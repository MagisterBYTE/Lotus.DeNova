namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Тип геометрии объекта карты.
    /// </summary>
    public enum TMapObjectGeometryType
    {
        /// <summary>
        /// Площадной объект (одна или несколько ячеек).
        /// </summary>
        Area = 0,

        /// <summary>
        /// Линейный объект.
        /// </summary>
        Linear = 1,

        /// <summary>
        /// Точечный объект.
        /// </summary>
        Point = 2,

        /// <summary>
        /// Группирующий список объектов (сам не рисуется).
        /// </summary>
        List = 3,

        /// <summary>
        /// Текстовый объект (точка или вдоль пути).
        /// </summary>
        Text = 4
    }
}

