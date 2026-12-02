using System.Collections.Generic;
using SSW.Play;
using UnityEngine;

namespace SSW.Stage
{
    internal sealed class CaptureObjective
    {
        private const float SpawnInterval = 3.2f;
        private const float FirstSpawnDelay = 1.5f;
        private const int MaxAlive = 4;

        private readonly Playfield field;
        private readonly EnemySpawner spawner;
        private readonly WindowPlatform target;
        private readonly IReadOnlyList<WaveSpawnKind> guards;
        private readonly float required;
        private float progress;
        private float spawnTimer = FirstSpawnDelay;
        private int spawned;

        public CaptureObjective(Playfield field, EnemySpawner spawner, WindowPlatform target, IReadOnlyList<WaveSpawnKind> guards, float required)
        {
            this.field = field;
            this.spawner = spawner;
            this.target = target;
            this.guards = guards;
            this.required = required;
        }

        public float Ratio => Mathf.Clamp01(progress / required);
        public bool IsComplete => progress >= required;
        public bool IsDecrypting { get; private set; }

        public void Tick(float deltaTime)
        {
            if (IsComplete)
            {
                return;
            }

            PlatformBody player = field.Player.Body;
            IsDecrypting = player.Grounded && player.Carrier == target;
            if (IsDecrypting)
            {
                progress += deltaTime;
            }

            spawnTimer -= deltaTime;
            if (spawnTimer > 0f || guards.Count == 0 || field.CountEnemiesAlive() >= MaxAlive)
            {
                return;
            }

            spawnTimer = SpawnInterval;
            spawner.Spawn(guards[spawned % guards.Count], spawned, 2);
            spawned++;
        }
    }
}
