using UnityEngine;

namespace SSW.Play
{
    internal sealed class BossLaserSet
    {
        private const int Capacity = 24;

        private readonly LaserField lasers;
        private readonly int[] handles = new int[Capacity];
        private readonly Vector2[] offsets = new Vector2[Capacity];
        private readonly bool[] attached = new bool[Capacity];
        private int count;

        public BossLaserSet(LaserField lasers)
        {
            this.lasers = lasers;
        }

        public bool IsBusy
        {
            get
            {
                Prune();
                return count > 0;
            }
        }

        public bool IsFiring
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (lasers.IsFiring(handles[i]))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public int Fire(in LaserShot shot)
        {
            return Track(lasers.Charge(shot), Vector2.zero, false);
        }

        public int Attach(in LaserShot shot, Vector2 anchor)
        {
            return Track(lasers.Charge(shot), shot.Origin - anchor, true);
        }

        public void Follow(Vector2 anchor)
        {
            Prune();
            for (int i = 0; i < count; i++)
            {
                if (attached[i])
                {
                    lasers.Move(handles[i], anchor + offsets[i]);
                }
            }
        }

        public void CancelAll()
        {
            for (int i = 0; i < count; i++)
            {
                lasers.Cancel(handles[i]);
            }

            count = 0;
        }

        private int Track(int handle, Vector2 offset, bool follow)
        {
            Prune();
            if (handle == LaserField.InvalidHandle || count >= Capacity)
            {
                return handle;
            }

            handles[count] = handle;
            offsets[count] = offset;
            attached[count] = follow;
            count++;
            return handle;
        }

        private void Prune()
        {
            int i = 0;
            while (i < count)
            {
                if (lasers.IsAlive(handles[i]))
                {
                    i++;
                    continue;
                }

                count--;
                handles[i] = handles[count];
                offsets[i] = offsets[count];
                attached[i] = attached[count];
            }
        }
    }
}
