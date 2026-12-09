using NUnit.Framework;
using SSW.PixelUI;

namespace SSW.Tests.PixelUI
{
    public sealed class MenuNavigationTests
    {
        private static MenuNavigation StartMenu()
        {
            return new MenuNavigation(new[]
            {
                new MenuEntryState(false, true, 'N', false),
                new MenuEntryState(false, false, 'C', false),
                new MenuEntryState(false, true, 'S', true),
                new MenuEntryState(false, true, 'D', false),
                new MenuEntryState(true, false, '\0', false),
                new MenuEntryState(false, true, 'U', false)
            });
        }

        [Test]
        public void MoveNextFromNothingHighlightsFirstEntry()
        {
            MenuNavigation navigation = StartMenu();

            Assert.That(navigation.MoveNext(), Is.EqualTo(0));
        }

        [Test]
        public void MovePreviousFromNothingHighlightsLastEntry()
        {
            MenuNavigation navigation = StartMenu();

            Assert.That(navigation.MovePrevious(), Is.EqualTo(5));
        }

        [Test]
        public void NavigationSkipsSeparatorsAndWraps()
        {
            MenuNavigation navigation = StartMenu();
            navigation.Highlight(3);

            Assert.That(navigation.MoveNext(), Is.EqualTo(5));
            Assert.That(navigation.MoveNext(), Is.EqualTo(0));
            Assert.That(navigation.MovePrevious(), Is.EqualTo(5));
            Assert.That(navigation.MovePrevious(), Is.EqualTo(3));
        }

        [Test]
        public void DisabledEntriesCanStillBeHighlighted()
        {
            MenuNavigation navigation = StartMenu();
            navigation.Highlight(0);

            Assert.That(navigation.MoveNext(), Is.EqualTo(1));
        }

        [Test]
        public void SeparatorCannotBeHighlightedDirectly()
        {
            MenuNavigation navigation = StartMenu();
            navigation.Highlight(4);

            Assert.That(navigation.Highlighted, Is.EqualTo(-1));
        }

        [Test]
        public void UniqueMnemonicHighlightsAndActivates()
        {
            MenuNavigation navigation = StartMenu();

            MenuMnemonicResult result = navigation.FindMnemonic('s');

            Assert.That(result.Found, Is.True);
            Assert.That(result.Index, Is.EqualTo(2));
            Assert.That(result.Activate, Is.True);
            Assert.That(navigation.Highlighted, Is.EqualTo(2));
        }

        [Test]
        public void SharedMnemonicCyclesWithoutActivating()
        {
            MenuNavigation navigation = new MenuNavigation(new[]
            {
                new MenuEntryState(false, true, 'A', false),
                new MenuEntryState(false, true, 'B', false),
                new MenuEntryState(false, true, 'A', false)
            });

            MenuMnemonicResult first = navigation.FindMnemonic('A');
            MenuMnemonicResult second = navigation.FindMnemonic('A');
            MenuMnemonicResult third = navigation.FindMnemonic('A');

            Assert.That(first.Index, Is.EqualTo(0));
            Assert.That(second.Index, Is.EqualTo(2));
            Assert.That(third.Index, Is.EqualTo(0));
            Assert.That(first.Activate || second.Activate || third.Activate, Is.False);
        }

        [Test]
        public void UnknownMnemonicKeepsHighlight()
        {
            MenuNavigation navigation = StartMenu();
            navigation.Highlight(3);

            MenuMnemonicResult result = navigation.FindMnemonic('Z');

            Assert.That(result.Found, Is.False);
            Assert.That(navigation.Highlighted, Is.EqualTo(3));
        }
    }
}
