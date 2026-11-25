using System.IO;
using NUnit.Framework;
using SSW.Core.Save;

namespace SSW.Tests.Core
{
    public sealed class SaveStoreTests
    {
        private TemporaryDirectory directory;
        private SaveStore store;

        [SetUp]
        public void SetUp()
        {
            directory = new TemporaryDirectory();
            store = new SaveStore(directory.Path);
        }

        [TearDown]
        public void TearDown()
        {
            directory.Dispose();
        }

        [Test]
        public void Load_WithoutFile_ReportsNotFound()
        {
            SaveLoadResult result = store.Load();

            Assert.That(store.Exists(), Is.False);
            Assert.That(result.Status, Is.EqualTo(SaveLoadStatus.NotFound));
            Assert.That(result.Data, Is.Null);
        }

        [Test]
        public void NewSaveData_HasExpectedDefaults()
        {
            var data = new SaveData();

            Assert.That(data.version, Is.EqualTo(SaveData.CurrentVersion));
            Assert.That(data.tutorialCleared, Is.False);
            Assert.That(data.clearedStageIds, Is.Empty);
            Assert.That(data.augments, Is.Empty);
            Assert.That(data.currentStageId, Is.Empty);
            Assert.That(data.maxHealth, Is.EqualTo(100));
            Assert.That(data.currentHealth, Is.EqualTo(100));
        }

        [Test]
        public void SaveThenLoad_RoundTripsEveryField()
        {
            var data = new SaveData
            {
                tutorialCleared = true,
                currentStageId = "stage-2",
                levels = 3,
                maxHealth = 120,
                currentHealth = 45
            };
            data.clearedStageIds.Add("stage-1");
            data.augments.Add(new AugmentRecord("overclock", true));
            data.augments.Add(new AugmentRecord("ghost-cursor", false));

            store.Save(data);
            SaveLoadResult result = new SaveStore(directory.Path).Load();

            Assert.That(store.Exists(), Is.True);
            Assert.That(result.Status, Is.EqualTo(SaveLoadStatus.Loaded));
            SaveData loaded = result.Data;
            Assert.That(loaded.version, Is.EqualTo(SaveData.CurrentVersion));
            Assert.That(loaded.tutorialCleared, Is.True);
            Assert.That(loaded.currentStageId, Is.EqualTo("stage-2"));
            Assert.That(loaded.levels, Is.EqualTo(3));
            Assert.That(loaded.maxHealth, Is.EqualTo(120));
            Assert.That(loaded.currentHealth, Is.EqualTo(45));
            Assert.That(loaded.clearedStageIds, Is.EqualTo(new[] { "stage-1" }));
            Assert.That(loaded.augments, Has.Count.EqualTo(2));
            Assert.That(loaded.augments[0].id, Is.EqualTo("overclock"));
            Assert.That(loaded.augments[0].permanent, Is.True);
            Assert.That(loaded.augments[1].id, Is.EqualTo("ghost-cursor"));
            Assert.That(loaded.augments[1].permanent, Is.False);
        }

        [Test]
        public void Save_OverExistingSave_ReplacesIt()
        {
            store.Save(new SaveData { levels = 1 });
            store.Save(new SaveData { levels = 2 });

            Assert.That(store.Load().Data.levels, Is.EqualTo(2));
            Assert.That(Directory.GetFiles(directory.Path), Has.Length.EqualTo(1));
        }

        [Test]
        public void Delete_RemovesSave()
        {
            store.Save(new SaveData());

            store.Delete();

            Assert.That(store.Exists(), Is.False);
            Assert.That(store.Load().Status, Is.EqualTo(SaveLoadStatus.NotFound));
        }

        [Test]
        public void Delete_WithoutSave_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => store.Delete());
        }

        [Test]
        public void Load_WithCorruptFile_KeepsBrokenFileAsideAndReportsCorruption()
        {
            const string broken = "{ \"tutorialCleared\": tru";
            File.WriteAllText(store.FilePath, broken);

            SaveLoadResult result = store.Load();

            Assert.That(result.Status, Is.EqualTo(SaveLoadStatus.Corrupted));
            Assert.That(result.Data, Is.Null);
            Assert.That(result.Error, Is.Not.Empty);
            Assert.That(result.CorruptFilePath, Is.EqualTo(store.CorruptFilePath));
            Assert.That(store.Exists(), Is.False);
            Assert.That(File.ReadAllText(store.CorruptFilePath), Is.EqualTo(broken));
        }

        [Test]
        public void Load_WithSecondCorruptFile_ReplacesPreviousCorruptCopy()
        {
            File.WriteAllText(store.FilePath, "first broken");
            store.Load();
            File.WriteAllText(store.FilePath, "second broken");

            SaveLoadResult result = store.Load();

            Assert.That(result.Status, Is.EqualTo(SaveLoadStatus.Corrupted));
            Assert.That(File.ReadAllText(store.CorruptFilePath), Is.EqualTo("second broken"));
        }

        [Test]
        public void Load_WithEmptyFile_ReportsCorruption()
        {
            File.WriteAllText(store.FilePath, string.Empty);

            Assert.That(store.Load().Status, Is.EqualTo(SaveLoadStatus.Corrupted));
            Assert.That(File.Exists(store.CorruptFilePath), Is.True);
        }

        [Test]
        public void Load_WithNewerVersion_ReportsCorruption()
        {
            File.WriteAllText(store.FilePath, "{\"version\":" + (SaveData.CurrentVersion + 1) + "}");

            SaveLoadResult result = store.Load();

            Assert.That(result.Status, Is.EqualTo(SaveLoadStatus.Corrupted));
            StringAssert.Contains("version", result.Error);
        }

        [Test]
        public void Load_WithPartialFile_FillsMissingFieldsWithDefaults()
        {
            File.WriteAllText(store.FilePath, "{\"tutorialCleared\":true}");

            SaveLoadResult result = store.Load();

            Assert.That(result.Status, Is.EqualTo(SaveLoadStatus.Loaded));
            Assert.That(result.Data.tutorialCleared, Is.True);
            Assert.That(result.Data.maxHealth, Is.EqualTo(SaveData.DefaultMaxHealth));
            Assert.That(result.Data.clearedStageIds, Is.Not.Null);
            Assert.That(result.Data.augments, Is.Not.Null);
        }
    }
}
