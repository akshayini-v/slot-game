using UnityEngine;

namespace SlotGame
{
    /// <summary>Plays all the sounds of the game.</summary>
    public class SoundManager : MonoBehaviour
    {
        [Header("Audio sources")]
        [SerializeField] private AudioSource effectsSource;
        [SerializeField] private AudioSource spinLoopSource;

        [Header("Clips")]
        [SerializeField] private AudioClip leverClip;
        [SerializeField] private AudioClip reelStopClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip jackpotClip;

        public void PlayLever() => effectsSource.PlayOneShot(leverClip);
        public void PlayReelStop() => effectsSource.PlayOneShot(reelStopClip);
        public void PlayWin(bool isBigWin) => effectsSource.PlayOneShot(isBigWin ? jackpotClip : winClip);
        public void StartSpinLoop() => spinLoopSource.Play();
        public void StopSpinLoop() => spinLoopSource.Stop();
    }
}
