using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class LockOnGrid
    {
        public const int MaxWaves = 3;
        private const int Lines = 3;
        private const int PerWave = Lines * 2;
        private const float LockRing = 44f;
        private const float LockRingSeconds = 0.26f;
        private const float CalloutLift = 16f;
        private static readonly Color LockColor = new Color32(0xFF, 0x48, 0x48, 0xFF);

        private readonly Playfield field;
        private readonly int[] handles = new int[PerWave * MaxWaves];
        private readonly float[] clocks = new float[MaxWaves];
        private readonly bool[] tracking = new bool[MaxWaves];
        private float spacing;
        private float lockAt;

        public LockOnGrid(Playfield field)
        {
            this.field = field;
            for (int i = 0; i < handles.Length; i++)
            {
                handles[i] = LaserField.InvalidHandle;
            }
        }

        public int Waves { get; private set; }

        public bool IsBusy
        {
            get
            {
                for (int i = 0; i < Waves * PerWave; i++)
                {
                    if (field.Lasers.IsAlive(handles[i]))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public void Launch(in LaserShot template, float gridSpacing, float lockLead)
        {
            int wave = Waves++;
            spacing = gridSpacing;
            lockAt = template.WarningSeconds + template.ChargeSeconds - lockLead;
            clocks[wave] = 0f;
            tracking[wave] = true;
            Rect area = field.World.Area;
            Vector2 center = field.Player.Body.Center;
            for (int i = 0; i < Lines; i++)
            {
                LaserShot column = template.At(Column(area, center, i)).Toward(90f).Fixed();
                LaserShot row = template.At(Row(area, center, i)).Toward(0f).Fixed();
                handles[wave * PerWave + i] = field.Lasers.Charge(in column);
                handles[wave * PerWave + Lines + i] = field.Lasers.Charge(in row);
            }
        }

        public void Tick(float deltaTime)
        {
            Rect area = field.World.Area;
            Vector2 center = field.Player.Body.Center;
            for (int wave = 0; wave < Waves; wave++)
            {
                if (!tracking[wave])
                {
                    continue;
                }

                clocks[wave] += deltaTime;
                if (clocks[wave] >= lockAt)
                {
                    tracking[wave] = false;
                    Lock(center);
                    continue;
                }

                for (int i = 0; i < Lines; i++)
                {
                    field.Lasers.Move(handles[wave * PerWave + i], Column(area, center, i));
                    field.Lasers.Move(handles[wave * PerWave + Lines + i], Row(area, center, i));
                }
            }
        }

        public void Reset()
        {
            for (int i = 0; i < handles.Length; i++)
            {
                field.Lasers.Cancel(handles[i]);
                handles[i] = LaserField.InvalidHandle;
            }

            for (int wave = 0; wave < MaxWaves; wave++)
            {
                tracking[wave] = false;
            }

            Waves = 0;
        }

        private void Lock(Vector2 center)
        {
            field.Rings.Burst(center, LockColor, LockRing, 6f, LockRingSeconds);
            field.Rings.Burst(center, Color.white, 4f, LockRing, LockRingSeconds);
            field.Numbers.Show(center + new Vector2(0f, -CalloutLift), BossLaserTexts.LockedCallout, LockColor);
            field.Play(UiSound.Deny);
        }

        private Vector2 Column(Rect area, Vector2 center, int index)
        {
            return new Vector2(center.x + (index - 1) * spacing, area.yMin);
        }

        private Vector2 Row(Rect area, Vector2 center, int index)
        {
            return new Vector2(area.xMin, center.y + (index - 1) * spacing);
        }
    }
}
