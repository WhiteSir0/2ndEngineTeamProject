using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class ChartCrashAttack : IBossAttack
    {
        private const int Waves = 3;
        private const int MaxBars = 32;
        private const float BarWidth = 28f;
        private const int SafeBars = 2;
        private const int ZoneBars = 5;
        private const float LowChance = 0.5f;
        private const float MidChance = 0.8f;
        private const float LowMin = 12f;
        private const float LowMax = 34f;
        private const float MidMin = 56f;
        private const float MidMax = 100f;
        private const float TallMin = 110f;
        private const float TallRatio = 0.4f;
        private const float WarnSeconds = 0.8f;
        private const float RiseSeconds = 0.14f;
        private const float HoldSeconds = 0.36f;
        private const float CrashSeconds = 0.22f;
        private const int Damage = 12;
        private static readonly Color WarnColor = new Color(1f, 0.3f, 0.3f, 0.35f);
        private static readonly Color BarColor = new Color32(0x30, 0x68, 0xE0, 0xFF);
        private static readonly Color CrashColor = new Color32(0x20, 0x3C, 0x98, 0xFF);

        private readonly Playfield field;
        private readonly Image[] bars = new Image[MaxBars];
        private readonly float[] heights = new float[MaxBars];
        private int count;
        private int wave;
        private float left;
        private float time;
        private float sparkTimer;
        private bool struck;

        public ChartCrashAttack(Playfield field)
        {
            this.field = field;
            for (int i = 0; i < bars.Length; i++)
            {
                bars[i] = PixelNode.CreateImage("ChartBar", field.ActorRoot, new RectInt(0, 0, 0, 0), null, BarColor);
                bars[i].transform.SetAsFirstSibling();
                bars[i].gameObject.SetActive(false);
            }
        }

        public string Message => "주가 폭락! 빈 칸으로 피해!";

        private static float Duration => WarnSeconds + RiseSeconds + HoldSeconds + CrashSeconds;

        public void Begin(Rect boss)
        {
            wave = 0;
            NewWave();
            field.Play(UiSound.Alarm);
        }

        public bool Tick(float deltaTime, Rect boss)
        {
            time += deltaTime;
            if (time >= WarnSeconds && time - deltaTime < WarnSeconds)
            {
                field.Play(UiSound.Shockwave);
                field.Shake(3f, 0.25f);
                EmitWaveBurst(boss.center);
            }

            if (time >= WarnSeconds && time < WarnSeconds + RiseSeconds + HoldSeconds)
            {
                HurtPlayer();
                EmitColumnSparks(deltaTime);
            }

            Draw();
            if (time < Duration)
            {
                return false;
            }

            wave++;
            if (wave < Waves)
            {
                NewWave();
                return false;
            }

            Cancel();
            return true;
        }

        public void Cancel()
        {
            foreach (Image bar in bars)
            {
                bar.gameObject.SetActive(false);
            }
        }

        public void Dispose()
        {
            foreach (Image bar in bars)
            {
                Object.Destroy(bar.gameObject);
            }
        }

        private void NewWave()
        {
            Rect area = field.World.Area;
            count = Mathf.Min(MaxBars, Mathf.FloorToInt(area.width / BarWidth));
            left = area.center.x - count * BarWidth * 0.5f;
            float tallest = Mathf.Max(TallMin, area.height * TallRatio);
            for (int i = 0; i < count; i++)
            {
                heights[i] = RandomHeight(tallest);
            }

            for (int start = 0; start < count; start += ZoneBars)
            {
                int safe = start + Random.Range(0, ZoneBars - SafeBars + 1);
                for (int i = safe; i < safe + SafeBars && i < count; i++)
                {
                    heights[i] = 0f;
                }
            }

            time = 0f;
            sparkTimer = 0f;
            struck = false;
        }

        private void EmitWaveBurst(Vector2 origin)
        {
            DanmakuField danmaku = field.Danmaku;
            DanmakuShot arrows = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Red, origin, wave * 12f, 78f);
            DanmakuShot rice = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Yellow, origin, wave * 12f + 10f, 56f).Hurting(5);
            danmaku.Ring(in arrows, danmaku.Scaled(18));
            danmaku.Ring(in rice, danmaku.Scaled(14));
        }

        private void EmitColumnSparks(float deltaTime)
        {
            sparkTimer -= deltaTime;
            if (sparkTimer > 0f)
            {
                return;
            }

            sparkTimer = 0.22f;
            DanmakuField danmaku = field.Danmaku;
            float ceiling = field.World.Area.yMin + 6f;
            int step = Mathf.Max(1, count / Mathf.Max(1, danmaku.Scaled(6)));
            for (int i = wave % step; i < count; i += step)
            {
                if (heights[i] <= 0f)
                {
                    continue;
                }

                float x = left + (i + 0.5f) * BarWidth;
                DanmakuShot drop = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Orange, new Vector2(x, ceiling), 90f, 66f).Hurting(5);
                danmaku.Fire(in drop);
            }
        }

        private static float RandomHeight(float tallest)
        {
            float roll = Random.value;
            if (roll < LowChance)
            {
                return Random.Range(LowMin, LowMax);
            }

            return roll < MidChance ? Random.Range(MidMin, MidMax) : Random.Range(TallMin, tallest);
        }

        private float HeightAt(int index)
        {
            if (time < WarnSeconds)
            {
                return heights[index];
            }

            float t = time - WarnSeconds;
            if (t < RiseSeconds)
            {
                return heights[index] * t / RiseSeconds;
            }

            t -= RiseSeconds;
            if (t < HoldSeconds)
            {
                return heights[index];
            }

            return heights[index] * Mathf.Clamp01(1f - (t - HoldSeconds) / CrashSeconds);
        }

        private Color CurrentColor()
        {
            if (time < WarnSeconds)
            {
                return Mathf.FloorToInt(time * 10f) % 2 == 0 ? WarnColor : Color.clear;
            }

            return time >= WarnSeconds + RiseSeconds + HoldSeconds ? CrashColor : BarColor;
        }

        private void Draw()
        {
            float floor = field.World.FloorY;
            Color color = CurrentColor();
            for (int i = 0; i < bars.Length; i++)
            {
                int height = i < count ? Mathf.RoundToInt(HeightAt(i)) : 0;
                Image bar = bars[i];
                bool visible = height > 0;
                if (bar.gameObject.activeSelf != visible)
                {
                    bar.gameObject.SetActive(visible);
                }

                if (!visible)
                {
                    continue;
                }

                PixelNode.Place(bar.rectTransform, Mathf.RoundToInt(left + i * BarWidth) + 1, Mathf.RoundToInt(floor) - height, Mathf.RoundToInt(BarWidth) - 2, height);
                bar.color = color;
            }
        }

        private void HurtPlayer()
        {
            VirusPlayer player = field.Player;
            if (struck || player.IsInvulnerable)
            {
                return;
            }

            Rect box = player.Hurtbox;
            float floor = field.World.FloorY;
            for (int i = 0; i < count; i++)
            {
                float height = HeightAt(i);
                Rect bar = new Rect(left + i * BarWidth, floor - height, BarWidth, height);
                if (height <= 0f)
                {
                    continue;
                }

                player.TryGraze(bar);
                if (bar.Overlaps(box))
                {
                    struck = true;
                    player.TakeDamage(Damage, new Vector2(bar.center.x, bar.yMin));
                    return;
                }
            }
        }
    }
}
