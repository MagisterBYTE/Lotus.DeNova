namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Тип депозита
    /// </summary>
    public enum TResourceDepositType
    { 
        /// <summary>
        /// Россыпь (легко добыть, мало запасов)
        /// </summary>
        Placer,

        /// <summary>
        /// Пласт (уголь, соль, известняк)
        /// </summary>
        Seam,

        /// <summary>
        /// Жила (глубокая руда, самоцветы)
        /// </summary>
        Vein,

        /// <summary>
        /// Аномалия (упавший метеорит, выход кристаллита)
        /// </summary>
        Anomaly,

        /// <summary>
        /// Лесной массив (породы деревьев + побочный промысел)
        /// </summary>
        Forest,

        /// <summary>
        /// Живой узел (пастбище, логово пауков, кладка жуков)
        /// </summary>
        Living,

        /// <summary>
        /// Пашня / сад (зерно, технические культуры, хмельники)
        /// </summary>
        Field
    }
}