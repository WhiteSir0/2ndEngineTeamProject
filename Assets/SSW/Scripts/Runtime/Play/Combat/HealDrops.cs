using System;

namespace SSW.Play
{
    public sealed class HealDrops : IDisposable
    {
        private readonly Playfield field;
        private readonly HealDropTable table = new HealDropTable();

        public HealDrops(Playfield field)
        {
            this.field = field;
            field.EnemyDefeated += OnEnemyDefeated;
        }

        public void Dispose()
        {
            field.EnemyDefeated -= OnEnemyDefeated;
        }

        private void OnEnemyDefeated(IEnemy enemy)
        {
            Health health = field.Player.Health;
            if (health.IsDead || health.Current >= health.Max || !table.Roll(UnityEngine.Random.value))
            {
                return;
            }

            field.Spawn(new HealthPickup(field, enemy.Hurtbox.center));
        }
    }
}
