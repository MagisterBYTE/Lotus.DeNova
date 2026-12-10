namespace Lotus.DeNova.Production
{
  /// <summary>
  /// Определение сооружения
  /// </summary>
  public class ConstructionDefinition
  {
    /// <summary>
    /// Идентификатор сооружения
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// Название сооружения
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Тип уровня сооружения
    /// </summary>
    public TResourceTier Tier { get; set; }

    /// <summary>
    /// Уровень сооружения
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// Характеристики сооружения
    /// </summary>
    public List<string> Characteristics { get; set; } = new List<string>();

    /// <summary>
    /// Свойства сооружения
    /// </summary>
    public List<KeyValuePair<string, string>> Properties { get; set; } = new List<KeyValuePair<string, string>>();
  }
}
