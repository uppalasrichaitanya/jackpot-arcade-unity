using UnityEngine;

namespace Jackpot
{
    public static class ReelMotion
    {
        // Integrate a speed ramp, a constant-speed section, and a longer braking ramp.
        public static float Distance(float time, float duration, float steps)
        {
            const float acceleration = 0.16f;
            const float brakeStart = 0.64f;
            const float braking = 1f - brakeStart;
            const float total = 0.5f * acceleration + brakeStart - acceleration + 0.5f * braking;
            float progress = Mathf.Clamp01(time / duration);

            if (progress <= acceleration)
                return steps * progress * progress / (2f * acceleration * total);

            if (progress <= brakeStart)
                return steps * (progress - acceleration / 2f) / total;

            float remaining = 1f - progress;
            return steps * (1f - remaining * remaining / (2f * braking * total));
        }
    }
}
