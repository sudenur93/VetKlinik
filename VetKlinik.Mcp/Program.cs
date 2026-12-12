using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Text.Json;

var apiAdresi = Environment.GetEnvironmentVariable("VETKLINIK_API") ?? "http://localhost:5140";

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHttpClient("klinik", c =>
{
    c.BaseAddress = new Uri(apiAdresi.TrimEnd('/') + "/");
    c.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
public static class KlinikAraclari
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    [McpServerTool, Description("Kliniğin hizmetlerini listeler. İsteğe bağlı ada göre arar ve üst ücret sınırı koyar.")]
    public static Task<string> HizmetleriListele(
        IHttpClientFactory httpFactory,
        [Description("Ada göre arama, örn. muayene")] string? ara = null,
        [Description("Bu ücretin üzerindeki hizmetleri gizler")] decimal? enFazlaUcret = null)
    {
        var q = new List<string>();
        if (!string.IsNullOrWhiteSpace(ara)) q.Add($"ara={Uri.EscapeDataString(ara)}");
        if (enFazlaUcret is decimal u) q.Add($"enFazlaUcret={u.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
        var yol = "api/hizmetler" + (q.Count == 0 ? "" : "?" + string.Join("&", q));
        return GetJson(httpFactory, yol);
    }

    [McpServerTool, Description("Veteriner hekimleri listeler. Hizmet numarası veya uzmanlık ile süzülebilir.")]
    public static Task<string> VeterinerleriListele(
        IHttpClientFactory httpFactory,
        [Description("Sadece bu hizmeti veren veterinerler")] int? hizmetId = null,
        [Description("Uzmanlık alanında arama")] string? uzmanlik = null)
    {
        var q = new List<string>();
        if (hizmetId is int id) q.Add($"hizmetId={id}");
        if (!string.IsNullOrWhiteSpace(uzmanlik)) q.Add($"uzmanlik={Uri.EscapeDataString(uzmanlik)}");
        var yol = "api/veterinerler" + (q.Count == 0 ? "" : "?" + string.Join("&", q));
        return GetJson(httpFactory, yol);
    }

    [McpServerTool, Description("Bir veterinerin verdiği hizmetleri ve haftalık çalışma saatlerini getirir.")]
    public static Task<string> VeterinerDetay(
        IHttpClientFactory httpFactory,
        [Description("Veteriner numarası")] int id)
        => GetJson(httpFactory, $"api/veterinerler/{id}");

    [McpServerTool, Description("Seçilen veteriner, hizmet ve gün için boş randevu saatlerini HH:mm listesi olarak döner.")]
    public static Task<string> MusaitSaatler(
        IHttpClientFactory httpFactory,
        [Description("Veteriner numarası")] int veterinerId,
        [Description("Hizmet numarası")] int hizmetId,
        [Description("Tarih, yyyy-MM-dd")] string tarih)
        => GetJson(httpFactory, $"api/musaitlik?veterinerId={veterinerId}&hizmetId={hizmetId}&tarih={Uri.EscapeDataString(tarih)}");

    private static async Task<string> GetJson(IHttpClientFactory httpFactory, string yol)
    {
        try
        {
            var http = httpFactory.CreateClient("klinik");
            using var cevap = await http.GetAsync(yol);
            var govde = await cevap.Content.ReadAsStringAsync();
            if (!cevap.IsSuccessStatusCode)
                return JsonSerializer.Serialize(new { hata = true, durum = (int)cevap.StatusCode, govde });
            return string.IsNullOrWhiteSpace(govde) ? "[]" : govde;
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new
            {
                hata = true,
                mesaj = "API'ye ulaşılamadı. Önce VetKlinik projesinde dotnet run çalıştırın.",
                ayrinti = ex.Message
            });
        }
    }
}