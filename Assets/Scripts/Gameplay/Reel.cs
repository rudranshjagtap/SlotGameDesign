using System.Collections;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>
    /// Scrolls symbols down behind a window and stops with a chosen symbol on the payline.
    /// The strip is endless: images that leave at the bottom are reused at the top with a new symbol.
    /// </summary>
    public class Reel : MonoBehaviour
    {
        [SerializeField] private ReelSymbol[] symbols;

        [Tooltip("Distance between the centres of two symbols.")]
        [SerializeField] private float symbolSpacing = 180f;

        [Tooltip("Cruising speed in symbols per second.")]
        [SerializeField] private float symbolsPerSecond = 16f;

        private SymbolPicker _picker;
        private int _restIndex;   // Strip index on the payline when the current spin started.
        private int _targetIndex; // Strip index that must hold the result.
        private SymbolDefinition _result;

        // A sound takes about this many seconds to be heard, so the landing is reported that much early.
        private const float SoundDelay = 0.09f;

        /// <summary>True once the current spin is about to land, early enough for a sound to be heard on the landing.</summary>
        public bool IsLanding { get; private set; }

        /// <summary>Fills the window with random symbols before the first spin.</summary>
        public void Initialize(SymbolPicker picker)
        {
            _picker = picker;

            for (int i = 0; i < symbols.Length; i++)
            {
                symbols[i].Show(_picker.Pick(), i);
            }

            Scroll(0f);
        }

        /// <summary>Spins for the given time and finishes with the result on the payline.</summary>
        public IEnumerator Spin(SymbolDefinition result, float duration)
        {
            foreach (ReelSymbol symbol in symbols)
            {
                symbol.StopWinAnimation();
            }

            // Travel at least one full window so the result is never already on screen when the spin starts.
            int distance = Mathf.Max(symbols.Length, Mathf.RoundToInt(duration * symbolsPerSecond));
            _result = result;
            IsLanding = false;
            _targetIndex = _restIndex + distance;

            float totalDuration = duration + ReelMotion.SettleDuration;
            for (float time = 0f; time < totalDuration; time += Time.deltaTime)
            {
                Scroll(ReelMotion.Travelled(time, duration, distance));
                IsLanding = time >= duration - SoundDelay;
                yield return null;
            }

            Scroll(distance);
            IsLanding = true;
            _restIndex = _targetIndex;
        }

        /// <summary>Pulses the symbol on the payline.</summary>
        public void PlayWinAnimation()
        {
            SymbolAt(_restIndex).PlayWinAnimation();
        }

        /// <summary>Places every image for the distance travelled, giving recycled images a new symbol.</summary>
        private void Scroll(float travelled)
        {
            int centreIndex = _restIndex + Mathf.RoundToInt(travelled);
            int firstIndex = centreIndex - symbols.Length / 2;

            for (int stripIndex = firstIndex; stripIndex < firstIndex + symbols.Length; stripIndex++)
            {
                ReelSymbol symbol = SymbolAt(stripIndex);

                if (symbol.StripIndex != stripIndex)
                {
                    symbol.Show(stripIndex == _targetIndex ? _result : _picker.Pick(), stripIndex);
                }

                symbol.SetHeight((stripIndex - _restIndex - travelled) * symbolSpacing);
            }
        }

        private ReelSymbol SymbolAt(int stripIndex)
        {
            // The extra modulo keeps the slot positive for the negative indices used before the first spin.
            int slot = (stripIndex % symbols.Length + symbols.Length) % symbols.Length;
            return symbols[slot];
        }
    }
}
