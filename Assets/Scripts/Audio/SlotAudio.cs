using UnityEngine;

namespace SlotMachine
{
    /// <summary>Plays the machine's sounds: one source for one-shots and one for the looping reel noise.</summary>
    public class SlotAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource effectSource;
        [SerializeField] private AudioSource spinLoopSource;

        [Header("Clips")]
        [SerializeField] private AudioClip lever;
        [SerializeField] private AudioClip reelStop;
        [SerializeField] private AudioClip win;
        [SerializeField] private AudioClip jackpot;

        public void PlayLever() => effectSource.PlayOneShot(lever);
        public void PlayReelStop() => effectSource.PlayOneShot(reelStop);
        public void PlayWin() => effectSource.PlayOneShot(win);
        public void PlayJackpot() => effectSource.PlayOneShot(jackpot);
        public void StartSpinLoop() => spinLoopSource.Play();
        public void StopSpinLoop() => spinLoopSource.Stop();
    }
}
