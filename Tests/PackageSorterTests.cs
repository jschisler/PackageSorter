using NUnit.Framework;
using System;

namespace GitHubPackageSorter.Tests
{
    public class PackageSorterTests
    {
        [Test]
        public void StandardPackage_ReturnsStandard()
        {
            var result = PackageSorter.Sort(50, 50, 50, 10);
            Assert.AreEqual(PackageCategory.STANDARD, result);
        }

        [Test]
        public void BulkyByDimension_ReturnsSpecial()
        {
            var result = PackageSorter.Sort(150, 50, 50, 10);
            Assert.AreEqual(PackageCategory.SPECIAL, result);
        }

        [Test]
        public void BulkyByVolume_ReturnsSpecial()
        {
            var result = PackageSorter.Sort(100, 100, 100, 10);
            Assert.AreEqual(PackageCategory.SPECIAL, result);
        }

        [Test]
        public void HeavyPackage_ReturnsSpecial()
        {
            var result = PackageSorter.Sort(50, 50, 50, 20);
            Assert.AreEqual(PackageCategory.SPECIAL, result);
        }

        [Test]
        public void BothBulkyAndHeavy_ReturnsRejected()
        {
            var result = PackageSorter.Sort(200, 200, 200, 25);
            Assert.AreEqual(PackageCategory.REJECTED, result);
        }

        [Test]
        public void NegativeMass_Throws()
        {
            Assert.Throws<ArgumentException>(() => PackageSorter.Sort(10, 10, 10, -1));
        }

        [Test]
        public void ZeroDimension_Throws()
        {
            Assert.Throws<ArgumentException>(() => PackageSorter.Sort(0, 10, 10, 10));
        }
    }
}