namespace UBFBaseLibrary.ApiModels.SlagMode;

public class ApiResult
{
    public int Code { get; set; }

    public string Message { get; set; }

    public SlagModeOutput Data { get; set; }
}
