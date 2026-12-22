using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>One line of the paytable: three matching symbols and what they pay.</summary>
    public class PaytableRow : MonoBehaviour
    {
        [SerializeField] private Image[] icons;
        [SerializeField] private TMP_Text multiplierLabel;

        public void Show(SymbolDefinition symbol)
        {
            foreach (Image icon in icons)
            {
                icon.sprite = symbol.Sprite;
            }

            multiplierLabel.text = $"x{symbol.PayoutMultiplier}";
        }
    }
}
