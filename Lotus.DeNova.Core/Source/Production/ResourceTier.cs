    namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Уровень ресурса
    /// </summary>
    public enum TResourceTier
    {
        /// <summary>
        /// Природный узел (на карте)
        /// </summary>
        Node = 0,

        /// <summary>
        /// Сырье (добытое с карты)
        /// </summary>
        Raw = 1,

        /// <summary>
        /// Материал / Полуфабрикат
        /// </summary>
        Material = 2,

        /// <summary>
        /// Продукт / Изделие
        /// </summary>
        Product = 3
    }
}