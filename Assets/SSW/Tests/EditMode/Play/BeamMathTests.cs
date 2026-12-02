using NUnit.Framework;
using SSW.Play;
using UnityEngine;

namespace SSW.Tests.Play
{
    public sealed class BeamMathTests
    {
        private static readonly Rect Box = new Rect(100f, 100f, 12f, 16f);

        [Test]
        public void Segment_ThroughTheBoxHits()
        {
            Assert.That(BeamMath.SegmentHitsRect(new Vector2(0f, 108f), new Vector2(300f, 108f), Box, 0f), Is.True);
            Assert.That(BeamMath.SegmentHitsRect(new Vector2(0f, 0f), new Vector2(212f, 216f), Box, 0f), Is.True);
        }

        [Test]
        public void Segment_PassingAboveMisses()
        {
            Assert.That(BeamMath.SegmentHitsRect(new Vector2(0f, 90f), new Vector2(300f, 90f), Box, 0f), Is.False);
        }

        [Test]
        public void Segment_EndingShortMisses()
        {
            Assert.That(BeamMath.SegmentHitsRect(new Vector2(0f, 108f), new Vector2(80f, 108f), Box, 0f), Is.False);
        }

        [Test]
        public void Thickness_WidensTheBeam()
        {
            Assert.That(BeamMath.SegmentHitsRect(new Vector2(0f, 97f), new Vector2(300f, 97f), Box, 2f), Is.False);
            Assert.That(BeamMath.SegmentHitsRect(new Vector2(0f, 97f), new Vector2(300f, 97f), Box, 4f), Is.True);
        }

        [Test]
        public void Rotate_TurnsNoFasterThanTheLimit()
        {
            Vector2 turned = BeamMath.Rotate(Vector2.right, Vector2.up, 30f);

            Assert.That(Mathf.Atan2(turned.y, turned.x) * Mathf.Rad2Deg, Is.EqualTo(30f).Within(0.01f));
            Assert.That(BeamMath.Rotate(Vector2.right, new Vector2(1f, 0.1f), 30f).normalized.y, Is.EqualTo(new Vector2(1f, 0.1f).normalized.y).Within(0.001f));
        }
    }
}
