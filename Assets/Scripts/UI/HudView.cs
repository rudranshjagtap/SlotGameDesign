using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>Shows credits, net result, bet, last win and messages, and reports button clicks. Holds no game rules.</summary>
    public class HudView : MonoBehaviour
    {
        [Header("Labels")]
        [SerializeField] private RollingNumber creditsLabel;
        [SerializeField] private RollingNumber netLabel;
        [SerializeField] private RollingNumber lastWinLabel;
        [SerializeField] private TMP_Text betLabel;
        [SerializeField] private TMP_Text messageLabel;

        [Header("Buttons")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button lowerBetButton;
        [SerializeField] private Button raiseBetButton;
        [SerializeField] private Button depositButton;
        [SerializeField] private Button withdrawButton;

        public event Action SpinClicked;
        public event Action DepositClicked;
        public event Action WithdrawClicked;

        /// <summary>Raised with -1 to lower the bet or +1 to raise it.</summary>
        public event Action<int> BetChangeClicked;

        private void Awake()
        {
            spinButton.onClick.AddListener(() => SpinClicked?.Invoke());
            lowerBetButton.onClick.AddListener(() => BetChangeClicked?.Invoke(-1));
            raiseBetButton.onClick.AddListener(() => BetChangeClicked?.Invoke(1));
            depositButton.onClick.AddListener(() => DepositClicked?.Invoke());
            withdrawButton.onClick.AddListener(() => WithdrawClicked?.Invoke());
        }

        public void SetCredits(int credits, int netEarned)
        {
            creditsLabel.RollTo(credits);
            netLabel.RollTo(netEarned);
        }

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

        public void SetCashButtons(bool canDeposit, bool canWithdraw)
        {
            depositButton.interactable = canDeposit;
            withdrawButton.interactable = canWithdraw;
        }
    }
}
