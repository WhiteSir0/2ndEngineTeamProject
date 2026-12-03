using System.Collections;
using SSW.App;
using SSW.Core.Audio;
using SSW.DevTools;
using SSW.PixelUI;
using SSW.Shell;
using SSW.Title.Boot;
using SSW.Title.Menu;
using SSW.Title.Settings;
using UnityEngine;

namespace SSW.Title
{
    public sealed class TitleApp : MonoBehaviour
    {
        [SerializeField] private UiosAssets assets;
        [SerializeField] private SynthUiSoundPlayer soundPlayer;

        private UiosContext context;
        private BootSequence boot;
        private ShutdownSequence shutdown;
        private ShellDesktop shell;
        private SettingsDialog settingsDialog;
        private TitleMenu titleMenu;
        private DebugTools debugTools;

        private void Awake()
        {
            context = new UiosContext(assets, soundPlayer, transform);
        }

        private void Start()
        {
            context.LoadSettings();
            debugTools = DebugTools.Attach(this, context, DebugScene.ForSaveFile(DebugTexts.TitleScene, context.Saves), false);
            debugTools.Suspended = true;
            StartCoroutine(RunTitle());
        }

        private void OnDestroy()
        {
            shutdown?.Dispose();
            shell?.Dispose();
            titleMenu?.Dispose();
            settingsDialog?.Dispose();
            boot?.Dispose();
            context.Dispose();
        }

        private IEnumerator RunTitle()
        {
            string userName = string.Empty;
            boot = new BootSequence(context.Ui, soundPlayer, this);
            yield return boot.Run(context.Settings.Current.quickBoot, name => userName = name);
            boot.Dispose();
            boot = null;

            settingsDialog = new SettingsDialog(context.Ui, context.Settings);
            titleMenu = new TitleMenu(context.Ui, context.Saves, context.Scenes, settingsDialog, this, RequestShutdown);
            shell = new ShellDesktop(context.Ui, new ShellOptions
            {
                UserName = userName,
                Settings = context.Settings,
                StartMenuItems = () => titleMenu.BuildStartMenuItems(shell.OpenRunDialog),
                VirusLaunched = titleMenu.LaunchVirus,
                TryOpenSchoolNetwork = titleMenu.TryOpenSchoolNetwork,
                SettingsRequested = titleMenu.OpenSettings,
                ShutdownRequested = titleMenu.AskShutdown,
                RunCommand = debugTools.RunCommand,
                Shortcut = new TaskbarShortcut(DebugTexts.BarButton, PixelIcons.Keys, debugTools.Toggle, DebugTexts.BarTip)
            }, this);
            debugTools.Suspended = false;
            yield return shell.PlayIntro();
            context.Sound.PlayMusic(BgmTrack.Desktop);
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
            context.Sound.StopMusic();
            shutdown = new ShutdownSequence(context.Ui, soundPlayer, this);
            yield return shutdown.Run();
            SceneTransitions.QuitApplication();
        }
    }
}
