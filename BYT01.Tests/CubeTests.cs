using System;
using NUnit.Framework;
using Tut2_s20123; 

namespace BYT01.Tests
{
    [TestFixture]
    public class CubeTests
    {
        [Test]
        public void Cube_Area_IsCalculatedCorrectly()
        {
            
            var cube = new Cube(4); 
            double result = cube.CalculateArea();
            Assert.That(result, Is.EqualTo(96.0).Within(0.01));
        }

        [Test]
        public void Cube_Volume_IsCalculatedCorrectly()
        {
            var cube = new Cube(4);
            double result = cube.CalculateVolume();
            Assert.That(result, Is.EqualTo(64.0).Within(0.01));
        }

        [Test]
        public void Cube_WithNegativeSide_ThrowsException()
        {
            Assert.That(() => new Cube(-4), Throws.TypeOf<ArgumentException>());
        }
    }
}