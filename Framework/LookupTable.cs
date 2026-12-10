using Combinatorics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework {
    public static class LookupTable {
        public static readonly ushort[] table;
        static LookupTable() {
            var assembly = typeof(LookupTable).Assembly;
            // default manifest resource name: <RootNamespace>.Data.five_card.dat
            string resourceName = assembly.GetName().Name + ".Data.five_card.dat";

            using Stream stream = assembly.GetManifestResourceStream(resourceName)!;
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

            Card[] sorted = new Card[cards.Length];
            Array.Copy(cards, 0, sorted, 0, cards.Length);
            Array.Sort(sorted, (a, b) => a.Value.CompareTo(b.Value));

            return table[BijectiveMapping.Encode(Array.ConvertAll(sorted, c => c.Value))];
        }
    }
}
