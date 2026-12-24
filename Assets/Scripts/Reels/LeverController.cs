using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>The red lever. The player can click it to spin.</summary>
    public class LeverController : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image image;
        [SerializeField] private Sprite upSprite;
        [SerializeField] private Sprite downSprite;
        [SerializeField] private float timeDown = 0.35f;

        public event Action Pulled;

        private void Awake()
        {
            button.onClick.AddListener(() => Pulled?.Invoke());
        }

        public void SetInteractable(bool canPull) => button.interactable = canPull;

        public void PlayPullAnimation()
        {
            StopAllCoroutines();
            StartCoroutine(Pull());
        }

        private IEnumerator Pull()
        {
            image.sprite = downSprite;
            yield return new WaitForSeconds(timeDown);
            image.sprite = upSprite;
        }
    }
}
