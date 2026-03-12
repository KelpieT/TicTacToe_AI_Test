using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TicTacToe.Settings
{
    /// <summary>
    /// ScriptableObject that holds all Addressable references and tuning
    /// values for the TicTacToe module — injected via Zenject.
    /// </summary>
    [CreateAssetMenu(
        fileName = "TicTacToeSettings",
        menuName  = "TicTacToe/Settings")]
    public class TicTacToeSettings : ScriptableObject
    {
        [Header("Prefab References")]
        public AssetReference ViewPrefabReference;
        public AssetReference CellPrefabReference;

        [Header("Tuning")]
        [Tooltip("Seconds the AI 'thinks' before placing its mark.")]
        [Range(0.1f, 2f)]
        public float AIDelay = 0.6f;
    }
}