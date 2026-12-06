using System.Collections;
using SSW.App;
using SSW.Core.Audio;
using SSW.DevTools;
using SSW.Title.Boot;
using UnityEngine;

namespace SSW.UserSelect
{
    public sealed class UserSelectApp : MonoBehaviour
    {
        [SerializeField] private UiosAssets assets;
        [SerializeField] private SynthUiSoundPlayer soundPlayer;
        [SerializeField] private Sprite[] avatars;
        [SerializeField] private Sprite[] lockedAvatars;

        private UiosContext context;
        private UserSelectScreen screen;
        private UserSelectFlow flow;
        private ShutdownSequence shutdown;

        private void Awake()
        {
            context = new UiosContext(assets, soundPlayer, transform);
            context.Ui.Transition.Cover(Color.black);
        }

        private void Start()
        {
            context.LoadSettings();
            UserSelectEntry entry = UserSelectEntry.Load(context.Saves);
            ComputerProgress progress = new ComputerProgress(entry.Data);
            screen = new UserSelectScreen(context.Ui, context.Settings, progress, avatars, lockedAvatars);
            flow = new UserSelectFlow(context.Ui, context.Saves, context.Scenes, screen, entry, progress, this, RequestShutdown);
            DebugTools.Attach(this, context, new DebugScene(DebugTexts.NetworkScene, () => entry.Data, _ => context.Saves.Save(entry.Data), reloadOnProgress: true));
            StartCoroutine(RunScreen());
        }

        private void OnDestroy()
        {
            shutdown?.Dispose();
            flow?.Dispose();
            screen?.Dispose();
            context.Dispose();
        }

        private IEnumerator RunScreen()
        {
            yield return screen.PlayIntro();
            context.Sound.PlayMusic(BgmTrack.Desktop);
            flow.Begin();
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
