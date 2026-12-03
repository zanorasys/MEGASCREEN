using System.Text.RegularExpressions;

namespace MegaScreen.Web.Infrastructure;

/// <summary>
/// Logo, favicon e tags de marketing (seção "Marca" do appsettings).
/// Campo vazio = item não é exibido/carregado.
/// </summary>
public sealed partial class MarcaOptions
{
    public const string Secao = "Marca";

    /// <summary>URL absoluta ou relativa ao site (aceita "~/img/logo.png").</summary>
    public string LogoUrl { get; set; } = "";

    /// <summary>URL absoluta ou relativa ao site (aceita "~/favicon.ico").</summary>
    public string FaviconUrl { get; set; } = "";

    /// <summary>ID do contêiner do Google Tag Manager. Ex.: GTM-ABC1234.</summary>
    public string GoogleTagManagerId { get; set; } = "";

    /// <summary>ID do Meta Pixel (somente números).</summary>
    public string MetaPixelId { get; set; } = "";

    // IDs são inseridos dentro de <script>: só aceita o formato oficial, evitando injeção de código.
    public string? GtmValido => Validar(GoogleTagManagerId, GtmRegex());
    public string? PixelValido => Validar(MetaPixelId, PixelRegex());

    private static string? Validar(string? valor, Regex regex)
    {
        var v = (valor ?? "").Trim();
        return regex.IsMatch(v) ? v : null;
    }

    [GeneratedRegex(@"^GTM-[A-Z0-9]{4,12}$")]
    private static partial Regex GtmRegex();

    [GeneratedRegex(@"^\d{6,20}$")]
    private static partial Regex PixelRegex();
}
