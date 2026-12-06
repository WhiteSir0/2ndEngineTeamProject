using System.Collections.Generic;
using NUnit.Framework;
using SSW.Core.Save;
using SSW.Play;
using SSW.UserSelect;

namespace SSW.Tests.UserSelect
{
    public sealed class NodeMapTests
    {
        private static readonly TeacherComputer Dayul = TeacherComputers.All[1];

        [Test]
        public void FreshComputer_OpensOnlyTheFirstNode()
        {
            NodeMap map = new NodeMap(Dayul, new SaveData());

            Assert.That(map.Nodes.Count, Is.EqualTo(5));
            Assert.That(Kinds(map), Is.EqualTo(new[] { MapNodeKind.Battle, MapNodeKind.Battle, MapNodeKind.Shop, MapNodeKind.Capture, MapNodeKind.Boss }));
            Assert.That(map.Nodes[0].State, Is.EqualTo(MapNodeState.Open));
            for (int i = 1; i < map.Nodes.Count; i++)
            {
                Assert.That(map.Nodes[i].State, Is.EqualTo(MapNodeState.Locked));
            }

            Assert.That(map.DefaultIndex, Is.Zero);
        }

        [Test]
        public void SecondNodeCleared_OpensOnlyShopUntilVisited()
        {
            SaveData data = new SaveData();
            data.clearedStageIds.Add("dayul-1");
            data.clearedStageIds.Add("dayul-2");

            NodeMap map = new NodeMap(Dayul, data);

            Assert.That(map.Nodes[0].State, Is.EqualTo(MapNodeState.Done));
            Assert.That(map.Nodes[1].State, Is.EqualTo(MapNodeState.Done));
            Assert.That(map.Nodes[NodeMap.ShopSlot].State, Is.EqualTo(MapNodeState.Open));
            Assert.That(map.Nodes[3].State, Is.EqualTo(MapNodeState.Locked));
            Assert.That(map.Nodes[4].State, Is.EqualTo(MapNodeState.Locked));
            Assert.That(map.DefaultIndex, Is.EqualTo(NodeMap.ShopSlot));
        }

        [Test]
        public void VisitedShop_UnlocksThirdNodeAndSelectsIt()
        {
            SaveData data = new SaveData();
            data.clearedStageIds.Add("dayul-1");
            data.clearedStageIds.Add("dayul-2");
            data.visitedShopIds.Add(NodeMap.ShopId(Dayul));

            NodeMap map = new NodeMap(Dayul, data);

            Assert.That(map.Nodes[NodeMap.ShopSlot].State, Is.EqualTo(MapNodeState.Done));
            Assert.That(map.Nodes[3].State, Is.EqualTo(MapNodeState.Open));
            Assert.That(map.Nodes[4].State, Is.EqualTo(MapNodeState.Locked));
            Assert.That(map.DefaultIndex, Is.EqualTo(3));
        }

        [Test]
        public void StageNodes_KeepStageIdsAndRisingDanger()
        {
            NodeMap map = new NodeMap(Dayul, new SaveData());

            Assert.That(map.Nodes[0].Id, Is.EqualTo("dayul-1"));
            Assert.That(map.Nodes[3].Id, Is.EqualTo("dayul-3"));
            Assert.That(map.Nodes[4].Id, Is.EqualTo("dayul-boss"));
            Assert.That(map.Nodes[4].Danger, Is.EqualTo(4));
            Assert.That(map.Nodes[NodeMap.ShopSlot].Id, Is.EqualTo("dayul-shop"));
        }

        [Test]
        public void Shop_SellsTeacherProgramsOnlyAfterTheirComputerFalls()
        {
            ShopLedger fresh = new ShopLedger(new SaveData(), new List<string>());
            ShopLedger afterMyeonghui = new ShopLedger(new SaveData(), new List<string> { AugmentCatalog.MyeonghuiId });

            Assert.That(fresh.Stock, Is.EqualTo(new[] { AugmentCatalog.Shockwave, AugmentCatalog.Overclock, AugmentCatalog.Freeze, AugmentCatalog.Doom }));
            Assert.That(afterMyeonghui.Stock, Has.Member(AugmentCatalog.Incubator));
            Assert.That(afterMyeonghui.Stock, Has.Member(AugmentCatalog.Clone));
            Assert.That(afterMyeonghui.Stock, Has.No.Member(AugmentCatalog.Cheer));
        }

        [Test]
        public void Install_SpendsLevelsOnceAndRecordsTheProgram()
        {
            SaveData data = new SaveData { levels = 7 };
            ShopLedger ledger = new ShopLedger(data, new List<string>());

            Assert.That(ledger.TryInstall(AugmentCatalog.Freeze), Is.True);
            Assert.That(data.levels, Is.EqualTo(7 - AugmentCatalog.Freeze.Cost));
            Assert.That(ledger.Owns(AugmentCatalog.Freeze), Is.True);
            Assert.That(ledger.TryInstall(AugmentCatalog.Freeze), Is.False);
            Assert.That(ledger.TryInstall(AugmentCatalog.Doom), Is.False);
            Assert.That(data.augments.Count, Is.EqualTo(1));
        }

        [Test]
        public void Heal_RestoresTwentyOncePerComputerAndNeverAboveMax()
        {
            SaveData data = new SaveData { levels = 10, currentHealth = 10, maxHealth = 50 };
            string firstShop = NodeMap.ShopId(TeacherComputers.All[0]);
            string secondShop = NodeMap.ShopId(TeacherComputers.All[1]);

            Assert.That(ShopLedger.For(data).TryHeal(firstShop), Is.True);
            Assert.That(data.currentHealth, Is.EqualTo(30));
            Assert.That(data.levels, Is.EqualTo(10 - ShopLedger.HealCost));
            Assert.That(ShopLedger.For(data).TryHeal(firstShop), Is.False);
            Assert.That(ShopLedger.For(data).TryHeal(secondShop), Is.True);
            Assert.That(data.currentHealth, Is.EqualTo(50));

            SaveData nearFull = new SaveData { levels = 10, currentHealth = 45, maxHealth = 50 };
            Assert.That(new ShopLedger(nearFull, new List<string>()).TryHeal(firstShop), Is.True);
            Assert.That(nearFull.currentHealth, Is.EqualTo(50));

            SaveData full = new SaveData { levels = 10 };
            Assert.That(new ShopLedger(full, new List<string>()).CanHeal(firstShop), Is.False);
        }

        [Test]
        public void Featured_PutsUnlockedTeacherProgramsFirstAndSkipsOwnedOnes()
        {
            SaveData data = new SaveData { tutorialCleared = true };
            data.clearedStageIds.AddRange(TeacherComputers.All[0].StageIds);
            data.augments.Add(new AugmentRecord(AugmentCatalog.Shockwave.Id, false));

            List<AugmentInfo> featured = ShopLedger.For(data).Featured(4);

            Assert.That(featured, Is.EqualTo(new[] { AugmentCatalog.Incubator, AugmentCatalog.Clone, AugmentCatalog.Overclock, AugmentCatalog.Freeze }));
        }

        [Test]
        public void MarkVisited_RecordsTheShopOnce()
        {
            SaveData data = new SaveData();
            ShopLedger ledger = new ShopLedger(data, new List<string>());

            ledger.MarkVisited("dayul-shop");
            ledger.MarkVisited("dayul-shop");

            Assert.That(data.visitedShopIds, Is.EqualTo(new[] { "dayul-shop" }));
        }

        private static MapNodeKind[] Kinds(NodeMap map)
        {
            MapNodeKind[] kinds = new MapNodeKind[map.Nodes.Count];
            for (int i = 0; i < kinds.Length; i++)
            {
                kinds[i] = map.Nodes[i].Kind;
            }

            return kinds;
        }
    }
}
