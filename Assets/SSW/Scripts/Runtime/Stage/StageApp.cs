using SSW.App;
using SSW.Core.Audio;
using SSW.DevTools;
using SSW.Play;
using UnityEngine;

namespace SSW.Stage
{
    public sealed class StageApp : MonoBehaviour
    {
        [SerializeField] private UiosAssets assets;
        [SerializeField] private SynthUiSoundPlayer soundPlayer;
        [SerializeField] private PlaySprites playSprites;

        private UiosContext context;
        private StageDirector director;

        private void Awake()
        {
            context = new UiosContext(assets, soundPlayer, transform);
        }

        private void Start()
        {
            context.LoadSettings();
            director = new StageDirector(context, playSprites, this);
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
