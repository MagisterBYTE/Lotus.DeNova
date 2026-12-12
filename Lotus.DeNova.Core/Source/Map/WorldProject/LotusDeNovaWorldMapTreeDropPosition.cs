namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Позиция drop в дереве обозревателя карты (платформо-независимо).
    /// </summary>
    public enum TWorldMapTreeDropPosition
    {
        /// <summary>
        /// Вставить перед целевым узлом (соседи).
        /// </summary>
        Before,

        /// <summary>
        /// Вставить после целевого узла (соседи).
        /// </summary>
        After,

        /// <summary>
        /// Вставить внутрь целевого узла (как дочерний).
        /// </summary>
        Into
    }
}
