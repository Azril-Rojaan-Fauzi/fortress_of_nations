using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FortressOfNations.UI
{
    /// <summary>
    /// World-space HUD above each enemy showing Name, HP, Armor, Cost, and HP bar (FR-22).
    /// </summary>
    public class EnemyWorldUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI statsText;
        [SerializeField] private Image hpFillImage;

        public void SetEnemyInfo(string enemyName, float currentHp, float maxHp, float armor, int cost)
        {
            if (nameText != null)
            {
                nameText.text = enemyName;
            }

            UpdateHealth(currentHp, maxHp, armor, cost);
        }

        public void UpdateHealth(float currentHp, float maxHp, float armor, int cost)
        {
            float clampedHp = Mathf.Max(0f, currentHp);
            float ratio = maxHp > 0f ? Mathf.Clamp01(clampedHp / maxHp) : 0f;

            if (hpFillImage != null)
            {
                hpFillImage.fillAmount = ratio;
            }

            if (statsText != null)
            {
                int armorPct = Mathf.RoundToInt(armor * 100f);
                statsText.text = $"HP {Mathf.CeilToInt(clampedHp)} | Arm {armorPct}% | Cost {cost}";
            }
        }
    }
}
