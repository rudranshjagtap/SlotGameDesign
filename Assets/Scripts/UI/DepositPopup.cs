using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>Lets the player choose how many credits to move from the wallet into the machine.</summary>
    public class DepositPopup : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text amountLabel;
        [SerializeField] private TMP_Text walletLabel;

        [Header("Buttons")]
        [SerializeField] private Button lowerButton;
        [SerializeField] private Button raiseButton;
        [SerializeField] private Button maxButton;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button closeButton;

        private int _amount;
        private int _available;
        private int _step;

        /// <summary>Raised with the chosen amount.</summary>
        public event Action<int> DepositConfirmed;

        private void Awake()
        {
            lowerButton.onClick.AddListener(() => SetAmount(_amount - _step));
            raiseButton.onClick.AddListener(() => SetAmount(_amount + _step));
            maxButton.onClick.AddListener(() => SetAmount(_available));
            confirmButton.onClick.AddListener(Confirm);
            closeButton.onClick.AddListener(Hide);
            Hide();
        }

        /// <param name="available">Credits in the wallet, the most that can be deposited.</param>
        /// <param name="suggested">Amount shown first.</param>
        /// <param name="step">How much each arrow press changes the amount.</param>
        public void Show(int available, int suggested, int step)
        {
            _available = available;
            _step = step;
            walletLabel.text = $"WALLET {available:N0}";
            SetAmount(suggested);
            panel.SetActive(true);
        }

        /// <summary>Keeps an amount between one step and the whole wallet, or the whole wallet if it holds less than a step.</summary>
        public static int LimitAmount(int amount, int step, int available)
        {
            return Mathf.Clamp(amount, Mathf.Min(step, available), available);
        }

        private void SetAmount(int amount)
        {
            _amount = LimitAmount(amount, _step, _available);
            amountLabel.text = _amount.ToString("N0");
            lowerButton.interactable = _amount > LimitAmount(0, _step, _available);
            raiseButton.interactable = _amount < _available;
            maxButton.interactable = _amount < _available;
        }

        private void Confirm()
        {
            Hide();
            DepositConfirmed?.Invoke(_amount);
        }

        private void Hide() => panel.SetActive(false);
    }
}
