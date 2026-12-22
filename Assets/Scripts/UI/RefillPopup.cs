using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>Asks a player who has run out of credits whether to keep playing with a fresh stack.</summary>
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

        public void Show(int refillAmount)
        {
            questionLabel.text = $"OUT OF CREDITS\n<size=60%>Play again with {refillAmount:N0} new credits?</size>";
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
