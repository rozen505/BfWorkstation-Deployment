namespace UBFBaseLibrary.ApiModels.SlagMode;

public class SlagModeInput
{
    public int PechId { get; set; }

    public int SpravProfileId { get; set; }

    public UBF_Chugun Chugun { get; set; }

    public UBF_Slag Slag { get; set; }

    public UBF_KoksComponent Koks { get; set; }

    public UBF_ShihtaComponent[] Shihta { get; set; }
}
