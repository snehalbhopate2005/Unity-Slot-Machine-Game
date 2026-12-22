using UnityEngine;
using UnityEngine.UI;

namespace SlotMachineGame
{
    /// <summary>
    /// Handles all HUD text updates, button interactivity, and win celebrations.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Text Elements")]
        [SerializeField] private Text balanceText;
        [SerializeField] private Text betText;
        [SerializeField] private Text statusText;

        [Header("Buttons")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button increaseBetButton;
        [SerializeField] private Button decreaseBetButton;

        [Header("Effects")]
        [SerializeField] private ParticleSystem winParticleEffect;

        public void ConfigureUI(Text balance, Text bet, Text status, Button spin, Button incBet, Button decBet)
        {
            balanceText = balance;
            betText = bet;
            statusText = status;
            spinButton = spin;
            increaseBetButton = incBet;
            decreaseBetButton = decBet;
        }

        public void UpdateBalanceDisplay(int balance)
        {
            if (balanceText != null) balanceText.text = $"Balance: ${balance}";
        }

        public void UpdateBetDisplay(int bet)
        {
            if (betText != null) betText.text = $"Bet: ${bet}";
        }

        public void ShowStatusMessage(string message)
        {
            if (statusText != null) statusText.text = message;
        }

        public void ShowWinFeedback(string symbolName, int payoutAmount)
        {
            ShowStatusMessage($"JACKPOT! 3x {symbolName} - Won ${payoutAmount}!");
            if (winParticleEffect != null) winParticleEffect.Play();
        }

        public void SetControlsInteractable(bool interactable)
        {
            if (spinButton != null) spinButton.interactable = interactable;
            if (increaseBetButton != null) increaseBetButton.interactable = interactable;
            if (decreaseBetButton != null) decreaseBetButton.interactable = interactable;
        }
    }
}
