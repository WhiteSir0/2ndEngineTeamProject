using NUnit.Framework;
using SSW.Core.Settings;
using UnityEngine;

namespace SSW.Tests.Core
{
    public sealed class WindowedResolutionTests
    {
        [TestCase(1920, 1040, 1280, 720)]
        [TestCase(2560, 1400, 1920, 1080)]
        [TestCase(3840, 2100, 3200, 1800)]
        [TestCase(1366, 728, 640, 360)]
        [TestCase(600, 300, 640, 360)]
        public void Fit_ChoosesLargestIntegerScaleThatFits(int availableWidth, int availableHeight, int expectedWidth, int expectedHeight)
        {
            Vector2Int size = WindowedResolution.Fit(availableWidth, availableHeight);

            Assert.That(size, Is.EqualTo(new Vector2Int(expectedWidth, expectedHeight)));
        }
    }
}
