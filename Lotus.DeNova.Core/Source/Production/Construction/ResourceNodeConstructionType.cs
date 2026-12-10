namespace Lotus.DeNova.Production
{
  /// <summary>
  /// Тип сооружения природного узла ресурса
  /// </summary>
  public enum TResourceNodeConstructionType
  {
    /// <summary>
    /// Открытая выемка
    /// </summary>
    OpenIncision,

    /// <summary>
    /// Старательский промысел (стан → гидромонитор → драга)
    /// </summary>
    PlacerWorks,

    /// <summary>
    /// Болотный рудник
    /// </summary>
    SwampMine,

    /// <summary>
    /// Соляной промысел (соляная ломка → соляные варницы)
    /// </summary>
    SaltWorks,

    /// <summary>
    /// Каменоломня
    /// </summary>
    Quarry,

    /// <summary>
    /// Неглубокая шахта
    /// </summary>
    ShallowShaft,

    /// <summary>
    /// Укрепленная шахта
    /// </summary>
    FortifiedMine,

    /// <summary>
    /// Глубокий забой
    /// </summary>
    DeepBorehole,

    /// <summary>
    /// Небесный промысел (обсерватория → горнило Шрама)
    /// </summary>
    SkyfallWorks,

    /// <summary>
    /// Промысел Завесы (астральный экстрактор → чертог трёх миров)
    /// </summary>
    VeilWorks,

    /// <summary>
    /// Лесопильный лагерь
    /// </summary>
    LoggingCamp,

    /// <summary>
    /// Лесной промысел (лесничество → смолокурня)
    /// </summary>
    ForestryWorks,

    /// <summary>
    /// Луга / пашня
    /// </summary>
    FieldWorks,

    /// <summary>
    /// Грибной грот / подземная ферма
    /// </summary>
    MushroomCave,

    /// <summary>
    /// Охотничий стан / звероловный лагерь
    /// </summary>
    HuntWorks,

    /// <summary>
    /// Загон / пастбище
    /// </summary>
    PastureWorks,

    /// <summary>
    /// Застава / лагерь охотников на чудовищ
    /// </summary>
    MonsterHunt,

    /// <summary>
    /// Коконный двор / паутинный двор
    /// </summary>
    SpiderWorks,

    /// <summary>
    /// Борть / пасека
    /// </summary>
    Apiary
  }
}