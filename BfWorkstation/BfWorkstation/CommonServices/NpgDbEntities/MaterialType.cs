namespace CommonServices.NpgDbEntities;

public enum MaterialType : byte
{
    /// <summary>
    /// Агломерат
    /// </summary>
    Agglomerate = 1,

    /// <summary>
    /// Окатыши
    /// </summary>
    Pellets = 2,

    /// <summary>
    /// Флюсы
    /// </summary>
    Fluxes = 3,

    /// <summary>
    /// Металлодобавки
    /// </summary>
    MetalAdditives = 4,

    /// <summary>
    /// ЖРМ
    /// </summary>
    IronOreMaterials = 5,

    /// <summary>
    /// Кокс
    /// </summary>
    Fuel = 6,

    /// <summary>
    /// Зола
    /// </summary>
    Ashes = 7,

    /// <summary>
    /// Отходы
    /// </summary>
    Wastes = 8
}
