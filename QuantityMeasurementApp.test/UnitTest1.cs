using NUnit.Framework;
using QuantityMeasurementApp.Model;

namespace QuantityMeasurementApp.Tests
{
    [TestFixture]
    public class QuantityMeasurementAppTest
    {
        // 1.0 ft == 1.0 ft
        [Test]
        public void testEquality_SameValue()
        {
            Feet f1 = new Feet(1.0);
            Feet f2 = new Feet(1.0);

            Assert.That(f1,Is.EqualTo(f2));
        }

        // 1.0 ft != 2.0 ft
        [Test]
        public void testEquality_DifferentValue()
        {
            Feet f1 = new Feet(1.0);
            Feet f2 = new Feet(2.0);

            Assert.That(f1,Is.Not.EqualTo(f2));
        }

        // Value compared with null
        [Test]
        public void testEquality_NullComparison()
        {
            Feet f1 = new Feet(1.0);

            Assert.That(f1,Is.Not.EqualTo(null));
        }

        // Value compared with non-numeric object
        [Test]
        public void testEquality_NonNumericInput()
        {
            Feet f1 = new Feet(1.0);
            object other = "1.0 ft";

            Assert.That(f1,Is.Not.EqualTo(other));
        }

        // Object compared with itself
        [Test]
        public void testEquality_SameReference()
        {
            Feet f1 = new Feet(1.0);

            Assert.That(f1,Is.EqualTo(f1));
        }
    }
}