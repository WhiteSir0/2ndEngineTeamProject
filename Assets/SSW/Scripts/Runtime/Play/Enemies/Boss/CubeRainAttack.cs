using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class CubeRainAttack : IBossAttack
    {
        private const int CubeCount = 7;
        private const float Interval = 0.38f;
        private const float Spread = 150f;
        private const float EndPause = 0.8f;

        private readonly Playfield field;
        private float timer;
        private int dropped;

        public CubeRainAttack(Playfield field)
        {
            this.field = field;
        }

        public string Message => "Play 모드 진입! 큐브 비!";

        public void Begin(Rect boss)
        {
            timer = 0.5f;
            dropped = 0;
            field.Play(UiSound.Alarm);
        }

        public bool Tick(float deltaTime, Rect boss)
        {
            timer -= deltaTime;
            if (timer > 0f)
            {
                return false;
            }

            if (dropped >= CubeCount)
            {
                return true;
            }

            Rect area = field.World.Area;
            float x = Mathf.Clamp(field.Player.Body.Center.x + Random.Range(-Spread, Spread), area.xMin + 12f, area.xMax - 12f);
            field.Spawn(new FallingCube(field, new Vector2(x, area.yMin - 8f), new Vector2(Random.Range(-40f, 40f), 60f)));
            DanmakuField danmaku = field.Danmaku;
            DanmakuShot spray = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Cyan, new Vector2(x, area.yMin + 6f), 90f, 68f).Hurting(5);
            danmaku.Fan(in spray, danmaku.Scaled(7), 64f);
            dropped++;
            timer = dropped >= CubeCount ? EndPause : Interval;
            return false;
        }

        public void Cancel()
        {
        }

        public void Dispose()
        {
        }
    }
}
