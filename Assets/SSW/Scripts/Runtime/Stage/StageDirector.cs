using System;
using System.Collections;
using System.Collections.Generic;
using SSW.App;
using SSW.Core.Audio;
using SSW.Core.Save;
using SSW.Core.Scenes;
using SSW.Core.Settings;
using SSW.DevTools;
using SSW.Play;
using SSW.PixelUI;
using SSW.Title.Settings;
using SSW.Tutorial;
using SSW.UserSelect;
using UnityEngine;

namespace SSW.Stage
{
    internal sealed class StageDirector : IStageMode
    {
        private const float FadeInSeconds = 0.55f;
        private const float ExitFadeSeconds = 0.5f;
        private const float BannerSeconds = 2.2f;
        private const float IntroBannerSeconds = 2.6f;
        private const float WaveSettleSeconds = 0.45f;
        private const float ToastSeconds = 0.55f;
        private const int UpgradeChoices = 3;
        private const float BreachBuildSeconds = 0.34f;
        private const float BreachSettleSeconds = 0.24f;
        private const float BreachPeak = 0.55f;
        private const float BreachHoldSeconds = 1.1f;
        private static readonly Color LevelUpColor = new Color32(0x4F, 0xD8, 0xFF, 0xFF);

        private readonly UiosContext context;
        private readonly MonoBehaviour host;
        private readonly SaveData save;
        private readonly StageInfo stage;
        private readonly StageArena arena;
        private readonly StageKeys keys;
        private readonly List<WaveRunner> runners = new List<WaveRunner>(4);
        private readonly PlayerStats stats = new PlayerStats();
        private readonly UpgradeLoadout loadout;
        private readonly UpgradeDeck deck = new UpgradeDeck(new System.Random());
        private readonly SettingsDialog settingsDialog;
        private readonly StageRecord stageRecord = new StageRecord();
        private Experience experience;
        private List<string> checkpointCards;
        private int checkpointExp;
        private int checkpointExpLevels;
        private int checkpointHealth;
        private int checkpointMaxHealth;
        private Coroutine flow;
        private Coroutine bannerFlow;
        private AnalogGlitch breachGlitch;
        private GuideWindow guide;
        private CaptureObjective capture;
        private SweepSchedule sweeps;
        private IBoss boss;
        private int waveIndex = -1;
        private int reachedWave;
        private int wavesCleared;
        private int levelsEarned;
        private int shownWave = -1;
        private int shownValue = -1;
        private bool finished;
        private bool leaving;
        private bool skipWave;
        private bool boostedMusic;

        public StageDirector(UiosContext context, PlaySprites sprites, MonoBehaviour host, SaveData save)
        {
            this.context = context;
            this.host = host;
            this.save = save;
            stage = StageCatalog.Resolve(save.currentStageId);
            loadout = new UpgradeLoadout(save.cardIds);
            stats.EasyMode = context.Settings.Current.easyMode;
            loadout.Apply(stats);
            experience = new Experience(save.exp, save.expLevels);
            arena = new StageArena(context.Ui, sprites, stage.ComputerIndex, stats, loadout, StageProgress.StartingHealth(save, stats.MaxHealth));
            arena.Field.ExpCollected += GainExperience;
            arena.Field.EnemyDefeated += CountKill;
            arena.Player.Health.Damaged += stageRecord.AddDamage;
            settingsDialog = new SettingsDialog(context.Ui, context.Settings);
            foreach (AugmentRecord record in save.augments)
            {
                AugmentInfo info = AugmentCatalog.FindById(record.id);
                if (info != null)
                {
                    arena.Install(info);
                }
            }

            keys = new StageKeys(context.Ui, arena.Programs, AskQuit, ShowStats);
            checkpointCards = new List<string>(save.cardIds);
            checkpointExp = save.exp;
            checkpointExpLevels = save.expLevels;
            MarkHealthCheckpoint();
            context.Settings.Changed += OnSettingsChanged;
            context.Ui.Keys.Push(keys);
            context.Ui.Windows.SpacePressesControls = false;
        }

        private PixelUi Ui => context.Ui;

        public DebugScene CreateDebugScene()
        {
            return new DebugScene(stage.Title, () => save, _ => SaveDebugEdit(), arena.Field, new[]
            {
                new DebugCommand(DebugTexts.SkipWave, DebugSkipWave),
                new DebugCommand(DebugTexts.ClearNode, DebugClearNode),
                new DebugCommand(DebugTexts.OfferCard, DebugOfferCard),
                new DebugCommand(DebugTexts.LevelUp, DebugLevelUp),
                new DebugCommand(DebugTexts.InstallAll, DebugInstallAll)
            });
        }

        public void Begin()
        {
            Ui.Transition.Cover(Color.black);
            arena.SetControls(false);
            flow = host.StartCoroutine(Run(true, 0));
        }

        public void Tick(float deltaTime)
        {
            arena.Field.Paused = finished || leaving || breachGlitch != null || Ui.Windows.HasModal;
            arena.Tick(deltaTime);
            if (arena.Field.Paused)
            {
                return;
            }

            stageRecord.Tick(deltaTime, arena.Field.Combo.Count);
            foreach (WaveRunner runner in runners)
            {
                runner.Tick(deltaTime);
            }

            if (capture != null)
            {
                capture.Tick(deltaTime);
                arena.ShowCapture(capture.Ratio);
            }

            sweeps?.Tick(deltaTime);

            if (!boostedMusic && boss is PrincipalBoss principal && principal.Phase >= 3)
            {
                boostedMusic = true;
                context.Sound.SetMusicPitch(1.07f);
            }

            ShowStatus();
            if (arena.Player.Health.IsDead)
            {
                Fail();
            }
        }

        public void Dispose()
        {
            StopFlow();
            StopBanner();
            context.Sound.StopMusic();
            context.Settings.Changed -= OnSettingsChanged;
            Ui.Keys.Remove(keys);
            settingsDialog.Dispose();
            arena.Field.ExpCollected -= GainExperience;
            arena.Field.EnemyDefeated -= CountKill;
            arena.Player.Health.Damaged -= stageRecord.AddDamage;
            arena.Dispose();
        }

        private IEnumerator Run(bool intro, int firstWave)
        {
            arena.Hud.SetStatus(stage.Title);
            ShowLevel();
            if (intro)
            {
                yield return Ui.Transition.FadeInRoutine(FadeInSeconds);
                arena.LockLayout();
                arena.SetControls(true);
                ShowBanner(string.Format(Mal.connected, stage.ComputerName), IntroBannerSeconds);
                while (bannerFlow != null)
                {
                    yield return null;
                }
            }
            else
            {
                arena.SetControls(true);
            }

            for (int i = firstWave; i < stage.Waves.Count; i++)
            {
                reachedWave = i;
                yield return RunWave(i);
                wavesCleared = i + 1;
                levelsEarned += stage.Waves[i].Reward;
                ShowLevel();
                Ui.Sound.Play(UiSound.PowerUp);
                arena.Field.SlowMo(0.3f, 0.2f);
                yield return Wait(WaveSettleSeconds);
                EndWave();
                if (i + 1 < stage.Waves.Count)
                {
                    ShowBanner(string.Format(Mal.waveclear, i + 1, stage.Waves[i].Reward), 1.1f);
                    yield return OfferUpgrade();
                    yield return Breach(i + 1);
                }
            }

            yield return Finish();
        }

        private IEnumerator RunWave(int index)
        {
            StageWave wave = stage.Waves[index];
            skipWave = false;
            boostedMusic = false;
            bool bossWave = wave.Kind == StageWaveKind.Boss;
            arena.Field.Threat = StageProgress.ThreatFor(stage.ComputerIndex, bossWave);
            arena.Field.Danmaku.Density = StageProgress.DanmakuDensityFor(stage.ComputerIndex, bossWave);
            arena.Field.FloorDamagePerSecond = 0f;
            PlayWaveMusic(wave);
            if (wave.Kind == StageWaveKind.Capture)
            {
                arena.OpenCapture(wave.Layout);
            }
            else
            {
                arena.OpenWindows(wave.Layout);
            }

            arena.ScatterProps();

            ShowBanner(string.Format(Mal.wavehead, index + 1, stage.Waves.Count, wave.Description), BannerSeconds);
            waveIndex = index;
            switch (wave.Kind)
            {
                case StageWaveKind.Capture:
                    capture = new CaptureObjective(arena.Field, arena.Spawner, arena.Target, wave.Reinforcements, wave.CaptureSeconds);
                    while (!skipWave && !capture.IsComplete)
                    {
                        yield return null;
                    }

                    break;
                case StageWaveKind.Boss:
                    checkpointCards = loadout.PermanentIds();
                    checkpointExp = experience.Current;
                    checkpointExpLevels = experience.LevelsGained;
                    MarkHealthCheckpoint();
                    boss = CreateBoss(wave);
                    arena.Field.Spawn(boss);
                    while (!skipWave && !boss.IsFinished)
                    {
                        yield return null;
                    }

                    break;
                default:
                    sweeps = wave.SweepInterval > 0f ? new SweepSchedule(arena.Field, wave.SweepInterval) : null;
                    if (wave.TryFindMorphTarget(out WaveSpawnKind morphInto))
                    {
                        arena.Spawner.MorphInto = morphInto;
                    }

                    foreach (WavePlan lane in wave.Lanes)
                    {
                        runners.Add(new WaveRunner(arena.Field, lane, arena.Spawner));
                    }

                    runners[0].GroupStarted += AnnouncePhase;

                    while (!skipWave && !WaveComplete())
                    {
                        yield return null;
                    }

                    sweeps = null;
                    arena.Field.RequestDismissEnemies(null);
                    break;
            }
        }

        private IEnumerator Breach(int nextWave)
        {
            Vector2Int widened = Ui.Screen.VirtualSizeAt(nextWave);
            if (widened == Ui.Screen.VirtualSize)
            {
                yield break;
            }

            StopBanner();
            yield return AnalogGlitch.Freeze(Ui, created => breachGlitch = created);
            Ui.Sound.Play(UiSound.Static);
            yield return Glitching(BreachBuildSeconds, 0f, BreachPeak);
            arena.Expand(nextWave);
            arena.Field.Play(UiSound.Shockwave);
            yield return Glitching(BreachSettleSeconds, BreachPeak, BreachPeak * 0.4f);
            breachGlitch.Dispose();
            breachGlitch = null;
            arena.Field.Shake(5f, 0.35f);
            ShowBanner(string.Format(Mal.screenbreach, widened.x, widened.y), BreachHoldSeconds);
            yield return Wait(BreachHoldSeconds);
        }

        private IEnumerator Glitching(float seconds, float from, float to)
        {
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                float delta = Time.unscaledDeltaTime;
                elapsed += delta;
                breachGlitch.Advance(delta, Mathf.Lerp(from, to, elapsed / seconds));
                yield return null;
            }
        }

        private void PlayWaveMusic(StageWave wave)
        {
            if (wave.Kind != StageWaveKind.Boss)
            {
                context.Sound.PlayMusic(BgmTrack.Battle);
                return;
            }

            context.Sound.PlayMusic(wave.BossKind == BossKind.Principal ? BgmTrack.Principal : BgmTrack.Boss);
        }

        private IEnumerator OfferUpgrade()
        {
            bool decided = false;
            new UpgradeCardWindow(Ui, deck.Draw(UpgradeChoices, loadout), loadout, stats, offer =>
            {
                ApplyUpgrade(offer);
                decided = true;
            }).Open();
            while (!decided)
            {
                yield return null;
            }
        }

        private void ApplyUpgrade(UpgradeOffer offer)
        {
            Health health = arena.Player.Health;
            int previousMax = stats.MaxHealth;
            loadout.Add(offer);
            loadout.Apply(stats);
            health.Set(health.Current + Mathf.Max(0, stats.MaxHealth - previousMax), stats.MaxHealth);
            switch (offer.Card.Stat)
            {
                case UpgradeStat.Heal:
                    health.Heal(Mathf.RoundToInt(offer.Amount));
                    break;
                case UpgradeStat.Levels:
                    levelsEarned += Mathf.RoundToInt(offer.Amount);
                    break;
            }

            ShowLevel();
        }

        private void CountKill(IEnemy enemy)
        {
            stageRecord.AddKill();
        }

        private void GainExperience(int amount)
        {
            int gained = experience.Add(amount);
            if (gained > 0)
            {
                levelsEarned += gained;
                Ui.Sound.Play(UiSound.PowerUp);
                arena.Field.Numbers.Show(new Vector2(arena.Player.Body.Center.x, arena.Player.Body.Top - 8f), Mal.levelup, LevelUpColor);
            }

            ShowLevel();
        }

        private void ShowLevel()
        {
            arena.Hud.SetLevel(save.levels + levelsEarned, experience.Ratio);
        }

        private void EndWave()
        {
            runners.Clear();
            capture = null;
            sweeps = null;
            boss = null;
            waveIndex = -1;
            arena.Field.ClearActors();
            arena.CloseWaveWindows();
            arena.Field.FloorDamagePerSecond = 0f;
            arena.Hud.SetStatus(stage.Title);
        }

        private IBoss CreateBoss(StageWave wave)
        {
            Playfield field = arena.Field;
            switch (wave.BossKind)
            {
                case BossKind.Morph:
                    return new MorphBoss(field, arena.Spawner, wave.BossTitle, wave.BossHealth, wave.Reinforcements);
                case BossKind.Singer:
                    return new SingerBoss(field, arena.Spawner, wave.BossTitle, wave.BossHealth, wave.Reinforcements);
                case BossKind.Bear:
                    return new BearBoss(field, arena.Spawner, wave.BossTitle, wave.BossHealth);
                case BossKind.Editor:
                    return new EditorBoss(field, wave.BossTitle, wave.BossHealth, wave.BossTier);
                case BossKind.CodeEditor:
                    return new CodeEditorBoss(field, wave.BossTitle, wave.BossHealth, wave.BossTier);
                case BossKind.RiderIde:
                    return new RiderIdeBoss(field, wave.BossTitle, wave.BossHealth, wave.BossTier);
                case BossKind.Printer:
                    return new PrinterBoss(field, wave.BossTitle, wave.BossHealth, wave.BossTier);
                default:
                    return new PrincipalBoss(field, arena.Spawner, wave.BossTitle, wave.BossHealth, wave.Reinforcements);
            }
        }

        private void AnnouncePhase(WaveGroup group)
        {
            if (group.Announcement.Length > 0)
            {
                ShowBanner(group.Announcement, BannerSeconds);
            }
        }

        private bool WaveComplete()
        {
            foreach (WaveRunner runner in runners)
            {
                if (!runner.IsComplete)
                {
                    return false;
                }
            }

            return true;
        }

        private IEnumerator Finish()
        {
            finished = true;
            StopBanner();
            context.Sound.StopMusic();
            arena.SetControls(false);
            arena.Hud.SetStatus(string.Empty);
            ClearSequence clear = new ClearSequence(Ui);
            yield return clear.PlayGlitch();
            KeepPermanentGrowth();
            SaveClear(levelsEarned);
            clear.ShowToast(Mal.hacked, string.Format(Mal.pwned, stage.ComputerName));
            yield return Wait(ToastSeconds);
            StageResult result = new StageResult(true, stage.Title, wavesCleared, stage.Waves.Count, levelsEarned, save.levels, stageRecord, arena.Player.Health.Max);
            Action next = CampaignRoute.TryNext(save, out CampaignStep step) ? () => GoTo(step) : null;
            arena.Field.SetVisible(false);
            OsWindow window = StageResultWindow.Open(Ui, result, () => Leave(SceneNames.UserSelect), () => Leave(SceneNames.Title), () => settingsDialog.Open(), next);
            clear.HighlightCloseButton(window);
        }

        private void GoTo(CampaignStep step)
        {
            save.mapComputerId = step.ComputerId;
            save.currentStageId = step.Node.Id;
            if (TrySave())
            {
                Leave(SceneNames.Stage);
            }
        }

        private void Fail()
        {
            finished = true;
            StopFlow();
            StopBanner();
            context.Sound.StopMusic();
            runners.Clear();
            capture = null;
            sweeps = null;
            boss = null;
            waveIndex = -1;
            arena.SetControls(false);
            arena.Hud.SetStatus(string.Empty);
            StageResult result = new StageResult(false, stage.Title, wavesCleared, stage.Waves.Count, 0, save.levels, stageRecord, arena.Player.Health.Max);
            arena.Field.SetVisible(false);
            StageResultWindow.Open(Ui, result, Retry, () => Leave(SceneNames.UserSelect), () => settingsDialog.Open());
        }

        private void Retry()
        {
            int firstWave = stage.RetryWaveIndex(reachedWave);
            loadout.Restore(checkpointCards);
            loadout.Apply(stats);
            experience = new Experience(checkpointExp, checkpointExpLevels);
            arena.Field.Combo.Reset();
            stageRecord.Reset();
            arena.Field.Selector.Recharge();
            arena.Field.SetVisible(true);
            arena.Expand(firstWave);
            arena.ResetForRetry(StageProgress.ScaleHealth(checkpointHealth, checkpointMaxHealth, stats.MaxHealth));
            arena.Field.FloorDamagePerSecond = 0f;
            wavesCleared = firstWave;
            levelsEarned = 0;
            for (int i = 0; i < firstWave; i++)
            {
                levelsEarned += stage.Waves[i].Reward;
            }

            shownWave = -1;
            finished = false;
            flow = host.StartCoroutine(Run(false, firstWave));
        }

        private void MarkHealthCheckpoint()
        {
            checkpointHealth = arena.Player.Health.Current;
            checkpointMaxHealth = stats.MaxHealth;
        }

        private void OnSettingsChanged(GameSettings settings)
        {
            if (settings.easyMode == stats.EasyMode)
            {
                return;
            }

            int previousMax = stats.MaxHealth;
            stats.EasyMode = settings.easyMode;
            loadout.Apply(stats);
            Health health = arena.Player.Health;
            health.Set(StageProgress.ScaleHealth(health.Current, previousMax, stats.MaxHealth), stats.MaxHealth);
        }

        private void KeepPermanentGrowth()
        {
            Health health = arena.Player.Health;
            loadout.Restore(loadout.PermanentIds());
            loadout.Apply(stats);
            health.Set(Mathf.Min(health.Current, stats.MaxHealth), stats.MaxHealth);
            StageProgress.KeepGrowth(save, loadout.PermanentIds(), experience.Current, experience.LevelsGained);
        }

        private void SaveClear(int earned)
        {
            StageProgress.Clear(save, stage.Id, earned, arena.Player.Health.Current, arena.Player.Health.Max);
            TrySave();
        }

        private bool TrySave()
        {
            try
            {
                context.Saves.Save(save);
                return true;
            }
            catch (SaveStoreException exception)
            {
                Debug.LogException(exception);
                Ui.MessageBoxes.Show(Mal.clear, string.Format(Mal.stagesavefail, exception.Message), MessageBoxIcon.Error, MessageBoxButtons.Ok);
                return false;
            }
        }

        private void ShowStatus()
        {
            if (waveIndex < 0)
            {
                return;
            }

            int value = StatusValue();
            if (value == shownValue && waveIndex == shownWave)
            {
                return;
            }

            shownValue = value;
            shownWave = waveIndex;
            arena.Hud.SetStatus(StatusText(value));
        }

        private int StatusValue()
        {
            if (capture != null)
            {
                return Mathf.FloorToInt(capture.Ratio * 100f);
            }

            if (boss != null)
            {
                return Mathf.CeilToInt(boss.HealthRatio * 100f);
            }

            int remaining = arena.Field.CountEnemiesAlive();
            foreach (WaveRunner runner in runners)
            {
                remaining += runner.PendingSpawns;
            }

            return remaining;
        }

        private string StatusText(int value)
        {
            if (capture != null)
            {
                return string.Format(Mal.decrypting, value);
            }

            if (boss != null)
            {
                return string.Format(stage.Waves[waveIndex].BossStatusFormat, value);
            }

            return string.Format(Mal.stagestatus, waveIndex + 1, stage.Waves.Count, value);
        }

        private void ShowBanner(string message, float seconds)
        {
            StopBanner();
            bannerFlow = host.StartCoroutine(BannerRoutine(message, seconds));
        }

        private IEnumerator BannerRoutine(string message, float seconds)
        {
            Ui.Sound.Play(UiSound.Notify);
            guide = new GuideWindow(Ui, message, Array.Empty<string>());
            guide.SlideIn(StatusHud.ReservedWidth);
            yield return Wait(seconds);
            if (guide == null)
            {
                yield break;
            }

            bool closed = false;
            guide.Complete(() => closed = true);
            while (!closed)
            {
                yield return null;
            }

            guide = null;
            bannerFlow = null;
        }

        private void StopBanner()
        {
            if (bannerFlow != null)
            {
                host.StopCoroutine(bannerFlow);
                bannerFlow = null;
            }

            guide?.Destroy();
            guide = null;
        }

        private void ShowStats()
        {
            if (Ui.Windows.HasModal || leaving || finished)
            {
                return;
            }

            StageStatsWindow.Open(Ui, stats, loadout, save.levels + levelsEarned);
        }

        private void AskQuit()
        {
            if (Ui.Windows.HasModal || leaving || finished)
            {
                return;
            }

            Ui.MessageBoxes.Show(Mal.abort, Mal.abortq, MessageBoxIcon.Question, MessageBoxButtons.YesNo, result =>
            {
                if (result == MessageBoxResult.Yes)
                {
                    Leave(SceneNames.UserSelect);
                }
            }, 1);
        }

        private void Leave(string sceneName)
        {
            if (leaving)
            {
                return;
            }

            leaving = true;
            StopFlow();
            StopBanner();
            context.Sound.StopMusic();
            Ui.Cursor.Push(PixelCursorShape.Busy);
            host.StartCoroutine(SceneTransitions.FadeAndLoad(Ui, context.Scenes, sceneName, ExitFadeSeconds));
        }

        private void StopFlow()
        {
            if (flow != null)
            {
                host.StopCoroutine(flow);
                flow = null;
            }

            breachGlitch?.Dispose();
            breachGlitch = null;
        }

        private void SaveDebugEdit()
        {
            context.Saves.Save(save);
            ShowLevel();
        }

        private bool RefuseDebug(bool refused)
        {
            if (refused)
            {
                Ui.Sound.Play(UiSound.Deny);
            }

            return refused;
        }

        private void DebugSkipWave()
        {
            if (RefuseDebug(waveIndex < 0 || finished || leaving))
            {
                return;
            }

            skipWave = true;
            runners.Clear();
            capture = null;
            sweeps = null;
            arena.Field.RequestDismissEnemies(null);
        }

        private void DebugClearNode()
        {
            if (RefuseDebug(finished || leaving))
            {
                return;
            }

            StopFlow();
            StopBanner();
            EndWave();
            wavesCleared = stage.Waves.Count;
            flow = host.StartCoroutine(Finish());
        }

        private void DebugOfferCard()
        {
            if (RefuseDebug(finished || leaving || Ui.Windows.HasModal))
            {
                return;
            }

            host.StartCoroutine(OfferUpgrade());
        }

        private void DebugLevelUp()
        {
            if (RefuseDebug(finished || leaving))
            {
                return;
            }

            GainExperience(experience.Needed - experience.Current);
        }

        private void DebugInstallAll()
        {
            foreach (AugmentInfo info in AugmentCatalog.All)
            {
                if (arena.Augments.IsInstalled(info))
                {
                    continue;
                }

                arena.Install(info);
                save.augments.Add(new AugmentRecord(info.Id, false));
            }

            context.Saves.Save(save);
        }

        private static IEnumerator Wait(float seconds)
        {
            float end = Time.unscaledTime + seconds;
            while (Time.unscaledTime < end)
            {
                yield return null;
            }
        }
    }
}
