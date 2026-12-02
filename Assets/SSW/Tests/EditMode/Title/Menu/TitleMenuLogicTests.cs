using NUnit.Framework;
using SSW.Core.Save;
using SSW.Core.Scenes;
using SSW.Core.Settings;
using SSW.Title.Menu;
using SSW.Title.Settings;

namespace SSW.Tests.Title.Menu
{
    public sealed class TitleMenuLogicTests
    {
        [Test]
        public void ForNewGame_ChecksInstallBeforeOverwrite()
        {
            Assert.That(TitleRoutes.ForNewGame(false, false), Is.EqualTo(NewGameStep.NotInstalled));
            Assert.That(TitleRoutes.ForNewGame(false, true), Is.EqualTo(NewGameStep.NotInstalled));
            Assert.That(TitleRoutes.ForNewGame(true, true), Is.EqualTo(NewGameStep.ConfirmOverwrite));
            Assert.That(TitleRoutes.ForNewGame(true, false), Is.EqualTo(NewGameStep.Begin));
        }

        [TestCase(true, SceneNames.UserSelect)]
        [TestCase(false, SceneNames.Tutorial)]
        public void ForContinue_LoadedSave_PicksSceneByTutorialProgress(bool tutorialCleared, string expected)
        {
            ContinuePlan plan = TitleRoutes.ForContinue(SaveLoadResult.FromData(new SaveData { tutorialCleared = tutorialCleared }));

            Assert.That(plan.Outcome, Is.EqualTo(ContinueOutcome.Launch));
            Assert.That(plan.SceneName, Is.EqualTo(expected));
        }

        [Test]
        public void ForContinue_CorruptedSave_ReportsCorruptFileName()
        {
            string path = System.IO.Path.Combine("saves", SaveStore.CorruptFileName);

            ContinuePlan plan = TitleRoutes.ForContinue(SaveLoadResult.FromCorruption("broken", path));

            Assert.That(plan.Outcome, Is.EqualTo(ContinueOutcome.Corrupted));
            Assert.That(plan.CorruptFileName, Is.EqualTo(SaveStore.CorruptFileName));
        }

        [Test]
        public void ForContinue_MissingSave_ReportsMissing()
        {
            Assert.That(TitleRoutes.ForContinue(SaveLoadResult.Missing()).Outcome, Is.EqualTo(ContinueOutcome.Missing));
        }

        [Test]
        public void Draft_ApplyEnabledOnlyWhileValuesDifferFromCommitted()
        {
            GameSettings committed = new GameSettings();
            SettingsDraft draft = new SettingsDraft(committed, committed);
            Assert.That(draft.CanApply, Is.False);

            draft.SetVolumeStep(VolumeChannel.Music, 3);
            Assert.That(draft.CanApply, Is.True);

            draft.SetVolumeStep(VolumeChannel.Music, VolumeScale.ToStep(committed.musicVolume));
            Assert.That(draft.CanApply, Is.False);

            draft.SetQuickBoot(true);
            draft.MarkCommitted();
            Assert.That(draft.CanApply, Is.False);
        }

        [Test]
        public void Draft_StartsApplicableWhenCurrentIsAlreadyPreviewing()
        {
            GameSettings current = new GameSettings { crtFilter = false };

            Assert.That(new SettingsDraft(new GameSettings(), current).CanApply, Is.True);
        }

        [Test]
        public void Draft_MuteRemembersLastAudibleMasterVolume()
        {
            SettingsDraft draft = new SettingsDraft(new GameSettings(), new GameSettings());
            draft.SetVolumeStep(VolumeChannel.Master, 6);

            draft.SetMuted(true);
            Assert.That(draft.IsMuted, Is.True);
            Assert.That(draft.VolumeStep(VolumeChannel.Master), Is.EqualTo(0));

            draft.SetMuted(false);
            Assert.That(draft.VolumeStep(VolumeChannel.Master), Is.EqualTo(6));
        }

        [Test]
        public void Draft_UnmuteFromSilentStartRestoresDefaultVolume()
        {
            GameSettings silent = new GameSettings { masterVolume = 0f };
            SettingsDraft draft = new SettingsDraft(silent, silent);

            draft.SetMuted(false);

            Assert.That(draft.CommitSnapshot().masterVolume, Is.EqualTo(GameSettings.DefaultMasterVolume));
        }

        [Test]
        public void Draft_FullscreenWaitsForCommit()
        {
            GameSettings committed = new GameSettings { fullscreen = true };
            SettingsDraft draft = new SettingsDraft(committed, committed);

            draft.SetFullscreen(false);

            Assert.That(draft.PreviewSnapshot().fullscreen, Is.True);
            Assert.That(draft.CommitSnapshot().fullscreen, Is.False);
            Assert.That(draft.CanApply, Is.True);
        }

        [Test]
        public void Draft_ResetToDefaultsRestoresEveryValue()
        {
            GameSettings custom = new GameSettings { masterVolume = 0.2f, crtFilter = false, quickBoot = true };
            SettingsDraft draft = new SettingsDraft(custom, custom);

            draft.ResetToDefaults();

            Assert.That(draft.CommitSnapshot().HasSameValues(new GameSettings()), Is.True);
        }

        [Test]
        public void VolumeScale_RoundTripsStepsAndClamps()
        {
            Assert.That(VolumeScale.ToVolume(8), Is.EqualTo(GameSettings.DefaultMasterVolume));
            Assert.That(VolumeScale.ToStep(0.7f), Is.EqualTo(7));
            Assert.That(VolumeScale.ToStep(2f), Is.EqualTo(VolumeScale.Steps));
            Assert.That(VolumeScale.ToVolume(-3), Is.EqualTo(0f));
        }

        [TestCase(147)]
        [TestCase(20)]
        [TestCase(5)]
        public void FitSliderWidth_KeepsTravelOnWholeTicks(int space)
        {
            int width = VolumeRowLayout.FitSliderWidth(space, VolumeScale.Steps);
            int travel = width - VolumeRowLayout.SliderThumbWidth;

            Assert.That(travel % VolumeScale.Steps, Is.EqualTo(0));
            Assert.That(travel, Is.GreaterThanOrEqualTo(0));
        }
    }
}
