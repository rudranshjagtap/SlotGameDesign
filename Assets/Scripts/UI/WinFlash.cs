using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>
    /// The classic win celebration: the corners of the screen glow on and off, while the WIN box and the LEDs
    /// blink twice as fast in time with them.
    /// </summary>
    public class WinFlash : MonoBehaviour
    {
        [SerializeField] private Graphic cornerGlow;
        [SerializeField] private Graphic winLight;
        [SerializeField] private LedBorder leds;

        [SerializeField] private int winFlashes = 8;
        [SerializeField] private int jackpotFlashes = 20;

        [Tooltip("Seconds the glow is on, then off. Keep at 0.17 or more: over three full-screen flashes a second can trigger seizures.")]
        [SerializeField] private float interval = 0.17f;

        public void Play(bool isJackpot)
        {
            Stop();
            StartCoroutine(Flash(isJackpot ? jackpotFlashes : winFlashes));
        }

        public void Stop()
        {
            StopAllCoroutines();
            cornerGlow.enabled = false;
            SetSmallLights(false);
            leds.ShowIdle();
        }

        private IEnumerator Flash(int count)
        {
            for (int i = 0; i < count; i++)
            {
                cornerGlow.enabled = true;
                yield return BlinkSmallLights();
                cornerGlow.enabled = false;
                yield return BlinkSmallLights();
            }

            leds.ShowIdle();
        }

        /// <summary>One quick blink that lasts as long as the glow stays on or off.</summary>
        private IEnumerator BlinkSmallLights()
        {
            SetSmallLights(true);
            yield return new WaitForSeconds(interval / 2f);
            SetSmallLights(false);
            yield return new WaitForSeconds(interval / 2f);
        }

        private void SetSmallLights(bool areOn)
        {
            winLight.enabled = areOn;
            leds.SetAll(areOn);
        }
    }
}
