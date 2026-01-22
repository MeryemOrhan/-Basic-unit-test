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
        [Test]
        public void Cube_Area_IsAlways_Positive_ForValidSide()
        {
            var cube = new Cube(0.1);
            Assert.That(cube.CalculateArea(), Is.GreaterThan(0));
        }

        [Test]
        public void Cube_Volume_Grows_When_Side_Grows()
        {
            var smallCube = new Cube(2);
            var bigCube = new Cube(3);

            Assert.That(bigCube.CalculateVolume(), Is.GreaterThan(smallCube.CalculateVolume()));
        }

        [Test]
        public void Cube_Implements_IShape_Interface()
        {
            IShape cube = new Cube(5);
            Assert.That(cube.CalculateVolume(), Is.EqualTo(125));
        }
    }
}
