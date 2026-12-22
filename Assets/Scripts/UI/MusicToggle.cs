using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine
{
    /// <summary>Button that turns the background music on and off. Sound effects keep playing.</summary>
    [RequireComponent(typeof(Button))]
    public class MusicToggle : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private TMP_Text label;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Toggle);
        }

        private void Toggle()
        {
            musicSource.mute = !musicSource.mute;
            label.text = musicSource.mute ? "MUSIC OFF" : "MUSIC ON";
        }
    }
}
