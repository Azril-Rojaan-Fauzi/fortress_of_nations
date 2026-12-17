using System;
using UnityEngine;

namespace FortressOfNations.Economy
{
    /// <summary>
    /// Single source of truth for all coin additions and spending (PRD Section 9).
    /// </summary>
    public class CoinManager : MonoBehaviour
    {
        [SerializeField] private int startingCoins = 100;

        public int CurrentCoins { get; private set; }
        public int TotalCoinsEarned { get; private set; }

        public event Action<int> OnCoinChanged;
        public event Action<int> OnTotalEarnedChanged;

        private void Awake()
        {
            ResetCoins();
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;

            CurrentCoins += amount;
            TotalCoinsEarned += amount;
            OnCoinChanged?.Invoke(CurrentCoins);
            OnTotalEarnedChanged?.Invoke(TotalCoinsEarned);
        }

        public bool CanAfford(int amount)
        {
            return amount >= 0 && CurrentCoins >= amount;
        }

        public bool TrySpendCoins(int amount)
        {
            if (amount < 0 || CurrentCoins < amount)
            {
                return false;
            }

            CurrentCoins -= amount;
            OnCoinChanged?.Invoke(CurrentCoins);
            return true;
        }

        public void ResetCoins()
        {
            CurrentCoins = Mathf.Max(0, startingCoins);
            TotalCoinsEarned = 0;
            OnCoinChanged?.Invoke(CurrentCoins);
            OnTotalEarnedChanged?.Invoke(TotalCoinsEarned);
        }
    }
}
