using UnityEngine;

namespace SlotMachine
{
    /// <summary>Describes one reel symbol: how it looks, how often it lands and what it pays.</summary>
    [CreateAssetMenu(menuName = "Slot Machine/Symbol")]
    public class SymbolDefinition : ScriptableObject
    {
        [SerializeField] private Sprite sprite;

        [Tooltip("Three of these on the payline pay the bet times this value.")]
        [SerializeField, Min(0)] private int payoutMultiplier = 1;

        [Tooltip("Chance of landing, relative to the weights of the other symbols.")]
        [SerializeField, Min(0)] private int weight = 1;

        [Tooltip("Three of these trigger the jackpot celebration.")]
        [SerializeField] private bool isJackpot;

        public Sprite Sprite => sprite;
        public int PayoutMultiplier => payoutMultiplier;
        public int Weight => weight;
        public bool IsJackpot => isJackpot;
    }
}
