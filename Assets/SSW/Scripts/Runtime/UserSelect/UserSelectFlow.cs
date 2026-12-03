using System;
using System.Collections;
using System.Collections.Generic;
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
        private NetworkMapWindow mapWindow;
        private ShopWindow shopWindow;
        private int mapIndex = -1;
        private bool reopeningMap;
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
                    else
                    {
                        ReopenLastMap();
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
            reopeningMap = true;
            shopWindow = null;
            mapWindow = null;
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

            OpenMap(index, screen.TileRect(index));
        }

        private void ReopenLastMap()
        {
            for (int i = 0; i < progress.Count; i++)
            {
                if (progress.Computer(i).Id == entry.Data.mapComputerId && progress.IsUnlocked(i))
                {
                    OpenMap(i, screen.TileRect(i));
                    return;
                }
            }
        }

        private void OpenMap(int index, RectInt? zoomFrom)
        {
            mapIndex = index;
            NodeMap map = new NodeMap(progress.Computer(index), entry.Data);
            mapWindow = new NetworkMapWindow(ui, map, entry.Data, OnNodeChosen);
            mapWindow.Open(zoomFrom);
            mapWindow.Window.Closed += OnMapClosed;
        }

        private void OnMapClosed(OsWindow closed)
        {
            closed.Closed -= OnMapClosed;
            mapWindow = null;
            if (reopeningMap || loading != null)
            {
                return;
            }

            if (entry.Data.mapComputerId.Length > 0)
            {
                entry.Data.mapComputerId = string.Empty;
                TrySave();
            }
        }

        private void CloseMapWindow()
        {
            if (mapWindow != null && !mapWindow.Window.IsClosing)
            {
                mapWindow.Window.Close();
            }
        }

        private void OnNodeChosen(MapNode node)
        {
            if (loading != null)
            {
                return;
            }

            if (node.Kind == MapNodeKind.Shop)
            {
                OpenShop(node);
                return;
            }

            EnterStage(node.Id);
        }

        private void OpenShop(MapNode node)
        {
            TeacherComputer computer = progress.Computer(mapIndex);
            List<string> captured = new List<string>(progress.Count);
            for (int i = 0; i < progress.Count; i++)
            {
                if (progress.IsCaptured(i))
                {
                    captured.Add(progress.Computer(i).Id);
                }
            }

            ShopLedger ledger = new ShopLedger(entry.Data, captured);
            shopWindow = new ShopWindow(ui, string.Format(NetworkTexts.ShopWindowTitleFormat, computer.Name), ledger, () => TrySave(), () => OnShopLeft(ledger, node.Id));
            shopWindow.Open();
        }

        private void OnShopLeft(ShopLedger ledger, string shopId)
        {
            shopWindow = null;
            if (reopeningMap)
            {
                return;
            }

            ledger.MarkVisited(shopId);
            TrySave();
            reopeningMap = true;
            CloseMapWindow();
            reopeningMap = false;
            OpenMap(mapIndex, null);
        }

        private void EnterStage(string stageId)
        {
            entry.Data.mapComputerId = progress.Computer(mapIndex).Id;
            if (!TrySaveCurrentStage(stageId))
            {
                return;
            }

            if (!scenes.IsAvailable(SceneNames.Stage))
            {
                string name = progress.Computer(mapIndex).Name;
                ShowBox(string.Format(UserSelectTexts.ComputerTitleFormat, name), string.Format(UserSelectTexts.NotInstalledFormat, name), MessageBoxIcon.Info, MessageBoxButtons.Ok);
                return;
            }

            ui.Sound.Play(UiSound.DiskSeek);
            LoadScene(SceneNames.Stage);
        }

        private bool TrySaveCurrentStage(string stageId)
        {
            entry.Data.currentStageId = stageId;
            return TrySave();
        }

        private bool TrySave()
        {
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
