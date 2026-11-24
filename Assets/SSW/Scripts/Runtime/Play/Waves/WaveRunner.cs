using System;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class WaveRunner
    {
        private const float EdgeMargin = 10f;
        private const float GroupDelay = 1.2f;
        private const float PopupLift = 14f;
        private const float PopupSpread = 150f;

        private readonly Playfield field;
        private readonly WavePlan plan;
        private int groupIndex = -1;
        private int spawned;
        private float timer;
        private bool waitingForClear;

        public WaveRunner(Playfield field, WavePlan plan)
        {
            this.field = field;
            this.plan = plan;
        }

        public event Action<WaveGroup> GroupStarted;
        public event Action Completed;

        public bool IsComplete { get; private set; }
        public int GroupIndex => groupIndex;
        public int GroupCount => plan.Groups.Count;

        public int PendingSpawns
        {
            get
            {
                int pending = 0;
                for (int i = Mathf.Max(groupIndex, 0); i < plan.Groups.Count; i++)
                {
                    pending += plan.Groups[i].Count;
                }

                return groupIndex >= 0 ? pending - spawned : pending;
            }
        }

        public void Tick(float deltaTime)
        {
            if (IsComplete)
            {
                return;
            }

            timer -= deltaTime;
            if (groupIndex < 0)
            {
                BeginGroup(0);
                return;
            }

            WaveGroup group = plan.Groups[groupIndex];
            if (!waitingForClear)
            {
                if (timer <= 0f && spawned < group.Count)
                {
                    SpawnOne(group);
                    timer = group.Interval;
                }

                waitingForClear = spawned >= group.Count;
                return;
            }

            if (field.CountEnemiesAlive() > 0)
            {
                return;
            }

            if (groupIndex + 1 >= plan.Groups.Count)
            {
                IsComplete = true;
                Completed?.Invoke();
                return;
            }

            BeginGroup(groupIndex + 1);
        }

        private void BeginGroup(int index)
        {
            groupIndex = index;
            spawned = 0;
            waitingForClear = false;
            timer = GroupDelay;
            field.Play(UiSound.Alarm);
            GroupStarted?.Invoke(plan.Groups[index]);
        }

        private void SpawnOne(WaveGroup group)
        {
            int order = spawned;
            spawned++;
            Rect area = field.World.Area;
            switch (group.Kind)
            {
                case WaveSpawnKind.FileWorm:
                    bool fromLeft = order % 2 == 0;
                    float x = fromLeft ? area.xMin + EdgeMargin : area.xMax - EdgeMargin;
                    field.Spawn(new FileWorm(field, new Vector2(x, field.World.FloorY), fromLeft ? 1 : -1));
                    break;
                case WaveSpawnKind.ErrorPopup:
                    float slot = (order + 1f) / (group.Count + 1f);
                    float left = Mathf.Lerp(area.xMin, area.xMax, slot) - 50f;
                    float spread = (order - (group.Count - 1) * 0.5f) * PopupSpread;
                    float lift = order * PopupLift;
                    float top = ErrorPopup.HoverTop(field.Player.Body.Feet.y) - lift;
                    field.Spawn(new ErrorPopup(field, new Vector2(left, top), order * 1.3f, spread, lift));
                    break;
            }
        }
    }
}
