using System;
using TMPro;
using UnityEngine;

namespace FortressOfNations.UI
{
    /// <summary>
    /// Floating "+N" coin popup spawned when an enemy is defeated (FR-24).
    /// </summary>
    public class FloatingCoinText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI amountText;
        [SerializeField] private float floatSpeed = 1.2f;
        [SerializeField] private float lifetime = 0.85f;

        private float _elapsed;
        private Color _baseColor;
        private Action<FloatingCoinText> _onComplete;

        private void Awake()
        {
            if (amountText != null)
            {
                _baseColor = amountText.color;
            }
        }

        public void Show(int coinAmount, Vector3 worldPos, Action<FloatingCoinText> onComplete = null)
        {
            transform.position = worldPos;
            _elapsed = 0f;
            _onComplete = onComplete;

            if (amountText != null)
            {
                amountText.text = $"+{coinAmount}";
                amountText.color = _baseColor;
            }

            gameObject.SetActive(true);
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            transform.position += Vector3.up * (floatSpeed * Time.deltaTime);

            if (amountText != null)
            {
                Color c = _baseColor;
                c.a = Mathf.Clamp01(1f - (_elapsed / lifetime));
                amountText.color = c;
            }

            if (_elapsed >= lifetime)
            {
                gameObject.SetActive(false);
                _onComplete?.Invoke(this);
            }
        }
    }
}
