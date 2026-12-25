using System.Collections.Generic;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class ConveyorSfxPlayer : MonoBehaviour
    {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _baleTap;
        [SerializeField] private AudioClip _baleBreak;
        [SerializeField] private AudioClip _clawGrab;
        [SerializeField] private AudioClip _binCorrect;
        [SerializeField] private AudioClip _binWrong;
        [SerializeField] private AudioClip _binFull;
        [SerializeField] private AudioClip _pitFall;
        [SerializeField] private AudioClip _waveStart;
        [SerializeField] private float _coalesceMs = 60f;

        private readonly Dictionary<AudioClip, float> _lastPlayedTimeByClip = new Dictionary<AudioClip, float>();

        public void SetCoalesceMs(float coalesceMs)
        {
            _coalesceMs = Mathf.Max(0f, coalesceMs);
        }

        public void PlayBaleTap() => PlayCoalesced(_baleTap);
        public void PlayBaleBreak() => PlayCoalesced(_baleBreak);
        public void PlayClawGrab() => PlayCoalesced(_clawGrab);
        public void PlayBinCorrect() => PlayCoalesced(_binCorrect);
        public void PlayBinWrong() => PlayCoalesced(_binWrong);
        public void PlayBinFull() => PlayCoalesced(_binFull);
        public void PlayPitFall() => PlayCoalesced(_pitFall);
        public void PlayWaveStart() => PlayCoalesced(_waveStart);

        private void PlayCoalesced(AudioClip clip)
        {
            if (_audioSource == null || clip == null)
            {
                return;
            }

            float now = Time.unscaledTime;
            if (_lastPlayedTimeByClip.TryGetValue(clip, out float lastTime) &&
                (now - lastTime) * 1000f < _coalesceMs)
            {
                return;
            }

            _lastPlayedTimeByClip[clip] = now;
            _audioSource.PlayOneShot(clip);
        }
    }
}
