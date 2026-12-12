using System;

namespace Framework.Games {
    internal static class Chooser {
        public static BoardEnumerable EnumerateBoards(Card[] deck, Card[] partialBoard)
            => new(deck, partialBoard);

        public readonly ref struct BoardEnumerable {
            private readonly Card[] _deck;
            private readonly Card[] _partialBoard;

            public BoardEnumerable(Card[] deck, Card[] partialBoard) {
                _deck = deck;
                _partialBoard = partialBoard;
            }

            public BoardEnumerator GetEnumerator() => new(_deck, _partialBoard);
        }

        public ref struct BoardEnumerator {
            private readonly Card[] _deck;
            private readonly Card[] _board;
            private readonly int[] _indices;
            private readonly int _partialLength;
            private readonly int _cardsNeeded;
            private bool _started;

            public BoardEnumerator(Card[] deck, Card[] partialBoard) {
                _deck = deck;
                _partialLength = partialBoard.Length;
                _cardsNeeded = 5 - _partialLength;
                _board = new Card[5];
                partialBoard.CopyTo(_board, 0);
                _indices = _cardsNeeded > 0 ? new int[_cardsNeeded] : Array.Empty<int>();
                _started = false;
            }

            public readonly Card[] Current => _board;

            public bool MoveNext() {
                if (!_started) {
                    _started = true;
                    for (int i = 0; i < _cardsNeeded; i++) {
                        _indices[i] = i;
                        _board[_partialLength + i] = _deck[i];
                    }
                    return true;
                }

                if (_cardsNeeded == 0) {
                    return false;
                }

                int maxOffset = _deck.Length - _cardsNeeded;
                int t = _cardsNeeded - 1;
                while (t >= 0 && _indices[t] >= maxOffset + t) {
                    t--;
                }

                if (t < 0) {
                    return false;
                }

                _indices[t]++;
                _board[_partialLength + t] = _deck[_indices[t]];
                for (int u = t + 1; u < _cardsNeeded; u++) {
                    _indices[u] = _indices[u - 1] + 1;
                    _board[_partialLength + u] = _deck[_indices[u]];
                }

                return true;
            }
        }
    }
}
