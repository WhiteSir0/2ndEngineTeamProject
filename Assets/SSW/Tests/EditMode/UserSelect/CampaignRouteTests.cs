using NUnit.Framework;
using SSW.Core.Save;
using SSW.UserSelect;

namespace SSW.Tests.UserSelect
{
    public sealed class CampaignRouteTests
    {
        [Test]
        public void FirstBattleCleared_LeadsToTheNextBattleOnTheSameComputer()
        {
            SaveData data = Cleared("myeonghui-1");

            Assert.That(CampaignRoute.TryNext(data, out CampaignStep step), Is.True);
            Assert.That(step.ComputerId, Is.EqualTo("myeonghui"));
            Assert.That(step.Node.Id, Is.EqualTo("myeonghui-2"));
            Assert.That(step.Node.Kind, Is.EqualTo(MapNodeKind.Battle));
        }

        [Test]
        public void SecondBattleCleared_LeadsToTheShopUntilVisited()
        {
            SaveData data = Cleared("myeonghui-1", "myeonghui-2");

            Assert.That(CampaignRoute.TryNext(data, out CampaignStep shop), Is.True);
            Assert.That(shop.Node.Kind, Is.EqualTo(MapNodeKind.Shop));
            Assert.That(shop.Node.Id, Is.EqualTo(NodeMap.ShopId(TeacherComputers.All[0])));

            data.visitedShopIds.Add(shop.Node.Id);
            Assert.That(CampaignRoute.TryNext(data, out CampaignStep capture), Is.True);
            Assert.That(capture.Node.Id, Is.EqualTo("myeonghui-3"));
            Assert.That(capture.Node.Kind, Is.EqualTo(MapNodeKind.Capture));
        }

        [Test]
        public void BossCleared_LeadsToTheFirstBattleOfTheNextComputer()
        {
            SaveData data = Cleared("myeonghui-1", "myeonghui-2", "myeonghui-3", "myeonghui-boss");
            data.visitedShopIds.Add(NodeMap.ShopId(TeacherComputers.All[0]));

            Assert.That(CampaignRoute.TryNext(data, out CampaignStep step), Is.True);
            Assert.That(step.ComputerId, Is.EqualTo("dayul"));
            Assert.That(step.Node.Id, Is.EqualTo("dayul-1"));
        }

        [Test]
        public void EveryComputerCaptured_HasNoNextNode()
        {
            SaveData data = new SaveData { tutorialCleared = true };
            foreach (TeacherComputer computer in TeacherComputers.All)
            {
                data.clearedStageIds.AddRange(computer.StageIds);
                data.visitedShopIds.Add(NodeMap.ShopId(computer));
            }

            Assert.That(CampaignRoute.TryNext(data, out _), Is.False);
        }

        [Test]
        public void ShopId_ResolvesBackToItsComputer()
        {
            Assert.That(NodeMap.TryFindShop(NodeMap.ShopId(TeacherComputers.All[2]), out int computerIndex), Is.True);
            Assert.That(computerIndex, Is.EqualTo(2));
            Assert.That(NodeMap.TryFindShop("seonhan-3", out _), Is.False);
        }

        private static SaveData Cleared(params string[] stageIds)
        {
            SaveData data = new SaveData { tutorialCleared = true };
            data.clearedStageIds.AddRange(stageIds);
            return data;
        }
    }
}
