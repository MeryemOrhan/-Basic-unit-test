using System;
using NUnit.Framework;
using Tut2_s20123;

namespace BYT01.Tests
{
    [TestFixture]
    public class CylinderTests
    {
        [Test]
        public void Cylinder_Area_IsCalculatedCorrectly()
        {
            var cylinder = new Cylinder(3, 7);
            double result = cylinder.CalculateArea();
            Assert.That(result, Is.EqualTo(188.50).Within(0.01));
        }

        [Test]
        public void Cylinder_Volume_IsCalculatedCorrectly()
        {
            var cylinder = new Cylinder(3, 7);
            double result = cylinder.CalculateVolume();
            Assert.That(result, Is.EqualTo(197.92).Within(0.01));
        }

        [Test]
        public void Cylinder_WithNegativeRadius_ThrowsException()
        {
            Assert.That(() => new Cylinder(-3, 7), 
                       Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void Cylinder_WithNegativeHeight_ThrowsException()
        {
            Assert.That(() => new Cylinder(3, -7), 
                       Throws.TypeOf<ArgumentException>());
        }
    }
}