using System;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class WaveRunner
    {
        private const float GroupDelay = 0.85f;
        private const float EmptyLaneSettle = 0.15f;
        private const float PhasePushSeconds = 12f;
        private const int PushAliveLimit = 2;

        private readonly Playfield field;
        private readonly WavePlan plan;
        private readonly EnemySpawner spawner;
        private int groupIndex = -1;
        private int spawned;
        private float timer;
        private float phaseTime;
        private bool waitingForClear;

        public WaveRunner(Playfield field, WavePlan plan, EnemySpawner spawner)
        {
            this.field = field;
            this.plan = plan;
            this.spawner = spawner;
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
            phaseTime += deltaTime;
            if (groupIndex < 0)
            {
                BeginGroup(0);
                return;
            }

            WaveGroup group = plan.Groups[groupIndex];
            if (!waitingForClear)
            {
                if (group.Count == 0)
                {
                    waitingForClear = timer <= -EmptyLaneSettle;
                    return;
                }

                if (timer <= 0f && spawned < group.Count)
                {
                    SpawnOne(group);
                    timer = group.Interval;
                }

                waitingForClear = spawned >= group.Count;
                return;
            }

            int alive = field.CountEnemiesAlive();
            bool hasNext = groupIndex + 1 < plan.Groups.Count;
            if (alive > 0 && !(hasNext && phaseTime >= PhasePushSeconds && alive <= PushAliveLimit))
            {
                return;
            }

            if (!hasNext)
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
            phaseTime = 0f;
            field.Play(UiSound.Alarm);
            GroupStarted?.Invoke(plan.Groups[index]);
        }

        private void SpawnOne(WaveGroup group)
        {
            int order = spawned;
            spawned++;
            spawner.Spawn(group.Kind, order, group.Count);
        }
    }
}
