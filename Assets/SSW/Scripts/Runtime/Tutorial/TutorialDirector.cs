using System;
using System.Collections;
using System.Collections.Generic;
using SSW.App;
using SSW.Core.Audio;
using SSW.Core.Save;
using SSW.Core.Scenes;
using SSW.DevTools;
using SSW.Play;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Tutorial
{
    public sealed class TutorialDirector : IDisposable
    {
        private const float StepGap = 0.45f;
        private const float WalkGoal = 56f;
        private const float DragGoal = 24f;
        private const float AnnouncementSeconds = 1.6f;
        private const float FadeInSeconds = 0.6f;
        private const float ExitFadeSeconds = 0.5f;
        private const int DummyOffsetFromRight = 40;

        private static readonly WavePlan Wave = new WavePlan("연습 웨이브", new[]
        {
            new WaveGroup(WaveSpawnKind.FileWorm, 6, 0.7f, TutorialTexts.WormAnnouncement),
            new WaveGroup(WaveSpawnKind.ErrorPopup, 2, 1.1f, TutorialTexts.PopupAnnouncement)
        });

        private readonly UiosContext context;
        private readonly MonoBehaviour host;
        private readonly TutorialStage stage;
        private readonly TutorialKeys keys;
        private GuideWindow guide;
        private WaveRunner wave;
        private Coroutine flow;
        private int dashes;
        private int deletes;
        private int launches;
        private bool installing;
        private bool recovering;
        private bool leaving;
        private bool finishing;
        private int shownEnemies = -1;

        public TutorialDirector(UiosContext context, PlaySprites sprites, MonoBehaviour host)
        {
            this.context = context;
            this.host = host;
            stage = new TutorialStage(context.Ui, sprites);
            stage.Player.Dashed += () => dashes++;
            stage.Field.Selector.Deleted += () => deletes++;
            stage.Programs.Launched += _ => launches++;
            keys = new TutorialKeys(context.Ui, stage.Programs, AskQuit);
            context.Ui.Keys.Push(keys);
            context.Ui.Windows.SpacePressesControls = false;
        }

        private PixelUi Ui => context.Ui;

        internal DebugScene CreateDebugScene()
        {
            return DebugScene.ForSaveFile(DebugTexts.TutorialScene, context.Saves, stage.Field, new[]
            {
                new DebugCommand(DebugTexts.SkipTutorial, DebugSkipTutorial),
                new DebugCommand(DebugTexts.InstallAll, DebugInstallAll)
            });
        }

        public void Begin()
        {
            Ui.Transition.Cover(Color.black);
            stage.SetControls(false);
            flow = host.StartCoroutine(Run());
        }

        public void Tick(float deltaTime)
        {
            stage.Field.Paused = installing || recovering || leaving || Ui.Windows.HasModal;
            stage.Tick(deltaTime);
            if (stage.Field.Paused || wave == null)
            {
                return;
            }

            wave.Tick(deltaTime);
            ShowEnemyCount(wave.IsComplete ? 0 : stage.Field.CountEnemiesAlive());
            if (stage.Player.Health.IsDead && !recovering)
            {
                recovering = true;
                Ui.MessageBoxes.Show(TutorialTexts.DeathTitle, TutorialTexts.DeathBody, MessageBoxIcon.Error, MessageBoxButtons.Ok, _ => RestartWave());
            }
        }

        public void Dispose()
        {
            if (flow != null)
            {
                host.StopCoroutine(flow);
            }

            context.Sound.StopMusic();
            Time.timeScale = 1f;
            Ui.Keys.Remove(keys);
            guide?.Destroy();
            stage.Dispose();
        }

        private IEnumerator Run()
        {
            stage.Hud.SetStatus(TutorialTexts.StatusPractice);
            yield return Ui.Transition.FadeInRoutine(FadeInSeconds);
            context.Sound.PlayMusic(BgmTrack.Desktop);
            stage.LockLayout();
            stage.SetControls(true);
            yield return Wait(0.35f);

            float walkBefore = stage.Player.DistanceWalked;
            yield return Step(TutorialTexts.MoveAndJump, new[] { TutorialTexts.KeyW, TutorialTexts.KeyA, TutorialTexts.KeyS, TutorialTexts.KeyD }, () => stage.Player.DistanceWalked - walkBefore >= WalkGoal);

            int dashesBefore = dashes;
            yield return Step(TutorialTexts.Dash, new[] { TutorialTexts.KeySpace, TutorialTexts.KeyShift }, () => dashes > dashesBefore);

            PracticeDummy dummy = SpawnDummy();
            yield return Step(TutorialTexts.Attack, new[] { TutorialTexts.KeyClick, TutorialTexts.KeyF }, () => dummy.IsDefeated);

            float dragBefore = stage.TotalDragged();
            yield return Step(TutorialTexts.DragWindow, new[] { TutorialTexts.KeyMouse }, () => stage.TotalDragged() - dragBefore >= DragGoal);

            int deletesBefore = deletes;
            stage.Field.Selector.ResetCooldown();
            SpawnDummy();
            yield return Step(TutorialTexts.MarqueeDelete, new[] { TutorialTexts.KeyRightDrag }, () => deletes > deletesBefore);

            AugmentInfo installed = null;
            installing = true;
            new AugmentInstallWizard(Ui, AugmentCatalog.Basic, info => installed = info).Open();
            while (installed == null)
            {
                yield return null;
            }

            installing = false;
            stage.Augments.Install(installed);
            stage.Programs.Add(installed);
            int launchesBefore = launches;
            string hotkey = stage.Programs.Count.ToString();
            yield return Step(string.Format(TutorialTexts.UseProgramFormat, installed.ExeName, hotkey), new[] { hotkey, TutorialTexts.KeyDoubleClick }, () => launches > launchesBefore);

            context.Sound.PlayMusic(BgmTrack.Battle);
            yield return Announce(TutorialTexts.WaveWarning);

            StartWave();
            while (!wave.IsComplete)
            {
                yield return null;
            }

            yield return Finish();
        }

        private IEnumerator Step(string message, IReadOnlyList<string> keyNames, Func<bool> done)
        {
            guide = new GuideWindow(Ui, message, keyNames);
            guide.SlideIn();
            while (!done())
            {
                yield return null;
            }

            bool closed = false;
            guide.Complete(() => closed = true);
            while (!closed)
            {
                yield return null;
            }

            guide = null;
            yield return Wait(StepGap);
        }

        private IEnumerator Announce(string message)
        {
            Ui.Sound.Play(UiSound.Alarm);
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

        private void ShowEnemyCount(int count)
        {
            if (count == shownEnemies)
            {
                return;
            }

            shownEnemies = count;
            stage.Hud.SetStatus(count > 0 ? string.Format(TutorialTexts.StatusWaveFormat, count) : string.Empty);
        }

        private PracticeDummy SpawnDummy()
        {
            Rect area = stage.Field.World.Area;
            PracticeDummy dummy = new PracticeDummy(stage.Field, new Vector2(area.center.x + DummyOffsetFromRight, area.center.y + 10f));
            stage.Field.Spawn(dummy);
            return dummy;
        }

        private void StartWave()
        {
            wave = new WaveRunner(stage.Field, Wave, new EnemySpawner(stage.Field));
            wave.GroupStarted += group => host.StartCoroutine(Announce(group.Announcement));
        }

        private void RestartWave()
        {
            stage.Field.ClearActors();
            stage.Player.Respawn(stage.SpawnPoint);
            StartWave();
            recovering = false;
        }

        private IEnumerator Finish()
        {
            finishing = true;
            context.Sound.StopMusic();
            stage.SetControls(false);
            stage.Hud.SetStatus(string.Empty);
            leaving = true;
            while (!SaveProgress(out string saveError))
            {
                MessageBoxResult? decision = null;
                Ui.MessageBoxes.Show(TutorialTexts.ClearWindowTitle, string.Format(TutorialTexts.SaveFailedFormat, saveError), MessageBoxIcon.Error, MessageBoxButtons.YesNo, result => decision = result);
                while (!decision.HasValue)
                {
                    yield return null;
                }

                if (decision != MessageBoxResult.Yes)
                {
                    yield return SceneTransitions.FadeAndLoad(Ui, context.Scenes, SceneNames.Title, ExitFadeSeconds);
                    yield break;
                }
            }

            ClearSequence clear = new ClearSequence(Ui);
            yield return clear.PlayGlitch();
            clear.ShowToast();
            yield return Wait(0.6f);
            bool proceed = false;
            clear.OpenExitWindow(() => proceed = true);
            while (!proceed)
            {
                yield return null;
            }

            string next = context.Scenes.IsAvailable(SceneNames.UserSelect) ? SceneNames.UserSelect : SceneNames.Title;
            if (next == SceneNames.Title)
            {
                bool acknowledged = false;
                Ui.MessageBoxes.Show(TutorialTexts.ClearWindowTitle, TutorialTexts.NextMissing, MessageBoxIcon.Info, MessageBoxButtons.Ok, _ => acknowledged = true);
                while (!acknowledged)
                {
                    yield return null;
                }
            }

            Ui.Cursor.Push(PixelCursorShape.Busy);
            yield return SceneTransitions.FadeAndLoad(Ui, context.Scenes, next, ExitFadeSeconds);
        }

        private bool SaveProgress(out string error)
        {
            try
            {
                SaveLoadResult loaded = context.Saves.Load();
                SaveData data = loaded.Status == SaveLoadStatus.Loaded ? loaded.Data : new SaveData();
                List<string> installed = new List<string>();
                foreach (AugmentInfo info in stage.Augments.Installed)
                {
                    installed.Add(info.Id);
                }

                context.Saves.Save(TutorialProgress.Complete(data, stage.Player.Health.Current, stage.Player.Health.Max, installed));
                error = null;
                return true;
            }
            catch (SaveStoreException exception)
            {
                Debug.LogException(exception);
                error = exception.Message;
                return false;
            }
        }

        private void AskQuit()
        {
            if (Ui.Windows.HasModal || leaving)
            {
                return;
            }

            Ui.MessageBoxes.Show(TutorialTexts.QuitTitle, TutorialTexts.QuitBody, MessageBoxIcon.Question, MessageBoxButtons.YesNo, result =>
            {
                if (result != MessageBoxResult.Yes)
                {
                    return;
                }

                leaving = true;
                context.Sound.StopMusic();
                Ui.Cursor.Push(PixelCursorShape.Busy);
                host.StartCoroutine(SceneTransitions.FadeAndLoad(Ui, context.Scenes, SceneNames.Title, ExitFadeSeconds));
            }, 1);
        }

        private void DebugSkipTutorial()
        {
            if (finishing || leaving)
            {
                Ui.Sound.Play(UiSound.Deny);
                return;
            }

            if (flow != null)
            {
                host.StopCoroutine(flow);
            }

            guide?.Destroy();
            guide = null;
            wave = null;
            installing = false;
            recovering = false;
            stage.Field.ClearActors();
            flow = host.StartCoroutine(Finish());
        }

        private void DebugInstallAll()
        {
            foreach (AugmentInfo info in AugmentCatalog.All)
            {
                if (!stage.Augments.IsInstalled(info))
                {
                    stage.Augments.Install(info);
                    stage.Programs.Add(info);
                }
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
