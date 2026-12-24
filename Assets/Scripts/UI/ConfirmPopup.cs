using System;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>A window with a question and two buttons: YES and NO.</summary>
    public class ConfirmPopup : MonoBehaviour
    {
        [SerializeField] private Text questionText;
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;

        public void Show(string question, Action onYes)
        {
            questionText.text = question;

            // Remove the old actions first. If not, an earlier question could also run.
            yesButton.onClick.RemoveAllListeners();
            noButton.onClick.RemoveAllListeners();

            yesButton.onClick.AddListener(() =>
            {
                Hide();
                onYes?.Invoke();
            });
            noButton.onClick.AddListener(Hide);

            gameObject.SetActive(true);
        }

        private void Hide() => gameObject.SetActive(false);
    }
}
