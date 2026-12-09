namespace SSW.Core.Audio.Synthesis
{
    internal sealed class FeedbackDelay
    {
        private readonly float[] line;
        private readonly float feedback;
        private readonly float damping;
        private int position;
        private float dampedEcho;

        public FeedbackDelay(int delaySamples, float feedback, float damping)
        {
            line = new float[delaySamples];
            this.feedback = feedback;
            this.damping = damping;
        }

        public float Process(float input)
        {
            float delayed = line[position];
            dampedEcho = delayed + damping * (dampedEcho - delayed);
            line[position] = input + dampedEcho * feedback;
            position++;
            if (position == line.Length)
            {
                position = 0;
            }

            return delayed;
        }
    }
}
