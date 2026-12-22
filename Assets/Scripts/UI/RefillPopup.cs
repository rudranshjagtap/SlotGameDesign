using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>Asks a player with nothing left in the machine or the wallet whether to start again.</summary>
    public class RefillPopup : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text questionLabel;
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;

        public event Action RefillAccepted;

        private void Awake()
        {
            yesButton.onClick.AddListener(Accept);
            noButton.onClick.AddListener(Hide);
            Hide();
        }

        public void Show()
        {
            questionLabel.text = "OUT OF CREDITS\n<size=60%>Your wallet is empty too. Start again?</size>";
            panel.SetActive(true);
        }

        private void Accept()
        {
            Hide();
            RefillAccepted?.Invoke();
        }

        private void Hide() => panel.SetActive(false);
    }
}
