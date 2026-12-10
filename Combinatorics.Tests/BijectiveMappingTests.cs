using System.Collections.Generic;
using Xunit;

namespace Combinatorics.Tests
{
    public class BijectiveMappingTests
    {
        // Hoist reused arrays to static readonly fields to avoid repeated allocations.
        private static readonly byte[] V_2_3 = [ 2, 3 ];
        private static readonly byte[] V_3_5 = [ 3, 5 ];
        private static readonly byte[] V_0_4 = [ 0, 4 ];
        private static readonly byte[] V_4_5 = [ 4, 5 ];
        private static readonly byte[] V_5_7 = [ 5, 7 ];

        private static readonly byte[] L3_A = [ 3, 4, 5 ];
        private static readonly byte[] L3_B = [ 0, 2, 6 ];
        private static readonly byte[] L3_C = [ 4, 5, 7 ];

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(42)]
        public void Encode_SingleElement_ReturnsValueAndDecodeRoundTrips(byte value)
        {
            var arr = new byte[] { value };
            int code = BijectiveMapping.Encode(arr);
            Assert.Equal(value, code);
            var decoded = BijectiveMapping.Decode(code, arr.Length);
            Assert.Equal(arr, decoded);
        }

        public static IEnumerable<object[]> Vectors()
        {
            yield return new object[] { V_2_3 };
            yield return new object[] { V_3_5 };
            yield return new object[] { V_0_4 };
            yield return new object[] { V_4_5 };
            yield return new object[] { V_5_7 };
        }

        [Theory]
        [MemberData(nameof(Vectors))]
        public void EncodeDecode_Roundtrip_ForLength2Vectors(byte[] arr)
        {
            int code = BijectiveMapping.Encode(arr);
            var decoded = BijectiveMapping.Decode(code, arr.Length);
            Assert.Equal(arr, decoded);
        }

        [Fact]
        public void EncodeDecode_Roundtrip_SomeLength3Vectors()
        {
            var list = new List<byte[]>
            {
                L3_A,
                L3_B,
                L3_C
            };
            foreach (var arr in list)
            {
                int code = BijectiveMapping.Encode(arr);
                var decoded = BijectiveMapping.Decode(code, arr.Length);
                Assert.Equal(arr, decoded);
            }
        }

        [Fact]
        public void Encode_NullOrNonStrictlyIncreasing_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => BijectiveMapping.Encode(null!));
            Assert.Throws<ArgumentException>(() => BijectiveMapping.Encode(new byte[] { 3, 3 }));
            Assert.Throws<ArgumentException>(() => BijectiveMapping.Encode(new byte[] { 5, 2 }));
        }

        [Fact]
        public void Decode_NegativeOrOutOfRange_ThrowsAndBoundaryRoundTrips()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BijectiveMapping.Decode(-1, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => BijectiveMapping.Decode(0, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => BijectiveMapping.Decode(1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => BijectiveMapping.Decode(256, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => BijectiveMapping.Decode(BijectiveMapping.Choose(256, 2), 2));

            Assert.Empty(BijectiveMapping.Decode(0, 0));

            byte[] maxPair = BijectiveMapping.Decode(BijectiveMapping.Choose(256, 2) - 1, 2);
            Assert.Equal(new byte[] { 254, 255 }, maxPair);
            Assert.Equal(BijectiveMapping.Choose(256, 2) - 1, BijectiveMapping.Encode(maxPair));

            byte[] maxInt5 = BijectiveMapping.Decode(int.MaxValue, 5);
            Assert.Equal(int.MaxValue, BijectiveMapping.Encode(maxInt5));
        }

        [Fact]
        public void Choose_IntermediateAndFinalOverflow_HandledCorrectly()
        {
            // Results fit in Int32 even though naive 32-bit intermediate c*(n-i) overflows.
            Assert.Equal(1_037_158_320, BijectiveMapping.Choose(33, 15));
            Assert.Equal(752_538_150, BijectiveMapping.Choose(52, 8));

            // Result exceeds Int32.MaxValue (C(52, 9) = 3,679,075,400).
            Assert.Throws<OverflowException>(() => BijectiveMapping.Choose(52, 9));
        }
    }
}
