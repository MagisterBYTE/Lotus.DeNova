using System.Windows;
using System.Windows.Controls;

using Lotus.Core;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Селектор шаблона узла обозревателя карты.
    /// </summary>
    public sealed class WorldMapTreeDataSelector : DataTemplateSelector
    {
        /// <summary>
        /// Шаблон для <see cref="WorldMapTreeNode"/>.
        /// </summary>
        public DataTemplate? NodeTemplate { get; set; }

        /// <summary>
        /// Шаблон для прочих узлов иерархии.
        /// </summary>
        public DataTemplate? DefaultTemplate { get; set; }

        /// <inheritdoc />
        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            if (item is WorldMapTreeNode)
                return NodeTemplate;

            if (item is ILotusViewModelHierarchy && DefaultTemplate != null)
                return DefaultTemplate;

            return base.SelectTemplate(item, container);
        }
    }
}
