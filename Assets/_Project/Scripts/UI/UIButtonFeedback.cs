using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FortressOfNations.UI
{
    /// <summary>
    /// Ensures every button visibly responds to Normal, Hover, Pressed, and Disabled states.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class UIButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float hoverScale = 1.04f;
        [SerializeField] private float pressedScale = 0.96f;

        private Button _button;
        private Vector3 _baseScale = Vector3.one;
        private bool _isHovered;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _baseScale = transform.localScale;
        }

        private void OnDisable()
        {
            _isHovered = false;
            transform.localScale = _baseScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_button == null || !_button.interactable) return;
            _isHovered = true;
            transform.localScale = _baseScale * hoverScale;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            transform.localScale = _baseScale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_button == null || !_button.interactable) return;
            transform.localScale = _baseScale * pressedScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_button == null || !_button.interactable) return;
            transform.localScale = _isHovered ? _baseScale * hoverScale : _baseScale;
        }
    }
}
