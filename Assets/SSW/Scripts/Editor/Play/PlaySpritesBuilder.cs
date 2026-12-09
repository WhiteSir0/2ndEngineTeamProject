using System;
using System.Collections.Generic;
using System.IO;
using SSW.EditorTools.Art;
using SSW.Play;
using UnityEditor;
using UnityEngine;

namespace SSW.EditorTools.Play
{
    public static class PlaySpritesBuilder
    {
        public const string AssetPath = "Assets/SSW/Data/PlaySprites.asset";
        private const string ArtFolder = "Assets/SSW/Art/Play";

        private static readonly (string Field, string Prefix)[] Animations =
        {
            ("playerIdle", "player_idle"),
            ("playerRun", "player_run"),
            ("playerJump", "player_jump"),
            ("playerFall", "player_fall"),
            ("playerDash", "player_dash"),
            ("playerAttack", "player_attack"),
            ("playerHurt", "player_hurt"),
            ("fxSlash", "fx_slash"),
            ("fxHit", "fx_hit"),
            ("fxDust", "fx_dust"),
            ("fxPoof", "fx_poof"),
            ("fxSpawn", "fx_spawn"),
            ("fxShockwave", "fx_shockwave"),
            ("fxOverclock", "fx_overclock"),
            ("fxBullet", "fx_bullet"),
            ("wormWalk", "worm_walk"),
            ("wormWindup", "worm_windup"),
            ("wormLunge", "worm_lunge"),
            ("wormHurt", "worm_hurt"),
            ("dummyIdle", "dummy_idle"),
            ("dummyHit", "dummy_hit"),
            ("popupEye", "popup_eye"),
            ("guardIdle", "guard_idle"),
            ("guardAlert", "guard_alert"),
            ("cubeIdle", "cube_idle"),
            ("cubeCast", "cube_cast"),
            ("riderWalk", "rider_walk"),
            ("riderThrow", "rider_throw"),
            ("slimeWalk", "slime_walk"),
            ("slimeMorph", "slime_morph"),
            ("studioWalk", "studio_walk"),
            ("studioDash", "studio_dash"),
            ("singerIdle", "singer_idle"),
            ("singerSing", "singer_sing"),
            ("bearIdle", "bear_idle"),
            ("bearCharge", "bear_charge"),
            ("bearSmoke", "bear_smoke"),
            ("bossEye", "boss_eye"),
            ("morphBossIdle", "boss_morph_idle"),
            ("morphBossDie", "boss_morph_die"),
            ("singerBossIdle", "boss_singer_idle"),
            ("singerBossDie", "boss_singer_die"),
            ("bearBossIdle", "boss_bear_idle"),
            ("bearBossPattern", "boss_bear_pattern"),
            ("bearBossDie", "boss_bear_die"),
            ("chickWalk", "chick_walk"),
            ("chickPeck", "chick_peck"),
            ("fxEgg", "fx_egg"),
            ("fxOrb", "fx_orb"),
            ("fxCode", "fx_code"),
            ("fxSpill", "fx_spill"),
            ("fxNote", "fx_note"),
            ("fxFreeze", "fx_freeze"),
            ("fxShot", "fx_shot"),
            ("principalIdle", "principal_IDLE"),
            ("principalGlare", "principal_Attack1"),
            ("principalKnife", "principal_Attack2"),
            ("principalDeath", "principal_Death"),
            ("principalShield", "principal_shield"),
            ("taskIdle", "task_idle"),
            ("taskAim", "task_aim"),
            ("scanIdle", "scan_idle"),
            ("scanFire", "scan_fire"),
            ("wallIdle", "wall_idle"),
            ("wallFire", "wall_fire"),
            ("spamFly", "spam_fly"),
            ("saverLogo", "saver_logo"),
            ("zipWalk", "zip_walk"),
            ("zipHurt", "zip_hurt"),
            ("forkIdle", "fork_idle"),
            ("forkSplit", "fork_split"),
            ("vaccineWalk", "vaccine_walk"),
            ("vaccineDash", "vaccine_dash"),
            ("quarantineIdle", "quarantine_idle"),
            ("quarantineThrow", "quarantine_throw"),
            ("fxCage", "fx_cage"),
            ("fxFloppy", "fx_floppy"),
            ("fxMail", "fx_mail"),
            ("danmakuPellet", "dm8_pellet"),
            ("danmakuOrb", "dm8_orb"),
            ("danmakuStar", "dm8_star"),
            ("danmakuRice", "dm12_rice"),
            ("danmakuArrow", "dm12_arrow"),
            ("danmakuNote", "dm12_note"),
            ("danmakuBubble", "dm12_bubble"),
            ("danmakuBig", "dm16_big"),
            ("laserBeam", "laser_beam"),
            ("laserDash", "laser_dash"),
            ("laserOrb", "laser_orb"),
            ("laserSpark", "laser_spark"),
            ("laserImpact", "laser_impact"),
            ("laserFlash", "laser_flash")
        };

        private static readonly (string Field, string File)[] Singles =
        {
            ("titlebarError", "titlebar_error.png"),
            ("hudHeart", "hud_heart.png"),
            ("photoHallway", "photo_hallway.png"),
            ("principalStamp", "principal_stamp.png"),
            ("principalStampTarget", "principal_stamp_target.png"),
            ("principalWarn", "principal_warn.png"),
            ("principalWordTail", "principal_word_tail.png"),
            ("danmakuHitbox", "danmaku_hitbox.png"),
            ("shortcutBadge", "shortcut_badge.png")
        };

        [MenuItem("SSW/Build/Play Sprites")]
        public static PlaySprites Build()
        {
            PlaySprites sprites = AssetDatabase.LoadAssetAtPath<PlaySprites>(AssetPath);
            if (sprites == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(AssetPath));
                sprites = ScriptableObject.CreateInstance<PlaySprites>();
                AssetDatabase.CreateAsset(sprites, AssetPath);
            }

            SerializedObject fields = new SerializedObject(sprites);
            List<string> missing = new List<string>();
            foreach ((string field, string prefix) in Animations)
            {
                List<Sprite> frames = LoadFrames(prefix);
                if (frames.Count == 0)
                {
                    missing.Add(prefix + "_00.png");
                }

                SerializedProperty array = fields.FindProperty(field);
                array.arraySize = frames.Count;
                for (int i = 0; i < frames.Count; i++)
                {
                    array.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
                }
            }

            foreach ((string field, string file) in Singles)
            {
                Sprite sprite = ArtSpriteLocator.Load(ArtFolder + "/" + file);
                if (sprite == null)
                {
                    missing.Add(file);
                }

                fields.FindProperty(field).objectReferenceValue = sprite;
            }

            fields.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(sprites);
            AssetDatabase.SaveAssets();
            if (missing.Count > 0)
            {
                throw new FileNotFoundException("Missing play sprites in " + ArtFolder + ": " + string.Join(", ", missing));
            }

            return sprites;
        }

        private static List<Sprite> LoadFrames(string prefix)
        {
            List<Sprite> frames = new List<Sprite>();
            for (int i = 0; i < 100; i++)
            {
                Sprite frame = ArtSpriteLocator.Load(ArtFolder + "/" + prefix + "_" + i.ToString("00") + ".png");
                if (frame == null)
                {
                    break;
                }

                frames.Add(frame);
            }

            return frames;
        }
    }
}
