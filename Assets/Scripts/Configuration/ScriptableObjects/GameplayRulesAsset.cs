using GreenFactory.Domain;
using UnityEngine;

namespace GreenFactory.Configuration
{
    /// <summary>
    /// Versioned gameplay rules without dedicated Excel columns.
    /// </summary>
    [CreateAssetMenu(fileName = "GameplayRules", menuName = "GreenFactory/Config/Gameplay Rules")]
    public sealed class GameplayRulesAsset : ScriptableObject
    {
        [SerializeField] private string _configVersion = "cai_rang_v3_3";
        [SerializeField] private float _binWarningRatio = 0.8f;
        [SerializeField] private float _maxTrashSpawnProgress = 0.7f;
        [SerializeField] private float _bossCountdownSeconds = 3f;
        [SerializeField] private int _orderFreeRefreshEveryBursts = 3;
        [SerializeField] private float _restWarningSeconds = 3f;
        [SerializeField] private float _touchDragOffsetY = -50f;

        public GameplayRulesData ToDomainData()
        {
            return new GameplayRulesData(
                _configVersion,
                _binWarningRatio,
                _maxTrashSpawnProgress,
                _bossCountdownSeconds,
                _orderFreeRefreshEveryBursts,
                _restWarningSeconds,
                _touchDragOffsetY);
        }
    }
}
