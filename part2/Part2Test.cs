namespace part2;

public class Part2Test
{
    public class Tests
    {
        [Test]
        public void TestAddition()
        {
            var calc = new Calculator(2, 3, "+");
            Assert.That(calc.Calculate(), Is.EqualTo(5));
        }

        [Test]
        public void TestSubtraction()
        {
            var calc = new Calculator(10, 4, "-");
            Assert.That(calc.Calculate(), Is.EqualTo(6));
        }

        [Test]
        public void TestMultiplication()
        {
            var calc = new Calculator(3, 5, "*");
            Assert.That(calc.Calculate(), Is.EqualTo(15));
        }

        [Test]
        public void TestDivision()
        {
            var calc = new Calculator(10, 2, "/");
            Assert.That(calc.Calculate(), Is.EqualTo(5));
        }

        [Test]
        public void TestDivisionByZero()
        {
            var calc = new Calculator(10, 0, "/");
            Assert.That(() => calc.Calculate(), Throws.TypeOf<DivideByZeroException>());
        }

        [Test]
        public void TestNegativeNumber()
        {
            var calc = new Calculator(-10, 5, "+");
            Assert.That(calc.Calculate(), Is.EqualTo(-5));
        }

        [Test]
        public void TestIllegalOperation()
        {
            var calc = new Calculator(10, 2, "^");
            Assert.That(() => calc.Calculate(), Throws.TypeOf<FormatException>());
        }
    }
}