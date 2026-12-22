using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>
    /// Small bulbs around the edge of this rectangle. They chase slowly while the machine waits,
    /// chase fast during a spin and blink alternately on a win.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class LedBorder : MonoBehaviour
    {
        // Every fourth bulb is lit in a chase, so the bulb count must be a multiple of this to join up.
        private const int ChaseLength = 4;

        [SerializeField] private Image bulbPrefab;

        [Tooltip("Preferred distance between bulbs. Adjusted slightly so they fit evenly.")]
        [SerializeField] private float spacing = 48f;

        [Tooltip("Distance from the edge to the centre of a bulb.")]
        [SerializeField] private float inset = 13f;

        [SerializeField] private Color litColor = Color.yellow;
        [SerializeField] private Color unlitColor = Color.gray;

        [Header("Seconds between light changes")]
        [SerializeField] private float idleInterval = 0.4f;
        [SerializeField] private float spinInterval = 0.09f;
        [SerializeField] private float winInterval = 0.18f;

        private readonly List<Image> _bulbs = new List<Image>();
        private RectTransform _area;
        private Vector2 _arrangedSize;
        private float _interval;
        private float _timer;
        private int _step;
        private bool _isBlinking;

        private void Awake()
        {
            _area = (RectTransform)transform;
            ShowIdle();
        }

        public void ShowIdle() => SetPattern(idleInterval, false);
        public void ShowSpin() => SetPattern(spinInterval, false);
        public void ShowWin() => SetPattern(winInterval, true);

        private void SetPattern(float interval, bool isBlinking)
        {
            _interval = interval;
            _isBlinking = isBlinking;
        }

        private void Update()
        {
            // The canvas changes size with the browser window.
            if (_area.rect.size != _arrangedSize)
            {
                Arrange();
                Light();
            }

            _timer += Time.deltaTime;
            if (_timer >= _interval)
            {
                _timer = 0f;
                _step++;
                Light();
            }
        }

        private void Arrange()
        {
            Rect area = _area.rect;
            _arrangedSize = area.size;
            var path = new Rect(area.x + inset, area.y + inset, area.width - 2f * inset, area.height - 2f * inset);
            float length = 2f * (path.width + path.height);
            int count = Mathf.Max(1, Mathf.RoundToInt(length / spacing / ChaseLength)) * ChaseLength;

            while (_bulbs.Count < count)
            {
                _bulbs.Add(Instantiate(bulbPrefab, transform));
            }

            for (int i = 0; i < _bulbs.Count; i++)
            {
                _bulbs[i].gameObject.SetActive(i < count);
                _bulbs[i].transform.localPosition = PointOnEdge(path, length * i / count);
            }
        }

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

        private void Light()
        {
            for (int i = 0; i < _bulbs.Count; i++)
            {
                bool isLit = _isBlinking ? (i + _step) % 2 == 0 : i % ChaseLength == _step % ChaseLength;
                _bulbs[i].color = isLit ? litColor : unlitColor;
            }
        }
    }
}
