using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>
    /// Small bulbs around the edge of this rectangle. They chase slowly while the machine waits and
    /// fast during a spin. <see cref="WinFlash"/> blinks them all together on a win.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class LedBorder : MonoBehaviour
    {
        // Every fourth bulb is lit in a chase, so the bulb count must be a multiple of this to join up.
        private const int ChaseLength = 4;

        [SerializeField] private Image bulbPrefab;

        [Tooltip("Preferred distance between bulbs. Adjusted slightly so they fit evenly.")]
        [SerializeField] private float spacing = 32f;

        [SerializeField] private Color litColor = Color.yellow;
        [SerializeField] private Color unlitColor = Color.gray;

        [Header("Seconds between light changes")]
        [SerializeField] private float idleInterval = 0.28f;
        [SerializeField] private float spinInterval = 0.06f;

        private Image[] _bulbs;
        private float _interval;
        private float _timer;
        private int _step;
        private bool _isChasing;

        private void Awake()
        {
            Rect edge = ((RectTransform)transform).rect;
            float length = 2f * (edge.width + edge.height);
            _bulbs = new Image[Mathf.Max(1, Mathf.RoundToInt(length / spacing / ChaseLength)) * ChaseLength];

            for (int i = 0; i < _bulbs.Length; i++)
            {
                _bulbs[i] = Instantiate(bulbPrefab, transform);
                _bulbs[i].transform.localPosition = PointOnEdge(edge, length * i / _bulbs.Length);
            }

            ShowIdle();
        }

        public void ShowIdle() => Chase(idleInterval);
        public void ShowSpin() => Chase(spinInterval);

        /// <summary>Stops the chase and turns every bulb on or off.</summary>
        public void SetAll(bool areLit)
        {
            _isChasing = false;
            foreach (Image bulb in _bulbs)
            {
                SetLit(bulb, areLit);
            }
        }

        private void Chase(float interval)
        {
            _isChasing = true;
            _interval = interval;
            ShowStep();
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_isChasing && _timer >= _interval)
            {
                _timer = 0f;
                _step++;
                ShowStep();
            }
        }

        private void ShowStep()
        {
            for (int i = 0; i < _bulbs.Length; i++)
            {
                SetLit(_bulbs[i], i % ChaseLength == _step % ChaseLength);
            }
        }

        private void SetLit(Image bulb, bool isLit) => bulb.color = isLit ? litColor : unlitColor;

        /// <summary>The point reached by walking clockwise from the top left corner.</summary>
        public static Vector2 PointOnEdge(Rect rect, float distance)
        {
            if (distance <= rect.width)
            {
                return new Vector2(rect.xMin + distance, rect.yMax);
            }

            distance -= rect.width;
            if (distance <= rect.height)
            {
                return new Vector2(rect.xMax, rect.yMax - distance);
            }

            distance -= rect.height;
            if (distance <= rect.width)
            {
                return new Vector2(rect.xMax - distance, rect.yMin);
            }

            return new Vector2(rect.xMin, rect.yMin + distance - rect.width);
        }
    }
}
