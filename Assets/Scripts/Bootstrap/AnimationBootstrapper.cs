using DG.Tweening;
using UnityEngine;

namespace GreenFactory.Bootstrap
{
    /// <summary>
    /// Initializes DOTween once with project-wide pooling and safety defaults.
    /// </summary>
    public sealed class AnimationBootstrapper : MonoBehaviour
    {
        private static bool _isInitialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState() => _isInitialized = false;

        private void Awake()
        {
            Initialize();
        }

        public void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }

            _isInitialized = true;

            DOTween.Init(recycleAllByDefault: true, useSafeMode: true, logBehaviour: LogBehaviour.ErrorsOnly)
                .SetCapacity(tweenersCapacity: 2000, sequencesCapacity: 200);

            DOTween.defaultAutoPlay = AutoPlay.All;
            DOTween.defaultAutoKill = true;
            DOTween.defaultEaseType = Ease.OutQuad;
            DOTween.defaultLoopType = LoopType.Restart;
            DOTween.defaultTimeScaleIndependent = false;
            DOTween.defaultUpdateType = UpdateType.Normal;
        }
    }
}
