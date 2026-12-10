namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Набор стилей слоёв одного системного пресета FMG
    /// (биомы, озёра, реки, государства, провинции, поселения, океан).
    /// </summary>
    public sealed class MapStylePresetPack
    {
        /// <summary>
        /// Создать набор стилей пресета.
        /// </summary>
        public MapStylePresetPack(
            string id,
            string name,
            MapStyleArea biomes,
            MapStyleArea lakes,
            MapStyleLine rivers,
            MapStyleArea states,
            MapStyleArea provinces,
            MapStylePoint settlements,
            MapStyleArea ocean)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Biomes = biomes ?? throw new ArgumentNullException(nameof(biomes));
            Lakes = lakes ?? throw new ArgumentNullException(nameof(lakes));
            Rivers = rivers ?? throw new ArgumentNullException(nameof(rivers));
            States = states ?? throw new ArgumentNullException(nameof(states));
            Provinces = provinces ?? throw new ArgumentNullException(nameof(provinces));
            Settlements = settlements ?? throw new ArgumentNullException(nameof(settlements));
            Ocean = ocean ?? throw new ArgumentNullException(nameof(ocean));
        }

        /// <summary>Идентификатор пресета (<c>clean</c>, <c>ink</c>, …).</summary>
        public string Id { get; }

        /// <summary>Отображаемое имя.</summary>
        public string Name { get; }

        /// <summary>Стиль слоя биомов.</summary>
        public MapStyleArea Biomes { get; }

        /// <summary>Стиль слоя озёр.</summary>
        public MapStyleArea Lakes { get; }

        /// <summary>Стиль слоя рек.</summary>
        public MapStyleLine Rivers { get; }

        /// <summary>Стиль слоя государств.</summary>
        public MapStyleArea States { get; }

        /// <summary>Стиль слоя провинций.</summary>
        public MapStyleArea Provinces { get; }

        /// <summary>Стиль слоя поселений.</summary>
        public MapStylePoint Settlements { get; }

        /// <summary>Стиль океана / фона воды.</summary>
        public MapStyleArea Ocean { get; }

        /// <summary>
        /// Все стили пакета (для регистрации в <see cref="MapData"/>).
        /// </summary>
        public IEnumerable<MapStyleBase> EnumerateStyles()
        {
            yield return Biomes;
            yield return Lakes;
            yield return Rivers;
            yield return States;
            yield return Provinces;
            yield return Settlements;
            yield return Ocean;
        }
    }
}
