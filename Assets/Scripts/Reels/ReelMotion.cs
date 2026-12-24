using System;

namespace SlotGame
{
    /// <summary>
    /// The maths of one reel spin. It answers: "after t seconds, how many symbols has the reel moved?"
    /// The reel speeds up, runs at full speed, slows down, goes a little too far, then moves back into place.
    /// Because the end point is a whole number, the symbol always stops exactly in the middle.
    /// </summary>
    public class ReelMotion
    {
        private const float SpeedUpTime = 0.25f;
        private const float SlowDownTime = 0.6f;
        private const float SettleTime = 0.18f;
        private const float Overshoot = 0.16f; // in symbols

        private readonly float moveTime;
        private readonly float topSpeed;

        /// <param name="duration">Total time in seconds.</param>
        /// <param name="symbolsPerSecond">The wanted top speed. It is adjusted a little to stop on a whole symbol.</param>
        public ReelMotion(float duration, float symbolsPerSecond)
        {
            Duration = Math.Max(duration, SpeedUpTime + SlowDownTime + SettleTime);
            moveTime = Duration - SettleTime;

            // Distance = the area under the speed graph (a triangle, a rectangle and a triangle).
            float timeAtTopSpeed = moveTime - (SpeedUpTime + SlowDownTime) / 2f;
            SymbolCount = Math.Max(1, (int)Math.Round(symbolsPerSecond * timeAtTopSpeed));
            topSpeed = (SymbolCount + Overshoot) / timeAtTopSpeed;
        }

        public float Duration { get; }

        /// <summary>How many symbols pass during the whole spin.</summary>
        public int SymbolCount { get; }

        public float GetDistance(float time)
        {
            if (time <= 0f)
            {
                return 0f;
            }

            if (time < SpeedUpTime)
            {
                return topSpeed * time * time / (2f * SpeedUpTime);
            }

            if (time < moveTime - SlowDownTime)
            {
                return topSpeed * (time - SpeedUpTime / 2f);
            }

            if (time < moveTime)
            {
                float timeLeft = moveTime - time;
                return SymbolCount + Overshoot - topSpeed * timeLeft * timeLeft / (2f * SlowDownTime);
            }

            if (time < Duration)
            {
                float progress = (time - moveTime) / SettleTime;
                float smooth = progress * progress * (3f - 2f * progress);
                return SymbolCount + Overshoot * (1f - smooth);
            }

            return SymbolCount;
        }
    }
}
