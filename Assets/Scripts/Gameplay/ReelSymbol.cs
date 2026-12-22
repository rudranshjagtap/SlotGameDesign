using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>One symbol image on a reel. Reels recycle a handful of these instead of building a long strip.</summary>
    public class ReelSymbol : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private Animation winAnimation;

        /// <summary>The position on the endless reel strip that this image currently shows.</summary>
        public int StripIndex { get; private set; }

        public void Show(SymbolDefinition symbol, int stripIndex)
        {
            image.sprite = symbol.Sprite;
            StripIndex = stripIndex;
        }

        public void SetHeight(float y)
        {
            transform.localPosition = new Vector3(0f, y, 0f);
        }

        public void PlayWinAnimation()
        {
            winAnimation.Play();
        }

        public void StopWinAnimation()
        {
            winAnimation.Stop();
            transform.localScale = Vector3.one;
        }
    }
}
