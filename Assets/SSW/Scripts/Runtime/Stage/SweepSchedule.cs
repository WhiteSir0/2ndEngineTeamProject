using SSW.Play;

namespace SSW.Stage
{
    internal sealed class SweepSchedule
    {
        private const float FirstDelay = 6f;

        private readonly Playfield field;
        private readonly float interval;
        private float timer = FirstDelay;

        public SweepSchedule(Playfield field, float interval)
        {
            this.field = field;
            this.interval = interval;
        }

        public void Tick(float deltaTime)
        {
            timer -= deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = interval;
            if (field.CountActive<VaccineSweep>() == 0)
            {
                field.Spawn(new VaccineSweep(field));
            }
        }
    }
}
