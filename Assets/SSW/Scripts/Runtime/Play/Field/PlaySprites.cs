using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    public sealed class PlaySprites : ScriptableObject
    {
        [SerializeField] private Sprite[] playerIdle;
        [SerializeField] private Sprite[] playerRun;
        [SerializeField] private Sprite[] playerJump;
        [SerializeField] private Sprite[] playerFall;
        [SerializeField] private Sprite[] playerDash;
        [SerializeField] private Sprite[] playerAttack;
        [SerializeField] private Sprite[] playerHurt;
        [SerializeField] private Sprite[] fxSlash;
        [SerializeField] private Sprite[] fxHit;
        [SerializeField] private Sprite[] fxDust;
        [SerializeField] private Sprite[] fxPoof;
        [SerializeField] private Sprite[] fxSpawn;
        [SerializeField] private Sprite[] fxShockwave;
        [SerializeField] private Sprite[] fxOverclock;
        [SerializeField] private Sprite[] fxBullet;
        [SerializeField] private Sprite[] wormWalk;
        [SerializeField] private Sprite[] wormWindup;
        [SerializeField] private Sprite[] wormLunge;
        [SerializeField] private Sprite[] wormHurt;
        [SerializeField] private Sprite[] dummyIdle;
        [SerializeField] private Sprite[] dummyHit;
        [SerializeField] private Sprite[] popupEye;
        [SerializeField] private Sprite titlebarError;
        [SerializeField] private Sprite hudHeart;
        [SerializeField] private Sprite photoHallway;

        public IReadOnlyList<Sprite> PlayerIdle => playerIdle;
        public IReadOnlyList<Sprite> PlayerRun => playerRun;
        public IReadOnlyList<Sprite> PlayerJump => playerJump;
        public IReadOnlyList<Sprite> PlayerFall => playerFall;
        public IReadOnlyList<Sprite> PlayerDash => playerDash;
        public IReadOnlyList<Sprite> PlayerAttack => playerAttack;
        public IReadOnlyList<Sprite> PlayerHurt => playerHurt;
        public IReadOnlyList<Sprite> FxSlash => fxSlash;
        public IReadOnlyList<Sprite> FxHit => fxHit;
        public IReadOnlyList<Sprite> FxDust => fxDust;
        public IReadOnlyList<Sprite> FxPoof => fxPoof;
        public IReadOnlyList<Sprite> FxSpawn => fxSpawn;
        public IReadOnlyList<Sprite> FxShockwave => fxShockwave;
        public IReadOnlyList<Sprite> FxOverclock => fxOverclock;
        public IReadOnlyList<Sprite> FxBullet => fxBullet;
        public IReadOnlyList<Sprite> WormWalk => wormWalk;
        public IReadOnlyList<Sprite> WormWindup => wormWindup;
        public IReadOnlyList<Sprite> WormLunge => wormLunge;
        public IReadOnlyList<Sprite> WormHurt => wormHurt;
        public IReadOnlyList<Sprite> DummyIdle => dummyIdle;
        public IReadOnlyList<Sprite> DummyHit => dummyHit;
        public IReadOnlyList<Sprite> PopupEye => popupEye;
        public Sprite TitlebarError => titlebarError;
        public Sprite HudHeart => hudHeart;
        public Sprite PhotoHallway => photoHallway;
    }
}
