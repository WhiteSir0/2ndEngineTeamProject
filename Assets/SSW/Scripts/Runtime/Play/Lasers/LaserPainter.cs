using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class LaserPainter
    {
        private const int BeamKinds = 6;
        private const int BeamLoopFrames = 4;
        private const int HotBeam = 4;
        private const int FlashBeam = 5;
        private const int DashKinds = 3;
        private const int DimDash = 0;
        private const int BrightDash = 1;
        private const int SolidDash = 2;
        private const int DashLength = 10;
        private const int DashRows = 3;
        private const int OrbStages = 6;
        private const int SparkKinds = 5;
        private const int StarSpark = 0;
        private const int PlusSpark = 1;
        private const int SmallSpark = 2;
        private const int DotSpark = 3;
        private const int PipSpark = 4;
        private const int ImpactFrames = 4;
        private const int FlashDisk = 0;
        private const int FlashStar = 1;
        private const int FlashRing = 2;
        private const float BeamFrameHz = 15f;
        private const float ScrollSpeed = 360f;
        private const float WarnFlickerHz = 12f;
        private const int WarnFlickerCycle = 4;
        private const float MarkHz = 8f;
        private const float BrightFrom = 0.35f;
        private const float HotLineFrom = 0.7f;
        private const float HotLineHz = 20f;
        private const float MarchSlow = 40f;
        private const float MarchFast = 160f;
        private const float PulseFrom = 0.45f;
        private const float PulseHz = 14f;
        private const float SustainPulseHz = 15f;
        private const int AnticipationShrink = 3;
        private const int SplashOrbShrink = 2;
        private const float RingSeconds = 0.06f;
        private const float ImpactHz = 20f;
        private const float FadeShrink = 0.6f;
        private const float FadeFlickerHz = 30f;
        private const int MinParticles = 6;
        private const int MaxParticles = 16;
        private const int ParticlesPerPixel = 3;
        private const float ParticleShownBase = 0.35f;
        private const float ParticleSlowPeriod = 0.55f;
        private const float ParticleFastPeriod = 0.24f;
        private const float ParticleNearFrom = 0.45f;
        private const float ParticleDotFrom = 0.8f;
        private const int ParticleTrail = 2;
        private const float ParticleTrailStep = 0.07f;
        private const float GatherRadius = 16f;
        private const float GatherPerPixel = 1.1f;
        private const int SplashSparks = 3;
        private const float SplashHz = 5f;
        private const float SplashGap = 2f;
        private const float SplashReach = 12f;
        private const float SplashSpread = 14f;
        private const float PipInset = 6f;
        private const int OrbMargin = 6;
        private static readonly int[] OrbDiameters = { 5, 9, 15, 21, 27, 31 };
        private static readonly Color32 Opaque = new Color32(255, 255, 255, 255);

        private readonly IReadOnlyList<Sprite> beams;
        private readonly IReadOnlyList<Sprite> dashes;
        private readonly IReadOnlyList<Sprite> orbs;
        private readonly IReadOnlyList<Sprite> sparks;
        private readonly IReadOnlyList<Sprite> impacts;
        private readonly IReadOnlyList<Sprite> flashes;
        private readonly Vector2 texel;
        private readonly UIVertex[] quad = new UIVertex[4];

        public LaserPainter(PlaySprites sprites)
        {
            beams = sprites.LaserBeam;
            dashes = sprites.LaserDash;
            orbs = sprites.LaserOrb;
            sparks = sprites.LaserSpark;
            impacts = sprites.LaserImpact;
            flashes = sprites.LaserFlash;
            Texture = beams[0].texture;
            texel = new Vector2(1f / Texture.width, 1f / Texture.height);
            for (int i = 0; i < quad.Length; i++)
            {
                UIVertex vertex = UIVertex.simpleVert;
                vertex.color = Opaque;
                quad[i] = vertex;
            }
        }

        public Texture Texture { get; }

        public void PaintBody(VertexHelper vh, in LaserState laser)
        {
            switch (laser.Phase)
            {
                case LaserPhase.Warning:
                    WarningLine(vh, laser);
                    break;
                case LaserPhase.Charge:
                    ChargeLine(vh, laser);
                    break;
                case LaserPhase.Fire:
                    Beam(vh, laser, laser.IsFlashing ? FlashBeam : HotBeam);
                    break;
                case LaserPhase.Sustain:
                    Beam(vh, laser, LoopFrame(laser));
                    break;
                default:
                    FadeBody(vh, laser);
                    break;
            }
        }

        public void PaintGlow(VertexHelper vh, in LaserState laser)
        {
            switch (laser.Phase)
            {
                case LaserPhase.Warning:
                    WarningMark(vh, laser);
                    break;
                case LaserPhase.Charge:
                    Converge(vh, laser);
                    ChargeOrb(vh, laser);
                    Pip(vh, laser);
                    break;
                case LaserPhase.Fire:
                    FireGlow(vh, laser);
                    break;
                case LaserPhase.Sustain:
                    Draw(vh, Orb(laser.Tint, SustainStage(laser)), laser.Origin);
                    EndCap(vh, laser);
                    break;
                default:
                    FadeGlow(vh, laser);
                    break;
            }
        }

        private void WarningLine(VertexHelper vh, in LaserState laser)
        {
            if (Flickered(laser))
            {
                return;
            }

            Dashes(vh, laser, DimDash, MarchSlow);
        }

        private void ChargeLine(VertexHelper vh, in LaserState laser)
        {
            float progress = laser.Progress;
            if (laser.IsAnticipating || laser.IsLockFlashing || (progress >= HotLineFrom && LaserNoise.Step(laser.Age, HotLineHz) % 2 == 0))
            {
                SolidLine(vh, laser);
                return;
            }

            if (progress < BrightFrom && Flickered(laser))
            {
                return;
            }

            Dashes(vh, laser, progress < BrightFrom ? DimDash : BrightDash, Mathf.Lerp(MarchSlow, MarchFast, progress));
        }

        private void FadeBody(VertexHelper vh, in LaserState laser)
        {
            bool flickering = !laser.Fired || laser.Progress >= FadeShrink;
            if (flickering && LaserNoise.Step(laser.Age, FadeFlickerHz) % 2 == 1)
            {
                return;
            }

            if (laser.Fired)
            {
                Beam(vh, laser, LoopFrame(laser));
            }
            else
            {
                Dashes(vh, laser, DimDash, MarchSlow);
            }
        }

        private void WarningMark(VertexHelper vh, in LaserState laser)
        {
            Draw(vh, Orb(laser.Tint, LaserNoise.Step(laser.Age, MarkHz) % 2), laser.Origin);
        }

        private void Converge(VertexHelper vh, in LaserState laser)
        {
            float progress = laser.Progress;
            int total = Mathf.Clamp(MinParticles + laser.Width / ParticlesPerPixel, MinParticles, MaxParticles);
            int shown = Mathf.CeilToInt(total * Mathf.Min(1f, ParticleShownBase + progress));
            float period = Mathf.Lerp(ParticleSlowPeriod, ParticleFastPeriod, progress);
            float radius = GatherRadius + laser.Width * GatherPerPixel;
            for (int i = 0; i < shown; i++)
            {
                float phase = laser.PhaseTime / period + LaserNoise.Value(laser.Seed, i);
                int cycle = (int)phase;
                float t = phase - cycle;
                float angle = LaserNoise.Value(laser.Seed + cycle, i + MaxParticles) * 360f * Mathf.Deg2Rad;
                Vector2 heading = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                for (int k = ParticleTrail; k > 0; k--)
                {
                    float trail = t - k * ParticleTrailStep;
                    if (trail > 0f)
                    {
                        Draw(vh, Spark(laser.Tint, DotSpark), laser.Origin + heading * Gather(radius, trail));
                    }
                }

                DanmakuTint tint = i % 3 == 0 ? DanmakuTint.White : laser.Tint;
                Draw(vh, Spark(tint, ParticleKind(i, t)), laser.Origin + heading * Gather(radius, t));
            }
        }

        private static float Gather(float radius, float t)
        {
            return radius * (1f - t * t);
        }

        private void ChargeOrb(VertexHelper vh, in LaserState laser)
        {
            int top = TopStage(laser.Width);
            if (laser.IsAnticipating)
            {
                Draw(vh, Orb(laser.Tint, Mathf.Max(0, top - AnticipationShrink)), laser.Origin);
                return;
            }

            float progress = laser.Progress;
            int stage = Mathf.Min(top, (int)(progress * (top + 1)));
            if (progress >= PulseFrom && LaserNoise.Step(laser.Age, PulseHz) % 2 == 1)
            {
                stage = Mathf.Max(0, stage - 1);
            }

            Draw(vh, Orb(laser.Tint, stage), laser.Origin);
        }

        private void Pip(VertexHelper vh, in LaserState laser)
        {
            if (!laser.DangerPip || LaserNoise.Step(laser.Age, MarkHz) % 2 == 1)
            {
                return;
            }

            float along = laser.EndVisible ? laser.Reach : Mathf.Max(0f, laser.Visible - PipInset);
            Draw(vh, Spark(laser.Tint, PipSpark), laser.Origin + laser.Direction * along);
        }

        private void FireGlow(VertexHelper vh, in LaserState laser)
        {
            if (laser.IsFlashing)
            {
                Draw(vh, flashes[FlashDisk], laser.Origin);
                if (laser.EndVisible)
                {
                    Draw(vh, flashes[FlashStar], laser.End);
                }

                return;
            }

            Draw(vh, Orb(laser.Tint, TopStage(laser.Width)), laser.Origin);
            if (laser.PhaseTime < LaserState.FlashSeconds + RingSeconds)
            {
                Draw(vh, flashes[FlashRing], laser.Origin);
            }

            EndCap(vh, laser);
        }

        private void EndCap(VertexHelper vh, in LaserState laser)
        {
            if (!laser.EndVisible)
            {
                return;
            }

            Vector2 end = laser.End;
            if (laser.Blocked)
            {
                Draw(vh, Orb(laser.Tint, Mathf.Max(0, TopStage(laser.Width) - SplashOrbShrink)), end);
                Splash(vh, laser, end);
            }

            Draw(vh, impacts[(int)laser.Tint * ImpactFrames + LaserNoise.Step(laser.Age, ImpactHz) % ImpactFrames], end);
        }

        private void Splash(VertexHelper vh, in LaserState laser, Vector2 end)
        {
            Vector2 back = -laser.Direction;
            Vector2 side = new Vector2(-laser.Direction.y, laser.Direction.x);
            for (int i = 0; i < SplashSparks; i++)
            {
                float phase = laser.Age * SplashHz + (float)i / SplashSparks;
                int cycle = (int)phase;
                float t = phase - cycle;
                float spread = (LaserNoise.Value(laser.Seed + cycle, i) * 2f - 1f) * SplashSpread * t;
                Vector2 point = end + back * (SplashGap + t * SplashReach) + side * spread;
                Draw(vh, Spark(i == 0 ? DanmakuTint.White : laser.Tint, t < 0.5f ? SmallSpark : DotSpark), point);
            }
        }

        private void FadeGlow(VertexHelper vh, in LaserState laser)
        {
            if (!laser.Fired)
            {
                if (LaserNoise.Step(laser.Age, FadeFlickerHz) % 2 == 0)
                {
                    Draw(vh, Orb(laser.Tint, 0), laser.Origin);
                }

                return;
            }

            float progress = laser.Progress;
            if (progress >= FadeShrink)
            {
                return;
            }

            int stage = Mathf.RoundToInt(TopStage(laser.Width) * (1f - progress / FadeShrink));
            Draw(vh, Orb(laser.Tint, stage), laser.Origin);
        }

        private void Dashes(VertexHelper vh, in LaserState laser, int kind, float march)
        {
            Sprite tile = dashes[(int)laser.Tint * DashKinds + kind];
            int shift = (int)(laser.Age * march) % DashLength;
            float half = DashRows * 0.5f;
            Tiles(vh, tile, Snap(laser.Origin, DashRows), laser.Direction, laser.Reach, shift - DashLength, DashLength, -half, half, 0, DashRows - 1);
        }

        private void SolidLine(VertexHelper vh, in LaserState laser)
        {
            Sprite tile = dashes[(int)laser.Tint * DashKinds + SolidDash];
            Rect rect = tile.textureRect;
            float half = DashRows * 0.5f;
            Strip(vh, Snap(laser.Origin, DashRows), laser.Direction, 0f, laser.Reach, -half, half, rect.xMin * texel.x, rect.xMax * texel.x, rect.yMax * texel.y, rect.yMin * texel.y);
        }

        private void Beam(VertexHelper vh, in LaserState laser, int kind)
        {
            int width = laser.DrawWidth;
            Sprite tile = beams[(int)laser.Tint * BeamKinds + kind];
            Vector2 origin = Snap(laser.Origin, width);
            Vector2 direction = laser.Direction;
            float half = width * 0.5f;
            int edge = LaserBands.EdgeRows(width);
            float start = (int)(laser.Age * ScrollSpeed) % LaserBands.TileLength - LaserBands.TileLength;
            Tiles(vh, tile, origin, direction, laser.Reach, start, LaserBands.TileLength, edge - half, half - edge, LaserBands.CoreTop, LaserBands.CoreBottom);
            if (edge == 0)
            {
                return;
            }

            Tiles(vh, tile, origin, direction, laser.Reach, start, LaserBands.TileLength, -half, edge - half, LaserBands.CoreTop - edge, LaserBands.CoreTop - 1);
            Tiles(vh, tile, origin, direction, laser.Reach, start, LaserBands.TileLength, half - edge, half, LaserBands.CoreBottom + 1, LaserBands.CoreBottom + edge);
        }

        private void Tiles(VertexHelper vh, Sprite tile, Vector2 origin, Vector2 direction, float reach, float start, int length, float across0, float across1, int firstRow, int lastRow)
        {
            Rect rect = tile.textureRect;
            float vTop = (rect.yMax - firstRow) * texel.y;
            float vBottom = (rect.yMax - lastRow - 1) * texel.y;
            for (float from = start; from < reach; from += length)
            {
                float a0 = Mathf.Max(from, 0f);
                float a1 = Mathf.Min(from + length, reach);
                if (a1 > a0)
                {
                    Strip(vh, origin, direction, a0, a1, across0, across1, (rect.xMin + a0 - from) * texel.x, (rect.xMin + a1 - from) * texel.x, vTop, vBottom);
                }
            }
        }

        private void Strip(VertexHelper vh, Vector2 origin, Vector2 direction, float from, float to, float across0, float across1, float u0, float u1, float vTop, float vBottom)
        {
            Vector2 normal = new Vector2(-direction.y, direction.x);
            Vector2 near = origin + direction * from;
            Vector2 far = origin + direction * to;
            Point(0, near + normal * across0, u0, vTop);
            Point(1, near + normal * across1, u0, vBottom);
            Point(2, far + normal * across1, u1, vBottom);
            Point(3, far + normal * across0, u1, vTop);
            vh.AddUIVertexQuad(quad);
        }

        private void Draw(VertexHelper vh, Sprite sprite, Vector2 center)
        {
            Rect rect = sprite.textureRect;
            float halfWidth = rect.width * 0.5f;
            float halfHeight = rect.height * 0.5f;
            float x = Mathf.Round(center.x) + rect.width % 2f * 0.5f;
            float y = Mathf.Round(center.y) + rect.height % 2f * 0.5f;
            float u0 = rect.xMin * texel.x;
            float u1 = rect.xMax * texel.x;
            float v0 = rect.yMin * texel.y;
            float v1 = rect.yMax * texel.y;
            Corner(0, x - halfWidth, -(y + halfHeight), u0, v0);
            Corner(1, x - halfWidth, -(y - halfHeight), u0, v1);
            Corner(2, x + halfWidth, -(y - halfHeight), u1, v1);
            Corner(3, x + halfWidth, -(y + halfHeight), u1, v0);
            vh.AddUIVertexQuad(quad);
        }

        private void Point(int index, Vector2 point, float u, float v)
        {
            Corner(index, point.x, -point.y, u, v);
        }

        private void Corner(int index, float x, float y, float u, float v)
        {
            UIVertex vertex = quad[index];
            vertex.position = new Vector3(x, y, 0f);
            vertex.uv0 = new Vector4(u, v, 0f, 0f);
            quad[index] = vertex;
        }

        private Sprite Orb(DanmakuTint tint, int stage)
        {
            return orbs[(int)tint * OrbStages + stage];
        }

        private Sprite Spark(DanmakuTint tint, int kind)
        {
            return sparks[(int)tint * SparkKinds + kind];
        }

        private static bool Flickered(in LaserState laser)
        {
            return LaserNoise.Step(laser.Age, WarnFlickerHz) % WarnFlickerCycle == WarnFlickerCycle - 1;
        }

        private static int LoopFrame(in LaserState laser)
        {
            return LaserNoise.Step(laser.Age, BeamFrameHz) % BeamLoopFrames;
        }

        private static int SustainStage(in LaserState laser)
        {
            int top = TopStage(laser.Width);
            return LaserNoise.Step(laser.Age, SustainPulseHz) % 2 == 0 ? top : top - 1;
        }

        private static int ParticleKind(int index, float t)
        {
            if (t >= ParticleDotFrom)
            {
                return DotSpark;
            }

            if (t >= ParticleNearFrom)
            {
                return SmallSpark;
            }

            return index % 4 == 0 ? StarSpark : PlusSpark;
        }

        private static int TopStage(int width)
        {
            for (int i = 0; i < OrbDiameters.Length; i++)
            {
                if (OrbDiameters[i] >= width + OrbMargin)
                {
                    return i;
                }
            }

            return OrbDiameters.Length - 1;
        }

        private static Vector2 Snap(Vector2 point, int width)
        {
            float half = width % 2 * 0.5f;
            return new Vector2(Mathf.Round(point.x) + half, Mathf.Round(point.y) + half);
        }
    }
}
