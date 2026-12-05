using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class TimetableGrid : IPlayActor
    {
        private const int MaxLanes = 32;
        private const float Cell = 76f;
        private const float EdgeClear = 20f;
        private const float Entry = 6f;
        private const float Spacing = 7f;
        private const float Period = 108f;
        private const float WallLength = 70f;
        private const float BaseSpeed = 40f;
        private const float SpeedStep = 6f;
        private const int SpeedSteps = 3;
        private const float WarnSeconds = 1.2f;
        private const float BlinkSeconds = 0.2f;
        private const float SpawnClear = 26f;
        private const int SlipDamage = 5;
        private const float DayDrop = 12f;
        private const DanmakuStyle SlipStyle = DanmakuStyle.Rice;
        private const DanmakuTint SlipTint = DanmakuTint.White;
        private static readonly Color DayColor = Color.white;

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly Lane[] lanes = new Lane[MaxLanes];
        private int laneCount;
        private float warnTime;
        private bool shownGuides = true;

        public TimetableGrid(Playfield field, Vector2 anchor, float speedScale)
        {
            this.field = field;
            root = PixelNode.Create("TimetableGrid", field.ActorRoot);
            PixelNode.Stretch(root, 0, 0, 0, 0);
            Color guideColor = field.Ui.Theme.Palette.Black;
            Rect area = field.World.Area;
            int order = 0;
            for (float x = FirstLane(anchor.x, area.xMin); x <= area.xMax - EdgeClear && laneCount < MaxLanes; x += Cell)
            {
                bool down = order % 2 == 0;
                Vector2 origin = new Vector2(x, down ? area.yMin - Entry : area.yMax + Entry);
                AddLane(origin, down ? 90f : -90f, true, order, speedScale);
                RectInt guide = new RectInt(Mathf.RoundToInt(x), Mathf.RoundToInt(area.yMin), 1, Mathf.RoundToInt(area.height));
                PixelNode.CreateImage("Column", root, guide, null, guideColor);
                if (order < BossPatternTexts.TimetableDays.Length)
                {
                    field.Numbers.Show(new Vector2(x, area.yMin + DayDrop), BossPatternTexts.TimetableDays[order], DayColor);
                }

                order++;
            }

            order = 0;
            for (float y = FirstLane(anchor.y, area.yMin); y <= area.yMax - EdgeClear && laneCount < MaxLanes; y += Cell)
            {
                bool right = order % 2 == 0;
                Vector2 origin = new Vector2(right ? area.xMin - Entry : area.xMax + Entry, y);
                AddLane(origin, right ? 0f : 180f, false, order, speedScale);
                RectInt guide = new RectInt(Mathf.RoundToInt(area.xMin), Mathf.RoundToInt(y), Mathf.RoundToInt(area.width), 1);
                PixelNode.CreateImage("Row", root, guide, null, guideColor);
                order++;
            }

            field.Play(UiSound.Warning);
        }

        public bool IsFinished { get; private set; }
        public bool IsFlowing { get; private set; }

        public void Tick(float deltaTime)
        {
            if (IsFlowing)
            {
                Flow(deltaTime);
                return;
            }

            warnTime += deltaTime;
            if (warnTime >= WarnSeconds)
            {
                StartFlow();
                return;
            }

            ShowGuides(Mathf.FloorToInt(warnTime / BlinkSeconds) % 2 == 0);
        }

        public void Stop()
        {
            if (IsFlowing)
            {
                field.Danmaku.Cancel(SlipStyle, SlipTint);
            }

            IsFlowing = false;
            IsFinished = true;
        }

        public void Dispose()
        {
            Object.Destroy(root.gameObject);
        }

        private static float FirstLane(float anchor, float min)
        {
            float lane = anchor + Cell * 0.5f;
            return lane - Mathf.Floor((lane - min - EdgeClear) / Cell) * Cell;
        }

        private void AddLane(Vector2 origin, float angle, bool vertical, int order, float speedScale)
        {
            float radians = angle * Mathf.Deg2Rad;
            lanes[laneCount] = new Lane
            {
                Origin = origin,
                Heading = new Vector2(Mathf.Round(Mathf.Cos(radians)), Mathf.Round(Mathf.Sin(radians))),
                Angle = angle,
                Speed = (BaseSpeed + order % SpeedSteps * SpeedStep) * speedScale,
                Offset = Random.Range(0f, Period),
                Vertical = vertical
            };
            laneCount++;
        }

        private void StartFlow()
        {
            IsFlowing = true;
            ShowGuides(false);
            Rect area = field.World.Area;
            Vector2 player = field.Player.Body.Center;
            DanmakuField danmaku = field.Danmaku;
            for (int i = 0; i < laneCount; i++)
            {
                Prefill(ref lanes[i], danmaku, area, player);
            }

            field.Play(UiSound.BiosBeep);
        }

        private void Prefill(ref Lane lane, DanmakuField danmaku, Rect area, Vector2 player)
        {
            float length = (lane.Vertical ? area.height : area.width) + Entry * 2f;
            int count = Mathf.CeilToInt(length / Spacing);
            float clear = SpawnClear * SpawnClear;
            for (int m = 0; m <= count; m++)
            {
                Vector2 at = lane.Origin + lane.Heading * (Spacing * m);
                if (IsWall(in lane, -m) && (at - player).sqrMagnitude >= clear)
                {
                    Slip(danmaku, in lane, at);
                }
            }

            lane.Index = 0;
            lane.Timer = Spacing / lane.Speed;
        }

        private void Flow(float deltaTime)
        {
            DanmakuField danmaku = field.Danmaku;
            for (int i = 0; i < laneCount; i++)
            {
                Emit(ref lanes[i], danmaku, deltaTime);
            }
        }

        private static void Emit(ref Lane lane, DanmakuField danmaku, float deltaTime)
        {
            lane.Timer -= deltaTime;
            while (lane.Timer <= 0f)
            {
                lane.Index++;
                if (IsWall(in lane, lane.Index))
                {
                    Slip(danmaku, in lane, lane.Origin + lane.Heading * (-lane.Timer * lane.Speed));
                }

                lane.Timer += Spacing / lane.Speed;
            }
        }

        private static bool IsWall(in Lane lane, int index)
        {
            return Mathf.Repeat(index * Spacing + lane.Offset, Period) < WallLength;
        }

        private static void Slip(DanmakuField danmaku, in Lane lane, Vector2 at)
        {
            DanmakuShot slip = DanmakuShot.Of(SlipStyle, SlipTint, at, lane.Angle, lane.Speed).Hurting(SlipDamage);
            danmaku.Fire(in slip);
        }

        private void ShowGuides(bool visible)
        {
            if (visible == shownGuides)
            {
                return;
            }

            shownGuides = visible;
            root.gameObject.SetActive(visible);
        }

        private struct Lane
        {
            public Vector2 Origin;
            public Vector2 Heading;
            public float Angle;
            public float Speed;
            public float Offset;
            public float Timer;
            public int Index;
            public bool Vertical;
        }
    }
}
