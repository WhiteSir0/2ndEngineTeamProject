namespace SSW.PixelUI
{
    public struct PixelTweenSettings
    {
        public PixelTweenSettings(float duration, PixelEase ease = PixelEase.Linear)
        {
            Duration = duration;
            Ease = ease;
            Steps = 0;
            Delay = 0f;
            Loop = PixelTweenLoop.None;
            LoopCount = -1;
        }

        public float Duration { get; set; }
        public PixelEase Ease { get; set; }
        public int Steps { get; set; }
        public float Delay { get; set; }
        public PixelTweenLoop Loop { get; set; }
        public int LoopCount { get; set; }

        public PixelTweenSettings WithSteps(int steps)
        {
            PixelTweenSettings copy = this;
            copy.Steps = steps;
            return copy;
        }

        public PixelTweenSettings WithDelay(float delay)
        {
            PixelTweenSettings copy = this;
            copy.Delay = delay;
            return copy;
        }

        public PixelTweenSettings WithLoop(PixelTweenLoop loop, int count = -1)
        {
            PixelTweenSettings copy = this;
            copy.Loop = loop;
            copy.LoopCount = count;
            return copy;
        }
    }
}
