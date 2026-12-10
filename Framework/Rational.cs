using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Framework {
    public readonly struct Rational : IEquatable<Rational>, IComparable<Rational> {
        public static readonly Rational Zero = new(0);
        public static readonly Rational One = new(1);
        public long Numerator { get; }
        public long Denominator { get; }

        public Rational(long numerator = 0, long denominator = 1) {
            if (denominator == 0)
                throw new ArgumentException("Denominator cannot be zero.", nameof(denominator));

            if (numerator == 0) {
                Numerator = 0;
                Denominator = 1;
                return;
            }

            if (denominator < 0) {
                numerator = -numerator;
                denominator = -denominator;
            }

            long gcd = GreatestCommonFactor(numerator, denominator);

            Numerator = numerator / gcd;
            Denominator = denominator / gcd;
        }

        public Rational GreatestCommonFactor(Rational rational)
            => new(GreatestCommonFactor(Numerator, rational.Numerator), GreatestCommonFactor(Denominator, rational.Denominator));

        public double Value => Numerator / (double)Denominator;

        public static Rational operator +(Rational lhs, Rational rhs) {
            long gcd = GreatestCommonFactor(lhs.Denominator, rhs.Denominator);
            long d1 = lhs.Denominator / gcd;
            long d2 = rhs.Denominator / gcd;
            return new(lhs.Numerator * d2 + rhs.Numerator * d1, lhs.Denominator * d2);
        }

        public static Rational operator -(Rational lhs, Rational rhs) {
            long gcd = GreatestCommonFactor(lhs.Denominator, rhs.Denominator);
            long d1 = lhs.Denominator / gcd;
            long d2 = rhs.Denominator / gcd;
            return new(lhs.Numerator * d2 - rhs.Numerator * d1, lhs.Denominator * d2);
        }

        public static Rational operator *(Rational lhs, Rational rhs) {
            long g1 = GreatestCommonFactor(lhs.Numerator, rhs.Denominator);
            long g2 = GreatestCommonFactor(rhs.Numerator, lhs.Denominator);
            return new((lhs.Numerator / g1) * (rhs.Numerator / g2), (lhs.Denominator / g2) * (rhs.Denominator / g1));
        }

        public static Rational operator /(Rational lhs, Rational rhs) {
            if (rhs.Numerator == 0)
                throw new DivideByZeroException();

            long g1 = GreatestCommonFactor(lhs.Numerator, rhs.Numerator);
            long g2 = GreatestCommonFactor(lhs.Denominator, rhs.Denominator);
            return new((lhs.Numerator / g1) * (rhs.Denominator / g2), (lhs.Denominator / g2) * (rhs.Numerator / g1));
        }

        public static Rational operator +(Rational lhs, long rhs)
            => new(lhs.Numerator + lhs.Denominator * rhs, lhs.Denominator);

        public static Rational operator -(Rational lhs, long rhs)
            => new(lhs.Numerator - lhs.Denominator * rhs, lhs.Denominator);

        public static Rational operator *(Rational lhs, long rhs) {
            long gcd = GreatestCommonFactor(lhs.Denominator, rhs);
            return new(lhs.Numerator * (rhs / gcd), lhs.Denominator / gcd);
        }

        public static Rational operator /(Rational lhs, long rhs) {
            if (rhs == 0)
                throw new DivideByZeroException();

            long gcd = GreatestCommonFactor(lhs.Numerator, rhs);
            return new(lhs.Numerator / gcd, lhs.Denominator * (rhs / gcd));
        }

        public static Rational operator +(long lhs, Rational rhs)
            => new(lhs * rhs.Denominator + rhs.Numerator, rhs.Denominator);

        public static Rational operator -(long lhs, Rational rhs)
            => new(lhs * rhs.Denominator - rhs.Numerator, rhs.Denominator);

        public static Rational operator *(long lhs, Rational rhs) {
            long gcd = GreatestCommonFactor(lhs, rhs.Denominator);
            return new((lhs / gcd) * rhs.Numerator, rhs.Denominator / gcd);
        }

        public static Rational operator /(long lhs, Rational rhs) {
            if (rhs.Numerator == 0)
                throw new DivideByZeroException();

            long gcd = GreatestCommonFactor(lhs, rhs.Numerator);
            return new((lhs / gcd) * rhs.Denominator, rhs.Numerator / gcd);
        }

        public static Rational operator -(Rational rhs)
            => new(-rhs.Numerator, rhs.Denominator);

        public static bool operator ==(Rational lhs, Rational rhs)
            => lhs.Numerator == rhs.Numerator && lhs.Denominator == rhs.Denominator;

        public static bool operator !=(Rational lhs, Rational rhs)
            => !(lhs == rhs);

        public static bool operator >(Rational lhs, Rational rhs)
            => Compare(lhs, rhs) > 0;

        public static bool operator >=(Rational lhs, Rational rhs)
            => Compare(lhs, rhs) >= 0;

        public static bool operator <(Rational lhs, Rational rhs)
            => Compare(lhs, rhs) < 0;

        public static bool operator <=(Rational lhs, Rational rhs)
            => Compare(lhs, rhs) <= 0;

        public static Rational Min(Rational lhs, Rational rhs)
            => lhs < rhs ? lhs : rhs;

        public static Rational Max(Rational lhs, Rational rhs)
            => lhs > rhs ? lhs : rhs;

        public int CompareTo(Rational other)
            => Compare(this, other);

        private static int Compare(Rational lhs, Rational rhs) {
            if (lhs.Numerator == rhs.Numerator && lhs.Denominator == rhs.Denominator)
                return 0;

            const long maxSafe = 3_037_000_499L; // floor(sqrt(long.MaxValue))
            if (lhs.Numerator >= -maxSafe && lhs.Numerator <= maxSafe && lhs.Denominator <= maxSafe &&
                rhs.Numerator >= -maxSafe && rhs.Numerator <= maxSafe && rhs.Denominator <= maxSafe) {
                return (lhs.Numerator * rhs.Denominator).CompareTo(rhs.Numerator * lhs.Denominator);
            }

            return ((BigInteger)lhs.Numerator * rhs.Denominator).CompareTo((BigInteger)rhs.Numerator * lhs.Denominator);
        }

        public bool Equals(Rational other)
            => this == other;

        public override string ToString() {
            StringBuilder builder = new();
            builder.Append(Numerator);
            if (Denominator != 1) {
                builder.Append('/');
                builder.Append(Denominator);
            }
            return builder.ToString();
        }

        public override bool Equals(object? obj)
            => obj is Rational rational && this == rational;

        public override int GetHashCode()
            => HashCode.Combine(Numerator, Denominator);

        private static long GreatestCommonFactor(long a, long b) {
            a = Math.Abs(a);
            b = Math.Abs(b);

            if (a == 0)
                return b;

            if (b == 0)
                return a;

            if (a < b)
                (b, a) = (a, b);

            while (true) {
                long mod = a % b;
                if (mod == 0)
                    return b;

                a = b;
                b = mod;
            }
        }
    }
}
