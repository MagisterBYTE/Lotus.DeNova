using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Карта мира: типизированные сущности и опциональный <see cref="MapData"/> со слоями.
    /// </summary>
    public class WorldMap : PropertyChangedBase, ILotusViewModelBuilder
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
        /// Опциональный документ карты.
        /// </summary>
        private MapData? _data;

        /// <summary>
        /// Имя документа мира.
        /// </summary>
        private string? _name;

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

        /// <summary>
        /// Слои по умолчанию (если в <see cref="Data"/> ещё нет слоя с тем же id).
        /// </summary>
        private readonly MapLayer _biomesLayer;
        private readonly MapLayer _riversLayer;
        private readonly MapLayer _lakesLayer;
        private readonly MapLayer _statesLayer;
        private readonly MapLayer _provincesLayer;
        private readonly MapLayer _settlementsLayer;
        #endregion

        #region Properties
        /// <summary>
        /// Опциональный набор данных карты (поля, слои, объекты отображения).
        /// </summary>
        public MapData? Data
        {
            get => _data;
            set
            {
                if (ReferenceEquals(_data, value))
                    return;
                _data = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Имя документа карты мира.
        /// </summary>
        public string? Name
        {
            get => _name;
            set
            {
                if (_name == value)
                    return;
                _name = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Слой биомов (из <see cref="Data"/> при наличии, иначе слой по умолчанию).
        /// </summary>
        public MapLayer BiomesLayer => Data?.FindLayer(BiomesLayerId) ?? _biomesLayer;

        /// <summary>
        /// Слой рек.
        /// </summary>
        public MapLayer RiversLayer => Data?.FindLayer(RiversLayerId) ?? _riversLayer;

        /// <summary>
        /// Слой озёр.
        /// </summary>
        public MapLayer LakesLayer => Data?.FindLayer(LakesLayerId) ?? _lakesLayer;

        /// <summary>
        /// Слой государств.
        /// </summary>
        public MapLayer StatesLayer => Data?.FindLayer(StatesLayerId) ?? _statesLayer;

        /// <summary>
        /// Слой провинций.
        /// </summary>
        public MapLayer ProvincesLayer => Data?.FindLayer(ProvincesLayerId) ?? _provincesLayer;

        /// <summary>
        /// Слой поселений.
        /// </summary>
        public MapLayer SettlementsLayer => Data?.FindLayer(SettlementsLayerId) ?? _settlementsLayer;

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
            Data = new MapData();

            _biomesLayer = new MapLayer(BiomesLayerId) { Name = "Biomes", Order = 0 };
            _riversLayer = new MapLayer(RiversLayerId) { Name = "Rivers", Order = 10 };
            _lakesLayer = new MapLayer(LakesLayerId) { Name = "Lakes", Order = 20 };
            _statesLayer = new MapLayer(StatesLayerId) { Name = "States", Order = 30 };
            _provincesLayer = new MapLayer(ProvincesLayerId) { Name = "Provinces", Order = 40 };
            _settlementsLayer = new MapLayer(SettlementsLayerId) { Name = "Settlements", Order = 50 };

            Data.AddLayer(_biomesLayer);
            Data.AddLayer(_riversLayer);
            Data.AddLayer(_lakesLayer);
            Data.AddLayer(_statesLayer);
            Data.AddLayer(_provincesLayer);
            Data.AddLayer(_settlementsLayer);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Текстовое представление карты мира.
        /// </summary>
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

        #region Biome methods
        /// <summary>
        /// Добавить биом (в список сущностей и, при наличии, в <see cref="Data"/> / слой).
        /// </summary>
        public void AddBiome(BiomeObject biome) =>
            AddEntity(biome, _biomes, BiomesLayer, nameof(Biomes), nameof(BiomeCount));

        /// <summary>
        /// Удалить биом.
        /// </summary>
        public bool RemoveBiome(BiomeObject biome) =>
            RemoveEntity(biome, _biomes, BiomesLayer, nameof(Biomes), nameof(BiomeCount));
        #endregion

        #region River methods
        /// <summary>
        /// Добавить реку.
        /// </summary>
        public void AddRiver(RiverObject river) =>
            AddEntity(river, _rivers, RiversLayer, nameof(Rivers), nameof(RiverCount));

        /// <summary>
        /// Удалить реку.
        /// </summary>
        public bool RemoveRiver(RiverObject river) =>
            RemoveEntity(river, _rivers, RiversLayer, nameof(Rivers), nameof(RiverCount));
        #endregion

        #region Lake methods
        /// <summary>
        /// Добавить озеро.
        /// </summary>
        public void AddLake(LakeObject lake) =>
            AddEntity(lake, _lakes, LakesLayer, nameof(Lakes), nameof(LakeCount));

        /// <summary>
        /// Удалить озеро.
        /// </summary>
        public bool RemoveLake(LakeObject lake) =>
            RemoveEntity(lake, _lakes, LakesLayer, nameof(Lakes), nameof(LakeCount));
        #endregion

        #region State methods
        /// <summary>
        /// Добавить государство.
        /// </summary>
        public void AddState(StateObject state) =>
            AddEntity(state, _states, StatesLayer, nameof(States), nameof(StateCount));

        /// <summary>
        /// Удалить государство.
        /// </summary>
        public bool RemoveState(StateObject state) =>
            RemoveEntity(state, _states, StatesLayer, nameof(States), nameof(StateCount));
        #endregion

        #region Province methods
        /// <summary>
        /// Добавить провинцию.
        /// </summary>
        public void AddProvince(ProvinceObject province) =>
            AddEntity(province, _provinces, ProvincesLayer, nameof(Provinces), nameof(ProvinceCount));

        /// <summary>
        /// Удалить провинцию.
        /// </summary>
        public bool RemoveProvince(ProvinceObject province) =>
            RemoveEntity(province, _provinces, ProvincesLayer, nameof(Provinces), nameof(ProvinceCount));
        #endregion

        #region Settlement methods
        /// <summary>
        /// Добавить поселение.
        /// </summary>
        public void AddSettlement(SettlementObject settlement) =>
            AddEntity(settlement, _settlements, SettlementsLayer, nameof(Settlements), nameof(SettlementCount));

        /// <summary>
        /// Удалить поселение.
        /// </summary>
        public bool RemoveSettlement(SettlementObject settlement) =>
            RemoveEntity(settlement, _settlements, SettlementsLayer, nameof(Settlements), nameof(SettlementCount));
        #endregion

        #region Style methods
        /// <summary>
        /// Зарегистрировать стили системного пресета и назначить их объектам по слоям.
        /// </summary>
        /// <param name="presetId">Идентификатор пресета, например <see cref="MapStylesConstants.CleanId"/>.</param>
        /// <returns>Число обновлённых объектов; 0, если <see cref="Data"/> отсутствует.</returns>
        public int ApplySystemPresetStyle(string presetId)
        {
            if (Data == null)
                return 0;

            var pack = MapStylesConstants.CreatePack(presetId);
            foreach (var style in pack.EnumerateStyles())
                Data.EnsureStyle(style);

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
        /// Назначить объектам параметры стиля «Чистый».
        /// </summary>
        public int ApplyCleanStyle() =>
            ApplySystemPresetStyle(MapStylesConstants.CleanId);
        #endregion

        #region Cell methods
        /// <summary>
        /// Добавить игровую ячейку.
        /// </summary>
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

        #region Clear methods
        /// <summary>
        /// Очистить типизированные сущности и связанные объекты карты в слоях / <see cref="Data"/>.
        /// </summary>
        public void ClearEntities()
        {
            ClearEntityList(_biomes, BiomesLayer, nameof(Biomes), nameof(BiomeCount));
            ClearEntityList(_rivers, RiversLayer, nameof(Rivers), nameof(RiverCount));
            ClearEntityList(_lakes, LakesLayer, nameof(Lakes), nameof(LakeCount));
            ClearEntityList(_states, StatesLayer, nameof(States), nameof(StateCount));
            ClearEntityList(_provinces, ProvincesLayer, nameof(Provinces), nameof(ProvinceCount));
            ClearEntityList(_settlements, SettlementsLayer, nameof(Settlements), nameof(SettlementCount));
        }
        #endregion

        #region ILotusViewModelBuilder methods
        /// <summary>
        /// Дочерние узлы дерева — из <see cref="Data"/> (поля и слои).
        /// </summary>
        public virtual int GetCountChildrenNode() => Data?.GetCountChildrenNode() ?? 0;

        /// <summary>
        /// Дочерний узел по индексу — из <see cref="Data"/>.
        /// </summary>
        public virtual object GetChildrenNode(int index)
        {
            if (Data == null)
                throw new InvalidOperationException("WorldMap.Data is not set.");
            return Data.GetChildrenNode(index);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Добавить сущность в список и при необходимости в <see cref="Data"/> / слой.
        /// </summary>
        private void AddEntity<T>(
            T entity,
            List<T> list,
            MapLayer layer,
            string listPropertyName,
            string countPropertyName)
            where T : WorldMapEntity
        {
            ArgumentNullException.ThrowIfNull(entity);
            if (list.Contains(entity))
                return;

            list.Add(entity);
            SyncMapObjectFromEntity(entity);
            AttachMapObject(entity.MapObject, layer);
            OnPropertyChanged(listPropertyName);
            OnPropertyChanged(countPropertyName);
        }

        /// <summary>
        /// Скопировать имя/группу сущности на объект карты (дерево показывает <see cref="MapObject"/>).
        /// </summary>
        private static void SyncMapObjectFromEntity(WorldMapEntity entity)
        {
            var mapObject = entity.MapObject;
            if (mapObject == null)
                return;

            if (!string.IsNullOrWhiteSpace(entity.Name))
                mapObject.Name = entity.Name;
            if (!string.IsNullOrWhiteSpace(entity.Group))
                mapObject.Group = entity.Group;
        }

        /// <summary>
        /// Удалить сущность из списка и снять геометрию с <see cref="Data"/> / слоя.
        /// </summary>
        private bool RemoveEntity<T>(
            T entity,
            List<T> list,
            MapLayer layer,
            string listPropertyName,
            string countPropertyName)
            where T : WorldMapEntity
        {
            ArgumentNullException.ThrowIfNull(entity);
            if (!list.Remove(entity))
                return false;

            DetachMapObject(entity.MapObject, layer);
            OnPropertyChanged(listPropertyName);
            OnPropertyChanged(countPropertyName);
            return true;
        }

        /// <summary>
        /// Очистить список сущностей и связанные объекты карты.
        /// </summary>
        private void ClearEntityList<T>(
            List<T> list,
            MapLayer layer,
            string listPropertyName,
            string countPropertyName)
            where T : WorldMapEntity
        {
            if (list.Count == 0)
                return;

            for (var i = 0; i < list.Count; i++)
                DetachMapObject(list[i].MapObject, layer);

            list.Clear();
            layer.Clear();
            OnPropertyChanged(listPropertyName);
            OnPropertyChanged(countPropertyName);
        }

        /// <summary>
        /// Зарегистрировать объект карты в <see cref="Data"/> и слое.
        /// </summary>
        private void AttachMapObject(MapObject? mapObject, MapLayer layer)
        {
            if (mapObject == null)
                return;

            Data?.AddObject(mapObject);
            layer.Add(mapObject);
        }

        /// <summary>
        /// Снять объект карты со слоя и из <see cref="Data"/>.
        /// </summary>
        private void DetachMapObject(MapObject? mapObject, MapLayer layer)
        {
            if (mapObject == null)
                return;

            layer.Remove(mapObject);
            Data?.RemoveObject(mapObject);
        }
        #endregion
    }
}
