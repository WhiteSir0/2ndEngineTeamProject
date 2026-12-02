using System.Collections.Generic;
using NUnit.Framework;
using SSW.Core.Settings;

namespace SSW.Tests.Core
{
    public sealed class SettingsServiceTests
    {
        private TemporaryDirectory directory;
        private SettingsStore store;
        private SettingsService service;
        private List<GameSettings> notifications;

        [SetUp]
        public void SetUp()
        {
            directory = new TemporaryDirectory();
            store = new SettingsStore(directory.Path);
            store.Save(new GameSettings { musicVolume = 0.4f });
            service = new SettingsService(store);
            notifications = new List<GameSettings>();
            service.Changed += notifications.Add;
        }

        [TearDown]
        public void TearDown()
        {
            service.Changed -= notifications.Add;
            directory.Dispose();
        }

        [Test]
        public void Load_NotifiesStoredSettings()
        {
            service.Load();

            Assert.That(notifications, Has.Count.EqualTo(1));
            Assert.That(notifications[0].musicVolume, Is.EqualTo(0.4f));
            Assert.That(service.IsPreviewing, Is.False);
        }

        [Test]
        public void Preview_AppliesLiveWithoutSaving()
        {
            service.Load();
            GameSettings working = service.Current;
            working.crtFilter = false;

            service.Preview(working);

            Assert.That(notifications, Has.Count.EqualTo(2));
            Assert.That(notifications[1].crtFilter, Is.False);
            Assert.That(service.IsPreviewing, Is.True);
            Assert.That(new SettingsStore(directory.Path).Load().crtFilter, Is.True);
        }

        [Test]
        public void Revert_RestoresCommittedSettings()
        {
            service.Load();
            GameSettings working = service.Current;
            working.sfxVolume = 0.1f;
            service.Preview(working);

            service.Revert();

            Assert.That(notifications, Has.Count.EqualTo(3));
            Assert.That(notifications[2].sfxVolume, Is.EqualTo(GameSettings.DefaultSfxVolume));
            Assert.That(service.Current.HasSameValues(service.Committed), Is.True);
            Assert.That(service.IsPreviewing, Is.False);
        }

        [Test]
        public void Commit_PersistsSettingsAndEndsPreview()
        {
            service.Load();
            GameSettings working = service.Current;
            working.screenShake = false;
            working.masterVolume = 0.3f;

            service.Commit(working);

            GameSettings stored = new SettingsStore(directory.Path).Load();
            Assert.That(stored.HasSameValues(working), Is.True);
            Assert.That(service.IsPreviewing, Is.False);
        }

        [Test]
        public void Preview_WithUnchangedValues_DoesNotNotify()
        {
            service.Load();

            service.Preview(service.Current);
            service.Revert();

            Assert.That(notifications, Has.Count.EqualTo(1));
        }

        [Test]
        public void Preview_ClampsCandidateValues()
        {
            service.Load();
            GameSettings working = service.Current;
            working.masterVolume = 3f;

            service.Preview(working);

            Assert.That(service.Current.masterVolume, Is.EqualTo(1f));
        }

        [Test]
        public void Current_ReturnsCopyThatCannotChangeService()
        {
            service.Load();

            service.Current.quickBoot = true;

            Assert.That(service.Current.quickBoot, Is.False);
        }
    }
}
