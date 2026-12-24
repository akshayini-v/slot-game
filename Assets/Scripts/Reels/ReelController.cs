using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SlotGame
{
    /// <summary>
    /// One spinning reel. It uses only four symbol pictures and reuses them:
    /// when a picture leaves the bottom, it comes back at the top with a new symbol.
    /// </summary>
    public class ReelController : MonoBehaviour
    {
        // Strip positions when the reel is not moving: 0 = below, 1 = middle (the win line), 2 = above, 3 = hidden above.
        private const int MiddleIndex = 1;
        private const int SymbolsAtRest = 4;

        [SerializeField] private SymbolView[] views;
        [SerializeField] private float symbolSpacing = 104f;
        [SerializeField] private float symbolsPerSecond = 18f;

        // The symbols that will pass during the spin, from first to last.
        private readonly List<SymbolData> strip = new List<SymbolData>();
        private float position = MiddleIndex;

        public void ShowRandomSymbols(Func<SymbolData> pickSymbol)
        {
            strip.Clear();
            AddSymbols(SymbolsAtRest, pickSymbol);
            position = MiddleIndex;
            Draw();
        }

        /// <summary>Spins the reel and stops with <paramref name="result"/> on the win line.</summary>
        public IEnumerator Spin(SymbolData result, float duration, Func<SymbolData> pickSymbol, Action onStopped)
        {
            SetMiddleWinning(false);

            var motion = new ReelMotion(duration, symbolsPerSecond);
            PrepareStrip(result, motion.SymbolCount, pickSymbol);

            for (float time = 0f; time < motion.Duration; time += Time.deltaTime)
            {
                position = MiddleIndex + motion.GetDistance(time);
                Draw();
                yield return null;
            }

            position = MiddleIndex + motion.SymbolCount;
            Draw();
            onStopped?.Invoke();
        }

        public void PlayWinAnimation() => SetMiddleWinning(true);

        /// <summary>Keeps the symbols that are on screen now, then adds the new ones after them.</summary>
        private void PrepareStrip(SymbolData result, int symbolCount, Func<SymbolData> pickSymbol)
        {
            // Remove the symbols that passed in the last spin.
            strip.RemoveRange(0, Mathf.RoundToInt(position) - MiddleIndex);
            position = MiddleIndex;

            AddSymbols(symbolCount, pickSymbol);
            strip[MiddleIndex + symbolCount] = result;
        }

        private void AddSymbols(int count, Func<SymbolData> pickSymbol)
        {
            for (int i = 0; i < count; i++)
            {
                strip.Add(pickSymbol());
            }
        }

        /// <summary>Puts every picture in the right place for the current position.</summary>
        private void Draw()
        {
            int lowestIndex = Mathf.FloorToInt(position) - 1;

            for (int i = 0; i < views.Length; i++)
            {
                int stripIndex = lowestIndex + i;
                GetView(stripIndex).Show(strip[stripIndex], (stripIndex - position) * symbolSpacing);
            }
        }

        // The remainder (%) makes each picture jump from the bottom to the top when it leaves the screen.
        private SymbolView GetView(int stripIndex) => views[stripIndex % views.Length];

        private void SetMiddleWinning(bool isWinning)
        {
            GetView(Mathf.RoundToInt(position)).SetWinning(isWinning);
        }
    }
}
