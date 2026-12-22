using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>The bonus feature: a popup with a counting prize and a shower of lucky sevens.</summary>
    public class JackpotCelebration : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private RollingNumber prizeLabel;
        [SerializeField] private ParticleSystem shower;
        [SerializeField] private Button closeButton;

        [Tooltip("Lets the winning reels be seen before the popup covers them.")]
        [SerializeField] private float delay = 0.8f;

        [Tooltip("Seconds until the popup closes by itself.")]
        [SerializeField] private float displayDuration = 6f;

        private bool _isClosed;

        private void Awake()
        {
            closeButton.onClick.AddListener(() => _isClosed = true);
            panel.SetActive(false);
        }

        /// <summary>Runs until the player closes the popup or its time is up.</summary>
        public IEnumerator Play(int prize)
        {
            shower.Play();
            yield return new WaitForSeconds(delay);

            _isClosed = false;
            panel.SetActive(true);
            prizeLabel.Set(0);
            prizeLabel.RollTo(prize);

            for (float time = 0f; time < displayDuration && !_isClosed; time += Time.deltaTime)
            {
                yield return null;
            }

            shower.Stop();
            panel.SetActive(false);
        }
    }
}
