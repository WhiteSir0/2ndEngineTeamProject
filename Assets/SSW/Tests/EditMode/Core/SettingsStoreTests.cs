using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SSW.Core.Settings;
using UnityEngine;
using UnityEngine.TestTools;

namespace SSW.Tests.Core
{
    public sealed class SettingsStoreTests
    {
        private TemporaryDirectory directory;
        private SettingsStore store;

        [SetUp]
        public void SetUp()
        {
            directory = new TemporaryDirectory();
            store = new SettingsStore(directory.Path);
        }

        [TearDown]
        public void TearDown()
        {
            directory.Dispose();
        }

        [Test]
        public void Load_WithoutFile_ReturnsDefaults()
        {
            GameSettings loaded = store.Load();

            Assert.That(loaded.HasSameValues(new GameSettings()), Is.True);
            Assert.That(loaded.masterVolume, Is.EqualTo(0.8f));
            Assert.That(loaded.musicVolume, Is.EqualTo(0.7f));
            Assert.That(loaded.sfxVolume, Is.EqualTo(0.8f));
            Assert.That(loaded.fullscreen, Is.True);
            Assert.That(loaded.crtFilter, Is.True);
            Assert.That(loaded.screenShake, Is.True);
            Assert.That(loaded.quickBoot, Is.False);
        }

        [Test]
        public void SaveThenLoad_RoundTripsEveryValue()
        {
            var settings = new GameSettings
            {
                masterVolume = 0.25f,
                musicVolume = 0f,
                sfxVolume = 1f,
                fullscreen = false,
                crtFilter = false,
                screenShake = false,
                quickBoot = true
            };

            store.Save(settings);
            GameSettings loaded = new SettingsStore(directory.Path).Load();

            Assert.That(loaded.HasSameValues(settings), Is.True);
        }

        [Test]
        public void Save_OverExistingFile_ReplacesItWithoutLeavingTemporaryFile()
        {
            store.Save(new GameSettings { masterVolume = 0.1f });
            store.Save(new GameSettings { masterVolume = 0.9f });

            Assert.That(store.Load().masterVolume, Is.EqualTo(0.9f));
            Assert.That(Directory.GetFiles(directory.Path), Has.Length.EqualTo(1));
        }

        [Test]
        public void Load_WithCorruptFile_ReturnsDefaultsAndReportsError()
        {
            File.WriteAllText(store.FilePath, "{ this is not json");
            LogAssert.Expect(LogType.Error, new Regex("could not be read"));

            GameSettings loaded = store.Load();

            Assert.That(loaded.HasSameValues(new GameSettings()), Is.True);
        }

        [Test]
        public void Load_WithEmptyFile_ReturnsDefaultsAndReportsError()
        {
            File.WriteAllText(store.FilePath, "   ");
            LogAssert.Expect(LogType.Error, new Regex("could not be read"));

            GameSettings loaded = store.Load();

            Assert.That(loaded.HasSameValues(new GameSettings()), Is.True);
        }

        [Test]
        public void Load_WithPartialFile_KeepsDefaultsForMissingFields()
        {
            File.WriteAllText(store.FilePath, "{\"masterVolume\":0.3,\"quickBoot\":true}");

            GameSettings loaded = store.Load();

            Assert.That(loaded.masterVolume, Is.EqualTo(0.3f).Within(1e-6f));
            Assert.That(loaded.quickBoot, Is.True);
            Assert.That(loaded.musicVolume, Is.EqualTo(GameSettings.DefaultMusicVolume));
            Assert.That(loaded.crtFilter, Is.True);
        }

        [Test]
        public void Load_WithOutOfRangeVolumes_ClampsThem()
        {
            File.WriteAllText(store.FilePath, "{\"masterVolume\":4.5,\"musicVolume\":-2,\"sfxVolume\":0.5}");

            GameSettings loaded = store.Load();

            Assert.That(loaded.masterVolume, Is.EqualTo(1f));
            Assert.That(loaded.musicVolume, Is.EqualTo(0f));
            Assert.That(loaded.sfxVolume, Is.EqualTo(0.5f));
        }

        [Test]
        public void Clone_ProducesIndependentCopy()
        {
            var original = new GameSettings();
            GameSettings copy = original.Clone();

            copy.masterVolume = 0.1f;
            copy.quickBoot = true;

            Assert.That(original.masterVolume, Is.EqualTo(GameSettings.DefaultMasterVolume));
            Assert.That(original.quickBoot, Is.False);
        }
    }
}
