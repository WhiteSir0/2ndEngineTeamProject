using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class ErrorSweepAttack : IBossAttack
    {
        private const float WarnSeconds = 0.75f;
        private const float SweepSpeed = 130f;
        private const float GapWidth = 92f;
        private const float Thickness = 5f;
        private const float WarnThickness = 2f;
        private const int Damage = 12;
        private static readonly Color LineColor = new Color(1f, 0.2f, 0.2f, 1f);
        private static readonly Color WarnColor = new Color(1f, 0.2f, 0.2f, 0.45f);
        private static readonly Color GapColor = new Color(0.49f, 1f, 0.42f, 0.35f);

        private readonly Playfield field;
        private readonly BeamView left;
        private readonly BeamView right;
        private readonly RectTransform gap;
        private float warn;
        private float y;
        private float gapLeft;
        private bool struck;

        public ErrorSweepAttack(Playfield field)
        {
            this.field = field;
            gap = PixelNode.CreateInactive("SweepGap", field.ActorRoot);
            PixelNode.AddImage(gap, null, GapColor);
            left = new BeamView(field.Fx, "SweepLeft");
            right = new BeamView(field.Fx, "SweepRight");
        }

        public string Message => "컴파일 에러! 초록 틈으로!";

        public void Begin(Rect boss)
        {
            Rect area = field.World.Area;
            warn = WarnSeconds;
            y = area.yMin;
            struck = false;
            gapLeft = Random.Range(area.xMin + 20f, area.xMax - GapWidth - 20f);
            field.Play(UiSound.Alarm);
        }

        public bool Tick(float deltaTime, Rect boss)
        {
            Rect area = field.World.Area;
            PixelNode.Place(gap, Mathf.RoundToInt(gapLeft), Mathf.RoundToInt(area.yMin), Mathf.RoundToInt(GapWidth), Mathf.RoundToInt(area.height));
            gap.gameObject.SetActive(true);
            if (warn > 0f)
            {
                warn -= deltaTime;
                Color color = Mathf.FloorToInt(warn * 12f) % 2 == 0 ? WarnColor : Color.clear;
                Draw(area, area.yMin + 3f, WarnThickness, color);
                if (warn <= 0f)
                {
                    field.Play(UiSound.Shockwave);
                }

                return false;
            }

            y += SweepSpeed * deltaTime;
            Draw(area, y, Thickness, LineColor);
            VirusPlayer player = field.Player;
            Rect box = player.Hurtbox;
            bool inGap = box.xMin >= gapLeft && box.xMax <= gapLeft + GapWidth;
            if (!inGap)
            {
                player.TryGraze(new Rect(area.xMin, y - Thickness * 0.5f, area.width, Thickness));
            }

            if (!struck && !inGap && !player.IsInvulnerable && box.yMin <= y + Thickness * 0.5f && box.yMax >= y - Thickness * 0.5f)
            {
                struck = true;
                player.TakeDamage(Damage, new Vector2(box.center.x, y));
            }

            if (y < area.yMax)
            {
                return false;
            }

            Cancel();
            return true;
        }

        public void Cancel()
        {
            left.Hide();
            right.Hide();
            gap.gameObject.SetActive(false);
        }

        public void Dispose()
        {
            left.Destroy();
            right.Destroy();
            Object.Destroy(gap.gameObject);
        }

        private void Draw(Rect area, float lineY, float thickness, Color color)
        {
            left.Show(new Vector2(area.xMin, lineY), new Vector2(gapLeft, lineY), thickness, color);
            right.Show(new Vector2(gapLeft + GapWidth, lineY), new Vector2(area.xMax, lineY), thickness, color);
        }
    }
}
