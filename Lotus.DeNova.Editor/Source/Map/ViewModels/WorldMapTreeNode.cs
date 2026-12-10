using Lotus.Core;
using Lotus.DeNova.Map;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Узел обозревателя карты: имя + видимость слоя/объекта/поля.
    /// </summary>
    public sealed class WorldMapTreeNode : ViewModelHierarchy<object>
    {
        private bool _syncing;
        private bool _isVisible = true;

        /// <summary>
        /// Создать узел дерева.
        /// </summary>
        public WorldMapTreeNode(object model, ILotusViewModelHierarchy? parent, string name)
            : base(model, parent, name)
        {
            SyncVisibleFromModel();
        }

        /// <summary>
        /// Показывать ли чекбокс видимости.
        /// </summary>
        public bool SupportsVisibility =>
            Model is MapLayerBase or MapObject or MapField;

        /// <summary>
        /// Видимость узла (слой / объект / поле). Двусторонняя связь с моделью.
        /// </summary>
        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (_isVisible == value)
                    return;

                _isVisible = value;
                NotifyPropertyChanged(nameof(IsVisible));

                if (_syncing)
                    return;

                ApplyVisibleToModel(value);
                (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
            }
        }

        /// <summary>
        /// Прочитать Visible из модели в чекбокс.
        /// </summary>
        public void SyncVisibleFromModel()
        {
            _syncing = true;
            try
            {
                _isVisible = Model switch
                {
                    MapLayerBase layer => layer.Visible,
                    MapObject obj => obj.Visible,
                    MapField field => field.Visible,
                    _ => true
                };
                NotifyPropertyChanged(nameof(IsVisible));
                NotifyPropertyChanged(nameof(SupportsVisibility));
            }
            finally
            {
                _syncing = false;
            }
        }

        private void ApplyVisibleToModel(bool visible)
        {
            switch (Model)
            {
                case MapLayerBase layer:
                    layer.Visible = visible;
                    break;
                case MapObject obj:
                    obj.Visible = visible;
                    break;
                case MapField field:
                    field.Visible = visible;
                    break;
            }
        }
    }
}
