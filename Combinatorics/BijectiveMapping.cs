namespace Combinatorics {
    public class BijectiveMapping {
        public static int Encode(byte[] arr) {
            ArgumentNullException.ThrowIfNull(arr);

            int code = 0;
            for (int i = 0; i < arr.Length; i++) {
                if (i > 0 && arr[i] <= arr[i - 1]) {
                    throw new ArgumentException("Input array must be strictly increasing.", nameof(arr));
                }

                checked {
                    code += Choose(arr[i], i + 1);
                }
            }
            return code;
        }

        public static byte[] Decode(int code, int length) {
            if (code < 0) {
                throw new ArgumentOutOfRangeException(nameof(code), "Code cannot be negative.");
            }
            if (length < 0) {
                throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative.");
            }
            if (length == 0) {
                if (code != 0) {
                    throw new ArgumentOutOfRangeException(nameof(code), "Code must be 0 when length is 0.");
                }
                return Array.Empty<byte>();
            }

            byte[] arr = new byte[length];
            for (int i = length - 1; i >= 0; i--) {
                int j = i;
                while (j <= byte.MaxValue + 1 && TryChoose(j, i + 1, out int c) && c <= code) {
                    j++;
                }

                int value = j - 1;
                if (value > byte.MaxValue) {
                    throw new ArgumentOutOfRangeException(nameof(code), "Code exceeds the maximum representable byte combination.");
                }

                arr[i] = (byte)value;
                code -= Choose(value, i + 1);
            }
            return arr;
        }

        public static int Choose(int n, int k) {
            if (!TryChoose(n, k, out int result)) {
                throw new OverflowException($"Binomial coefficient C({n}, {k}) exceeds Int32.MaxValue.");
            }
            return result;
        }

        private static bool TryChoose(int n, int k, out int result) {
            if (k < 0 || k > n) {
                result = 0;
                return true;
            }
            if (k == 0 || k == n) {
                result = 1;
                return true;
            }

            k = Math.Min(k, n - k); // Take advantage of symmetry
            long c = 1;
            for (int i = 0; i < k; i++) {
                long factor = n - i;
                long divisor = i + 1;
                if (c > long.MaxValue / factor) {
                    long g1 = Gcd(c, divisor);
                    c /= g1;
                    divisor /= g1;
                    factor /= divisor;
                    if (c > long.MaxValue / factor) {
                        result = 0;
                        return false;
                    }
                    c *= factor;
                }
                else {
                    c = c * factor / divisor;
                }
            }

            if (c > int.MaxValue) {
                result = 0;
                return false;
            }

            result = (int)c;
            return true;
        }

        private static long Gcd(long a, long b) {
            while (b != 0) {
                long t = a % b;
                a = b;
                b = t;
            }
            return a;
        }
    }
}
