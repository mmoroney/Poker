using Combinatorics;
using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Framework {
    public static class LookupTable {
        public static readonly ushort[] table;
        private static readonly int[,] ChooseTable = new int[52, 6];

        static LookupTable() {
            for (int n = 0; n < 52; n++) {
                for (int k = 1; k <= 5; k++) {
                    ChooseTable[n, k] = BijectiveMapping.Choose(n, k);
                }
            }

            var assembly = typeof(LookupTable).Assembly;
            // default manifest resource name: <RootNamespace>.Data.five_card.dat
            string resourceName = assembly.GetName().Name + ".Data.five_card.dat";

            using Stream stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' was not found.");
            using MemoryStream ms = new();
            stream.CopyTo(ms);
            byte[] bytes = ms.ToArray();

            table = new ushort[bytes.Length / sizeof(ushort)];
            Buffer.BlockCopy(bytes, 0, table, 0, bytes.Length);
        }

        public static ushort Lookup(Card[] cards) {
            ArgumentNullException.ThrowIfNull(cards);
            if (cards.Length != 5) {
                throw new ArgumentException("LookupTable.Lookup requires exactly 5 cards.", nameof(cards));
            }

            return Lookup(cards[0], cards[1], cards[2], cards[3], cards[4]);
        }

        public static ushort Lookup(Card c0, Card c1, Card c2, Card c3, Card c4) {
            byte a = c0.Value;
            byte b = c1.Value;
            byte c = c2.Value;
            byte d = c3.Value;
            byte e = c4.Value;

            // 9-comparator optimal sorting network for 5 bytes.
            SwapIfGreater(ref a, ref b);
            SwapIfGreater(ref d, ref e);
            SwapIfGreater(ref c, ref e);
            SwapIfGreater(ref c, ref d);
            SwapIfGreater(ref a, ref d);
            SwapIfGreater(ref a, ref c);
            SwapIfGreater(ref b, ref e);
            SwapIfGreater(ref b, ref d);
            SwapIfGreater(ref b, ref c);

            int index = ChooseTable[a, 1]
                + ChooseTable[b, 2]
                + ChooseTable[c, 3]
                + ChooseTable[d, 4]
                + ChooseTable[e, 5];
            return table[index];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void SwapIfGreater(ref byte x, ref byte y) {
            if (x > y) {
                (x, y) = (y, x);
            }
        }
    }
}
