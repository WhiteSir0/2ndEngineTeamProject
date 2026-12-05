using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class DanmakuField
    {
        private const int Capacity = 3200;
        private const float AppearSeconds = 0.14f;
        private const float AppearScale = 2.2f;
        private const float AppearAlpha = 0.35f;
        private const float FadeSeconds = 0.22f;
        private const float FadeDrift = -24f;
        private const float LifeSeconds = 18f;
        private const float Margin = 24f;
        private const float GrazeRadius = 12f;
        private const float DangerRadius = 56f;
        private const float HitClearRadius = 44f;
        private const float ReflectGap = 0.12f;
        private const float BlockFxGap = 0.04f;
        private const int ParryReflectLimit = 4;
        private static readonly Color32 Opaque = new Color32(255, 255, 255, 255);

        private readonly Playfield field;
        private readonly DanmakuGraphic graphic;
        private readonly Sprite[][] sprites;
        private readonly Sprite hitbox;
        private readonly Shot[] shots = new Shot[Capacity];
        private readonly UIVertex[] quad = new UIVertex[4];
        private int count;
        private float reflectCooldown;
        private float blockFxCooldown;

        public DanmakuField(Playfield field, RectTransform parent)
        {
            this.field = field;
            int styles = System.Enum.GetValues(typeof(DanmakuStyle)).Length;
            sprites = new Sprite[styles][];
            for (int i = 0; i < styles; i++)
            {
                IReadOnlyList<Sprite> frames = field.Sprites.Danmaku((DanmakuStyle)i);
                sprites[i] = new Sprite[frames.Count];
                for (int t = 0; t < frames.Count; t++)
                {
                    sprites[i][t] = frames[t];
                }
            }

            hitbox = field.Sprites.DanmakuHitbox;
            RectTransform rect = PixelNode.Create("Danmaku", parent);
            PixelNode.Stretch(rect, 0, 0, 0, 0);
            rect.pivot = new Vector2(0f, 1f);
            graphic = rect.gameObject.AddComponent<DanmakuGraphic>();
            graphic.Bind(this, sprites[0][0].texture);
            for (int i = 0; i < quad.Length; i++)
            {
                quad[i] = UIVertex.simpleVert;
            }
        }

        public int Count => count;
        public float Density { get; set; } = 1f;

        public int Scaled(int baseCount)
        {
            return Mathf.Max(1, Mathf.RoundToInt(baseCount * Density));
        }

        public Vector2 PositionAt(int index)
        {
            return shots[index].Position;
        }

        public Vector2 VelocityAt(int index)
        {
            return shots[index].Fading ? Vector2.zero : shots[index].Velocity;
        }

        public float RadiusAt(int index)
        {
            return shots[index].Fading ? 0f : DanmakuShapes.Radius(shots[index].Style);
        }

        public float AngleTo(Vector2 from)
        {
            Vector2 delta = field.Player.Body.Center - from;
            return Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        }

        public void Fire(in DanmakuShot shot)
        {
            if (count >= Capacity)
            {
                return;
            }

            float radians = shot.Angle * Mathf.Deg2Rad;
            shots[count++] = new Shot
            {
                Position = shot.Position,
                Angle = shot.Angle,
                Speed = shot.Speed,
                Velocity = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * shot.Speed,
                Acceleration = shot.Acceleration,
                MinSpeed = shot.MinSpeed,
                MaxSpeed = shot.MaxSpeed,
                Turn = shot.Turn,
                RetargetAt = shot.RetargetAt,
                RetargetSpeed = shot.RetargetSpeed,
                Style = shot.Style,
                Tint = shot.Tint,
                Damage = shot.Damage
            };
        }

        public void Ring(in DanmakuShot shot, int bullets)
        {
            float step = 360f / bullets;
            for (int i = 0; i < bullets; i++)
            {
                Fire(shot.Toward(shot.Angle + step * i));
            }
        }

        public void Fan(in DanmakuShot shot, int bullets, float spread)
        {
            if (bullets == 1)
            {
                Fire(shot);
                return;
            }

            float step = spread / (bullets - 1);
            float start = shot.Angle - spread * 0.5f;
            for (int i = 0; i < bullets; i++)
            {
                Fire(shot.Toward(start + step * i));
            }
        }

        public int Cancel(Vector2 center, float radius)
        {
            float limit = radius * radius;
            int cancelled = 0;
            for (int i = 0; i < count; i++)
            {
                if (!shots[i].Fading && (shots[i].Position - center).sqrMagnitude <= limit)
                {
                    Fade(ref shots[i]);
                    cancelled++;
                }
            }

            return cancelled;
        }

        public int Cancel(Rect area)
        {
            int cancelled = 0;
            for (int i = 0; i < count; i++)
            {
                if (!shots[i].Fading && area.Contains(shots[i].Position))
                {
                    Fade(ref shots[i]);
                    cancelled++;
                }
            }

            return cancelled;
        }

        public int Cancel(DanmakuStyle style, DanmakuTint tint)
        {
            int cancelled = 0;
            for (int i = 0; i < count; i++)
            {
                if (!shots[i].Fading && shots[i].Style == style && shots[i].Tint == tint)
                {
                    Fade(ref shots[i]);
                    cancelled++;
                }
            }

            return cancelled;
        }

        public int CancelAll()
        {
            int cancelled = 0;
            for (int i = 0; i < count; i++)
            {
                if (!shots[i].Fading)
                {
                    Fade(ref shots[i]);
                    cancelled++;
                }
            }

            return cancelled;
        }

        public int Parry(Vector2 origin, Vector2 center, float radius, float scale, float overload, Color tint, bool split)
        {
            float reach = radius * 0.85f;
            float near = radius * 0.75f;
            int parried = 0;
            for (int i = 0; i < count; i++)
            {
                ref Shot shot = ref shots[i];
                if (shot.Fading || ((shot.Position - origin).magnitude > reach && (shot.Position - center).magnitude > near))
                {
                    continue;
                }

                if (parried < ParryReflectLimit)
                {
                    field.ReflectShot(shot.Position, shot.Velocity, scale, overload, tint, split);
                }

                Fade(ref shot);
                parried++;
            }

            return parried;
        }

        public void Clear()
        {
            count = 0;
            graphic.SetVerticesDirty();
        }

        public void Tick(float deltaTime)
        {
            reflectCooldown -= deltaTime;
            blockFxCooldown -= deltaTime;
            VirusPlayer player = field.Player;
            Vector2 core = player.Body.Center;
            bool vulnerable = !player.IsInvulnerable && !player.Health.IsDead && !field.Cheats.Invincible;
            Rect area = field.World.Area;
            Rect bounds = new Rect(area.xMin - Margin, area.yMin - Margin, area.width + Margin * 2f, area.height + Margin * 2f);
            bool struck = false;
            Vector2 strikePoint = Vector2.zero;
            int strikeDamage = 0;
            int alive = 0;
            for (int i = 0; i < count; i++)
            {
                Shot shot = shots[i];
                shot.Age += deltaTime;
                if (shot.Fading)
                {
                    if (shot.Age >= FadeSeconds)
                    {
                        continue;
                    }

                    shot.Position.y += FadeDrift * deltaTime;
                    shots[alive++] = shot;
                    continue;
                }

                Advance(ref shot, deltaTime, core);
                if (shot.Age > LifeSeconds || !bounds.Contains(shot.Position))
                {
                    continue;
                }

                if (shot.Age >= AppearSeconds)
                {
                    DanmakuBlock block = field.Infection.AbsorbDanmaku(shot.Position, shot.Velocity, reflectCooldown <= 0f, blockFxCooldown <= 0f);
                    if (block != DanmakuBlock.None)
                    {
                        blockFxCooldown = BlockFxGap;
                        if (block == DanmakuBlock.Reflected)
                        {
                            reflectCooldown = ReflectGap;
                        }

                        Fade(ref shot);
                        shots[alive++] = shot;
                        continue;
                    }

                    float radius = DanmakuShapes.Radius(shot.Style) + PlayerTuning.BulletHitRadius;
                    float distance = (shot.Position - core).sqrMagnitude;
                    if (distance < DangerRadius * DangerRadius)
                    {
                        player.SenseHazard(shot.Position);
                    }

                    if (distance < radius * radius && vulnerable && !struck)
                    {
                        struck = true;
                        strikePoint = shot.Position;
                        strikeDamage = shot.Damage;
                        continue;
                    }

                    float graze = radius + GrazeRadius;
                    if (distance < graze * graze)
                    {
                        if (player.IsDashing)
                        {
                            player.TryGraze(new Rect(shot.Position.x - 1f, shot.Position.y - 1f, 2f, 2f));
                        }
                        else if (!shot.Grazed)
                        {
                            shot.Grazed = true;
                            player.GrazeDanmaku(shot.Position);
                        }
                    }
                }

                shots[alive++] = shot;
            }

            count = alive;
            if (struck)
            {
                player.TakeDamage(strikeDamage, strikePoint);
                Cancel(core, HitClearRadius);
            }

            graphic.SetVerticesDirty();
        }

        public void Populate(VertexHelper vh)
        {
            for (int i = 0; i < count; i++)
            {
                Shot shot = shots[i];
                Sprite sprite = sprites[(int)shot.Style][(int)shot.Tint];
                float scale = 1f;
                float alpha = 1f;
                if (shot.Fading)
                {
                    float t = shot.Age / FadeSeconds;
                    scale = Mathf.Lerp(1f, 0.4f, t);
                    alpha = 1f - t;
                }
                else if (shot.Age < AppearSeconds)
                {
                    float t = shot.Age / AppearSeconds;
                    scale = Mathf.Lerp(AppearScale, 1f, t);
                    alpha = Mathf.Lerp(AppearAlpha, 1f, t);
                }

                float angle = DanmakuShapes.FacesMotion(shot.Style) ? shot.Angle : DanmakuShapes.Spins(shot.Style) ? shot.Age * 300f : 0f;
                AddQuad(vh, sprite, shot.Position, scale, angle, alpha);
            }

            VirusPlayer player = field.Player;
            if (player != null && player.ShowsHitbox)
            {
                AddQuad(vh, hitbox, player.Body.Center, 1f, 0f, 1f);
            }
        }

        private void AddQuad(VertexHelper vh, Sprite sprite, Vector2 center, float scale, float angle, float alpha)
        {
            Rect rect = sprite.rect;
            float halfWidth = rect.width * 0.5f * scale;
            float halfHeight = rect.height * 0.5f * scale;
            Vector4 uv = UnityEngine.Sprites.DataUtility.GetOuterUV(sprite);
            Vector2 origin = new Vector2(Mathf.Round(center.x), -Mathf.Round(center.y));
            if (Mathf.Approximately(scale, 1f) && rect.width % 2f == 1f)
            {
                origin += new Vector2(0.5f, -0.5f);
            }

            Color32 color = Opaque;
            color.a = (byte)Mathf.RoundToInt(alpha * 255f);
            float radians = -angle * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            Corner(0, origin, -halfWidth, -halfHeight, cos, sin, uv.x, uv.y, color);
            Corner(1, origin, -halfWidth, halfHeight, cos, sin, uv.x, uv.w, color);
            Corner(2, origin, halfWidth, halfHeight, cos, sin, uv.z, uv.w, color);
            Corner(3, origin, halfWidth, -halfHeight, cos, sin, uv.z, uv.y, color);
            vh.AddUIVertexQuad(quad);
        }

        private void Corner(int index, Vector2 origin, float x, float y, float cos, float sin, float u, float v, Color32 color)
        {
            UIVertex vertex = quad[index];
            vertex.position = new Vector3(origin.x + x * cos - y * sin, origin.y + x * sin + y * cos, 0f);
            vertex.uv0 = new Vector4(u, v, 0f, 0f);
            vertex.color = color;
            quad[index] = vertex;
        }

        private void Advance(ref Shot shot, float deltaTime, Vector2 core)
        {
            if (shot.RetargetAt > 0f && !shot.Retargeted && shot.Age >= shot.RetargetAt)
            {
                Vector2 delta = core - shot.Position;
                shot.Angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
                shot.Speed = shot.RetargetSpeed;
                shot.Acceleration = 0f;
                shot.Turn = 0f;
                shot.Retargeted = true;
            }

            if (shot.Acceleration != 0f)
            {
                shot.Speed = Mathf.Clamp(shot.Speed + shot.Acceleration * deltaTime, shot.MinSpeed, shot.MaxSpeed);
            }

            if (shot.Turn != 0f)
            {
                shot.Angle += shot.Turn * deltaTime;
            }

            float radians = shot.Angle * Mathf.Deg2Rad;
            shot.Velocity = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * shot.Speed;
            shot.Position += shot.Velocity * deltaTime;
        }

        private static void Fade(ref Shot shot)
        {
            shot.Fading = true;
            shot.Age = 0f;
        }

        private struct Shot
        {
            public Vector2 Position;
            public Vector2 Velocity;
            public float Angle;
            public float Speed;
            public float Acceleration;
            public float MinSpeed;
            public float MaxSpeed;
            public float Turn;
            public float RetargetAt;
            public float RetargetSpeed;
            public float Age;
            public DanmakuStyle Style;
            public DanmakuTint Tint;
            public int Damage;
            public bool Grazed;
            public bool Retargeted;
            public bool Fading;
        }
    }
}
