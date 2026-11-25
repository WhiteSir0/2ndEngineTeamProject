using NUnit.Framework;
using SSW.PixelUI;

namespace SSW.Tests.PixelUI
{
    public sealed class MnemonicTests
    {
        [Test]
        public void ParsesKoreanLabelWithMnemonicInParentheses()
        {
            MnemonicText text = Mnemonic.Parse("새로 시작(&N)");

            Assert.That(text.Plain, Is.EqualTo("새로 시작(N)"));
            Assert.That(text.Key, Is.EqualTo('N'));
            Assert.That(text.Index, Is.EqualTo(6));
            Assert.That(text.HasKey, Is.True);
        }

        [Test]
        public void LowercaseMnemonicIsNormalizedToUppercase()
        {
            MnemonicText text = Mnemonic.Parse("&exit");

            Assert.That(text.Plain, Is.EqualTo("exit"));
            Assert.That(text.Key, Is.EqualTo('E'));
            Assert.That(text.Index, Is.EqualTo(0));
        }

        [Test]
        public void DoubleAmpersandIsLiteral()
        {
            MnemonicText text = Mnemonic.Parse("A && B");

            Assert.That(text.Plain, Is.EqualTo("A & B"));
            Assert.That(text.HasKey, Is.False);
        }

        [Test]
        public void TrailingAmpersandIsKeptAsText()
        {
            MnemonicText text = Mnemonic.Parse("Save&");

            Assert.That(text.Plain, Is.EqualTo("Save&"));
            Assert.That(text.HasKey, Is.False);
        }

        [Test]
        public void FirstMarkerWins()
        {
            MnemonicText text = Mnemonic.Parse("&A&B");

            Assert.That(text.Plain, Is.EqualTo("AB"));
            Assert.That(text.Key, Is.EqualTo('A'));
        }

        [Test]
        public void LiteralKeepsAmpersands()
        {
            MnemonicText text = Mnemonic.Parse("&Q");
            MnemonicText literal = Mnemonic.Literal("&Q");

            Assert.That(text.Plain, Is.EqualTo("Q"));
            Assert.That(literal.Plain, Is.EqualTo("&Q"));
            Assert.That(literal.HasKey, Is.False);
        }

        [Test]
        public void MatchesIgnoresCaseAndEmptyMnemonic()
        {
            Assert.That(Mnemonic.Matches('N', 'n'), Is.True);
            Assert.That(Mnemonic.Matches('N', 'M'), Is.False);
            Assert.That(Mnemonic.Matches('\0', '\0'), Is.False);
        }
    }
}
