using System;
using Framework;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FrameworkTest {
    [TestClass]
    public class RationalTest {
        [TestMethod]
        public void Constructor_NormalizesSignsAndZero() {
            Rational zeroFromNegative = new(0, -5);
            Assert.AreEqual(0L, zeroFromNegative.Numerator);
            Assert.AreEqual(1L, zeroFromNegative.Denominator);
            Assert.AreEqual(Rational.Zero, zeroFromNegative);

            Rational negDenom = new(4, -6);
            Assert.AreEqual(-2L, negDenom.Numerator);
            Assert.AreEqual(3L, negDenom.Denominator);

            Rational bothNeg = new(-4, -6);
            Assert.AreEqual(2L, bothNeg.Numerator);
            Assert.AreEqual(3L, bothNeg.Denominator);
        }

        [TestMethod]
        public void Constructor_ZeroDenominator_ThrowsArgumentException() {
            Assert.ThrowsException<ArgumentException>(() => new Rational(1, 0));
            Assert.ThrowsException<ArgumentException>(() => new Rational(0, 0));
        }

        [TestMethod]
        public void ArithmeticOperators_ReturnExpectedResults() {
            Rational a = new(3, 4);
            Rational b = new(1, 6);

            Assert.AreEqual(new Rational(11, 12), a + b);
            Assert.AreEqual(new Rational(7, 12), a - b);
            Assert.AreEqual(new Rational(1, 8), a * b);
            Assert.AreEqual(new Rational(9, 2), a / b);

            Assert.AreEqual(new Rational(11, 4), a + 2);
            Assert.AreEqual(new Rational(-5, 4), a - 2);
            Assert.AreEqual(new Rational(3, 2), a * 2);
            Assert.AreEqual(new Rational(3, 8), a / 2);

            Assert.AreEqual(new Rational(11, 4), 2 + a);
            Assert.AreEqual(new Rational(5, 4), 2 - a);
            Assert.AreEqual(new Rational(3, 2), 2 * a);
            Assert.AreEqual(new Rational(8, 3), 2 / a);

            Assert.AreEqual(new Rational(-3, 4), -a);
        }

        [TestMethod]
        public void DivisionByZero_ThrowsDivideByZeroException() {
            Rational a = new(3, 4);
            Assert.ThrowsException<DivideByZeroException>(() => a / Rational.Zero);
            Assert.ThrowsException<DivideByZeroException>(() => a / 0);
            Assert.ThrowsException<DivideByZeroException>(() => 2 / Rational.Zero);
        }

        [TestMethod]
        public void ComparisonOperators_HandleLessGreaterAndEqualCorrectly() {
            Rational small = new(1, 3);
            Rational large = new(1, 2);
            Rational equalToSmall = new(2, 6);

            Assert.IsTrue(small < large);
            Assert.IsTrue(small <= large);
            Assert.IsTrue(large > small);
            Assert.IsTrue(large >= small);

            Assert.IsFalse(small < equalToSmall);
            Assert.IsTrue(small <= equalToSmall);
            Assert.IsFalse(small > equalToSmall);
            Assert.IsTrue(small >= equalToSmall);

            Assert.AreEqual(small, Rational.Min(small, large));
            Assert.AreEqual(large, Rational.Max(small, large));
            Assert.IsTrue(small.CompareTo(large) < 0);
            Assert.IsTrue(large.CompareTo(small) > 0);
            Assert.AreEqual(0, small.CompareTo(equalToSmall));
        }

        [TestMethod]
        public void LargeDenominators_DoNotOverflowInt32() {
            Rational sum = Rational.Zero;
            for (int d = 1; d <= 20; d++) {
                sum += new Rational(1, d);
            }

            Rational averaged = sum / 1_712_304L;
            Assert.IsTrue(averaged.Denominator > int.MaxValue);
            Assert.AreEqual(sum.Value / 1_712_304.0, averaged.Value, 1e-15);

            // Cross-product exceeds long.MaxValue when comparing two large-denominator rationals.
            Rational a = new(1_000_000_000_000L, 3_000_000_000_001L);
            Rational b = new(1_000_000_000_000L, 3_000_000_000_003L);
            Assert.IsTrue(a > b);
            Assert.IsTrue(b < a);
        }
    }
}
