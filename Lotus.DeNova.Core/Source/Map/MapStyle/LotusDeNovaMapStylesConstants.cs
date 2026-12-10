namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Описание системного пресета стиля карты (FMG style preset).
    /// </summary>
    /// <param name="Id">Идентификатор пресета (имя файла без расширения).</param>
    /// <param name="NameRu">Отображаемое имя (локаль FMG ru).</param>
    /// <param name="NameEn">Отображаемое имя (английское, как в FMG id-labels).</param>
    /// <param name="FileName">Имя JSON-файла пресета.</param>
    public readonly record struct MapStylePresetInfo(
        string Id,
        string NameRu,
        string NameEn,
        string FileName);

    /// <summary>
    /// Константы системных пресетов стиля FMG
    /// (<c>default</c>, <c>ink</c>, <c>ancient</c>, … <c>monochrome</c>).
    /// </summary>
    public static class MapStylesConstants
    {
        #region Ids
        /// <summary>Стандартный.</summary>
        public const string DefaultId = "default";

        /// <summary>Чернила.</summary>
        public const string InkId = "ink";

        /// <summary>Старинный.</summary>
        public const string AncientId = "ancient";

        /// <summary>Пепельное дерево.</summary>
        public const string CinderwoodId = "cinderwood";

        /// <summary>Чистый.</summary>
        public const string CleanId = "clean";

        /// <summary>Атлас.</summary>
        public const string AtlasId = "atlas";

        /// <summary>Светлый.</summary>
        public const string LightId = "light";

        /// <summary>Бледный.</summary>
        public const string PaleId = "pale";

        /// <summary>Акварель.</summary>
        public const string WatercolorId = "watercolor";

        /// <summary>Морозный.</summary>
        public const string FrostbiteId = "frostbite";

        /// <summary>Мрачный.</summary>
        public const string GloomId = "gloom";

        /// <summary>Тёмные моря.</summary>
        public const string DarkSeasId = "darkSeas";

        /// <summary>Киберпанк.</summary>
        public const string CyberpunkId = "cyberpunk";

        /// <summary>Ночь.</summary>
        public const string NightId = "night";

        /// <summary>Монохром.</summary>
        public const string MonochromeId = "monochrome";
        #endregion

        #region Presets
        /// <summary>Стандартный.</summary>
        public static readonly MapStylePresetInfo Default =
            new(DefaultId, "Стандартный", "Default", "default.json");

        /// <summary>Чернила.</summary>
        public static readonly MapStylePresetInfo Ink =
            new(InkId, "Чернила", "Ink", "ink.json");

        /// <summary>Старинный.</summary>
        public static readonly MapStylePresetInfo Ancient =
            new(AncientId, "Старинный", "Ancient", "ancient.json");

        /// <summary>Пепельное дерево.</summary>
        public static readonly MapStylePresetInfo Cinderwood =
            new(CinderwoodId, "Пепельное дерево", "Cinderwood", "cinderwood.json");

        /// <summary>Чистый.</summary>
        public static readonly MapStylePresetInfo Clean =
            new(CleanId, "Чистый", "Clean", "clean.json");

        /// <summary>Атлас.</summary>
        public static readonly MapStylePresetInfo Atlas =
            new(AtlasId, "Атлас", "Atlas", "atlas.json");

        /// <summary>Светлый.</summary>
        public static readonly MapStylePresetInfo Light =
            new(LightId, "Светлый", "Light", "light.json");

        /// <summary>Бледный.</summary>
        public static readonly MapStylePresetInfo Pale =
            new(PaleId, "Бледный", "Pale", "pale.json");

        /// <summary>Акварель.</summary>
        public static readonly MapStylePresetInfo Watercolor =
            new(WatercolorId, "Акварель", "Watercolor", "watercolor.json");

        /// <summary>Морозный.</summary>
        public static readonly MapStylePresetInfo Frostbite =
            new(FrostbiteId, "Морозный", "Frostbite", "frostbite.json");

        /// <summary>Мрачный.</summary>
        public static readonly MapStylePresetInfo Gloom =
            new(GloomId, "Мрачный", "Gloom", "gloom.json");

        /// <summary>Тёмные моря.</summary>
        public static readonly MapStylePresetInfo DarkSeas =
            new(DarkSeasId, "Тёмные моря", "Dark Seas", "darkSeas.json");

        /// <summary>Киберпанк.</summary>
        public static readonly MapStylePresetInfo Cyberpunk =
            new(CyberpunkId, "Киберпанк", "Cyberpunk", "cyberpunk.json");

        /// <summary>Ночь.</summary>
        public static readonly MapStylePresetInfo Night =
            new(NightId, "Ночь", "Night", "night.json");

        /// <summary>Монохром.</summary>
        public static readonly MapStylePresetInfo Monochrome =
            new(MonochromeId, "Монохром", "Monochrome", "monochrome.json");
        #endregion

        #region Catalog
        /// <summary>
        /// Все системные пресеты в порядке галереи FMG.
        /// </summary>
        public static readonly IReadOnlyList<MapStylePresetInfo> SystemPresets =
        [
            Default,
            Ink,
            Ancient,
            Cinderwood,
            Clean,
            Atlas,
            Light,
            Pale,
            Watercolor,
            Frostbite,
            Gloom,
            DarkSeas,
            Cyberpunk,
            Night,
            Monochrome
        ];

        /// <summary>
        /// Найти пресет по идентификатору (без учёта регистра).
        /// </summary>
        /// <param name="id">Идентификатор, например <c>darkSeas</c>.</param>
        /// <returns>Пресет или <c>null</c>.</returns>
        public static MapStylePresetInfo? FindById(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            for (var i = 0; i < SystemPresets.Count; i++)
            {
                if (string.Equals(SystemPresets[i].Id, id, StringComparison.OrdinalIgnoreCase))
                    return SystemPresets[i];
            }

            return null;
        }

        /// <summary>
        /// Проверить, является ли идентификатор системным пресетом.
        /// </summary>
        public static bool IsSystemPreset(string? id) => FindById(id).HasValue;

        /// <summary>
        /// Создать набор стилей слоёв с реальными параметрами из FMG-пресета.
        /// </summary>
        /// <param name="presetId">Идентификатор пресета (<see cref="CleanId"/>, <see cref="InkId"/>, …).</param>
        public static MapStylePresetPack CreatePack(string presetId)
        {
            if (string.IsNullOrWhiteSpace(presetId))
                throw new ArgumentException("Preset id is required.", nameof(presetId));

            if (string.Equals(presetId, DefaultId, StringComparison.OrdinalIgnoreCase))
                return MapStyleDefault.Create();
            if (string.Equals(presetId, InkId, StringComparison.OrdinalIgnoreCase))
                return MapStyleInk.Create();
            if (string.Equals(presetId, AncientId, StringComparison.OrdinalIgnoreCase))
                return MapStyleAncient.Create();
            if (string.Equals(presetId, CinderwoodId, StringComparison.OrdinalIgnoreCase))
                return MapStyleCinderwood.Create();
            if (string.Equals(presetId, CleanId, StringComparison.OrdinalIgnoreCase))
                return MapStyleClean.Create();
            if (string.Equals(presetId, AtlasId, StringComparison.OrdinalIgnoreCase))
                return MapStyleAtlas.Create();
            if (string.Equals(presetId, LightId, StringComparison.OrdinalIgnoreCase))
                return MapStyleLight.Create();
            if (string.Equals(presetId, PaleId, StringComparison.OrdinalIgnoreCase))
                return MapStylePale.Create();
            if (string.Equals(presetId, WatercolorId, StringComparison.OrdinalIgnoreCase))
                return MapStyleWatercolor.Create();
            if (string.Equals(presetId, FrostbiteId, StringComparison.OrdinalIgnoreCase))
                return MapStyleFrostbite.Create();
            if (string.Equals(presetId, GloomId, StringComparison.OrdinalIgnoreCase))
                return MapStyleGloom.Create();
            if (string.Equals(presetId, DarkSeasId, StringComparison.OrdinalIgnoreCase))
                return MapStyleDarkSeas.Create();
            if (string.Equals(presetId, CyberpunkId, StringComparison.OrdinalIgnoreCase))
                return MapStyleCyberpunk.Create();
            if (string.Equals(presetId, NightId, StringComparison.OrdinalIgnoreCase))
                return MapStyleNight.Create();
            if (string.Equals(presetId, MonochromeId, StringComparison.OrdinalIgnoreCase))
                return MapStyleMonochrome.Create();

            throw new ArgumentException($"Unknown system style preset <{presetId}>.", nameof(presetId));
        }
        #endregion
    }
}
