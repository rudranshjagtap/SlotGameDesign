using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>The classic win celebration: lights behind the winning row flash on and off with the LEDs.</summary>
    public class WinFlash : MonoBehaviour
    {
        [Tooltip("Shown and hidden with each flash.")]
        [SerializeField] private Graphic[] lights;
        [SerializeField] private LedBorder leds;

        [SerializeField] private int winFlashes = 8;
        [SerializeField] private int jackpotFlashes = 20;

        [Tooltip("Seconds on and seconds off. Keep at 0.17 or more: over three flashes a second can trigger seizures.")]
        [SerializeField] private float interval = 0.18f;

        private void Awake() => SetLights(false);

        public void Play(bool isJackpot)
        {
            Stop();
            leds.ShowWin();
            StartCoroutine(Flash(isJackpot ? jackpotFlashes : winFlashes));
        }

        public void Stop()
        {
            StopAllCoroutines();
            SetLights(false);
            leds.ShowIdle();
        }

        private IEnumerator Flash(int count)
        {
            for (int i = 0; i < count; i++)
            {
                SetLights(true);
                yield return new WaitForSeconds(interval);
                SetLights(false);
                yield return new WaitForSeconds(interval);
            }

            leds.ShowIdle();
        }

        private void SetLights(bool areOn)
        {
            foreach (Graphic light in lights)
            {
                light.enabled = areOn;
            }
        }
    }
}
