using System.Collections;
using SSW.Core.Audio;
using SSW.Core.Save;
using SSW.Core.Scenes;
using SSW.Core.Settings;
using SSW.PixelUI;
using SSW.Shell;
using SSW.Title.Boot;
using SSW.Title.Menu;
using SSW.Title.Settings;
using UnityEngine;
using UnityEngine.Audio;

namespace SSW.Title
{
    public sealed class TitleApp : MonoBehaviour
    {
        [SerializeField] private PixelTheme theme;
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private SynthUiSoundPlayer soundPlayer;
        [SerializeField] private PixelScreenMode screenMode = PixelScreenMode.UpscaleCamera;

        private PixelUi ui;
        private SettingsService settings;
        private SettingsApplier applier;
        private SaveStore saves;
        private SceneLoader scenes;
        private BootSequence boot;
        private ShutdownSequence shutdown;
        private ShellDesktop shell;
        private SettingsDialog settingsDialog;
        private TitleMenu titleMenu;

        private void Awake()
        {
            soundPlayer.Initialize(sfxGroup, musicGroup);
            ui = PixelUi.Create(PixelScreen.Create(screenMode, transform), theme, soundPlayer);
            settings = new SettingsService(new SettingsStore());
            applier = new SettingsApplier(mixer);
            saves = new SaveStore();
            scenes = new SceneLoader();
            settings.Changed += ApplySettings;
        }

        private void Start()
        {
            settings.Load();
            StartCoroutine(RunTitle());
        }

        private void OnDestroy()
        {
            settings.Changed -= ApplySettings;
            shutdown?.Dispose();
            shell?.Dispose();
            titleMenu?.Dispose();
            settingsDialog?.Dispose();
            boot?.Dispose();
        }

        private void ApplySettings(GameSettings value)
        {
            applier.Apply(value);
            ui.Crt.SetVisible(value.crtFilter);
        }

        private IEnumerator RunTitle()
        {
            string userName = string.Empty;
            boot = new BootSequence(ui, soundPlayer, this);
            yield return boot.Run(settings.Current.quickBoot, name => userName = name);
            boot.Dispose();
            boot = null;

            settingsDialog = new SettingsDialog(ui, settings);
            titleMenu = new TitleMenu(ui, saves, scenes, settingsDialog, this, RequestShutdown);
            shell = new ShellDesktop(ui, new ShellOptions
            {
                UserName = userName,
                Settings = settings,
                StartMenuItems = titleMenu.BuildStartMenuItems,
                VirusLaunched = titleMenu.StartNewGame,
                SettingsRequested = titleMenu.OpenSettings,
                ShutdownRequested = titleMenu.AskShutdown
            }, this);
            yield return shell.PlayIntro();
        }

        private void RequestShutdown()
        {
            if (shutdown != null)
            {
                return;
            }

            StartCoroutine(RunShutdown());
        }

        private IEnumerator RunShutdown()
        {
            shutdown = new ShutdownSequence(ui, soundPlayer, this);
            yield return shutdown.Run();
            QuitApplication();
        }

        private static void QuitApplication()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
