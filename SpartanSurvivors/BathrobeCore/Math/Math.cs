using Microsoft.Xna.Framework;

namespace BathrobeCore
{
    public class MathExtended
    {
        private static readonly Random RNG = new Random();

        /// <summary>
        /// Calculates a new <see cref="Vector2"/> with the component-wise minimum values from two given
        /// <see cref="Vector2"/> values.
        /// </summary>
        /// <param name="first">The first Vector2 value.</param>
        /// <param name="second">The second Vector2 value.</param>
        /// <returns>
        /// The calculated <see cref="Vector2"/> value with the component-wise minimum values.</returns>
        public static Vector2 CalculateMinimumVector2(Vector2 first, Vector2 second)
        {
            return new Vector2
            {
                X = first.X < second.X ? first.X : second.X,
                Y = first.Y < second.Y ? first.Y : second.Y
            };
        }

        /// <summary>
        /// Calculates a new <see cref="Vector2"/> with the component-wise minimum values from two given
        /// <see cref="Vector2"/> values.
        /// </summary>
        /// <param name="first">The first Vector2 value.</param>
        /// <param name="second">The second Vector2 value.</param>
        /// <param name="result">
        /// When this method returns, contains the calculated <see cref="Vector2"/> value with the component-wise minimum
        /// values. This parameter is passed uninitialized.
        /// </param>
        public static void CalculateMinimumVector2(Vector2 first, Vector2 second, out Vector2 result)
        {
            result.X = first.X < second.X ? first.X : second.X;
            result.Y = first.Y < second.Y ? first.Y : second.Y;
        }

        /// <summary>
        /// Calculates a new <see cref="Vector2"/> with the component-wise minimum values from two given
        /// <see cref="Vector2"/> values.
        /// </summary>
        /// <param name="first">The first Vector2 value.</param>
        /// <param name="second">The second Vector2 value.</param>
        /// <returns>The calculated <see cref="Vector2"/> value with the component-wise maximum values.</returns>
        public static Vector2 CalculateMaximumVector2(Vector2 first, Vector2 second)
        {
            return new Vector2
            {
                X = first.X > second.X ? first.X : second.X,
                Y = first.Y > second.Y ? first.Y : second.Y
            };
        }

        /// <summary>
        /// Calculates a new <see cref="Vector2"/> with the component-wise  values from two given
        /// <see cref="Vector2"/> values.
        /// </summary>
        /// <param name="first">The first Vector2 value.</param>
        /// <param name="second">The second Vector2 value.</param>
        /// <param name="result">
        /// When this method returns, contains the calculated <see cref="Vector2"/> value with the component-wise maximum
        /// values. This parameter is passed uninitialized.
        /// </param>
        public static void CalculateMaximumVector2(Vector2 first, Vector2 second, out Vector2 result)
        {
            result.X = first.X > second.X ? first.X : second.X;
            result.Y = first.Y > second.Y ? first.Y : second.Y;
        }

        public static Vector2 ConvertRadianToVector(double angleInRadians)
        {
            float x = (float)Math.Cos(angleInRadians);
            float y = (float)Math.Sin(angleInRadians);

            return new Vector2(x, y);
        }

        public static float DegToRad(float deg)
        {
            return deg * (float)Math.PI / 180.0f;
        }

        public static bool IsPowerOfTwo(ulong x)
        {
            return (x != 0) && ((x & (x - 1)) == 0);
        }

        public static float Clamp(float value, float min, float max)
        {
            return (value < min) ? min : (value > max) ? max : value;
        }

        public static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * Clamp(t, 0f, 1f);
        }

        public static float Lerp(float a, float b, float t, float duration)
        {
            return a + (b - a) * Clamp(t, 0f, duration);
        }

        public static double rLerp(float A, float B, float w)
        {
            var CS = (1 - w) * Math.Cos(A) + w * Math.Cos(B);
            var SN = (1 - w) * Math.Sin(A) + w * Math.Sin(B);
            return Math.Atan2(SN, CS);
        }

        public static float EaseIn(float t)
        {
            // Approximation of a cubic-bezier curve
            return t * t;
        }

        public static float EaseOut(float t)
        {
            return t * (2 - t);
        }

        public static float EaseInOut(float t)
        {
            return t < 0.5f ? 2 * t * t : -1 + (4 - 2 * t) * t;
        }

        public static float NextFloat(Random random)
        {
            double mantissa = (random.NextDouble() * 2.0) - 1.0;
            double exponent = System.Math.Pow(2.0, random.Next(-126, 128));
            return (float)(mantissa * exponent);
        }

        public static float Percentage(float percentage, float total)
        {
            if (percentage == 0f) return 0;
            return total * (percentage / 100);
        }

        public static float AdjustByPercentage(float percentage, float baseValue)
        {
            return baseValue * (percentage / 100f);
        }

        public static Vector2 GetRandomPositionInRectangle(RectangleF rectangle)
        {
            float minX = rectangle.X;
            float maxX = rectangle.X + rectangle.Width;
            float minY = rectangle.Y;
            float maxY = rectangle.Y + rectangle.Height;

            float x = (float)RNG.NextDouble() * (maxX - minX) + minX;
            float y = (float)RNG.NextDouble() * (maxY - minY) + minY;

            return new Vector2(x, y);
        }

        public static Vector2? GetRandomPositionInRectangleWithExclusions(RectangleF rectangle, List<RectangleF> exclusions, int maxRetries = 10)
        {
            float minX = rectangle.X;
            float maxX = rectangle.X + rectangle.Width;
            float minY = rectangle.Y;
            float maxY = rectangle.Y + rectangle.Height;

            Vector2? result = null;

            for (int i = 0; i < maxRetries; i++)
            {
                float x = (float)RNG.NextDouble() * (maxX - minX) + minX;
                float y = (float)RNG.NextDouble() * (maxY - minY) + minY;

                bool isValid = true;

                foreach (var exclusion in exclusions)
                {
                    if (x >= exclusion.X && x <= exclusion.X + exclusion.Width &&
                        y >= exclusion.Y && y <= exclusion.Y + exclusion.Height)
                    {
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    result = new Vector2(x, y);
                    break;
                }
            }

            // Return null if no valid position found within max retries
            return result;
        }
    }
}
