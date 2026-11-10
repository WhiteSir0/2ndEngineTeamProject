using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public sealed class WaveManager : MonoBehaviour
{
    public enum WaveState { Idle, Fighting, Waiting, Completed }

    [Serializable]
    private sealed class Spawn
    {
        [SerializeField] internal GameObject prefab;
        [SerializeField] internal Transform point;
        [SerializeField, Min(1)] internal int count = 1;
    }

    [Serializable]
    private sealed class Wave
    {
        [SerializeField] internal Spawn[] enemies = Array.Empty<Spawn>();
    }

    [SerializeField] private Wave[] waves = { new Wave(), new Wave(), new Wave() };
    [SerializeField, Min(0f)] private float interval = 2f;
    [SerializeField] private UnityEvent<int> waveStarted = new UnityEvent<int>();
    [SerializeField] private UnityEvent<int> waveCleared = new UnityEvent<int>();
    [SerializeField] private UnityEvent completed = new UnityEvent();
    private readonly HashSet<WaveEnemy> alive = new HashSet<WaveEnemy>();
    private float remaining;

    public WaveState State { get; private set; }
    public int CurrentWave { get; private set; }
    public int TotalWaves => waves.Length;
    public int AliveCount => alive.Count;

    public void Begin()
    {
        if (!isActiveAndEnabled || State == WaveState.Fighting || State == WaveState.Waiting)
            return;

        ValidateWaves();
        CurrentWave = 0;
        SpawnWave();
    }

    public void Stop()
    {
        State = WaveState.Idle;
        CurrentWave = 0;
        foreach (WaveEnemy enemy in alive)
        {
            enemy.Release();
            Destroy(enemy.gameObject);
        }
        alive.Clear();
    }

    private void Update()
    {
        if (State == WaveState.Fighting && alive.Count == 0)
        {
            bool last = CurrentWave == waves.Length;
            State = last ? WaveState.Completed : WaveState.Waiting;
            remaining = interval;
            waveCleared.Invoke(CurrentWave);
            if (last && State == WaveState.Completed)
                completed.Invoke();
        }
        else if (State == WaveState.Waiting)
        {
            remaining -= Time.deltaTime;
            if (remaining <= 0f)
                SpawnWave();
        }
    }

    private void SpawnWave()
    {
        Wave wave = waves[CurrentWave++];
        State = WaveState.Fighting;
        foreach (Spawn spawn in wave.enemies)
        {
            for (int i = 0; i < spawn.count; i++)
            {
                GameObject instance = Instantiate(spawn.prefab, spawn.point.position, spawn.point.rotation, transform);
                if (!instance.TryGetComponent(out WaveEnemy enemy))
                    enemy = instance.AddComponent<WaveEnemy>();
                enemy.Initialize(this);
                alive.Add(enemy);
            }
        }
        waveStarted.Invoke(CurrentWave);
    }

    internal void Remove(WaveEnemy enemy)
    {
        alive.Remove(enemy);
    }

    private void ValidateWaves()
    {
        if (waves.Length == 0)
            throw new InvalidOperationException("웨이브를 설정해야 합니다.");
        foreach (Wave wave in waves)
        {
            if (wave.enemies.Length == 0)
                throw new InvalidOperationException("웨이브에 적을 설정해야 합니다.");
            foreach (Spawn spawn in wave.enemies)
                if (spawn.prefab == null || spawn.point == null || spawn.count < 1)
                    throw new InvalidOperationException("적 프리팹, 생성 위치, 개수를 확인해야 합니다.");
        }
    }

    private void OnDisable()
    {
        Stop();
    }
}
