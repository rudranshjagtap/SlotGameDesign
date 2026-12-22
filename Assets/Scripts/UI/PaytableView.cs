using System.Collections.Generic;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>Lists every payout. Built from the config, so it always matches what the game really pays.</summary>
    public class PaytableView : MonoBehaviour
    {
        [SerializeField] private PaytableRow rowPrefab;
        [SerializeField] private Transform rowParent;

        public void Build(IReadOnlyList<SymbolDefinition> symbols)
        {
            foreach (SymbolDefinition symbol in symbols)
            {
                Instantiate(rowPrefab, rowParent).Show(symbol);
            }
        }
    }
}
