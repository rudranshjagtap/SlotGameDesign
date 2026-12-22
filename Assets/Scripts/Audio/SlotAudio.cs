using UnityEngine;

namespace SlotMachine
{
    /// <summary>Plays the machine's sounds: one source for one-shots and one for the looping reel noise.</summary>
    public class SlotAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource effectSource;
        [SerializeField] private AudioSource spinLoopSource;

        [Header("Clips")]
        [SerializeField] private AudioClip leverPull;
        [SerializeField] private AudioClip leverLatch;
        [SerializeField] private AudioClip leverReturn;
        [SerializeField] private AudioClip reelStop;
        [SerializeField] private AudioClip win;
        [SerializeField] private AudioClip jackpot;
        [SerializeField] private AudioClip outOfCredits;
        [SerializeField] private AudioClip button;
        [SerializeField] private AudioClip betChange;

        public void PlayLeverPull() => effectSource.PlayOneShot(leverPull);
        public void PlayLeverLatch() => effectSource.PlayOneShot(leverLatch);
        public void PlayLeverReturn() => effectSource.PlayOneShot(leverReturn);
        public void PlayReelStop() => effectSource.PlayOneShot(reelStop);
        public void PlayWin() => effectSource.PlayOneShot(win);
        public void PlayJackpot() => effectSource.PlayOneShot(jackpot);
        public void PlayOutOfCredits() => effectSource.PlayOneShot(outOfCredits);

        // Called from the buttons' On Click events in the scene.
        public void PlayButton() => effectSource.PlayOneShot(button);
        public void PlayBetChange() => effectSource.PlayOneShot(betChange);

        public void StartSpinLoop() => spinLoopSource.Play();
        public void StopSpinLoop() => spinLoopSource.Stop();
    }
}
