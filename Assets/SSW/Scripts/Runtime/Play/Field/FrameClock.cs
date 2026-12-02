using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    public struct FrameClock
    {
        private float time;

        public float Time => time;

        public void Advance(float deltaTime)
        {
            time += deltaTime;
        }

        public void Reset()
        {
            time = 0f;
        }

        public Sprite Loop(IReadOnlyList<Sprite> frames, float framesPerSecond)
        {
            int index = Mathf.FloorToInt(time * framesPerSecond) % frames.Count;
            return frames[index];
        }

        public Sprite Once(IReadOnlyList<Sprite> frames, float framesPerSecond)
        {
            int index = Mathf.Min(Mathf.FloorToInt(time * framesPerSecond), frames.Count - 1);
            return frames[index];
        }

        public static Sprite AtProgress(IReadOnlyList<Sprite> frames, float progress)
        {
            int index = Mathf.Clamp(Mathf.FloorToInt(progress * frames.Count), 0, frames.Count - 1);
            return frames[index];
        }

        public bool Finished(IReadOnlyList<Sprite> frames, float framesPerSecond)
        {
            return time * framesPerSecond >= frames.Count;
        }
    }
}
