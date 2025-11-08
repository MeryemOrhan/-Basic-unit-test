using System;
using NUnit.Framework;
using Tut2_s20123;  

namespace BYT01.Tests
{
    [TestFixture]
    public class RectangleTests
    {
        [Test]
        public void Rectangle_Area_IsCalculatedCorrectly()
        {
            var rectangle = new Rectangle(5, 10);
            double result = rectangle.CalculateArea();
            Assert.That(result, Is.EqualTo(50.0).Within(0.01));
        }

        [Test]
        public void Rectangle_WithZeroHeight_AreaIsZero()
        {
            var rectangle = new Rectangle(5, 0);
            double result = rectangle.CalculateArea();
            Assert.That(result, Is.EqualTo(0.0).Within(0.01));
        }

        [Test]
        public void Rectangle_WithNegativeWidth_ThrowsException()
        {
            Assert.That(() => new Rectangle(-5, 10), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void Rectangle_WithNegativeHeight_ThrowsException()
        {
            Assert.That(() => new Rectangle(5, -10), Throws.TypeOf<ArgumentException>());
        }
    }
}