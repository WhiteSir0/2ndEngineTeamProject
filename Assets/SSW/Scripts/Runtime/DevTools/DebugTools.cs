using System;
using System.Collections;
using System.IO;
using SSW.App;
using SSW.Core.Audio;
using SSW.Core.Save;
using SSW.Core.Scenes;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SSW.DevTools
{
    internal sealed class DebugTools : MonoBehaviour
    {
        private const float RefreshSeconds = 0.2f;
        private const float TravelFadeSeconds = 0.4f;
        private static readonly string[] RunNames = { "debug", "debug.exe", "debugger", "디버그" };

        private UiosContext context;
        private DebugScene scene;
        private DebugBadge badge;
        private HitboxOverlay hitboxes;
        private DebugTaskbar taskbar;
        private DebugLoginDialog login;
        private DebugConsole console;
        private Coroutine travel;
        private float refreshTimer;
        private bool suspended;
        private bool openWhenResumed;

        public PixelUi Ui => context.Ui;
        public DebugScene Scene => scene;
        public bool IsConsoleOpen => console != null;

        public bool Suspended
        {
            get => suspended;
            set
            {
                suspended = value;
                if (!suspended && openWhenResumed)
                {
                    openWhenResumed = false;
                    Toggle();
                }
            }
        }

        public static DebugTools Attach(MonoBehaviour host, UiosContext context, DebugScene scene, bool withTaskbar = true)
        {
            DebugTools tools = host.gameObject.AddComponent<DebugTools>();
            tools.context = context;
            tools.scene = scene;
            tools.badge = new DebugBadge(context.Ui);
            if (withTaskbar)
            {
                tools.taskbar = new DebugTaskbar(context.Ui, tools);
            }

            if (scene.HasField)
            {
                scene.Field.Cheats = DebugSession.Cheats;
                tools.hitboxes = new HitboxOverlay(context.Ui, scene.Field);
            }

            if (DebugSession.Unlocked)
            {
                Time.timeScale = DebugSession.GameSpeed;
            }

            if (DebugSession.Unlocked && DebugSession.ReopenConsole)
            {
                DebugSession.ReopenConsole = false;
                tools.OpenConsole();
            }

            return tools;
        }

        public bool RunCommand(string command)
        {
            if (Array.IndexOf(RunNames, command.Trim().ToLowerInvariant()) < 0)
            {
                return false;
            }

            if (console != null)
            {
                console.Attract();
            }
            else
            {
                Toggle();
            }

            return true;
        }

        public void Toggle()
        {
            if (travel != null)
            {
                return;
            }

            if (login != null)
            {
                login.Attract();
                return;
            }

            if (!DebugSession.Unlocked)
            {
                login = new DebugLoginDialog(Ui, OnUnlocked, () => login = null);
                return;
            }

            if (console != null)
            {
                console.Close();
                return;
            }

            OpenConsole();
        }

        public void Deny()
        {
            Ui.Sound.Play(UiSound.Deny);
        }

        public void Run(DebugCommand command)
        {
            try
            {
                command.Run();
            }
            catch (SaveStoreException exception)
            {
                ShowSaveError(exception);
            }

            console?.Refresh();
        }

        public bool EditSave(Action<SaveData> edit, bool progressChanged)
        {
            try
            {
                edit(scene.EditSave());
                scene.SaveEdited(progressChanged);
            }
            catch (SaveStoreException exception)
            {
                ShowSaveError(exception);
                return false;
            }

            if (progressChanged && scene.ReloadOnProgress)
            {
                DebugSession.ReopenConsole = true;
                Travel(SceneManager.GetActiveScene().name);
            }

            return true;
        }

        public int SavedLevels()
        {
            try
            {
                return scene.EditSave().levels;
            }
            catch (SaveStoreException exception)
            {
                Debug.LogException(exception);
                return 0;
            }
        }

        public void SetGameSpeed(float speed)
        {
            DebugSession.GameSpeed = speed;
            Time.timeScale = speed;
            StateChanged();
        }

        public void CheatsChanged()
        {
            StateChanged();
        }

        public void Travel(string sceneName)
        {
            if (travel != null || context.Scenes.IsLoading || !context.Scenes.IsAvailable(sceneName))
            {
                Ui.MessageBoxes.Show(DebugTexts.ConsoleTitle, DebugTexts.TravelFailed, MessageBoxIcon.Warning, MessageBoxButtons.Ok);
                return;
            }

            console?.Close();
            Ui.Sound.Play(UiSound.DiskSeek);
            travel = StartCoroutine(TravelRoutine(sceneName));
        }

        public void Lock()
        {
            DebugSession.Lock();
            Time.timeScale = DebugSession.NormalSpeed;
            console?.Close();
            StateChanged();
            Ui.Sound.Play(UiSound.CrtOff);
        }

        private void Update()
        {
            if (HotkeyPressed())
            {
                if (suspended)
                {
                    openWhenResumed = true;
                }
                else
                {
                    Toggle();
                }
            }

            badge.Tick(Time.unscaledDeltaTime);
            taskbar?.Tick(Time.unscaledDeltaTime);
            if (hitboxes != null)
            {
                hitboxes.Tick(DebugSession.Unlocked && DebugSession.ShowHitboxes);
            }

            if (console == null)
            {
                return;
            }

            refreshTimer -= Time.unscaledDeltaTime;
            if (refreshTimer <= 0f)
            {
                refreshTimer = RefreshSeconds;
                console.Refresh();
            }
        }

        private void OnDestroy()
        {
            login?.Close();
            console?.Close();
            hitboxes?.Destroy();
            taskbar?.Destroy();
            badge?.Destroy();
        }

        private static bool HotkeyPressed()
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.dKey.wasPressedThisFrame && keyboard.ctrlKey.isPressed && keyboard.shiftKey.isPressed;
        }

        private void OnUnlocked()
        {
            Ui.Sound.Play(UiSound.Logon);
            Time.timeScale = DebugSession.GameSpeed;
            OpenConsole();
        }

        private void OpenConsole()
        {
            console = new DebugConsole(this, OnConsoleClosed);
            refreshTimer = RefreshSeconds;
            StateChanged();
        }

        private void OnConsoleClosed()
        {
            console = null;
            StateChanged();
        }

        private void StateChanged()
        {
            badge.Refresh();
            taskbar?.Refresh();
            console?.Refresh();
        }

        private void ShowSaveError(SaveStoreException exception)
        {
            Debug.LogException(exception);
            Ui.MessageBoxes.Show(DebugTexts.ConsoleTitle, string.Format(DebugTexts.SaveFailedFormat, Path.GetFileName(exception.FilePath)), MessageBoxIcon.Error, MessageBoxButtons.Ok);
        }

        private IEnumerator TravelRoutine(string sceneName)
        {
            Ui.Cursor.Push(PixelCursorShape.Busy);
            yield return SceneTransitions.FadeAndLoad(Ui, context.Scenes, sceneName, TravelFadeSeconds);
        }
    }
}
