using System.Collections.Generic;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>All the numbers that balance the game, editable in the Inspector without touching code.</summary>
    [CreateAssetMenu(menuName = "Slot Machine/Config")]
    public class SlotMachineConfig : ScriptableObject
    {
        [SerializeField, Min(0)] private int startingCredits = 1000;

        [Tooltip("Bets the player can choose from, lowest first.")]
        [SerializeField] private int[] betOptions = { 10, 50, 100 };

        [Tooltip("Symbols on every reel, highest payout first.")]
        [SerializeField] private SymbolDefinition[] symbols;

        public int StartingCredits => startingCredits;
        public IReadOnlyList<int> BetOptions => betOptions;
        public IReadOnlyList<SymbolDefinition> Symbols => symbols;
    }
}
