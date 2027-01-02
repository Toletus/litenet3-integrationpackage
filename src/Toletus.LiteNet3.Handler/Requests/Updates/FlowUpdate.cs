namespace Toletus.LiteNet3.Handler.Requests.Updates;

public class FlowUpdate : UpdateBase
{
    public FlowUpdate(bool inverted, string @in, string @out, string frontWait, int pictoWaitIn, int pictoWaitOut)
        : this(inverted, @in, @out, frontWait, pictoWaitIn, pictoWaitOut, null)
    {
    }

    /// <param name="frontDenied">
    /// Cor da barra e do teclado no "não liberado", hex <c>RRGGBB</c>. Nula não vai no comando, e a placa fica com a que
    /// já tem; o firmware que não conhece a chave a ignora.
    /// </param>
    public FlowUpdate(
        bool inverted,
        string @in,
        string @out,
        string frontWait,
        int pictoWaitIn,
        int pictoWaitOut,
        string? frontDenied)
    {
        Update = "flow";

        var data = new Dictionary<string, object>
        {
            ["inverted"] = inverted,
            ["In"] = @in,
            ["Out"] = @out,
            ["frontWait"] = frontWait,
            ["pictoWaitIn"] = pictoWaitIn,
            ["pictoWaitOut"] = pictoWaitOut,
        };

        if (frontDenied is not null)
            data["frontDenied"] = frontDenied;

        Data = data;
    }
}