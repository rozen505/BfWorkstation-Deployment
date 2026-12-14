namespace UBFBaseLibrary;

public class UBF_ASUTP
{
    public UBF_ASUTP()
    {
        HotBlow = new UBF_HotBlow();
        KolGaz = new UBF_KolGaz();
    }

    public UBF_HotBlow HotBlow { get; set; }

    public UBF_KolGaz KolGaz { get; set; }
}
