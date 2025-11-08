using System;
using NUnit.Framework;
using Tut2_s20123; 

namespace BYT01.Tests
{
    [TestFixture]
    public class SphereTests
    {
        [Test]
        public void Sphere_Volume_IsCalculatedCorrectly()
        {
            var sphere = new Sphere(5);
            double result = sphere.CalculateVolume();
            Assert.That(result, Is.EqualTo(523.60).Within(0.01));
        }

        [Test]
        public void Sphere_Area_IsCalculatedCorrectly()
        {
            var sphere = new Sphere(5);
            double result = sphere.CalculateArea();
            Assert.That(result, Is.EqualTo(314.16).Within(0.01));
        }

        [Test]
        public void Sphere_WithNegativeRadius_ThrowsException()
        {
            Assert.That(() => new Sphere(-5), Throws.TypeOf<ArgumentException>());
        }
    }
}