using Lotus.DeNova.Biome;

using Xunit.Abstractions;

namespace Lotus.DeNova.Test.Biome
{
    /// <summary>
    /// Тесты скорости роста пород деревьев.
    /// </summary>
    public sealed class TreeGrowthTests
    {
        private readonly ITestOutputHelper _output;

        public TreeGrowthTests(ITestOutputHelper output)
        {
            _output = output;
        }

        public static IEnumerable<object[]> GrowthCases()
        {
            foreach (var tree in XTreeTypedefs.All)
            {
                foreach (var variant in GetVariants(tree))
                {
                    yield return new object[]
                    {
                        tree.Type,
                        variant.SoilType,
                        variant.Watering,
                        variant.Ecology,
                        variant.Title
                    };
                }
            }
        }

        [Theory]
        [MemberData(nameof(GrowthCases))]
        public void GetGrowth_ReturnsNonNegativeValue(
            TTreeType treeType,
            TSoilType soilType,
            float watering,
            float ecology,
            string title)
        {
            var tree = XTreeTypedefs.FindOrDefault(treeType);
            Assert.NotNull(tree);

            float growth = tree.GetGrowth(soilType, watering, ecology);

            _output.WriteLine(
                "{0,-16} | {1,-14} | вода {2,3:0} | экология {3,3:0} | рост {4,6:0.000} | {5}",
                tree.DisplayName,
                XSoilTypedefs.FindOrDefault(soilType)?.DisplayName,
                watering,
                ecology,
                growth,
                title);

            Assert.True(growth >= 0f, title);
        }

        [Fact]
        public void GetGrowth_CleanSiteGrowsNotWorseThanFactory()
        {
            foreach (var tree in XTreeTypedefs.All)
            {
                var bestSoil = GetBestSoil(tree);
                float watering = GetWateringForOptimum(tree, bestSoil);

                float clean = tree.GetGrowth(bestSoil, watering, 100f);
                float factory = tree.GetGrowth(bestSoil, watering, 0f);

                _output.WriteLine(
                    "{0,-16} | лучшая почва {1,-14} | вода {2,3:0} | чисто {3,6:0.000} | завод {4,6:0.000}",
                    tree.DisplayName,
                    bestSoil.DisplayName,
                    watering,
                    clean,
                    factory);

                Assert.True(clean >= factory, tree.DisplayName);
            }
        }

        [Fact]
        public void GetGrowth_ForbiddenSoilsGiveZero()
        {
            Assert.Equal(0f, XTreeTypedefs.Oak.GetGrowth(TSoilType.Sandy, 50f, 100f));
            Assert.Equal(0f, XTreeTypedefs.Oak.GetGrowth(TSoilType.Peat, 50f, 100f));
            Assert.Equal(0f, XTreeTypedefs.Alder.GetGrowth(TSoilType.Serozem, 50f, 100f));
            Assert.Equal(0f, XTreeTypedefs.Baobab.GetGrowth(TSoilType.Peat, 50f, 100f));
            Assert.Equal(0f, XTreeTypedefs.Sequoia.GetGrowth(TSoilType.Sandy, 50f, 100f));
            Assert.Equal(0f, XTreeTypedefs.Bamboo.GetGrowth(TSoilType.TundraGley, 50f, 100f));
        }

        [Fact]
        public void Dump_GrowthTableForAnalysis()
        {
            _output.WriteLine("Дерево           | Почва          | Вода | Экология | Рост   | Вариант");
            _output.WriteLine(new string('-', 110));

            foreach (var tree in XTreeTypedefs.All)
            {
                foreach (var variant in GetVariants(tree))
                {
                    float growth = tree.GetGrowth(variant.SoilType, variant.Watering, variant.Ecology);
                    string soilName = XSoilTypedefs.FindOrDefault(variant.SoilType)?.DisplayName ?? variant.SoilType.ToString();

                    _output.WriteLine(
                        "{0,-16} | {1,-14} | {2,4:0} | {3,8:0} | {4,6:0.000} | {5}",
                        tree.DisplayName,
                        soilName,
                        variant.Watering,
                        variant.Ecology,
                        growth,
                        variant.Title);
                }
            }
        }

        private static IEnumerable<GrowthVariant> GetVariants(TreeTypedef tree)
        {
            var bestSoil = GetBestSoil(tree);
            float optimumWatering = GetWateringForOptimum(tree, bestSoil);

            yield return new GrowthVariant(
                bestSoil.Type,
                optimumWatering,
                100f,
                "лучшая почва, полив под оптимум, экология 100");

            yield return new GrowthVariant(
                bestSoil.Type,
                optimumWatering,
                0f,
                "лучшая почва, полив под оптимум, экология 0");

            yield return new GrowthVariant(
                TSoilType.GrayForest,
                50f,
                100f,
                "серые лесные, полив 50, экология 100");

            var hostile = GetHostileVariant(tree);
            yield return hostile;
        }

        private static SoilTypedef GetBestSoil(TreeTypedef tree)
        {
            return XSoilTypedefs.All.MaxBy(soil => tree.GetSoilAffinity(soil.Type))!;
        }

        private static float GetWateringForOptimum(TreeTypedef tree, SoilTypedef soil)
        {
            return Math.Clamp(tree.OptimalWater - soil.MoistureBias, 0f, 100f);
        }

        private static GrowthVariant GetHostileVariant(TreeTypedef tree)
        {
            var forbidden = XSoilTypedefs.All.FirstOrDefault(soil => tree.GetSoilAffinity(soil.Type) <= 0f);
            if (forbidden != null)
            {
                return new GrowthVariant(
                    forbidden.Type,
                    50f,
                    100f,
                    $"запретная почва {forbidden.DisplayName}, полив 50, экология 100");
            }

            if (tree.OptimalWater >= 70f)
            {
                return new GrowthVariant(
                    TSoilType.Sandy,
                    0f,
                    100f,
                    "песок, полив 0, экология 100");
            }

            return new GrowthVariant(
                TSoilType.Peat,
                100f,
                100f,
                "торф, полив 100, экология 100");
        }

        private readonly record struct GrowthVariant(
            TSoilType SoilType,
            float Watering,
            float Ecology,
            string Title);
    }
}
