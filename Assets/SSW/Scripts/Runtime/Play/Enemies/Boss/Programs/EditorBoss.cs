using System;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class EditorBoss : ProgramBoss
    {
        private const int WindowWidth = 184;
        private const int SceneTop = EditorToolbar.Height + 2;
        private const int ClientHeight = SceneTop + EditorScene.Height;
        private static readonly Color Accent = new Color32(0xFF, 0x90, 0x20, 0xFF);

        private readonly EditorToolbar toolbar;
        private readonly EditorScene scene;

        public EditorBoss(Playfield field, string title, int maxHealth, int tier)
            : base(field, Spec(), new ProgramProfile(title, maxHealth, Mal.unityidle, Accent, field.Sprites.MorphBossIdle[0]))
        {
            PixelBuilder builder = View.Builder;
            toolbar = new EditorToolbar(builder, View.ClientSize.x);
            scene = new EditorScene(builder, 0, SceneTop);
            SetMoves(EditorAttacks.Create(field, this, scene, tier));
            SetCards(EditorCards.Create(field, this, tier));
        }

        protected override void TickClient(float deltaTime)
        {
            toolbar.SetPlaying(IsAttacking || IsCardActive);
            if (!IsDefeated && !IsBroken)
            {
                scene.Tick(deltaTime);
            }
        }

        private static ProgramWindowSpec Spec()
        {
            return new ProgramWindowSpec(Mal.unitywin, PixelIcons.Unity, WindowWidth, ClientHeight, Array.Empty<string>(), false);
        }
    }
}
