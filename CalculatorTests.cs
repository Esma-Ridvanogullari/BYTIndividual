using NUnit.Framework;
using System;

namespace CalculatorApp.Tests
{
    [TestFixture]
    public class CalculatorTests
    {
        [TestCase(5, 3, Operation.Add, 8)]
        [TestCase(-5, 3, Operation.Add, -2)]
        [TestCase(0, 0, Operation.Add, 0)]
        public void Add_Works_Correctly(double a, double b, Operation op, double expected)
        {
            var calc = new Calculator(a, b, op);
            double result=calc.Compute();
            Assert.That(result, Is.EqualTo(expected).Within(1e-9));
        }

        [TestCase(10, 3, Operation.Subtract, 7)]
        [TestCase(3, 10, Operation.Subtract, -7)]
        [TestCase(-4, -6, Operation.Subtract, 2)]
        public void Subtract_Works_Correctly(double a,double b,Operation op,double expected)
        {
            var calc=new Calculator(a, b, op);
            double result = calc.Compute();
            Assert.That(result, Is.EqualTo(expected).Within(1e-9));
        }

        [TestCase(2, 3, Operation.Multiply, 6)]
        [TestCase(-2, 3, Operation.Multiply, -6)]
        [TestCase(0, 99, Operation.Multiply, 0)]
        public void Multiply_Works_Correctly(double a, double b, Operation op, double expected)
        {
            var calc = new Calculator(a, b, op);
            double result = calc.Compute();
            Assert.That(result, Is.EqualTo(expected).Within(1e-9));
        }

        [TestCase(10, 5, Operation.Divide, 2)]
        [TestCase(-10, 5, Operation.Divide, -2)]
        [TestCase(7.5, 2.5, Operation.Divide, 3)]
        public void Divide_Works_Correctly(double a, double b, Operation op, double expected)
        {
            var calc = new Calculator(a, b, op);
            double result = calc.Compute();
            Assert.That(result, Is.EqualTo(expected).Within(1e-9));
        }
        [Test]
        public void Divide_ByZero_Throws_Exception()
        {
            var calc = new Calculator(10, 0, Operation.Divide);
            Assert.That(() => calc.Compute(), Throws.TypeOf<DivideByZeroException>());
        }
        [Test]
        public void Unsupported_Operation_Throws_Exception()
        {
            var calc=new Calculator(1, 1, (Operation)999);
            Assert.That(() => calc.Compute(), Throws.TypeOf<NotSupportedException>());
        }
    }
}
