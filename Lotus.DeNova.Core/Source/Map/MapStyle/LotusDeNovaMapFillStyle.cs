namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Вид заливки площадного объекта.
    /// </summary>
    public enum TMapFillKind
    {
        /// <summary>
        /// Без заливки.
        /// </summary>
        None = 0,

        /// <summary>
        /// Сплошная заливка цветом.
        /// </summary>
        Solid = 1,

        /// <summary>
        /// Заливка именованным паттерном (штриховка).
        /// </summary>
        Pattern = 2
    }

    /// <summary>
    /// Именованный паттерн заливки (3–4 пресета, реализуемые и в Unity, и в WPF).
    /// </summary>
    public enum TMapFillPattern
    {
        /// <summary>
        /// Паттерн не задан.
        /// </summary>
        None = 0,

        /// <summary>
        /// Диагональная штриховка.
        /// </summary>
        HatchDiagonal = 1,

        /// <summary>
        /// Перекрёстная штриховка.
        /// </summary>
        HatchCross = 2,

        /// <summary>
        /// Горизонтальная штриховка.
        /// </summary>
        HatchHorizontal = 3,

        /// <summary>
        /// Вертикальная штриховка.
        /// </summary>
        HatchVertical = 4
    }
}
