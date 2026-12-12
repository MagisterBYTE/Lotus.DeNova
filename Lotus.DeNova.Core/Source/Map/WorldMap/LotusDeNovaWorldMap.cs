namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Карта мира: <see cref="MapData"/> с типизированными списками природы/политики
    /// и заранее созданными слоями.
    /// </summary>
    public class WorldMap : MapData
    {
        #region Const
        /// <summary>
        /// Идентификатор слоя биомов.
        /// </summary>
        public const string BiomesLayerId = "biomes";

        /// <summary>
        /// Идентификатор слоя рек.
        /// </summary>
        public const string RiversLayerId = "rivers";

        /// <summary>
        /// Идентификатор слоя озёр.
        /// </summary>
        public const string LakesLayerId = "lakes";

        /// <summary>
        /// Идентификатор слоя государств.
        /// </summary>
        public const string StatesLayerId = "states";

        /// <summary>
        /// Идентификатор слоя провинций.
        /// </summary>
        public const string ProvincesLayerId = "provinces";

        /// <summary>
        /// Идентификатор слоя поселений.
        /// </summary>
        public const string SettlementsLayerId = "settlements";

        /// <summary>
        /// Шаблон текстового представления.
        /// </summary>
        private const string ToStringFormat = "WorldMap B:{0} R:{1} L:{2} S:{3} P:{4} Sett:{5}";
        #endregion

        #region Fields
        /// <summary>
        /// Биомы.
        /// </summary>
        private readonly List<BiomeObject> _biomes = new();

        /// <summary>
        /// Реки.
        /// </summary>
        private readonly List<RiverObject> _rivers = new();

        /// <summary>
        /// Озёра.
        /// </summary>
        private readonly List<LakeObject> _lakes = new();

        /// <summary>
        /// Государства.
        /// </summary>
        private readonly List<StateObject> _states = new();

        /// <summary>
        /// Провинции.
        /// </summary>
        private readonly List<ProvinceObject> _provinces = new();

        /// <summary>
        /// Поселения.
        /// </summary>
        private readonly List<SettlementObject> _settlements = new();

        /// <summary>
        /// Игровые ячейки карты мира.
        /// </summary>
        private readonly List<WorldMapCell> _cells = new();
        #endregion

        #region Properties
        /// <summary>
        /// Слой биомов.
        /// </summary>
        public MapLayer BiomesLayer { get; }

        /// <summary>
        /// Слой рек.
        /// </summary>
        public MapLayer RiversLayer { get; }

        /// <summary>
        /// Слой озёр.
        /// </summary>
        public MapLayer LakesLayer { get; }

        /// <summary>
        /// Слой государств.
        /// </summary>
        public MapLayer StatesLayer { get; }

        /// <summary>
        /// Слой провинций.
        /// </summary>
        public MapLayer ProvincesLayer { get; }

        /// <summary>
        /// Слой поселений.
        /// </summary>
        public MapLayer SettlementsLayer { get; }

        /// <summary>
        /// Биомы карты мира.
        /// </summary>
        public IReadOnlyList<BiomeObject> Biomes => _biomes;

        /// <summary>
        /// Реки карты мира.
        /// </summary>
        public IReadOnlyList<RiverObject> Rivers => _rivers;

        /// <summary>
        /// Озёра карты мира.
        /// </summary>
        public IReadOnlyList<LakeObject> Lakes => _lakes;

        /// <summary>
        /// Государства карты мира.
        /// </summary>
        public IReadOnlyList<StateObject> States => _states;

        /// <summary>
        /// Провинции карты мира.
        /// </summary>
        public IReadOnlyList<ProvinceObject> Provinces => _provinces;

        /// <summary>
        /// Поселения карты мира.
        /// </summary>
        public IReadOnlyList<SettlementObject> Settlements => _settlements;

        /// <summary>
        /// Игровые ячейки (климат / покрытие).
        /// </summary>
        public IReadOnlyList<WorldMapCell> Cells => _cells;

        /// <summary>
        /// Число биомов.
        /// </summary>
        public int BiomeCount => _biomes.Count;

        /// <summary>
        /// Число рек.
        /// </summary>
        public int RiverCount => _rivers.Count;

        /// <summary>
        /// Число озёр.
        /// </summary>
        public int LakeCount => _lakes.Count;

        /// <summary>
        /// Число государств.
        /// </summary>
        public int StateCount => _states.Count;

        /// <summary>
        /// Число провинций.
        /// </summary>
        public int ProvinceCount => _provinces.Count;

        /// <summary>
        /// Число поселений.
        /// </summary>
        public int SettlementCount => _settlements.Count;

        /// <summary>
        /// Число игровых ячеек.
        /// </summary>
        public int CellCount => _cells.Count;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать карту мира со слоями природы и политики.
        /// </summary>
        public WorldMap()
        {
            BiomesLayer = new MapLayer(BiomesLayerId) { Name = "Biomes", Order = 0 };
            RiversLayer = new MapLayer(RiversLayerId) { Name = "Rivers", Order = 10 };
            LakesLayer = new MapLayer(LakesLayerId) { Name = "Lakes", Order = 20 };
            StatesLayer = new MapLayer(StatesLayerId) { Name = "States", Order = 30 };
            ProvincesLayer = new MapLayer(ProvincesLayerId) { Name = "Provinces", Order = 40 };
            SettlementsLayer = new MapLayer(SettlementsLayerId) { Name = "Settlements", Order = 50 };

            AddLayer(BiomesLayer);
            AddLayer(RiversLayer);
            AddLayer(LakesLayer);
            AddLayer(StatesLayer);
            AddLayer(ProvincesLayer);
            AddLayer(SettlementsLayer);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Текстовое представление карты мира.
        /// </summary>
        /// <returns>Строка по <see cref="ToStringFormat"/>.</returns>
        public override string ToString() =>
            string.Format(
                ToStringFormat,
                _biomes.Count,
                _rivers.Count,
                _lakes.Count,
                _states.Count,
                _provinces.Count,
                _settlements.Count);
        #endregion

        #region Object methods
        /// <inheritdoc />
        public override void AddObject(MapObject mapObject)
        {
            base.AddObject(mapObject);
            RegisterTypedObject(mapObject);
        }

        /// <inheritdoc />
        public override bool RemoveObject(MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            UnregisterTypedObject(mapObject);
            return base.RemoveObject(mapObject);
        }

        /// <inheritdoc />
        public override void ClearObjects()
        {
            ClearTypedLists();
            BiomesLayer.Clear();
            RiversLayer.Clear();
            LakesLayer.Clear();
            StatesLayer.Clear();
            ProvincesLayer.Clear();
            SettlementsLayer.Clear();
            base.ClearObjects();
        }
        #endregion

        #region Biome methods
        /// <summary>
        /// Добавить биом (в реестр объектов и слой биомов).
        /// </summary>
        /// <param name="biome">Объект биома.</param>
        public void AddBiome(BiomeObject biome) => AddObject(biome);

        /// <summary>
        /// Удалить биом.
        /// </summary>
        /// <param name="biome">Объект биома.</param>
        /// <returns><c>true</c>, если удалён.</returns>
        public bool RemoveBiome(BiomeObject biome) => RemoveObject(biome);
        #endregion

        #region River methods
        /// <summary>
        /// Добавить реку (в реестр объектов и слой рек).
        /// </summary>
        /// <param name="river">Объект реки.</param>
        public void AddRiver(RiverObject river) => AddObject(river);

        /// <summary>
        /// Удалить реку.
        /// </summary>
        /// <param name="river">Объект реки.</param>
        /// <returns><c>true</c>, если удалена.</returns>
        public bool RemoveRiver(RiverObject river) => RemoveObject(river);
        #endregion

        #region Lake methods
        /// <summary>
        /// Добавить озеро (в реестр объектов и слой озёр).
        /// </summary>
        /// <param name="lake">Объект озера.</param>
        public void AddLake(LakeObject lake) => AddObject(lake);

        /// <summary>
        /// Удалить озеро.
        /// </summary>
        /// <param name="lake">Объект озера.</param>
        /// <returns><c>true</c>, если удалено.</returns>
        public bool RemoveLake(LakeObject lake) => RemoveObject(lake);
        #endregion

        #region State methods
        /// <summary>
        /// Добавить государство (в реестр объектов и слой государств).
        /// </summary>
        /// <param name="state">Объект государства.</param>
        public void AddState(StateObject state) => AddObject(state);

        /// <summary>
        /// Удалить государство.
        /// </summary>
        /// <param name="state">Объект государства.</param>
        /// <returns><c>true</c>, если удалено.</returns>
        public bool RemoveState(StateObject state) => RemoveObject(state);
        #endregion

        #region Province methods
        /// <summary>
        /// Добавить провинцию (в реестр объектов и слой провинций).
        /// </summary>
        /// <param name="province">Объект провинции.</param>
        public void AddProvince(ProvinceObject province) => AddObject(province);

        /// <summary>
        /// Удалить провинцию.
        /// </summary>
        /// <param name="province">Объект провинции.</param>
        /// <returns><c>true</c>, если удалена.</returns>
        public bool RemoveProvince(ProvinceObject province) => RemoveObject(province);
        #endregion

        #region Settlement methods
        /// <summary>
        /// Добавить поселение (в реестр объектов и слой поселений).
        /// </summary>
        /// <param name="settlement">Объект поселения.</param>
        public void AddSettlement(SettlementObject settlement) => AddObject(settlement);

        /// <summary>
        /// Удалить поселение.
        /// </summary>
        /// <param name="settlement">Объект поселения.</param>
        /// <returns><c>true</c>, если удалено.</returns>
        public bool RemoveSettlement(SettlementObject settlement) => RemoveObject(settlement);
        #endregion

        #region Style methods
        /// <summary>
        /// Зарегистрировать стили системного пресета (цвета, opacity, blur из FMG JSON)
        /// и назначить их объектам по слоям.
        /// </summary>
        /// <param name="presetId">Идентификатор пресета, например <see cref="MapStylesConstants.CleanId"/>.</param>
        /// <returns>Число обновлённых объектов.</returns>
        public int ApplySystemPresetStyle(string presetId)
        {
            var pack = MapStylesConstants.CreatePack(presetId);
            foreach (var style in pack.EnumerateStyles())
                EnsureStyle(style);

            var count = 0;
            count += BiomesLayer.ApplyStyle(pack.Biomes);
            count += LakesLayer.ApplyStyle(pack.Lakes);
            count += RiversLayer.ApplyStyle(pack.Rivers);
            count += StatesLayer.ApplyStyle(pack.States);
            count += ProvincesLayer.ApplyStyle(pack.Provinces);
            count += SettlementsLayer.ApplyStyle(pack.Settlements);
            return count;
        }

        /// <summary>
        /// Назначить объектам реальные параметры стиля «Чистый» (<c>clean.json</c>).
        /// </summary>
        /// <returns>Число обновлённых объектов.</returns>
        public int ApplyCleanStyle() =>
            ApplySystemPresetStyle(MapStylesConstants.CleanId);
        #endregion

        #region Cell methods
        /// <summary>
        /// Добавить игровую ячейку.
        /// </summary>
        /// <param name="cell">Ячейка.</param>
        public void AddCell(WorldMapCell cell)
        {
            ArgumentNullException.ThrowIfNull(cell);
            if (_cells.Contains(cell))
                return;

            _cells.Add(cell);
            OnPropertyChanged(nameof(Cells));
            OnPropertyChanged(nameof(CellCount));
        }

        /// <summary>
        /// Очистить реестр игровых ячеек.
        /// </summary>
        public void ClearCells()
        {
            if (_cells.Count == 0)
                return;

            _cells.Clear();
            OnPropertyChanged(nameof(Cells));
            OnPropertyChanged(nameof(CellCount));
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Зарегистрировать типизированный объект в списке и слое.
        /// </summary>
        private void RegisterTypedObject(MapObject mapObject)
        {
            switch (mapObject)
            {
                case BiomeObject biome:
                    if (_biomes.Contains(biome))
                        return;
                    BiomesLayer.Add(biome);
                    _biomes.Add(biome);
                    OnPropertyChanged(nameof(Biomes));
                    OnPropertyChanged(nameof(BiomeCount));
                    break;

                case RiverObject river:
                    if (_rivers.Contains(river))
                        return;
                    RiversLayer.Add(river);
                    _rivers.Add(river);
                    OnPropertyChanged(nameof(Rivers));
                    OnPropertyChanged(nameof(RiverCount));
                    break;

                case LakeObject lake:
                    if (_lakes.Contains(lake))
                        return;
                    LakesLayer.Add(lake);
                    _lakes.Add(lake);
                    OnPropertyChanged(nameof(Lakes));
                    OnPropertyChanged(nameof(LakeCount));
                    break;

                case StateObject state:
                    if (_states.Contains(state))
                        return;
                    StatesLayer.Add(state);
                    _states.Add(state);
                    OnPropertyChanged(nameof(States));
                    OnPropertyChanged(nameof(StateCount));
                    break;

                case ProvinceObject province:
                    if (_provinces.Contains(province))
                        return;
                    ProvincesLayer.Add(province);
                    _provinces.Add(province);
                    OnPropertyChanged(nameof(Provinces));
                    OnPropertyChanged(nameof(ProvinceCount));
                    break;

                case SettlementObject settlement:
                    if (_settlements.Contains(settlement))
                        return;
                    SettlementsLayer.Add(settlement);
                    _settlements.Add(settlement);
                    OnPropertyChanged(nameof(Settlements));
                    OnPropertyChanged(nameof(SettlementCount));
                    break;
            }
        }

        /// <summary>
        /// Снять типизированный объект со списка и слоя.
        /// </summary>
        private void UnregisterTypedObject(MapObject mapObject)
        {
            switch (mapObject)
            {
                case BiomeObject biome:
                    if (!_biomes.Remove(biome))
                        return;
                    BiomesLayer.Remove(biome);
                    OnPropertyChanged(nameof(Biomes));
                    OnPropertyChanged(nameof(BiomeCount));
                    break;

                case RiverObject river:
                    if (!_rivers.Remove(river))
                        return;
                    RiversLayer.Remove(river);
                    OnPropertyChanged(nameof(Rivers));
                    OnPropertyChanged(nameof(RiverCount));
                    break;

                case LakeObject lake:
                    if (!_lakes.Remove(lake))
                        return;
                    LakesLayer.Remove(lake);
                    OnPropertyChanged(nameof(Lakes));
                    OnPropertyChanged(nameof(LakeCount));
                    break;

                case StateObject state:
                    if (!_states.Remove(state))
                        return;
                    StatesLayer.Remove(state);
                    OnPropertyChanged(nameof(States));
                    OnPropertyChanged(nameof(StateCount));
                    break;

                case ProvinceObject province:
                    if (!_provinces.Remove(province))
                        return;
                    ProvincesLayer.Remove(province);
                    OnPropertyChanged(nameof(Provinces));
                    OnPropertyChanged(nameof(ProvinceCount));
                    break;

                case SettlementObject settlement:
                    if (!_settlements.Remove(settlement))
                        return;
                    SettlementsLayer.Remove(settlement);
                    OnPropertyChanged(nameof(Settlements));
                    OnPropertyChanged(nameof(SettlementCount));
                    break;
            }
        }

        /// <summary>
        /// Очистить все типизированные списки.
        /// </summary>
        private void ClearTypedLists()
        {
            if (_biomes.Count > 0)
            {
                _biomes.Clear();
                OnPropertyChanged(nameof(Biomes));
                OnPropertyChanged(nameof(BiomeCount));
            }

            if (_rivers.Count > 0)
            {
                _rivers.Clear();
                OnPropertyChanged(nameof(Rivers));
                OnPropertyChanged(nameof(RiverCount));
            }

            if (_lakes.Count > 0)
            {
                _lakes.Clear();
                OnPropertyChanged(nameof(Lakes));
                OnPropertyChanged(nameof(LakeCount));
            }

            if (_states.Count > 0)
            {
                _states.Clear();
                OnPropertyChanged(nameof(States));
                OnPropertyChanged(nameof(StateCount));
            }

            if (_provinces.Count > 0)
            {
                _provinces.Clear();
                OnPropertyChanged(nameof(Provinces));
                OnPropertyChanged(nameof(ProvinceCount));
            }

            if (_settlements.Count > 0)
            {
                _settlements.Clear();
                OnPropertyChanged(nameof(Settlements));
                OnPropertyChanged(nameof(SettlementCount));
            }
        }
        #endregion
    }
}
