using UnityEngine;

namespace SlotGame
{
    /// <summary>
    /// The settings of one symbol (for example "Cherry").
    /// Each symbol is an asset file, so the game can be balanced in the Inspector without changing code.
    /// </summary>
    [CreateAssetMenu(menuName = "Slot Game/Symbol", fileName = "NewSymbol")]
    public class SymbolData : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private Sprite sprite;

        [Tooltip("How often the symbol appears. A bigger number means more often.")]
        [SerializeField, Min(1)] private int weight = 1;

        [Tooltip("Three of this symbol pay: bet x this number.")]
        [SerializeField, Min(0)] private int payoutMultiplier = 1;

        [Tooltip("A Wild can replace any other symbol.")]
        [SerializeField] private bool isWild;

        public string DisplayName => displayName;
        public Sprite Sprite => sprite;
        public int Weight => weight;
        public int PayoutMultiplier => payoutMultiplier;
        public bool IsWild => isWild;
    }
}
