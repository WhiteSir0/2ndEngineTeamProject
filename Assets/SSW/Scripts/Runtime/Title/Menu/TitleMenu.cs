using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using SSW.Core.Audio;
using SSW.Core.Save;
using SSW.Core.Scenes;
using SSW.PixelUI;
using SSW.Title.Settings;
using UnityEngine;

namespace SSW.Title.Menu
{
    public sealed class TitleMenu : IDisposable
    {
        private const float LaunchDelaySeconds = 0.35f;
        private const float LaunchFadeSeconds = 0.6f;
        private const float RecoverFadeSeconds = 0.3f;
        private const int StartButtonLeft = 2;
        private const int StartButtonBottom = 3;
        private const int StartButtonWidth = 54;
        private const int StartButtonHeight = 22;

        private readonly PixelUi ui;
        private readonly SaveStore saves;
        private readonly SceneLoader scenes;
        private readonly SettingsDialog settingsDialog;
        private readonly MonoBehaviour host;
        private readonly Action shutdownRequested;
        private OsWindow messageBox;
        private Coroutine launch;
        private PixelCursorRequest busyCursor;

        public TitleMenu(PixelUi ui, SaveStore saves, SceneLoader scenes, SettingsDialog settingsDialog, MonoBehaviour host, Action shutdownRequested)
        {
            this.ui = ui;
            this.saves = saves;
            this.scenes = scenes;
            this.settingsDialog = settingsDialog;
            this.host = host;
            this.shutdownRequested = shutdownRequested;
        }

        public IReadOnlyList<PopupMenuItem> BuildStartMenuItems(Action openRun)
        {
            bool hasSave = saves.Exists();
            return new[]
            {
                PopupMenuItem.Command(Mal.newrun, StartNewGame, LargeIcon(PixelIcons.NewGame)),
                PopupMenuItem.Command(Mal.keepgoing, ContinueGame, LargeIcon(PixelIcons.Continue), hasSave),
                PopupMenuItem.Command(Mal.tweak, OpenSettingsFromStart, LargeIcon(PixelIcons.Settings)),
                PopupMenuItem.Command(Mal.wipeitem, AskEraseSave, LargeIcon(PixelIcons.Erase), hasSave),
                PopupMenuItem.Command(Mal.runitem, openRun, LargeIcon(PixelIcons.Computer)),
                PopupMenuItem.Separator(),
                PopupMenuItem.Command(Mal.quititem, AskShutdown, LargeIcon(PixelIcons.Shutdown))
            };
        }

        public void StartNewGame()
        {
            if (RefuseWhileBusy())
            {
                return;
            }

            switch (TitleRoutes.ForNewGame(scenes.IsAvailable(SceneNames.Tutorial), saves.Exists()))
            {
                case NewGameStep.NotInstalled:
                    ShowNotInstalled(SceneNames.Tutorial);
                    break;
                case NewGameStep.ConfirmOverwrite:
                    ShowBox(Mal.newruntitle, Mal.overwriteq, MessageBoxIcon.Warning, MessageBoxButtons.YesNo, OnOverwriteAnswered, 1);
                    break;
                default:
                    BeginNewGame();
                    break;
            }
        }

        public void LaunchVirus()
        {
            if (saves.Exists())
            {
                ContinueGame();
            }
            else
            {
                StartNewGame();
            }
        }

        public bool TryOpenSchoolNetwork()
        {
            return LaunchSavedGame(schoolNetworkOnly: true);
        }

        public void Dispose()
        {
            if (launch != null && host != null)
            {
                host.StopCoroutine(launch);
            }

            launch = null;
            busyCursor.Release();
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

        private void OnOverwriteAnswered(MessageBoxResult result)
        {
            if (result == MessageBoxResult.Yes)
            {
                BeginNewGame();
            }
        }

        private void BeginNewGame()
        {
            try
            {
                saves.Save(new SaveData());
            }
            catch (SaveStoreException exception)
            {
                ShowFileError(Mal.newruntitle, Mal.cantwrite, exception);
                return;
            }

            Launch(SceneNames.Tutorial);
        }

        private void ContinueGame()
        {
            LaunchSavedGame();
        }

        private bool LaunchSavedGame(bool schoolNetworkOnly = false)
        {
            if (RefuseWhileBusy())
            {
                return true;
            }

            SaveLoadResult result;
            try
            {
                result = saves.Load();
            }
            catch (SaveStoreException exception)
            {
                ShowFileError(Mal.keepgoingtitle, Mal.cantread, exception);
                return true;
            }

            ContinuePlan plan = TitleRoutes.ForContinue(result);
            if (schoolNetworkOnly && (plan.Outcome == ContinueOutcome.Missing || plan.SceneName == SceneNames.Tutorial))
            {
                return false;
            }

            switch (plan.Outcome)
            {
                case ContinueOutcome.Corrupted:
                    ShowBox(Mal.keepgoingtitle, string.Format(Mal.brokensave, plan.CorruptFileName), MessageBoxIcon.Error, MessageBoxButtons.Ok);
                    break;
                case ContinueOutcome.Missing:
                    ShowBox(Mal.keepgoingtitle, Mal.nosave, MessageBoxIcon.Info, MessageBoxButtons.Ok);
                    break;
                default:
                    LaunchIfInstalled(plan.SceneName);
                    break;
            }

            return true;
        }

        public void OpenSettings(RectInt zoomFrom)
        {
            if (RefuseWhileBusy())
            {
                return;
            }

            settingsDialog.Open(zoomFrom);
        }

        private void OpenSettingsFromStart()
        {
            Vector2Int screen = ui.Screen.VirtualSize;
            OpenSettings(new RectInt(StartButtonLeft, screen.y - StartButtonBottom - StartButtonHeight, StartButtonWidth, StartButtonHeight));
        }

        private void AskEraseSave()
        {
            if (RefuseWhileBusy())
            {
                return;
            }

            ShowBox(Mal.wipetitle, Mal.wipeq, MessageBoxIcon.Warning, MessageBoxButtons.YesNo, OnEraseAnswered, 1);
        }

        private void OnEraseAnswered(MessageBoxResult result)
        {
            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                saves.Delete();
            }
            catch (SaveStoreException exception)
            {
                ShowFileError(Mal.wipetitle, Mal.cantdelete, exception);
                return;
            }

            ShowBox(Mal.wipetitle, Mal.wipedout, MessageBoxIcon.Info, MessageBoxButtons.Ok);
        }

        public void AskShutdown()
        {
            if (RefuseWhileBusy())
            {
                return;
            }

            ShowBox(Mal.byetitle, Mal.byeq, MessageBoxIcon.Question, MessageBoxButtons.YesNo, OnShutdownAnswered);
        }

        private void OnShutdownAnswered(MessageBoxResult result)
        {
            if (result == MessageBoxResult.Yes)
            {
                shutdownRequested();
            }
        }

        private void LaunchIfInstalled(string sceneName)
        {
            if (!scenes.IsAvailable(sceneName))
            {
                ShowNotInstalled(sceneName);
                return;
            }

            Launch(sceneName);
        }

        private void Launch(string sceneName)
        {
            busyCursor = ui.Cursor.Push(PixelCursorShape.Busy);
            ui.Sound.Play(UiSound.DiskSeek);
            launch = host.StartCoroutine(LaunchRoutine(sceneName));
        }

        private IEnumerator LaunchRoutine(string sceneName)
        {
            yield return new WaitForSecondsRealtime(LaunchDelaySeconds);
            yield return ui.Transition.FadeOutRoutine(LaunchFadeSeconds, Color.black);
            Awaitable.Awaiter loading = scenes.LoadAsync(sceneName).GetAwaiter();
            while (!loading.IsCompleted)
            {
                yield return null;
            }

            launch = null;
            busyCursor.Release();
            try
            {
                loading.GetResult();
            }
            catch (Exception exception) when (exception is InvalidOperationException || exception is ArgumentException)
            {
                Debug.LogException(exception);
                ui.Transition.FadeIn(RecoverFadeSeconds);
                ShowBox(TitleMenuTexts.ProgramName(sceneName), Mal.launchfail, MessageBoxIcon.Error, MessageBoxButtons.Ok);
            }
        }

        private bool RefuseWhileBusy()
        {
            if (launch == null && messageBox == null)
            {
                return false;
            }

            ui.Sound.Play(UiSound.Deny);
            if (messageBox != null)
            {
                messageBox.FlashTitle();
            }

            return true;
        }

        private void ShowNotInstalled(string sceneName)
        {
            ShowBox(TitleMenuTexts.ProgramName(sceneName), Mal.notinstalled, MessageBoxIcon.Info, MessageBoxButtons.Ok);
        }

        private void ShowFileError(string title, string format, SaveStoreException exception)
        {
            Debug.LogException(exception);
            ShowBox(title, string.Format(format, Path.GetFileName(exception.FilePath)), MessageBoxIcon.Error, MessageBoxButtons.Ok);
        }

        private void ShowBox(string title, string text, MessageBoxIcon icon, MessageBoxButtons buttons, Action<MessageBoxResult> onResult = null, int defaultButton = 0)
        {
            messageBox = ui.MessageBoxes.Show(title, text, icon, buttons, onResult, defaultButton);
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

        private Sprite LargeIcon(string name)
        {
            return ui.Theme.Icon(name, PixelIconSize.Large);
        }
    }
}
