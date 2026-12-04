using NUnit.Framework;
using SSW.Play;

namespace SSW.Tests.Play
{
    public sealed class HealDropTableTests
    {
        [Test]
        public void Roll_DropsBelowBaseChance()
        {
            HealDropTable table = new HealDropTable();

            Assert.That(table.Roll(HealDropTable.BaseChance - 0.01f), Is.True);
            Assert.That(table.Roll(HealDropTable.BaseChance + 0.01f), Is.False);
        }

        [Test]
        public void Roll_RaisesChanceAfterMissesAndResetsOnDrop()
        {
            HealDropTable table = new HealDropTable();
            table.Roll(0.99f);
            table.Roll(0.99f);

            Assert.That(table.Chance, Is.EqualTo(HealDropTable.BaseChance + HealDropTable.ChanceStep * 2).Within(0.0001f));
            Assert.That(table.Roll(HealDropTable.BaseChance + HealDropTable.ChanceStep), Is.True);
            Assert.That(table.Chance, Is.EqualTo(HealDropTable.BaseChance).Within(0.0001f));
        }

        [Test]
        public void Roll_GuaranteesDropAfterLongDrought()
        {
            HealDropTable table = new HealDropTable();
            int rolls = 0;
            while (!table.Roll(0.9999f))
            {
                rolls++;
                Assert.That(rolls, Is.LessThan(30));
            }

            Assert.That(table.Chance, Is.EqualTo(HealDropTable.BaseChance).Within(0.0001f));
        }
    }
}
