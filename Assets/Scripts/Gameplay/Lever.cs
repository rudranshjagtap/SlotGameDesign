using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SlotMachine
{
    /// <summary>The lever on the side of the machine. Reports pulls and plays the pull animation.</summary>
    public class Lever : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private Animation pullAnimation;

        /// <summary>Raised when the player grabs the lever.</summary>
        public event Action Pulled;

        public void OnPointerDown(PointerEventData eventData)
        {
            Pulled?.Invoke();
        }

        public void PlayPull()
        {
            pullAnimation.Play();
        }
    }
}
