using System;
using FortressOfNations.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FortressOfNations.UI
{
    /// <summary>
    /// Bottom-bar tower card displaying icon, name, level, Damage, Range, Cooldown, cost, and button (FR-43).
    /// </summary>
    public class TowerCardUI : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI statsText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private Button actionButton;

        private TowerStats _stats;
        private Action<TowerStats> _onSelected;

        public void Bind(TowerStats stats, int level, int currentCoins, Action<TowerStats> onSelected)
        {
            _stats = stats;
            _onSelected = onSelected;

            if (stats == null) return;

            if (iconImage != null && stats.icon != null)
            {
                iconImage.sprite = stats.icon;
            }

            if (nameText != null) nameText.text = stats.towerName;
            if (levelText != null) levelText.text = $"Lv.{level}";
            if (statsText != null)
            {
                statsText.text = $"DMG {stats.damage:0.#} | RNG {stats.range:0.#} | CD {stats.cooldown:0.#}s";
            }

            if (costText != null) costText.text = $"{stats.buildCost} C";

            RefreshInteractable(currentCoins);

            if (actionButton != null)
            {
                actionButton.onClick.RemoveAllListeners();
                actionButton.onClick.AddListener(() => _onSelected?.Invoke(_stats));
            }
        }

        public void RefreshInteractable(int currentCoins)
        {
            if (actionButton != null && _stats != null)
            {
                actionButton.interactable = currentCoins >= _stats.buildCost;
            }
        }
    }
}
