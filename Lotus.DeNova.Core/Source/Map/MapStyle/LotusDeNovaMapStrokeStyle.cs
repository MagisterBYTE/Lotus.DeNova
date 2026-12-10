namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Пресет паттерна штриха линии (декларативно для Unity и WPF).
    /// </summary>
    public enum TMapStrokePattern
    {
        /// <summary>
        /// Сплошная линия.
        /// </summary>
        Solid = 0,

        /// <summary>
        /// Штриховая линия (дефолтный dash/gap).
        /// </summary>
        Dashed = 1,

        /// <summary>
        /// Пунктирная линия (дефолтный dot/gap).
        /// </summary>
        Dotted = 2,

        /// <summary>
        /// Произвольный паттерн из <c>DashPattern</c>.
        /// </summary>
        Custom = 3
    }

    /// <summary>
    /// Форма окончания линии.
    /// </summary>
    public enum TMapLineCap
    {
        /// <summary>
        /// Обрез по торцу.
        /// </summary>
        Butt = 0,

        /// <summary>
        /// Скругление.
        /// </summary>
        Round = 1,

        /// <summary>
        /// Квадратный выступ.
        /// </summary>
        Square = 2
    }

    /// <summary>
    /// Способ соединения сегментов линии.
    /// </summary>
    public enum TMapLineJoin
    {
        /// <summary>
        /// Острый угол (miter).
        /// </summary>
        Miter = 0,

        /// <summary>
        /// Скругление.
        /// </summary>
        Round = 1,

        /// <summary>
        /// Срез (bevel).
        /// </summary>
        Bevel = 2
    }

    /// <summary>
    /// Дефолтные dash-паттерны пресетов (мировые единицы, пары on/off).
    /// </summary>
    public static class XMapStrokePatterns
    {
        /// <summary>
        /// Дефолт для <see cref="TMapStrokePattern.Dashed"/>.
        /// </summary>
        public static readonly float[] Dashed = [4f, 3f];

        /// <summary>
        /// Дефолт для <see cref="TMapStrokePattern.Dotted"/>.
        /// </summary>
        public static readonly float[] Dotted = [1f, 2f];

        /// <summary>
        /// Развернуть эффективный dash-массив для рендерера.
        /// </summary>
        /// <param name="pattern">Пресет паттерна.</param>
        /// <param name="customDash">Пользовательский массив (для Custom или переопределения).</param>
        /// <returns>
        /// Массив пар on/off; <c>null</c> для сплошной линии.
        /// </returns>
        public static float[]? Resolve(TMapStrokePattern pattern, float[]? customDash)
        {
            if (customDash != null && customDash.Length > 0)
            {
                if (customDash.Length % 2 != 0)
                {
                    var even = new float[customDash.Length + 1];
                    Array.Copy(customDash, even, customDash.Length);
                    even[^1] = customDash[^1];
                    return even;
                }
                return customDash;
            }

            return pattern switch
            {
                TMapStrokePattern.Dashed => Dashed,
                TMapStrokePattern.Dotted => Dotted,
                TMapStrokePattern.Custom => null,
                _ => null
            };
        }
    }
}
