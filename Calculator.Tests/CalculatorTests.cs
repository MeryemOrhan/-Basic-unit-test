using NUnit.Framework;
using Calculator;
using System;

namespace Calculator.Tests
{
    [TestFixture]
    public class CalculatorTests
    {
        [Test]
        public void Addition_Works_Correctly()
        {
            var calc = new Calculator(10, 5, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(15));
        }

        [Test]
        public void Subtraction_Works_Correctly()
        {
            var calc = new Calculator(10, 5, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(5));
        }

        [Test]
        public void Multiplication_Works_Correctly()
        {
            var calc = new Calculator(4, 3, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(12));
        }

        [Test]
        public void Division_Works_Correctly()
        {
            var calc = new Calculator(20, 4, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(5));
        }

        [Test]
        public void Division_ByZero_ThrowsException()
        {
            var calc = new Calculator(10, 0, '/');
            Assert.That(() => calc.Calculate(), Throws.TypeOf<DivideByZeroException>());
        }

        [Test]
        public void InvalidOperation_ThrowsException()
        {
            var calc = new Calculator(10, 2, '%');
            Assert.That(() => calc.Calculate(), Throws.TypeOf<InvalidOperationException>());
        }
    }
}