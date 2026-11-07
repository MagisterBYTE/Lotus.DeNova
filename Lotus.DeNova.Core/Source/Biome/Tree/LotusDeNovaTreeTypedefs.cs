namespace Lotus.DeNova.Biome
{
    /// <summary>
    /// Статический класс для определения всех пород деревьев.
    /// </summary>
    public static class XTreeTypedefs
    {
        #region Fields
        /// <summary>
        /// Бамбук.
        /// </summary>
        public static readonly TreeTypedef Bamboo = new()
        {
            Type = TTreeType.Bamboo,
            Name = TTreeType.Bamboo.ToString(),
            DisplayName = "Бамбук",
            GrowthRate = 3.0f,
            OptimalWater = 85f,
            WaterTolerance = 40f,
            EcologySensitivity = 0.3f,
            WoodDensity = 0.3f,
            TreeClass = TTreeClass.Common,
            DefaultSoilAffinity = 0.1f,
            SoilAffinities = new()
            {
                [TSoilType.Krasnozem] = 1.0f,
                [TSoilType.Alluvial] = 1.0f,
                [TSoilType.Zheltozem] = 0.95f,
                [TSoilType.Volcanic] = 0.7f,
                [TSoilType.Clay] = 0.45f,
                [TSoilType.Chernozem] = 0.35f,
                [TSoilType.Peat] = 0.25f,
                [TSoilType.TundraGley] = 0.0f,
            },
            AdditionalInfo = "Экстремальная скорость. Дешёвое сырьё для ранних построек. Легко горит, низкое HP зданий."
        };

        /// <summary>
        /// Сосна.
        /// </summary>
        public static readonly TreeTypedef Pine = new()
        {
            Type = TTreeType.Pine,
            Name = TTreeType.Pine.ToString(),
            DisplayName = "Сосна",
            GrowthRate = 1.0f,
            OptimalWater = 25f,
            WaterTolerance = 55f,
            EcologySensitivity = 0.5f,
            WoodDensity = 0.5f,
            TreeClass = TTreeClass.Common,
            DefaultSoilAffinity = 0.3f,
            SoilAffinities = new()
            {
                [TSoilType.Sandy] = 1.0f,
                [TSoilType.SodPodzolic] = 0.9f,
                [TSoilType.Serozem] = 0.85f,
                [TSoilType.GrayForest] = 0.8f,
                [TSoilType.Chestnut] = 0.75f,
                [TSoilType.Brown] = 0.55f,
                [TSoilType.Volcanic] = 0.55f,
                [TSoilType.TundraGley] = 0.35f,
                [TSoilType.Clay] = 0.3f,
                [TSoilType.Chernozem] = 0.25f,
                [TSoilType.Peat] = 0.15f,
            },
            AdditionalInfo = "Неприхотливая. Растёт на сухом песке, где другие гибнут. Основной источник стандартных досок."
        };

        /// <summary>
        /// Берёза.
        /// </summary>
        public static readonly TreeTypedef Birch = new()
        {
            Type = TTreeType.Birch,
            Name = TTreeType.Birch.ToString(),
            DisplayName = "Берёза",
            GrowthRate = 1.5f,
            OptimalWater = 45f,
            WaterTolerance = 50f,
            EcologySensitivity = 0.2f,
            WoodDensity = 0.6f,
            TreeClass = TTreeClass.Common,
            DefaultSoilAffinity = 0.25f,
            SoilAffinities = new()
            {
                [TSoilType.SodPodzolic] = 1.0f,
                [TSoilType.GrayForest] = 0.85f,
                [TSoilType.Clay] = 0.55f,
                [TSoilType.Alluvial] = 0.5f,
                [TSoilType.Chernozem] = 0.45f,
                [TSoilType.Peat] = 0.4f,
                [TSoilType.Sandy] = 0.35f,
            },
            AdditionalInfo = "Сорняк-завоеватель. Быстро заселяет пожарища и вырубки. Идёт на дрова и уголь."
        };

        /// <summary>
        /// Осина.
        /// </summary>
        public static readonly TreeTypedef Aspen = new()
        {
            Type = TTreeType.Aspen,
            Name = TTreeType.Aspen.ToString(),
            DisplayName = "Осина",
            GrowthRate = 1.6f,
            OptimalWater = 40f,
            WaterTolerance = 55f,
            EcologySensitivity = 0.15f,
            WoodDensity = 0.55f,
            TreeClass = TTreeClass.Common,
            DefaultSoilAffinity = 0.3f,
            SoilAffinities = new()
            {
                [TSoilType.SodPodzolic] = 0.95f,
                [TSoilType.GrayForest] = 0.8f,
                [TSoilType.Sandy] = 0.5f,
                [TSoilType.Clay] = 0.5f,
                [TSoilType.Chernozem] = 0.4f,
                [TSoilType.Peat] = 0.35f,
            },
            AdditionalInfo = "Ещё быстрее берёзы занимает брошенные поля. Мягкая древесина, почти только дрова и бумага."
        };

        /// <summary>
        /// Ель.
        /// </summary>
        public static readonly TreeTypedef Spruce = new()
        {
            Type = TTreeType.Spruce,
            Name = TTreeType.Spruce.ToString(),
            DisplayName = "Ель",
            GrowthRate = 0.8f,
            OptimalWater = 55f,
            WaterTolerance = 40f,
            EcologySensitivity = 0.4f,
            WoodDensity = 0.4f,
            TreeClass = TTreeClass.Industrial,
            DefaultSoilAffinity = 0.2f,
            SoilAffinities = new()
            {
                [TSoilType.Clay] = 1.0f,
                [TSoilType.SodPodzolic] = 0.95f,
                [TSoilType.GrayForest] = 0.65f,
                [TSoilType.Brown] = 0.55f,
                [TSoilType.Peat] = 0.45f,
                [TSoilType.Alluvial] = 0.4f,
                [TSoilType.TundraGley] = 0.35f,
                [TSoilType.Sandy] = 0.15f,
            },
            AdditionalInfo = "Поверхностные корни, нужна стабильная влага. Ураганы легко валят еловые леса."
        };

        /// <summary>
        /// Лиственница.
        /// </summary>
        public static readonly TreeTypedef Larch = new()
        {
            Type = TTreeType.Larch,
            Name = TTreeType.Larch.ToString(),
            DisplayName = "Лиственница",
            GrowthRate = 0.5f,
            OptimalWater = 35f,
            WaterTolerance = 50f,
            EcologySensitivity = 0.25f,
            WoodDensity = 0.8f,
            TreeClass = TTreeClass.Industrial,
            DefaultSoilAffinity = 0.35f,
            SoilAffinities = new()
            {
                [TSoilType.TundraGley] = 1.0f,
                [TSoilType.SodPodzolic] = 0.75f,
                [TSoilType.Clay] = 0.5f,
                [TSoilType.Sandy] = 0.5f,
                [TSoilType.Peat] = 0.45f,
                [TSoilType.GrayForest] = 0.4f,
                [TSoilType.Chernozem] = 0.25f,
            },
            AdditionalInfo = "Древесина твердеет в воде. Нужна для мостов, причалов, шлюзов и портовых доков."
        };

        /// <summary>
        /// Ольха.
        /// </summary>
        public static readonly TreeTypedef Alder = new()
        {
            Type = TTreeType.Alder,
            Name = TTreeType.Alder.ToString(),
            DisplayName = "Ольха",
            GrowthRate = 1.2f,
            OptimalWater = 90f,
            WaterTolerance = 35f,
            EcologySensitivity = 0.25f,
            WoodDensity = 0.5f,
            TreeClass = TTreeClass.Industrial,
            DefaultSoilAffinity = 0.15f,
            SoilAffinities = new()
            {
                [TSoilType.Peat] = 1.0f,
                [TSoilType.Alluvial] = 0.9f,
                [TSoilType.Clay] = 0.55f,
                [TSoilType.SodPodzolic] = 0.4f,
                [TSoilType.Sandy] = 0.05f,
                [TSoilType.Serozem] = 0.0f,
                [TSoilType.TundraGley] = 0.2f,
            },
            AdditionalInfo = "Растёт на болотах без осушения. Подсказка игроку, что рядом грунтовые воды."
        };

        /// <summary>
        /// Ива.
        /// </summary>
        public static readonly TreeTypedef Willow = new()
        {
            Type = TTreeType.Willow,
            Name = TTreeType.Willow.ToString(),
            DisplayName = "Ива",
            GrowthRate = 1.3f,
            OptimalWater = 92f,
            WaterTolerance = 40f,
            EcologySensitivity = 0.2f,
            WoodDensity = 0.45f,
            TreeClass = TTreeClass.Industrial,
            DefaultSoilAffinity = 0.15f,
            SoilAffinities = new()
            {
                [TSoilType.Alluvial] = 1.0f,
                [TSoilType.Peat] = 0.9f,
                [TSoilType.Clay] = 0.5f,
                [TSoilType.Chernozem] = 0.35f,
                [TSoilType.Sandy] = 0.05f,
                [TSoilType.Serozem] = 0.0f,
            },
            AdditionalInfo = "Держится у самой воды: берега рек и сырые поймы. Гибкие прутья на корзины, плетни и верёвки."
        };

        /// <summary>
        /// Кедр.
        /// </summary>
        public static readonly TreeTypedef Cedar = new()
        {
            Type = TTreeType.Cedar,
            Name = TTreeType.Cedar.ToString(),
            DisplayName = "Кедр",
            GrowthRate = 0.6f,
            OptimalWater = 50f,
            WaterTolerance = 40f,
            EcologySensitivity = 0.45f,
            WoodDensity = 0.6f,
            TreeClass = TTreeClass.Noble,
            DefaultSoilAffinity = 0.2f,
            SoilAffinities = new()
            {
                [TSoilType.SodPodzolic] = 1.0f,
                [TSoilType.Volcanic] = 0.8f,
                [TSoilType.GrayForest] = 0.65f,
                [TSoilType.Brown] = 0.55f,
                [TSoilType.Clay] = 0.4f,
                [TSoilType.Sandy] = 0.3f,
                [TSoilType.TundraGley] = 0.25f,
            },
            AdditionalInfo = "Медленный рост. Живой кедровник циклически даёт ценные орехи."
        };

        /// <summary>
        /// Бук.
        /// </summary>
        public static readonly TreeTypedef Beech = new()
        {
            Type = TTreeType.Beech,
            Name = TTreeType.Beech.ToString(),
            DisplayName = "Бук",
            GrowthRate = 0.7f,
            OptimalWater = 60f,
            WaterTolerance = 35f,
            EcologySensitivity = 0.65f,
            WoodDensity = 0.75f,
            TreeClass = TTreeClass.Noble,
            DefaultSoilAffinity = 0.15f,
            SoilAffinities = new()
            {
                [TSoilType.Brown] = 1.0f,
                [TSoilType.GrayForest] = 0.75f,
                [TSoilType.Volcanic] = 0.65f,
                [TSoilType.Chernozem] = 0.5f,
                [TSoilType.Alluvial] = 0.45f,
                [TSoilType.Clay] = 0.4f,
                [TSoilType.Peat] = 0.1f,
                [TSoilType.Sandy] = 0.05f,
                [TSoilType.TundraGley] = 0.0f,
            },
            AdditionalInfo = "Не выносит морозов и грязного воздуха. Древесина на гнутую мебель, мушкеты и арбалеты."
        };

        /// <summary>
        /// Дуб.
        /// </summary>
        public static readonly TreeTypedef Oak = new()
        {
            Type = TTreeType.Oak,
            Name = TTreeType.Oak.ToString(),
            DisplayName = "Дуб",
            GrowthRate = 0.4f,
            OptimalWater = 50f,
            WaterTolerance = 40f,
            EcologySensitivity = 0.5f,
            WoodDensity = 0.9f,
            TreeClass = TTreeClass.Noble,
            DefaultSoilAffinity = 0.15f,
            SoilAffinities = new()
            {
                [TSoilType.Chernozem] = 1.0f,
                [TSoilType.GrayForest] = 0.95f,
                [TSoilType.Brown] = 0.7f,
                [TSoilType.Alluvial] = 0.55f,
                [TSoilType.Volcanic] = 0.5f,
                [TSoilType.Clay] = 0.45f,
                [TSoilType.Chestnut] = 0.4f,
                [TSoilType.Serozem] = 0.1f,
                [TSoilType.Sandy] = 0.0f,
                [TSoilType.Peat] = 0.0f,
                [TSoilType.TundraGley] = 0.0f,
            },
            AdditionalInfo = "Растёт веками, корни уходят глубоко. Сверхпрочная древесина для кораблей и ратуш. Не растёт на песке и болоте."
        };

        /// <summary>
        /// Эвкалипт.
        /// </summary>
        public static readonly TreeTypedef Eucalyptus = new()
        {
            Type = TTreeType.Eucalyptus,
            Name = TTreeType.Eucalyptus.ToString(),
            DisplayName = "Эвкалипт",
            GrowthRate = 2.5f,
            OptimalWater = 80f,
            WaterTolerance = 45f,
            EcologySensitivity = 0.35f,
            WoodDensity = 0.8f,
            TreeClass = TTreeClass.Exotic,
            DefaultSoilAffinity = 0.2f,
            SoilAffinities = new()
            {
                [TSoilType.Peat] = 0.9f,
                [TSoilType.Chestnut] = 0.85f,
                [TSoilType.Krasnozem] = 0.8f,
                [TSoilType.Serozem] = 0.75f,
                [TSoilType.Alluvial] = 0.7f,
                [TSoilType.Zheltozem] = 0.7f,
                [TSoilType.Sandy] = 0.55f,
                [TSoilType.TundraGley] = 0.0f,
            },
            AdditionalInfo = "Био-насос: осушает болота рядом. Много дров за цикл, но масла в древесине провоцируют пожары."
        };

        /// <summary>
        /// Секвойя.
        /// </summary>
        public static readonly TreeTypedef Sequoia = new()
        {
            Type = TTreeType.Sequoia,
            Name = TTreeType.Sequoia.ToString(),
            DisplayName = "Секвойя",
            GrowthRate = 0.1f,
            OptimalWater = 75f,
            WaterTolerance = 30f,
            EcologySensitivity = 0.85f,
            WoodDensity = 0.4f,
            TreeClass = TTreeClass.Exotic,
            DefaultSoilAffinity = 0.1f,
            SoilAffinities = new()
            {
                [TSoilType.Brown] = 1.0f,
                [TSoilType.GrayForest] = 0.9f,
                [TSoilType.Volcanic] = 0.85f,
                [TSoilType.Alluvial] = 0.7f,
                [TSoilType.Chernozem] = 0.45f,
                [TSoilType.Peat] = 0.2f,
                [TSoilType.Sandy] = 0.0f,
                [TSoilType.Serozem] = 0.0f,
                [TSoilType.TundraGley] = 0.0f,
            },
            AdditionalInfo = "Одно дерево даёт огромный запас древесины, пилится только продвинутой техникой. Кора защищает лес от пожаров."
        };

        /// <summary>
        /// Баобаб.
        /// </summary>
        public static readonly TreeTypedef Baobab = new()
        {
            Type = TTreeType.Baobab,
            Name = TTreeType.Baobab.ToString(),
            DisplayName = "Баобаб",
            GrowthRate = 0.2f,
            OptimalWater = 15f,
            WaterTolerance = 30f,
            EcologySensitivity = 0.2f,
            WoodDensity = 0.2f,
            TreeClass = TTreeClass.Exotic,
            DefaultSoilAffinity = 0.1f,
            SoilAffinities = new()
            {
                [TSoilType.Sandy] = 1.0f,
                [TSoilType.Serozem] = 0.95f,
                [TSoilType.Chestnut] = 0.8f,
                [TSoilType.Volcanic] = 0.4f,
                [TSoilType.Krasnozem] = 0.35f,
                [TSoilType.Clay] = 0.15f,
                [TSoilType.Alluvial] = 0.05f,
                [TSoilType.Peat] = 0.0f,
                [TSoilType.TundraGley] = 0.0f,
            },
            AdditionalInfo = "Древесина почти бесполезна, но живое дерево копит воду и смягчает засуху поселения. Из коры крутят верёвки."
        };

        /// <summary>
        /// Красное дерево.
        /// </summary>
        public static readonly TreeTypedef Mahogany = new()
        {
            Type = TTreeType.Mahogany,
            Name = TTreeType.Mahogany.ToString(),
            DisplayName = "Красное дерево",
            GrowthRate = 0.5f,
            OptimalWater = 80f,
            WaterTolerance = 35f,
            EcologySensitivity = 0.55f,
            WoodDensity = 0.7f,
            TreeClass = TTreeClass.Exotic,
            DefaultSoilAffinity = 0.1f,
            SoilAffinities = new()
            {
                [TSoilType.Krasnozem] = 1.0f,
                [TSoilType.Zheltozem] = 0.85f,
                [TSoilType.Volcanic] = 0.55f,
                [TSoilType.Alluvial] = 0.5f,
                [TSoilType.Peat] = 0.25f,
                [TSoilType.Chernozem] = 0.2f,
                [TSoilType.Sandy] = 0.15f,
                [TSoilType.TundraGley] = 0.0f,
            },
            AdditionalInfo = "Растёт в глубине влажных тропиков. Элитная мебель и галеоны, повышает счастье богачей."
        };

        /// <summary>
        /// Чёрное дерево.
        /// </summary>
        public static readonly TreeTypedef Ebony = new()
        {
            Type = TTreeType.Ebony,
            Name = TTreeType.Ebony.ToString(),
            DisplayName = "Чёрное дерево",
            GrowthRate = 0.1f,
            OptimalWater = 25f,
            WaterTolerance = 40f,
            EcologySensitivity = 0.4f,
            WoodDensity = 1.2f,
            TreeClass = TTreeClass.Exotic,
            DefaultSoilAffinity = 0.15f,
            SoilAffinities = new()
            {
                [TSoilType.Serozem] = 0.9f,
                [TSoilType.Sandy] = 0.85f,
                [TSoilType.Chestnut] = 0.75f,
                [TSoilType.Krasnozem] = 0.7f,
                [TSoilType.Volcanic] = 0.5f,
                [TSoilType.Alluvial] = 0.1f,
                [TSoilType.Peat] = 0.0f,
                [TSoilType.TundraGley] = 0.0f,
            },
            AdditionalInfo = "Растёт медленно, тонет в воде. Товар роскоши: инкрустация, инструменты, оружейные рукояти."
        };

        /// <summary>
        /// Список всех пород деревьев.
        /// </summary>
        public static readonly TreeTypedef[] All = new TreeTypedef[]
        {
            Bamboo,
            Pine,
            Birch,
            Aspen,
            Spruce,
            Larch,
            Alder,
            Willow,
            Cedar,
            Beech,
            Oak,
            Eucalyptus,
            Sequoia,
            Baobab,
            Mahogany,
            Ebony,
        };

        /// <summary>
        /// Обычные породы.
        /// </summary>
        public static readonly TreeTypedef[] ClassCommon = new TreeTypedef[]
        {
            Bamboo,
            Pine,
            Birch,
            Aspen,
        };

        /// <summary>
        /// Инженерные породы.
        /// </summary>
        public static readonly TreeTypedef[] ClassIndustrial = new TreeTypedef[]
        {
            Spruce,
            Larch,
            Alder,
            Willow,
        };

        /// <summary>
        /// Благородные породы.
        /// </summary>
        public static readonly TreeTypedef[] ClassNoble = new TreeTypedef[]
        {
            Cedar,
            Beech,
            Oak,
        };

        /// <summary>
        /// Экзотические породы.
        /// </summary>
        public static readonly TreeTypedef[] ClassExotic = new TreeTypedef[]
        {
            Eucalyptus,
            Sequoia,
            Baobab,
            Mahogany,
            Ebony,
        };
        #endregion

        #region Main methods
        /// <summary>
        /// Найти указанную породу дерева.
        /// </summary>
        /// <param name="treeType">Порода дерева.</param>
        /// <returns>Определение породы или null.</returns>
        public static TreeTypedef? FindOrDefault(TTreeType? treeType)
        {
            if (treeType == null)
            {
                return null;
            }

            return Array.Find(All, x => x.Type == treeType.Value);
        }
        #endregion
    }
}
