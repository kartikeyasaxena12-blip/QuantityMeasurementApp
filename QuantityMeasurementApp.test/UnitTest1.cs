using NUnit.Framework;
using QuantityMeasurementApp.Model;

namespace QuantityMeasurementApp.Tests
{
    [TestFixture]
    public class QuantityMeasurementAppTest
    {
        // ---------- FEET TEST CASES ----------

        // 1.0 ft == 1.0 ft
        [Test]
        public void testFeetEquality_SameValue()
        {
            Feet f1 = new Feet(1.0);
            Feet f2 = new Feet(1.0);

            Assert.That(f1, Is.EqualTo(f2));
        }

        // 1.0 ft != 2.0 ft
        [Test]
        public void testFeetEquality_DifferentValue()
        {
            Feet f1 = new Feet(1.0);
            Feet f2 = new Feet(2.0);

            Assert.That(f1, Is.Not.EqualTo(f2));
        }

        // Value compared with null
        [Test]
        public void testFeetEquality_NullComparison()
        {
            Feet f1 = new Feet(1.0);

            Assert.That(f1, Is.Not.EqualTo(null));
        }

        // Value compared with non-numeric object
        [Test]
        public void testFeetEquality_NonNumericInput()
        {
            Feet f1 = new Feet(1.0);
            object other = "1.0 ft";

            Assert.That(f1, Is.Not.EqualTo(other));
        }

        // Object compared with itself
        [Test]
        public void testFeetEquality_SameReference()
        {
            Feet f1 = new Feet(1.0);

            Assert.That(f1, Is.EqualTo(f1));
        }

        // ---------- INCHES TEST CASES ----------

        // 1.0 inch == 1.0 inch
        [Test]
        public void testInchesEquality_SameValue()
        {
            Inches i1 = new Inches(1.0);
            Inches i2 = new Inches(1.0);

            Assert.That(i1, Is.EqualTo(i2));
        }

        // 1.0 inch != 2.0 inch
        [Test]
        public void testInchesEquality_DifferentValue()
        {
            Inches i1 = new Inches(1.0);
            Inches i2 = new Inches(2.0);

            Assert.That(i1, Is.Not.EqualTo(i2));
        }

        // Value compared with null
        [Test]
        public void testInchesEquality_NullComparison()
        {
            Inches i1 = new Inches(1.0);

            Assert.That(i1, Is.Not.EqualTo(null));
        }

        // Value compared with non-numeric object
        [Test]
        public void testInchesEquality_NonNumericInput()
        {
            Inches i1 = new Inches(1.0);
            object other = "1.0 inch";

            Assert.That(i1, Is.Not.EqualTo(other));
        }

        // Object compared with itself
        [Test]
        public void testInchesEquality_SameReference()
        {
            Inches i1 = new Inches(1.0);

            Assert.That(i1, Is.EqualTo(i1));
        }
    }
}