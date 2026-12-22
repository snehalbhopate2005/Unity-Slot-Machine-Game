using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachineGame
{
    /// <summary>
    /// Controls an individual vertical reel, smooth deceleration animation, and weighted RNG outcome.
    /// </summary>
    public class Reel : MonoBehaviour
    {
        [Header("UI Slot References")]
        [SerializeField] private Image topSymbolImage;
        [SerializeField] private Image centerSymbolImage;
        [SerializeField] private Image bottomSymbolImage;

        [Header("Animation Settings")]
        [SerializeField] private float minSpinStepInterval = 0.04f;
        [SerializeField] private float maxSpinStepInterval = 0.16f;
        [SerializeField] private AnimationCurve decelerationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private List<SymbolData> availableSymbols = new List<SymbolData>();
        private SymbolData currentCenterSymbol;
        private bool isSpinning;

        public bool IsSpinning => isSpinning;
        public SymbolData CurrentCenterSymbol => currentCenterSymbol;

        public void SetSlotImages(Image top, Image center, Image bottom)
        {
            topSymbolImage = top;
            centerSymbolImage = center;
            bottomSymbolImage = bottom;
        }

        public void Initialize(List<SymbolData> symbols)
        {
            availableSymbols = symbols;
            if (availableSymbols == null || availableSymbols.Count == 0)
            {
                Debug.LogError($"[{gameObject.name}] No symbols assigned to Reel!");
                return;
            }

            SetDisplayedSymbols(
                GetWeightedRandomSymbol(),
                GetWeightedRandomSymbol(),
                GetWeightedRandomSymbol()
            );
        }

        public void StartSpin(float spinDuration, Action onSpinComplete = null)
        {
            if (isSpinning) return;
            StartCoroutine(SpinRoutine(spinDuration, onSpinComplete));
        }

        private IEnumerator SpinRoutine(float duration, Action onSpinComplete)
        {
            isSpinning = true;
            float elapsed = 0f;

            SymbolData targetOutcome = GetWeightedRandomSymbol();
            SymbolData prevTop = currentCenterSymbol != null ? currentCenterSymbol : GetWeightedRandomSymbol();
            SymbolData prevCenter = currentCenterSymbol != null ? currentCenterSymbol : GetWeightedRandomSymbol();

            while (elapsed < duration)
            {
                float normalizedTime = Mathf.Clamp01(elapsed / duration);
                float curveFactor = decelerationCurve.Evaluate(normalizedTime);
                float currentInterval = Mathf.Lerp(minSpinStepInterval, maxSpinStepInterval, curveFactor);

                SymbolData newTop = GetWeightedRandomSymbol();
                SetDisplayedSymbols(newTop, prevTop, prevCenter);

                prevCenter = prevTop;
                prevTop = newTop;

                yield return new WaitForSeconds(currentInterval);
                elapsed += currentInterval;
            }

            SetDisplayedSymbols(
                GetWeightedRandomSymbol(),
                targetOutcome,
                GetWeightedRandomSymbol()
            );

            isSpinning = false;
            onSpinComplete?.Invoke();
        }

        private SymbolData GetWeightedRandomSymbol()
        {
            int totalWeight = 0;
            foreach (SymbolData symbol in availableSymbols)
            {
                totalWeight += Mathf.Max(1, symbol.spawnWeight);
            }

            int randomRoll = UnityEngine.Random.Range(0, totalWeight);
            int cumulativeWeight = 0;

            foreach (SymbolData symbol in availableSymbols)
            {
                cumulativeWeight += Mathf.Max(1, symbol.spawnWeight);
                if (randomRoll < cumulativeWeight)
                {
                    return symbol;
                }
            }

            return availableSymbols[0];
        }

        private void SetDisplayedSymbols(SymbolData top, SymbolData center, SymbolData bottom)
        {
            currentCenterSymbol = center;
            if (topSymbolImage != null && top != null) topSymbolImage.sprite = top.symbolSprite;
            if (centerSymbolImage != null && center != null) centerSymbolImage.sprite = center.symbolSprite;
            if (bottomSymbolImage != null && bottom != null) bottomSymbolImage.sprite = bottom.symbolSprite;
        }
    }
}
