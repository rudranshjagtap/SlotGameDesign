using System;
using System.Collections.Generic;
using System.Linq;

namespace SlotMachine
{
    /// <summary>Picks random symbols, respecting each symbol's weight. Every pick is independent.</summary>
    public class SymbolPicker
    {
        private readonly IReadOnlyList<SymbolDefinition> _symbols;
        private readonly int[] _weights;
        private readonly int _totalWeight;

        public SymbolPicker(IReadOnlyList<SymbolDefinition> symbols)
        {
            _symbols = symbols;
            _weights = symbols.Select(symbol => symbol.Weight).ToArray();
            _totalWeight = _weights.Sum();

            if (_totalWeight <= 0)
            {
                throw new ArgumentException("At least one symbol needs a weight above zero.", nameof(symbols));
            }
        }

        public SymbolDefinition Pick()
        {
            // Random.Range excludes the upper bound for integers, so the roll is always inside the weights.
            int roll = UnityEngine.Random.Range(0, _totalWeight);
            return _symbols[IndexForRoll(_weights, roll)];
        }

        /// <summary>Maps a roll in [0, sum of weights) to an index: a weight of 3 owns three consecutive rolls.</summary>
        public static int IndexForRoll(IReadOnlyList<int> weights, int roll)
        {
            for (int i = 0; i < weights.Count; i++)
            {
                if (roll < weights[i])
                {
                    return i;
                }

                roll -= weights[i];
            }

            throw new ArgumentOutOfRangeException(nameof(roll), "The roll must be below the sum of the weights.");
        }
    }
}
