using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework
{
    [DebuggerDisplay("{ToString()}")]
    public readonly record struct Suit {
        public static readonly Suit CLUBS = new(0);
        public static readonly Suit DIAMONDS = new(1);
        public static readonly Suit HEARTS = new(2);
        public static readonly Suit SPADES = new(3);

        private readonly byte _value;
        public byte Value {
            get => _value;
            init {
                if (value > 3) {
                    throw new ArgumentOutOfRangeException(nameof(value), "Suit must be between 0 and 3.");
                }
                _value = value;
            }
        }

        public Suit(byte value) {
            Value = value;
        }

        public Suit(int value) {
            if (value < 0 || value > 3) {
                throw new ArgumentOutOfRangeException(nameof(value), "Suit must be between 0 and 3.");
            }
            _value = (byte)value;
        }

        public override string ToString() {
            return "cdhs"[Value].ToString();
        }
    }
}
