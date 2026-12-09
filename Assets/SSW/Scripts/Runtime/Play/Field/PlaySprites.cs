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
        [SerializeField] private Sprite[] guardIdle;
        [SerializeField] private Sprite[] guardAlert;
        [SerializeField] private Sprite[] cubeIdle;
        [SerializeField] private Sprite[] cubeCast;
        [SerializeField] private Sprite[] riderWalk;
        [SerializeField] private Sprite[] riderThrow;
        [SerializeField] private Sprite[] slimeWalk;
        [SerializeField] private Sprite[] slimeMorph;
        [SerializeField] private Sprite[] studioWalk;
        [SerializeField] private Sprite[] studioDash;
        [SerializeField] private Sprite[] singerIdle;
        [SerializeField] private Sprite[] singerSing;
        [SerializeField] private Sprite[] bearIdle;
        [SerializeField] private Sprite[] bearCharge;
        [SerializeField] private Sprite[] bearSmoke;
        [SerializeField] private Sprite[] bossEye;
        [SerializeField] private Sprite[] morphBossIdle;
        [SerializeField] private Sprite[] morphBossDie;
        [SerializeField] private Sprite[] singerBossIdle;
        [SerializeField] private Sprite[] singerBossDie;
        [SerializeField] private Sprite[] bearBossIdle;
        [SerializeField] private Sprite[] bearBossPattern;
        [SerializeField] private Sprite[] bearBossDie;
        [SerializeField] private Sprite[] chickWalk;
        [SerializeField] private Sprite[] chickPeck;
        [SerializeField] private Sprite[] fxEgg;
        [SerializeField] private Sprite[] fxOrb;
        [SerializeField] private Sprite[] fxCode;
        [SerializeField] private Sprite[] fxSpill;
        [SerializeField] private Sprite[] fxNote;
        [SerializeField] private Sprite[] fxFreeze;
        [SerializeField] private Sprite[] fxShot;
        [SerializeField] private Sprite[] principalIdle;
        [SerializeField] private Sprite[] principalGlare;
        [SerializeField] private Sprite[] principalKnife;
        [SerializeField] private Sprite[] principalDeath;
        [SerializeField] private Sprite[] principalShield;
        [SerializeField] private Sprite[] taskIdle;
        [SerializeField] private Sprite[] taskAim;
        [SerializeField] private Sprite[] scanIdle;
        [SerializeField] private Sprite[] scanFire;
        [SerializeField] private Sprite[] wallIdle;
        [SerializeField] private Sprite[] wallFire;
        [SerializeField] private Sprite[] spamFly;
        [SerializeField] private Sprite[] saverLogo;
        [SerializeField] private Sprite[] zipWalk;
        [SerializeField] private Sprite[] zipHurt;
        [SerializeField] private Sprite[] forkIdle;
        [SerializeField] private Sprite[] forkSplit;
        [SerializeField] private Sprite[] vaccineWalk;
        [SerializeField] private Sprite[] vaccineDash;
        [SerializeField] private Sprite[] quarantineIdle;
        [SerializeField] private Sprite[] quarantineThrow;
        [SerializeField] private Sprite[] danmakuPellet;
        [SerializeField] private Sprite[] danmakuOrb;
        [SerializeField] private Sprite[] danmakuStar;
        [SerializeField] private Sprite[] danmakuRice;
        [SerializeField] private Sprite[] danmakuArrow;
        [SerializeField] private Sprite[] danmakuNote;
        [SerializeField] private Sprite[] danmakuBubble;
        [SerializeField] private Sprite[] danmakuBig;
        [SerializeField] private Sprite[] fxCage;
        [SerializeField] private Sprite[] fxFloppy;
        [SerializeField] private Sprite[] fxMail;
        [SerializeField] private Sprite[] laserBeam;
        [SerializeField] private Sprite[] laserDash;
        [SerializeField] private Sprite[] laserOrb;
        [SerializeField] private Sprite[] laserSpark;
        [SerializeField] private Sprite[] laserImpact;
        [SerializeField] private Sprite[] laserFlash;
        [SerializeField] private Sprite titlebarError;
        [SerializeField] private Sprite hudHeart;
        [SerializeField] private Sprite photoHallway;
        [SerializeField] private Sprite principalStamp;
        [SerializeField] private Sprite principalStampTarget;
        [SerializeField] private Sprite principalWarn;
        [SerializeField] private Sprite principalWordTail;
        [SerializeField] private Sprite danmakuHitbox;
        [SerializeField] private Sprite shortcutBadge;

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
        public IReadOnlyList<Sprite> GuardIdle => guardIdle;
        public IReadOnlyList<Sprite> GuardAlert => guardAlert;
        public IReadOnlyList<Sprite> CubeIdle => cubeIdle;
        public IReadOnlyList<Sprite> CubeCast => cubeCast;
        public IReadOnlyList<Sprite> RiderWalk => riderWalk;
        public IReadOnlyList<Sprite> RiderThrow => riderThrow;
        public IReadOnlyList<Sprite> SlimeWalk => slimeWalk;
        public IReadOnlyList<Sprite> SlimeMorph => slimeMorph;
        public IReadOnlyList<Sprite> StudioWalk => studioWalk;
        public IReadOnlyList<Sprite> StudioDash => studioDash;
        public IReadOnlyList<Sprite> SingerIdle => singerIdle;
        public IReadOnlyList<Sprite> SingerSing => singerSing;
        public IReadOnlyList<Sprite> BearIdle => bearIdle;
        public IReadOnlyList<Sprite> BearCharge => bearCharge;
        public IReadOnlyList<Sprite> BearSmoke => bearSmoke;
        public IReadOnlyList<Sprite> BossEye => bossEye;
        public IReadOnlyList<Sprite> MorphBossIdle => morphBossIdle;
        public IReadOnlyList<Sprite> MorphBossDie => morphBossDie;
        public IReadOnlyList<Sprite> SingerBossIdle => singerBossIdle;
        public IReadOnlyList<Sprite> SingerBossDie => singerBossDie;
        public IReadOnlyList<Sprite> BearBossIdle => bearBossIdle;
        public IReadOnlyList<Sprite> BearBossPattern => bearBossPattern;
        public IReadOnlyList<Sprite> BearBossDie => bearBossDie;
        public IReadOnlyList<Sprite> ChickWalk => chickWalk;
        public IReadOnlyList<Sprite> ChickPeck => chickPeck;
        public IReadOnlyList<Sprite> FxEgg => fxEgg;
        public IReadOnlyList<Sprite> FxOrb => fxOrb;
        public IReadOnlyList<Sprite> FxCode => fxCode;
        public IReadOnlyList<Sprite> FxSpill => fxSpill;
        public IReadOnlyList<Sprite> FxNote => fxNote;
        public IReadOnlyList<Sprite> FxFreeze => fxFreeze;
        public IReadOnlyList<Sprite> FxShot => fxShot;
        public IReadOnlyList<Sprite> PrincipalIdle => principalIdle;
        public IReadOnlyList<Sprite> PrincipalGlare => principalGlare;
        public IReadOnlyList<Sprite> PrincipalKnife => principalKnife;
        public IReadOnlyList<Sprite> PrincipalDeath => principalDeath;
        public IReadOnlyList<Sprite> PrincipalShield => principalShield;
        public IReadOnlyList<Sprite> TaskIdle => taskIdle;
        public IReadOnlyList<Sprite> TaskAim => taskAim;
        public IReadOnlyList<Sprite> ScanIdle => scanIdle;
        public IReadOnlyList<Sprite> ScanFire => scanFire;
        public IReadOnlyList<Sprite> WallIdle => wallIdle;
        public IReadOnlyList<Sprite> WallFire => wallFire;
        public IReadOnlyList<Sprite> SpamFly => spamFly;
        public IReadOnlyList<Sprite> SaverLogo => saverLogo;
        public IReadOnlyList<Sprite> ZipWalk => zipWalk;
        public IReadOnlyList<Sprite> ZipHurt => zipHurt;
        public IReadOnlyList<Sprite> ForkIdle => forkIdle;
        public IReadOnlyList<Sprite> ForkSplit => forkSplit;
        public IReadOnlyList<Sprite> VaccineWalk => vaccineWalk;
        public IReadOnlyList<Sprite> VaccineDash => vaccineDash;
        public IReadOnlyList<Sprite> QuarantineIdle => quarantineIdle;
        public IReadOnlyList<Sprite> QuarantineThrow => quarantineThrow;
        public IReadOnlyList<Sprite> FxCage => fxCage;
        public IReadOnlyList<Sprite> FxFloppy => fxFloppy;
        public IReadOnlyList<Sprite> FxMail => fxMail;
        public IReadOnlyList<Sprite> LaserBeam => laserBeam;
        public IReadOnlyList<Sprite> LaserDash => laserDash;
        public IReadOnlyList<Sprite> LaserOrb => laserOrb;
        public IReadOnlyList<Sprite> LaserSpark => laserSpark;
        public IReadOnlyList<Sprite> LaserImpact => laserImpact;
        public IReadOnlyList<Sprite> LaserFlash => laserFlash;
        public Sprite TitlebarError => titlebarError;
        public Sprite HudHeart => hudHeart;
        public Sprite PhotoHallway => photoHallway;
        public Sprite PrincipalStamp => principalStamp;
        public Sprite PrincipalStampTarget => principalStampTarget;
        public Sprite PrincipalWarn => principalWarn;
        public Sprite PrincipalWordTail => principalWordTail;
        public Sprite DanmakuHitbox => danmakuHitbox;
        public Sprite ShortcutBadge => shortcutBadge;

        public IReadOnlyList<Sprite> Danmaku(DanmakuStyle style)
        {
            switch (style)
            {
                case DanmakuStyle.Pellet:
                    return danmakuPellet;
                case DanmakuStyle.Orb:
                    return danmakuOrb;
                case DanmakuStyle.Star:
                    return danmakuStar;
                case DanmakuStyle.Rice:
                    return danmakuRice;
                case DanmakuStyle.Arrow:
                    return danmakuArrow;
                case DanmakuStyle.Note:
                    return danmakuNote;
                case DanmakuStyle.Bubble:
                    return danmakuBubble;
                default:
                    return danmakuBig;
            }
        }
    }
}
