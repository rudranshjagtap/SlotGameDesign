using TMPro;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>A number that counts up or down to its new value instead of jumping.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public class RollingNumber : MonoBehaviour
    {
        [Tooltip("Seconds a change takes, however large it is.")]
        [SerializeField] private float duration = 0.6f;

        [Tooltip("C# number format. Sections split by ; are for positive, negative and zero.")]
        [SerializeField] private string format = "N0";

        private TMP_Text _label;
        private float _shown;
        private float _speed;
        private int _target;

        private void Awake()
        {
            _label = GetComponent<TMP_Text>();
            Refresh();
        }

        public void RollTo(int value)
        {
            _target = value;
            _speed = Mathf.Abs(value - _shown) / duration;
        }

        /// <summary>Shows the value at once, without counting.</summary>
        public void Set(int value)
        {
            _target = value;
            _shown = value;
            Refresh();
        }

        private void Update()
        {
            if (Mathf.Approximately(_shown, _target))
            {
                return;
            }

            _shown = Mathf.MoveTowards(_shown, _target, _speed * Time.deltaTime);
            Refresh();
        }

        private void Refresh()
        {
            // Set can be called before Awake when the object starts inactive.
            if (_label == null)
            {
                _label = GetComponent<TMP_Text>();
            }

            _label.text = Mathf.RoundToInt(_shown).ToString(format);
        }
    }
}
