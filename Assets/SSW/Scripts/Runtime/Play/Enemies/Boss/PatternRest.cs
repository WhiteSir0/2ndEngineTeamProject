namespace SSW.Play
{
    internal sealed class PatternRest
    {
        private const float CalmSeconds = 1.1f;
        private const float SweepAfterSeconds = 2.2f;
        private const float GiveUpSeconds = SweepAfterSeconds + CalmSeconds;

        private readonly Playfield field;
        private float calm;
        private float waited;
        private bool swept;

        public PatternRest(Playfield field)
        {
            this.field = field;
        }

        public void Restart()
        {
            calm = 0f;
            waited = 0f;
            swept = false;
        }

        public bool Tick(float deltaTime)
        {
            waited += deltaTime;
            if (field.HasEnemyShots())
            {
                calm = 0f;
                if (!swept && waited >= SweepAfterSeconds)
                {
                    swept = true;
                    field.CancelEnemyShots();
                }
            }
            else
            {
                calm += deltaTime;
            }

            return calm >= CalmSeconds || waited >= GiveUpSeconds;
        }
    }
}
