using SSW.App;
using SSW.Core.Audio;
using SSW.DevTools;
using SSW.Play;
using UnityEngine;

namespace SSW.Tutorial
{
    public sealed class TutorialApp : MonoBehaviour
    {
        [SerializeField] private UiosAssets assets;
        [SerializeField] private SynthUiSoundPlayer soundPlayer;
        [SerializeField] private PlaySprites playSprites;

        private UiosContext context;
        private TutorialDirector director;

        private void Awake()
        {
            context = new UiosContext(assets, soundPlayer, transform);
        }

        private void Start()
        {
            context.LoadSettings();
            director = new TutorialDirector(context, playSprites, this);
            director.Begin();
            DebugTools.Attach(this, context, director.CreateDebugScene());
        }

        private void Update()
        {
            director?.Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            director?.Dispose();
            context.Dispose();
        }
    }
}
