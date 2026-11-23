using System;
using System.Collections.Generic;
using NUnit.Framework;
using SSW.Shell;
using UnityEngine;

namespace SSW.Tests.Shell
{
    public sealed class ShellLogicTests
    {
        private static readonly IconGrid Grid = new IconGrid(new Vector2Int(2, 6), new Vector2Int(72, 54), 4, 6);

        [Test]
        public void Fit_UsesWholeCellsInsideWorkArea()
        {
            IconGrid grid = IconGrid.Fit(new Vector2Int(2, 6), new Vector2Int(72, 54), new RectInt(0, 0, 640, 332));

            Assert.That(grid.Columns, Is.EqualTo(8));
            Assert.That(grid.Rows, Is.EqualTo(6));
        }

        [Test]
        public void SlotOfIndex_FillsColumnsTopToBottom()
        {
            Assert.That(Grid.SlotOfIndex(0), Is.EqualTo(new Vector2Int(0, 0)));
            Assert.That(Grid.SlotOfIndex(5), Is.EqualTo(new Vector2Int(0, 5)));
            Assert.That(Grid.SlotOfIndex(6), Is.EqualTo(new Vector2Int(1, 0)));
        }

        [Test]
        public void SlotNearest_RoundsAndClampsToGrid()
        {
            Assert.That(Grid.SlotNearest(new Vector2Int(2 + 72 + 30, 6 + 20)), Is.EqualTo(new Vector2Int(1, 0)));
            Assert.That(Grid.SlotNearest(new Vector2Int(2 + 72 + 40, 6 + 30)), Is.EqualTo(new Vector2Int(2, 1)));
            Assert.That(Grid.SlotNearest(new Vector2Int(-500, 9000)), Is.EqualTo(new Vector2Int(0, 5)));
        }

        [Test]
        public void FreeSlotNear_KeepsWantedSlotWhenFree()
        {
            Assert.That(Grid.FreeSlotNear(new Vector2Int(2, 3), _ => false), Is.EqualTo(new Vector2Int(2, 3)));
        }

        [Test]
        public void FreeSlotNear_PicksClosestFreeSlotWhenTaken()
        {
            HashSet<Vector2Int> taken = new HashSet<Vector2Int> { new Vector2Int(1, 1) };

            Vector2Int slot = Grid.FreeSlotNear(new Vector2Int(1, 1), taken.Contains);

            Assert.That(slot, Is.EqualTo(new Vector2Int(0, 1)));
        }

        [Test]
        public void FreeSlotNear_StaysInsideGrid()
        {
            HashSet<Vector2Int> taken = new HashSet<Vector2Int> { new Vector2Int(0, 0) };

            Vector2Int slot = Grid.FreeSlotNear(new Vector2Int(0, 0), taken.Contains);

            Assert.That(Grid.Contains(slot), Is.True);
            Assert.That(slot, Is.Not.EqualTo(new Vector2Int(0, 0)));
        }

        [Test]
        public void Neighbor_MovesAlongDirectionPreferringSameLine()
        {
            Vector2Int[] slots = { new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(1, 2), new Vector2Int(2, 0) };

            Assert.That(IconGrid.Neighbor(slots, 1, Vector2Int.up), Is.EqualTo(2));
            Assert.That(IconGrid.Neighbor(slots, 1, Vector2Int.down), Is.EqualTo(0));
            Assert.That(IconGrid.Neighbor(slots, 2, Vector2Int.right), Is.EqualTo(3));
            Assert.That(IconGrid.Neighbor(slots, 0, Vector2Int.right), Is.EqualTo(4));
            Assert.That(IconGrid.Neighbor(slots, 0, Vector2Int.left), Is.EqualTo(0));
        }

        [TestCase(500, 0, 0)]
        [TestCase(500, 1, TaskButtonLayout.MaxWidth)]
        [TestCase(300, 3, 98)]
        [TestCase(10, 5, 1)]
        public void ButtonWidth_SharesSpaceUpToMaximum(int available, int count, int expected)
        {
            Assert.That(TaskButtonLayout.ButtonWidth(available, count), Is.EqualTo(expected));
        }

        [Test]
        public void Ellipsize_ShortensUntilItFits()
        {
            Func<string, int> measure = text => text.Length * 6;

            Assert.That(TaskButtonLayout.Ellipsize("메모장", 60, measure), Is.EqualTo("메모장"));
            Assert.That(TaskButtonLayout.Ellipsize("읽어보세요.txt - 메모장", 60, measure), Is.EqualTo("읽어보세요.t..."));
            Assert.That(TaskButtonLayout.Ellipsize("내 컴퓨터", 12, measure), Is.EqualTo("..."));
        }

        [Test]
        public void CaptionWrap_SplitsLongLabelAtBalancedSpace()
        {
            Func<string, int> measure = text => text.Length * 6;

            Assert.That(CaptionLayout.Wrap("내 컴퓨터", 68, measure), Is.EqualTo("내 컴퓨터"));
            Assert.That(CaptionLayout.Wrap("3½ 플로피 디스크 (A:)", 68, measure), Is.EqualTo("3½ 플로피\n디스크 (A:)"));
            Assert.That(CaptionLayout.Wrap("과제_최종_진짜최종.txt", 68, measure), Is.EqualTo("과제_최종_진짜최종.txt"));
        }

        [Test]
        public void ClockText_UsesKoreanTwelveHourFormat()
        {
            Assert.That(ShellClockText.Time(new DateTime(2026, 11, 24, 0, 5, 0)), Is.EqualTo("오전 12:05"));
            Assert.That(ShellClockText.Time(new DateTime(2026, 11, 24, 12, 0, 0)), Is.EqualTo("오후 12:00"));
            Assert.That(ShellClockText.Time(new DateTime(2026, 11, 24, 23, 27, 0)), Is.EqualTo("오후 11:27"));
            Assert.That(ShellClockText.Date(new DateTime(2026, 11, 24)), Is.EqualTo("2026년 11월 24일 화요일"));
        }
    }
}
