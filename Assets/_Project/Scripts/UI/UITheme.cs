using UnityEngine;

namespace FortressOfNations.UI
{
    /// <summary>
    /// Centralized color palette from PRD Section 10.
    /// </summary>
    [CreateAssetMenu(fileName = "UITheme", menuName = "Fortress of Nations/UI/Theme")]
    public class UITheme : ScriptableObject
    {
        [Header("PRD Palette")]
        public Color backgroundPanel = new Color(0.106f, 0.141f, 0.188f, 1f); // #1B2430
        public Color panelSurface = new Color(0.145f, 0.192f, 0.255f, 0.95f);
        public Color coinReward = new Color(0.949f, 0.639f, 0.227f, 1f);      // #F2A33A
        public Color playerDefense = new Color(0.290f, 0.639f, 0.875f, 1f);   // #4AA3DF
        public Color dangerHp = new Color(0.839f, 0.271f, 0.271f, 1f);        // #D64545

        [Header("Text & Button States")]
        public Color textPrimary = Color.white;
        public Color textMuted = new Color(0.76f, 0.81f, 0.87f, 1f);
        public Color buttonNormal = new Color(0.20f, 0.27f, 0.36f, 1f);
        public Color buttonHover = new Color(0.290f, 0.639f, 0.875f, 1f);
        public Color buttonPressed = new Color(0.18f, 0.45f, 0.66f, 1f);
        public Color buttonDisabled = new Color(0.15f, 0.18f, 0.22f, 0.6f);
    }
}
