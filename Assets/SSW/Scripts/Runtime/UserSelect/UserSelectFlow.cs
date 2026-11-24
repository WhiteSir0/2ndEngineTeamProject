using System;
using System.Collections;
using System.IO;
using SSW.App;
using SSW.Core.Audio;
using SSW.Core.Save;
using SSW.Core.Scenes;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.UserSelect
{
    internal sealed class UserSelectFlow : IDisposable
    {
        private const float LoadFadeSeconds = 0.6f;
        private const float RecoverFadeSeconds = 0.3f;

        private readonly PixelUi ui;
        private readonly SaveStore saves;
        private readonly SceneLoader scenes;
        private readonly UserSelectScreen screen;
        private readonly UserSelectEntry entry;
        private readonly ComputerProgress progress;
        private readonly MonoBehaviour host;
        private readonly Action shutdownRequested;
        private OsWindow messageBox;
        private Coroutine loading;
        private PixelCursorRequest busyCursor;

        public UserSelectFlow(PixelUi ui, SaveStore saves, SceneLoader scenes, UserSelectScreen screen, UserSelectEntry entry, ComputerProgress progress, MonoBehaviour host, Action shutdownRequested)
        {
            this.ui = ui;
            this.saves = saves;
            this.scenes = scenes;
            this.screen = screen;
            this.entry = entry;
            this.progress = progress;
            this.host = host;
            this.shutdownRequested = shutdownRequested;
            screen.StartRequested += OnStartRequested;
            screen.LogoffRequested += LogOff;
            screen.ShutdownRequested += AskShutdown;
        }

        public void Begin()
        {
            switch (entry.Problem)
            {
                case SaveProblem.Corrupted:
                    ShowBox(UserSelectTexts.ProgramTitle, string.Format(UserSelectTexts.CorruptedFormat, entry.ProblemFileName), MessageBoxIcon.Error, MessageBoxButtons.Ok, _ => ReturnForTutorial());
                    break;
                case SaveProblem.ReadFailed:
                    ShowBox(UserSelectTexts.ProgramTitle, string.Format(UserSelectTexts.ReadFailedFormat, entry.ProblemFileName), MessageBoxIcon.Error, MessageBoxButtons.Ok, _ => ReturnForTutorial());
                    break;
                default:
                    if (entry.RequiresTutorial)
                    {
                        ReturnForTutorial();
                    }

                    break;
            }
        }

        public void Dispose()
        {
            screen.StartRequested -= OnStartRequested;
            screen.LogoffRequested -= LogOff;
            screen.ShutdownRequested -= AskShutdown;
            if (loading != null && host != null)
            {
                host.StopCoroutine(loading);
            }

            loading = null;
            busyCursor.Release();
            CloseMessageBox();
        }

        private void ReturnForTutorial()
        {
            screen.Lock();
            ShowBox(UserSelectTexts.ProgramTitle, UserSelectTexts.TutorialRequired, MessageBoxIcon.Info, MessageBoxButtons.Ok, _ => LoadScene(SceneNames.Title));
        }

        private void OnStartRequested(int index)
        {
            if (loading != null)
            {
                return;
            }

            if (!progress.IsUnlocked(index))
            {
                screen.RefuseLocked(index);
                return;
            }

            if (!TrySaveCurrentStage(progress.NextStageId(index)))
            {
                return;
            }

            if (!scenes.IsAvailable(SceneNames.Stage))
            {
                string name = progress.Computer(index).Name;
                ShowBox(string.Format(UserSelectTexts.ComputerTitleFormat, name), string.Format(UserSelectTexts.NotInstalledFormat, name), MessageBoxIcon.Info, MessageBoxButtons.Ok, null, 0, screen.TileRect(index));
                return;
            }

            ui.Sound.Play(UiSound.DiskSeek);
            LoadScene(SceneNames.Stage);
        }

        private bool TrySaveCurrentStage(string stageId)
        {
            entry.Data.currentStageId = stageId;
            try
            {
                saves.Save(entry.Data);
                return true;
            }
            catch (SaveStoreException exception)
            {
                Debug.LogException(exception);
                ShowBox(UserSelectTexts.ProgramTitle, string.Format(UserSelectTexts.WriteFailedFormat, Path.GetFileName(exception.FilePath)), MessageBoxIcon.Error, MessageBoxButtons.Ok);
                return false;
            }
        }

        private void LogOff()
        {
            if (loading == null)
            {
                LoadScene(SceneNames.Title);
            }
        }

        private void AskShutdown()
        {
            if (loading == null)
            {
                ShowBox(UserSelectTexts.ShutdownTitle, UserSelectTexts.ShutdownQuestion, MessageBoxIcon.Question, MessageBoxButtons.YesNo, OnShutdownAnswered, 0, screen.PowerRect);
            }
        }

        private void OnShutdownAnswered(MessageBoxResult result)
        {
            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            screen.Lock();
            shutdownRequested();
        }

        private void LoadScene(string sceneName)
        {
            screen.Lock();
            busyCursor = ui.Cursor.Push(PixelCursorShape.Busy);
            loading = host.StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            IEnumerator steps = SceneTransitions.FadeAndLoad(ui, scenes, sceneName, LoadFadeSeconds);
            while (true)
            {
                try
                {
                    if (!steps.MoveNext())
                    {
                        break;
                    }
                }
                catch (Exception exception) when (exception is InvalidOperationException || exception is ArgumentException)
                {
                    Debug.LogException(exception);
                    Recover();
                    yield break;
                }

                yield return steps.Current;
            }

            loading = null;
            busyCursor.Release();
        }

        private void Recover()
        {
            loading = null;
            busyCursor.Release();
            ui.Transition.FadeIn(RecoverFadeSeconds);
            screen.Unlock();
            ShowBox(UserSelectTexts.ProgramTitle, UserSelectTexts.LaunchFailed, MessageBoxIcon.Error, MessageBoxButtons.Ok);
        }

        private void ShowBox(string title, string text, MessageBoxIcon icon, MessageBoxButtons buttons, Action<MessageBoxResult> onResult = null, int defaultButton = 0, RectInt? zoomFrom = null)
        {
            messageBox = ui.MessageBoxes.Show(title, text, icon, buttons, onResult, defaultButton, zoomFrom);
            messageBox.Closed += ForgetMessageBox;
        }

        private void ForgetMessageBox(OsWindow closed)
        {
            closed.Closed -= ForgetMessageBox;
            if (messageBox == closed)
            {
                messageBox = null;
            }
        }

        private void CloseMessageBox()
        {
            if (messageBox == null)
            {
                return;
            }

            OsWindow open = messageBox;
            messageBox = null;
            open.Closed -= ForgetMessageBox;
            if (!open.IsClosing)
            {
                open.Close();
            }
        }
    }
}
