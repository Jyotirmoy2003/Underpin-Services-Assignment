using UnityEngine;

namespace SlotGame.Presentation
{
    /// <summary>All sounds of the game. Callers name the moment, not the audio clip.</summary>
    public sealed class SoundPlayer : MonoBehaviour
    {
        private const string MutedKey = "SlotGame.Muted";

        [SerializeField] private AudioSource _effects;
        [SerializeField] private AudioSource _spinLoop;

        [Header("Clips")]
        [SerializeField] private AudioClip _buttonClick;
        [SerializeField] private AudioClip _denied;
        [SerializeField] private AudioClip _leverPull;
        [SerializeField] private AudioClip _reelStop;
        [SerializeField] private AudioClip _smallWin;
        [SerializeField] private AudioClip _bigWin;
        [SerializeField] private AudioClip _jackpot;
        [SerializeField] private AudioClip _freeSpins;
        [SerializeField] private AudioClip _coinPayout;

        public bool IsMuted { get; private set; }

        private void Awake() => SetMuted(PlayerPrefs.GetInt(MutedKey, 0) == 1);

        public void ToggleMuted()
        {
            SetMuted(!IsMuted);
            PlayerPrefs.SetInt(MutedKey, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void PlayClick() => _effects.PlayOneShot(_buttonClick);
        public void PlayDenied() => _effects.PlayOneShot(_denied);
        public void PlayLever() => _effects.PlayOneShot(_leverPull);
        public void PlayReelStop() => _effects.PlayOneShot(_reelStop);
        public void PlayFreeSpins() => _effects.PlayOneShot(_freeSpins);
        public void StartSpinLoop() => _spinLoop.Play();
        public void StopSpinLoop() => _spinLoop.Stop();

        public void PlayWin(WinTier tier)
        {
            switch (tier)
            {
                case WinTier.Small:
                    _effects.PlayOneShot(_smallWin);
                    break;
                case WinTier.Big:
                    _effects.PlayOneShot(_bigWin);
                    _effects.PlayOneShot(_coinPayout);
                    break;
                case WinTier.Jackpot:
                    _effects.PlayOneShot(_jackpot);
                    _effects.PlayOneShot(_coinPayout);
                    break;
            }
        }

        private void SetMuted(bool isMuted)
        {
            IsMuted = isMuted;
            _effects.mute = isMuted;
            _spinLoop.mute = isMuted;
        }
    }
}
