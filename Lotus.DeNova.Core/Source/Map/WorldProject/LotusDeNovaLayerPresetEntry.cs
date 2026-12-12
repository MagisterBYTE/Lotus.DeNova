using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Элемент набора слоёв: ссылка на слой или группу слоёв и видимость.
    /// Порядок в списке <see cref="LayerPreset.Entries"/> = порядок отображения (снизу вверх).
    /// </summary>
    public class LayerPresetEntry : PropertyChangedBase
    {
        #region Fields
        /// <summary>
        /// Идентификатор слоя или группы слоёв.
        /// </summary>
        private string _layerId;

        /// <summary>
        /// Видимость в этом наборе.
        /// </summary>
        private bool _visible = true;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать элемент набора.
        /// </summary>
        /// <param name="layerId">Id слоя (<see cref="MapLayerBase.Id"/>) или группы слоёв.</param>
        /// <param name="visible">Видимость.</param>
        public LayerPresetEntry(string layerId, bool visible = true)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(layerId);
            _layerId = layerId;
            _visible = visible;
        }
        #endregion

        #region Properties
        /// <summary>
        /// Id слоя или группы слоёв.
        /// </summary>
        public string LayerId
        {
            get => _layerId;
            set
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(value);
                if (string.Equals(_layerId, value, StringComparison.Ordinal))
                    return;
                _layerId = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Видимость в этом наборе слоёв.
        /// </summary>
        public bool Visible
        {
            get => _visible;
            set
            {
                if (_visible == value)
                    return;
                _visible = value;
                OnPropertyChanged();
            }
        }
        #endregion
    }
}
