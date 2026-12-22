using UnityEngine;

namespace SlotMachine
{
    /// <summary>
    /// The feel of a reel spin as a pure function of time: speed up, cruise, slow down,
    /// roll slightly past the stop and settle back like a mechanical reel.
    /// Because position depends only on time, a reel always lands exactly on a symbol at any frame rate.
    /// </summary>
    public static class ReelMotion
    {
        private const float AccelerationShare = 0.15f; // Share of the spin spent speeding up.
        private const float DecelerationShare = 0.3f;  // Share of the spin spent slowing down.

        /// <summary>How far past the stop the reel rolls, in symbols.</summary>
        public const float Overshoot = 0.22f;

        /// <summary>Seconds the reel takes to settle back after the overshoot.</summary>
        public const float SettleDuration = 0.22f;

        /// <summary>Distance travelled, in symbols, after the given time.</summary>
        public static float Travelled(float time, float spinDuration, int symbolCount)
        {
            float furthest = symbolCount + Overshoot;

            if (time < spinDuration)
            {
                return furthest * SpinProgress(Mathf.Clamp01(time / spinDuration));
            }

            float settle = Mathf.Clamp01((time - spinDuration) / SettleDuration);
            return Mathf.Lerp(furthest, symbolCount, Mathf.SmoothStep(0f, 1f, settle));
        }

        /// <summary>Maps time 0..1 to distance 0..1 using constant acceleration, cruise and deceleration.</summary>
        private static float SpinProgress(float t)
        {
            // Top speed that makes the area under the speed curve equal to 1.
            const float topSpeed = 1f / (1f - AccelerationShare / 2f - DecelerationShare / 2f);

            if (t < AccelerationShare)
            {
                return topSpeed * t * t / (2f * AccelerationShare);
            }

            if (t < 1f - DecelerationShare)
            {
                return topSpeed * (t - AccelerationShare / 2f);
            }

            float remaining = 1f - t;
            return 1f - topSpeed * remaining * remaining / (2f * DecelerationShare);
        }
    }
}
