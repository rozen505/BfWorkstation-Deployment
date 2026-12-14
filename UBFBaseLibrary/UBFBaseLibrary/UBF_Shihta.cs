using System.Collections.Generic;

namespace UBFBaseLibrary;

public class UBF_Shihta
{
    public List<UBF_ShihtaComponent> Components { get; set; }

    public List<UBF_KoksComponent> Koks { get; set; }

    public UBF_Shihta()
    {
        Components = new List<UBF_ShihtaComponent>();
        Koks = new List<UBF_KoksComponent>();
    }
}