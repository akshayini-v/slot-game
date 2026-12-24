using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>Shows one symbol picture on a reel.</summary>
    [RequireComponent(typeof(Image), typeof(Animator))]
    public class SymbolView : MonoBehaviour
    {
        private static readonly int IsWinningParameter = Animator.StringToHash("IsWinning");

        [SerializeField] private Image image;
        [SerializeField] private Animator animator;
        [SerializeField] private RectTransform rectTransform;

        public void Show(SymbolData symbol, float yPosition)
        {
            if (image.sprite != symbol.Sprite)
            {
                image.sprite = symbol.Sprite;
            }

            rectTransform.anchoredPosition = new Vector2(0f, yPosition);
        }

        /// <summary>Starts or stops the "win" animation (Assets/Animations/SymbolWin).</summary>
        public void SetWinning(bool isWinning)
        {
            animator.SetBool(IsWinningParameter, isWinning);
        }
    }
}
