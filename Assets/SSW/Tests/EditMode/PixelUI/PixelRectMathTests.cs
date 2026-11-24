using NUnit.Framework;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Tests.PixelUI
{
    public sealed class PixelRectMathTests
    {
        private static readonly RectInt Desktop = new RectInt(0, 0, 640, 332);

        [Test]
        public void ClampKeepsRectThatAlreadyFits()
        {
            RectInt rect = new RectInt(100, 50, 200, 120);

            Assert.That(PixelRectMath.ClampInside(rect, Desktop), Is.EqualTo(rect));
        }

        [Test]
        public void ClampPullsRectBackFromRightAndBottom()
        {
            RectInt clamped = PixelRectMath.ClampInside(new RectInt(600, 300, 200, 120), Desktop);

            Assert.That(clamped, Is.EqualTo(new RectInt(440, 212, 200, 120)));
        }

        [Test]
        public void ClampPushesRectAwayFromNegativeOrigin()
        {
            RectInt clamped = PixelRectMath.ClampInside(new RectInt(-30, -5, 100, 50), Desktop);

            Assert.That(clamped.position, Is.EqualTo(Vector2Int.zero));
        }

        [Test]
        public void OversizedRectAlignsToTopLeftOfBounds()
        {
            RectInt clamped = PixelRectMath.ClampInside(new RectInt(50, 50, 800, 400), Desktop);

            Assert.That(clamped.position, Is.EqualTo(Vector2Int.zero));
            Assert.That(clamped.size, Is.EqualTo(new Vector2Int(800, 400)));
        }

        [Test]
        public void TitleClampLetsWindowHangBelowButKeepsTitleVisible()
        {
            RectInt dragged = PixelRectMath.ClampTitleInside(new RectInt(100, 300, 200, 120), Desktop, 22);
            RectInt tooLow = PixelRectMath.ClampTitleInside(new RectInt(-40, 400, 200, 120), Desktop, 22);

            Assert.That(dragged, Is.EqualTo(new RectInt(100, 300, 200, 120)));
            Assert.That(tooLow.position, Is.EqualTo(new Vector2Int(0, 310)));
        }

        [Test]
        public void CenterInUsesFloorForOddRemainders()
        {
            Assert.That(PixelRectMath.CenterIn(new Vector2Int(101, 50), new RectInt(0, 0, 640, 332)), Is.EqualTo(new Vector2Int(269, 141)));
        }

        [Test]
        public void LerpRoundsToWholePixels()
        {
            RectInt from = new RectInt(0, 0, 10, 10);
            RectInt to = new RectInt(11, 21, 31, 41);

            Assert.That(PixelRectMath.Lerp(from, to, 0.5f), Is.EqualTo(new RectInt(6, 10, 20, 26)));
            Assert.That(PixelRectMath.Lerp(from, to, 1f), Is.EqualTo(to));
        }

        [Test]
        public void ContextMenuFlipsLeftAndUpNearBottomRightCorner()
        {
            PopupPlacement placement = PixelRectMath.PlaceAtPoint(new Vector2Int(600, 320), new Vector2Int(100, 80), Desktop);

            Assert.That(placement.TopLeft, Is.EqualTo(new Vector2Int(500, 240)));
            Assert.That(placement.Direction, Is.EqualTo(PopupDirection.Up));
        }

        [Test]
        public void ContextMenuOpensDownRightWhenSpaceAllows()
        {
            PopupPlacement placement = PixelRectMath.PlaceAtPoint(new Vector2Int(10, 10), new Vector2Int(100, 80), Desktop);

            Assert.That(placement.TopLeft, Is.EqualTo(new Vector2Int(10, 10)));
            Assert.That(placement.Direction, Is.EqualTo(PopupDirection.Down));
        }

        [Test]
        public void StartMenuOpensAboveAnchor()
        {
            RectInt startButton = new RectInt(2, 334, 54, 22);
            PopupPlacement placement = PixelRectMath.PlaceAbove(startButton, new Vector2Int(160, 200), new RectInt(0, 0, 640, 360));

            Assert.That(placement.TopLeft, Is.EqualTo(new Vector2Int(2, 134)));
            Assert.That(placement.Direction, Is.EqualTo(PopupDirection.Up));
        }

        [Test]
        public void SubmenuOpensRightWithOverlap()
        {
            RectInt item = new RectInt(10, 40, 120, 18);
            PopupPlacement placement = PixelRectMath.PlaceBeside(item, new Vector2Int(100, 60), Desktop);

            Assert.That(placement.TopLeft, Is.EqualTo(new Vector2Int(130 - PixelRectMath.SubmenuOverlap, 40 - PixelRectMath.SubmenuOverlap)));
            Assert.That(placement.Direction, Is.EqualTo(PopupDirection.Right));
        }

        [Test]
        public void SubmenuFlipsLeftWhenRightEdgeIsTooClose()
        {
            RectInt item = new RectInt(500, 40, 120, 18);
            PopupPlacement placement = PixelRectMath.PlaceBeside(item, new Vector2Int(100, 60), Desktop);

            Assert.That(placement.TopLeft.x, Is.EqualTo(500 + PixelRectMath.SubmenuOverlap - 100));
            Assert.That(placement.Direction, Is.EqualTo(PopupDirection.Left));
        }
    }
}
