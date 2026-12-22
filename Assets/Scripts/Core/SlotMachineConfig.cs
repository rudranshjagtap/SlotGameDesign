using System.Collections.Generic;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>All the numbers that balance the game, editable in the Inspector without touching code.</summary>
    [CreateAssetMenu(menuName = "Slot Machine/Config")]
    public class SlotMachineConfig : ScriptableObject
    {
        [Tooltip("Credits already in the machine when the game starts.")]
        [SerializeField, Min(0)] private int startingCredits = 1000;

        [Tooltip("Credits in the player's wallet when the game starts.")]
        [SerializeField, Min(0)] private int startingWallet = 5000;

        [Tooltip("How much each arrow press changes the deposit amount.")]
        [SerializeField, Min(1)] private int depositStep = 500;

        [Tooltip("Bets the player can choose from, lowest first.")]
        [SerializeField] private int[] betOptions = { 10, 50, 100 };

        [Tooltip("Symbols on every reel, highest payout first.")]
        [SerializeField] private SymbolDefinition[] symbols;

        public int StartingCredits => startingCredits;
        public int StartingWallet => startingWallet;
        public int DepositStep => depositStep;
        public IReadOnlyList<int> BetOptions => betOptions;
        public IReadOnlyList<SymbolDefinition> Symbols => symbols;
    }
}
