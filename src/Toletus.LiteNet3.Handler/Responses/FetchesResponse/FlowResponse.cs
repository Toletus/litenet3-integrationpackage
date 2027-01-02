namespace Toletus.LiteNet3.Handler.Responses.FetchesResponse;

public class FlowResponse
{
    public bool Inverted { get; set; }
    public string? In { get; set; }
    public string? Out { get; set; }
    public string? FrontWait { get; set; }

    /// <summary>Cor do "não liberado". Nula no firmware que não tem a opção (sempre vermelho).</summary>
    public string? FrontDenied { get; set; }

    public int PictoWaitIn { get; set; }
    public int PictoWaitOut { get; set; }
}