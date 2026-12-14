using System.ComponentModel;

namespace UBFBaseLibrary.Enums;

public enum UBF_ShihtaComponentType
{
    [Description("Агломерат")]
    Aglomerat = 1,

    [Description("Окатыши")]
    Okatishi = 2,

    [Description("Металлодобавки")]
    Metallodobavki = 3,

    [Description("Флюсы")]
    Flux = 4,

    [Description("Отсев агломерата")]
    AglomeratOtsev = 5
}
