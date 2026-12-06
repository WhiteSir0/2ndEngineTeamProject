using NUnit.Framework;
using SSW.Play;

namespace SSW.Tests.Play
{
    public sealed class CodeSyntaxTests
    {
        [Test]
        public void Keywords_AreSplitFromPlainText()
        {
            CodeRun[] runs = CodeSyntax.Split("int hp = 100;");

            Assert.That(runs.Length, Is.EqualTo(2));
            Assert.That(runs[0].Ink, Is.EqualTo(CodeInk.Keyword));
            Assert.That(runs[0].Length, Is.EqualTo(3));
            Assert.That(runs[1].Ink, Is.EqualTo(CodeInk.Plain));
            Assert.That(runs[1].Start, Is.EqualTo(3));
        }

        [Test]
        public void KeywordInsideALongerName_StaysPlain()
        {
            CodeRun[] runs = CodeSyntax.Split("print(format);");

            Assert.That(runs.Length, Is.EqualTo(1));
            Assert.That(runs[0].Ink, Is.EqualTo(CodeInk.Plain));
        }

        [Test]
        public void CommentRunsToTheEndOfTheLine()
        {
            CodeRun[] runs = CodeSyntax.Split("x++; // for int");

            Assert.That(runs[runs.Length - 1].Ink, Is.EqualTo(CodeInk.Comment));
            Assert.That(runs[runs.Length - 1].Start, Is.EqualTo(5));
            Assert.That(runs[runs.Length - 1].Length, Is.EqualTo(10));
        }

        [Test]
        public void QuotedTextIsALiteralEvenWithKeywordsInside()
        {
            CodeRun[] runs = CodeSyntax.Split("Log(\"if new\");");

            Assert.That(runs.Length, Is.EqualTo(3));
            Assert.That(runs[1].Ink, Is.EqualTo(CodeInk.Literal));
            Assert.That(runs[1].Start, Is.EqualTo(4));
            Assert.That(runs[1].Length, Is.EqualTo(8));
        }

        [Test]
        public void RunsCoverTheWholeLine()
        {
            const string line = "for (int i = 0; i < 3; i++)";
            CodeRun[] runs = CodeSyntax.Split(line);

            int covered = 0;
            for (int i = 0; i < runs.Length; i++)
            {
                Assert.That(runs[i].Start, Is.EqualTo(covered));
                covered += runs[i].Length;
            }

            Assert.That(covered, Is.EqualTo(line.Length));
        }
    }
}
