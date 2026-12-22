using UnityEngine;

namespace SlotMachineGame
{
    /// <summary>
    /// ScriptableObject defining the properties, payout multiplier, and RNG weight of a slot symbol.
    /// </summary>
    [CreateAssetMenu(fileName = "NewSymbolData", menuName = "Slot Machine/Symbol Data")]
    public class SymbolData : ScriptableObject
    {
        [Header("Symbol Identity")]
        public string symbolName;
        public Sprite symbolSprite;

        [Header("Payout & Rules")]
        [Min(1)] public int payoutMultiplier = 2;
        public bool isWild = false;
        [Min(1)] public int spawnWeight = 10;
    }
}
