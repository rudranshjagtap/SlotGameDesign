using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SlotMachine
{
    /// <summary>
    /// The lever on the side of the machine. The player drags the ball down: it resists at first and gets
    /// lighter on the way. Letting go too early springs it back, and a simple click does nothing.
    /// </summary>
    public class Lever : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("Parts")]
        [SerializeField] private RectTransform ball;
        [SerializeField] private RectTransform rod;
        [SerializeField] private Animation pullAnimation;

        [Header("Travel")]
        [SerializeField] private float ballTopHeight = 387.7f;
        [SerializeField] private float ballBottomHeight = -79.6f;

        [Tooltip("How far the pointer has to move for a full pull.")]
        [SerializeField] private float dragDistance = 400f;

        [Tooltip("Share of a full pull that starts the spin.")]
        [SerializeField, Range(0.1f, 1f)] private float triggerPoint = 0.8f;

        [Header("Weight")]
        [Tooltip("1 follows the pointer evenly. Higher values resist more at the start of the pull.")]
        [SerializeField, Min(1f)] private float heaviness = 2f;

        [Tooltip("How quickly the lever catches up with the pointer at the top and at the bottom.")]
        [SerializeField] private float followSpeedAtTop = 6f;
        [SerializeField] private float followSpeedAtBottom = 22f;

        [Tooltip("How quickly the lever returns when it is let go too early.")]
        [SerializeField] private float springBackSpeed = 12f;

        /// <summary>Moment the lever reaches the bottom in the pull animation, in seconds.</summary>
        private const float AnimationBottomTime = 0.22f;

        private bool _isHeld;
        private float _grabHeight;
        private float _pull;       // 0 is up, 1 is all the way down.
        private float _targetPull;

        /// <summary>Raised when the player has pulled the lever far enough.</summary>
        public event Action Pulled;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (pullAnimation.isPlaying)
            {
                return;
            }

            _isHeld = true;
            _targetPull = _pull;
            _grabHeight = PointerHeight(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_isHeld)
            {
                float drag = (_grabHeight - PointerHeight(eventData)) / dragDistance;
                _targetPull = ResistedPull(drag, heaviness);
            }
        }

        public void OnPointerUp(PointerEventData eventData) => LetGo();

        /// <summary>Finishes the pull from wherever the lever is now, then returns it to the top.</summary>
        public void PlayPull()
        {
            // The animation eases down with a smoothstep curve; its inverse finds the moment that matches the pull.
            float progress = 0.5f - Mathf.Sin(Mathf.Asin(1f - 2f * _pull) / 3f);

            pullAnimation.Play();
            pullAnimation[pullAnimation.clip.name].time = progress * AnimationBottomTime;
            _pull = 0f;
            LetGo();
        }

        /// <summary>Turns pointer travel (0..1) into lever travel (0..1), moving little at first and more later.</summary>
        public static float ResistedPull(float drag, float heaviness)
        {
            return Mathf.Pow(Mathf.Clamp01(drag), heaviness);
        }

        private void Update()
        {
            if (pullAnimation.isPlaying)
            {
                return;
            }

            float speed = _isHeld ? Mathf.Lerp(followSpeedAtTop, followSpeedAtBottom, _pull) : springBackSpeed;

            // Exponential smoothing gives the same lag at any frame rate.
            _pull = Mathf.Lerp(_pull, _targetPull, 1f - Mathf.Exp(-speed * Time.deltaTime));
            ball.anchoredPosition = new Vector2(ball.anchoredPosition.x, Mathf.Lerp(ballTopHeight, ballBottomHeight, _pull));
            rod.localScale = new Vector3(1f, Mathf.Max(0.01f, 1f - _pull), 1f);

            if (_isHeld && _pull >= triggerPoint)
            {
                LetGo();
                Pulled?.Invoke();
            }
        }

        private void LetGo()
        {
            _isHeld = false;
            _targetPull = 0f;
        }

        private float PointerHeight(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)transform, eventData.position, eventData.pressEventCamera, out Vector2 point);
            return point.y;
        }
    }
}
