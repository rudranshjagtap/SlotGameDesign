using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>Shows credits, bet, last win and messages, and reports button clicks. Holds no game rules.</summary>
    public class HudView : MonoBehaviour
    {
        [Header("Labels")]
        [SerializeField] private RollingNumber creditsLabel;
        [SerializeField] private RollingNumber lastWinLabel;
        [SerializeField] private TMP_Text betLabel;
        [SerializeField] private TMP_Text messageLabel;

        [Header("Buttons")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button lowerBetButton;
        [SerializeField] private Button raiseBetButton;

        public event Action SpinClicked;

        /// <summary>Raised with -1 to lower the bet or +1 to raise it.</summary>
        public event Action<int> BetChangeClicked;

        private void Awake()
        {
            spinButton.onClick.AddListener(() => SpinClicked?.Invoke());
            lowerBetButton.onClick.AddListener(() => BetChangeClicked?.Invoke(-1));
            raiseBetButton.onClick.AddListener(() => BetChangeClicked?.Invoke(1));
        }

        public void SetCredits(int credits) => creditsLabel.RollTo(credits);

        public void SetMessage(string message) => messageLabel.text = message;

        public void SetLastWin(int amount)
        {
            if (amount == 0)
            {
                lastWinLabel.Set(0);
            }
            else
            {
                lastWinLabel.RollTo(amount);
            }
        }

        public void SetBet(int bet, bool canLower, bool canRaise, bool isInteractable)
        {
            betLabel.text = $"BET {bet}";
            lowerBetButton.interactable = isInteractable && canLower;
            raiseBetButton.interactable = isInteractable && canRaise;
            spinButton.interactable = isInteractable;
        }
    }
}
