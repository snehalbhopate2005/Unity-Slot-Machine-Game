using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SlotMachineGame
{
    /// <summary>
    /// Central controller managing reels, balance/bet economy, staggered spins, and payouts.
    /// </summary>
    public class SlotMachineManager : MonoBehaviour
    {
        [Header("Game Configuration")]
        [SerializeField] private List<Reel> reels = new List<Reel>();
        [SerializeField] private List<SymbolData> symbolPool = new List<SymbolData>();

        [Header("Economy Settings")]
        [SerializeField] private int startingBalance = 1000;
        [SerializeField] private int minBet = 10;
        [SerializeField] private int maxBet = 100;
        [SerializeField] private int betStep = 10;

        [Header("Reel Timing")]
        [SerializeField] private float baseSpinDuration = 1.5f;
        [SerializeField] private float staggerDelayPerReel = 0.35f;

        [Header("References")]
        [SerializeField] private UIManager uiManager;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip spinStartClip;
        [SerializeField] private AudioClip reelStopClip;
        [SerializeField] private AudioClip winClip;

        private int currentBalance;
        private int currentBet;
        private bool isRoundActive;

        public int CurrentBalance => currentBalance;
        public int CurrentBet => currentBet;
        public bool IsRoundActive => isRoundActive;

        public void ConfigureReferences(List<Reel> reelList, List<SymbolData> symbols, UIManager ui, AudioSource source, AudioClip spinClip, AudioClip stopClip, AudioClip jackpotClip)
        {
            reels = reelList;
            symbolPool = symbols;
            uiManager = ui;
            audioSource = source;
            spinStartClip = spinClip;
            reelStopClip = stopClip;
            winClip = jackpotClip;
        }

        private void Start()
        {
            currentBalance = startingBalance;
            currentBet = minBet;

            foreach (Reel reel in reels)
            {
                reel.Initialize(symbolPool);
            }

            if (uiManager != null)
            {
                uiManager.UpdateBalanceDisplay(currentBalance);
                uiManager.UpdateBetDisplay(currentBet);
                uiManager.ShowStatusMessage("Press SPIN to play!");
            }
        }

        public void RequestSpin()
        {
            if (isRoundActive) return;

            if (currentBalance < currentBet)
            {
                uiManager?.ShowStatusMessage("Insufficient balance! Lower your bet.");
                return;
            }

            StartCoroutine(ExecuteSpinRound());
        }

        public void IncreaseBet()
        {
            if (isRoundActive) return;
            currentBet = Mathf.Min(maxBet, currentBet + betStep);
            uiManager?.UpdateBetDisplay(currentBet);
        }

        public void DecreaseBet()
        {
            if (isRoundActive) return;
            currentBet = Mathf.Max(minBet, currentBet - betStep);
            uiManager?.UpdateBetDisplay(currentBet);
        }

        public void ResetBalance()
        {
            if (isRoundActive) return;
            currentBalance = startingBalance;
            uiManager?.UpdateBalanceDisplay(currentBalance);
            uiManager?.ShowStatusMessage("Balance refilled! Press SPIN.");
        }

        private IEnumerator ExecuteSpinRound()
        {
            isRoundActive = true;
            currentBalance -= currentBet;

            uiManager?.UpdateBalanceDisplay(currentBalance);
            uiManager?.SetControlsInteractable(false);
            uiManager?.ShowStatusMessage("Spinning...");

            PlaySound(spinStartClip);

            int completedReels = 0;

            for (int i = 0; i < reels.Count; i++)
            {
                float reelDuration = baseSpinDuration + (i * staggerDelayPerReel);
                reels[i].StartSpin(reelDuration, () =>
                {
                    completedReels++;
                    PlaySound(reelStopClip);
                });
            }

            yield return new WaitUntil(() => completedReels >= reels.Count);

            EvaluateWinCondition();

            isRoundActive = false;
            uiManager?.SetControlsInteractable(true);
        }

        private void EvaluateWinCondition()
        {
            if (reels.Count == 0) return;

            SymbolData referenceSymbol = null;
            bool isWin = true;

            foreach (Reel reel in reels)
            {
                SymbolData landed = reel.CurrentCenterSymbol;
                if (landed == null)
                {
                    isWin = false;
                    break;
                }

                if (landed.isWild) continue;

                if (referenceSymbol == null)
                {
                    referenceSymbol = landed;
                }
                else if (landed != referenceSymbol)
                {
                    isWin = false;
                    break;
                }
            }

            if (isWin && referenceSymbol == null)
            {
                referenceSymbol = reels[0].CurrentCenterSymbol;
            }

            if (isWin && referenceSymbol != null)
            {
                int payout = currentBet * referenceSymbol.payoutMultiplier;
                currentBalance += payout;

                uiManager?.UpdateBalanceDisplay(currentBalance);
                uiManager?.ShowWinFeedback(referenceSymbol.symbolName, payout);
                PlaySound(winClip);
            }
            else
            {
                uiManager?.ShowStatusMessage("No match. Try again!");
            }
        }

        private void PlaySound(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
