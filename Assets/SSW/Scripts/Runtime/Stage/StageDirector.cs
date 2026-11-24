using System;
using System.Collections;
using System.Collections.Generic;
using SSW.App;
using SSW.Core.Audio;
using SSW.Core.Save;
using SSW.Core.Scenes;
using SSW.Play;
using SSW.PixelUI;
using SSW.Tutorial;
using UnityEngine;

namespace SSW.Stage
{
    internal sealed class StageDirector : IDisposable
    {
        private const float FadeInSeconds = 0.8f;
        private const float ExitFadeSeconds = 0.6f;
        private const float AnnouncementSeconds = 2.2f;
        private const float WaveSettleSeconds = 0.8f;
        private const float ToastSeconds = 0.6f;
        private const float FloorDamagePerSecond = 4f;
        private const int LevelsPerWave = 1;

        private readonly UiosContext context;
        private readonly MonoBehaviour host;
        private readonly SaveData save;
        private readonly StageInfo stage;
        private readonly StageArena arena;
        private readonly StageKeys keys;
        private readonly List<WaveRunner> runners = new List<WaveRunner>(2);
        private Coroutine flow;
        private GuideWindow guide;
        private int waveIndex = -1;
        private int wavesCleared;
        private int shownWave = -1;
        private int shownRemaining = -1;
        private bool finished;
        private bool leaving;

        public StageDirector(UiosContext context, PlaySprites sprites, MonoBehaviour host)
        {
            this.context = context;
            this.host = host;
            save = LoadSave(context.Saves);
            stage = StageCatalog.Resolve(save.currentStageId);
            arena = new StageArena(context.Ui, sprites, stage, StageProgress.StartingHealth(save), save.maxHealth);
            foreach (AugmentRecord record in save.augments)
            {
                AugmentInfo info = AugmentCatalog.FindById(record.id);
                if (info != null)
                {
                    arena.Install(info);
                }
            }

            keys = new StageKeys(context.Ui, AskQuit);
            context.Ui.Keys.Push(keys);
        }

        private PixelUi Ui => context.Ui;

        public void Begin()
        {
            Ui.Transition.Cover(Color.black);
            arena.SetControls(false);
            flow = host.StartCoroutine(Run(true));
        }

        public void Tick(float deltaTime)
        {
            arena.Field.Paused = finished || leaving || Ui.Windows.HasModal;
            arena.Tick(deltaTime);
            if (arena.Field.Paused)
            {
                return;
            }

            foreach (WaveRunner runner in runners)
            {
                runner.Tick(deltaTime);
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
            Ui.Keys.Remove(keys);
            guide?.Destroy();
            arena.Dispose();
        }

        private IEnumerator Run(bool intro)
        {
            arena.Hud.SetStatus(stage.Title);
            if (intro)
            {
                yield return Ui.Transition.FadeInRoutine(FadeInSeconds);
                arena.LockLayout();
                arena.SetControls(true);
                yield return Announce(string.Format(StageTexts.IntrusionFormat, stage.ComputerName));
            }
            else
            {
                arena.SetControls(true);
            }

            for (int i = 0; i < stage.Waves.Count; i++)
            {
                yield return RunWave(i);
                wavesCleared = i + 1;
                Ui.Sound.Play(UiSound.PowerUp);
                yield return Wait(WaveSettleSeconds);
                EndWave();
                if (i + 1 < stage.Waves.Count)
                {
                    yield return Announce(string.Format(StageTexts.WaveClearFormat, i + 1, LevelsPerWave));
                }
            }

            yield return Finish();
        }

        private IEnumerator RunWave(int index)
        {
            StageWave wave = stage.Waves[index];
            arena.OpenWaveWindows(wave.Windows, index);
            arena.Field.FloorDamagePerSecond = FloorDamagePerSecond;
            yield return Announce(string.Format(StageTexts.WaveFormat, index + 1, stage.Waves.Count, wave.Description));
            waveIndex = index;
            foreach (WavePlan lane in wave.Lanes)
            {
                runners.Add(new WaveRunner(arena.Field, lane));
            }

            while (!WaveComplete())
            {
                yield return null;
            }
        }

        private void EndWave()
        {
            runners.Clear();
            waveIndex = -1;
            arena.Field.ClearActors();
            arena.CloseWaveWindows();
            arena.Field.FloorDamagePerSecond = 0f;
            arena.Hud.SetStatus(stage.Title);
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
            arena.SetControls(false);
            arena.Hud.SetStatus(string.Empty);
            ClearSequence clear = new ClearSequence(Ui);
            yield return clear.PlayGlitch();
            int earned = wavesCleared * LevelsPerWave;
            SaveClear(earned);
            clear.ShowToast(StageTexts.ToastTitle, string.Format(StageTexts.ToastBodyFormat, stage.ComputerName));
            yield return Wait(ToastSeconds);
            StageResult result = new StageResult(true, stage.Title, wavesCleared, stage.Waves.Count, earned, save.levels);
            OsWindow window = StageResultWindow.Open(Ui, result, () => Leave(SceneNames.UserSelect), () => Leave(SceneNames.Title));
            clear.HighlightCloseButton(window);
        }

        private void Fail()
        {
            finished = true;
            StopFlow();
            runners.Clear();
            waveIndex = -1;
            guide?.Destroy();
            guide = null;
            arena.SetControls(false);
            arena.Hud.SetStatus(string.Empty);
            StageResult result = new StageResult(false, stage.Title, wavesCleared, stage.Waves.Count, 0, save.levels);
            StageResultWindow.Open(Ui, result, Retry, () => Leave(SceneNames.Title));
        }

        private void Retry()
        {
            arena.ResetForRetry();
            arena.Field.FloorDamagePerSecond = 0f;
            wavesCleared = 0;
            shownWave = -1;
            finished = false;
            flow = host.StartCoroutine(Run(false));
        }

        private void SaveClear(int earned)
        {
            StageProgress.Clear(save, stage.Id, earned, arena.Player.Health.Current, arena.Player.Health.Max);
            try
            {
                context.Saves.Save(save);
            }
            catch (SaveStoreException exception)
            {
                Debug.LogException(exception);
                Ui.MessageBoxes.Show(StageTexts.ClearTitle, string.Format(StageTexts.SaveFailedFormat, exception.Message), MessageBoxIcon.Error, MessageBoxButtons.Ok);
            }
        }

        private void ShowStatus()
        {
            if (waveIndex < 0)
            {
                return;
            }

            int remaining = arena.Field.CountEnemiesAlive();
            foreach (WaveRunner runner in runners)
            {
                remaining += runner.PendingSpawns;
            }

            if (remaining == shownRemaining && waveIndex == shownWave)
            {
                return;
            }

            shownRemaining = remaining;
            shownWave = waveIndex;
            arena.Hud.SetStatus(string.Format(StageTexts.StatusFormat, waveIndex + 1, stage.Waves.Count, remaining));
        }

        private IEnumerator Announce(string message)
        {
            Ui.Sound.Play(UiSound.Notify);
            guide = new GuideWindow(Ui, message, Array.Empty<string>());
            guide.SlideIn();
            yield return Wait(AnnouncementSeconds);
            bool closed = false;
            guide.Complete(() => closed = true);
            while (!closed)
            {
                yield return null;
            }

            guide = null;
        }

        private void AskQuit()
        {
            if (Ui.Windows.HasModal || leaving || finished)
            {
                return;
            }

            Ui.MessageBoxes.Show(StageTexts.QuitTitle, StageTexts.QuitBody, MessageBoxIcon.Question, MessageBoxButtons.YesNo, result =>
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
        }

        private static SaveData LoadSave(SaveStore saves)
        {
            try
            {
                SaveLoadResult loaded = saves.Load();
                return loaded.Status == SaveLoadStatus.Loaded ? loaded.Data : new SaveData();
            }
            catch (SaveStoreException exception)
            {
                Debug.LogException(exception);
                return new SaveData();
            }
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
