using System.ComponentModel;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;

var apiAdresi = Environment.GetEnvironmentVariable("VETKLINIK_API") ?? "http://localhost:5140";
var cerezler = new CookieContainer();

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddSingleton(cerezler);
builder.Services.AddHttpClient("klinik", c =>
{
    c.BaseAddress = new Uri(apiAdresi.TrimEnd('/') + "/");
    c.Timeout = TimeSpan.FromSeconds(15);
}).ConfigurePrimaryHttpMessageHandler(sp => new HttpClientHandler
{
    UseCookies = true,
    CookieContainer = sp.GetRequiredService<CookieContainer>()
});
builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
public static class KlinikAraclari
{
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

    [McpServerTool, Description("Üye hesabıyla API'ye giriş yapar. Randevu listeleme/oluşturma/iptal için önce bunu çağırın.")]
    public static async Task<string> GirisYap(
        IHttpClientFactory httpFactory,
        [Description("Üye e-postası")] string email,
        [Description("Şifre")] string sifre)
    {
        var http = httpFactory.CreateClient("klinik");
        using var cevap = await http.PostAsJsonAsync("api/giris", new { email, sifre });
        return await cevap.Content.ReadAsStringAsync() + $" (HTTP {(int)cevap.StatusCode})";
    }

    [McpServerTool, Description("Giriş yapmış üyenin randevularını listeler.")]
    public static Task<string> Randevularim(IHttpClientFactory httpFactory)
        => GetJson(httpFactory, "api/randevular");

    [McpServerTool, Description("Giriş yapmış üye için randevu oluşturur. Saat müsait değilse 409 döner.")]
    public static async Task<string> RandevuOlustur(
        IHttpClientFactory httpFactory,
        [Description("Evcil hayvan numarası")] int evcilHayvanId,
        [Description("Hizmet numarası")] int hizmetId,
        [Description("Veteriner numarası")] int veterinerId,
        [Description("Başlangıç, örn. 2026-12-14T11:00:00")] string baslangic)
    {
        var http = httpFactory.CreateClient("klinik");
        using var cevap = await http.PostAsJsonAsync("api/randevular", new
        {
            evcilHayvanId,
            hizmetId,
            veterinerId,
            baslangic
        });
        var govde = await cevap.Content.ReadAsStringAsync();
        return string.IsNullOrWhiteSpace(govde) ? $"HTTP {(int)cevap.StatusCode}" : govde + $" (HTTP {(int)cevap.StatusCode})";
    }

    [McpServerTool, Description("Giriş yapmış üyenin randevusunu iptal eder.")]
    public static async Task<string> RandevuIptalEt(
        IHttpClientFactory httpFactory,
        [Description("Randevu numarası")] int id)
    {
        var http = httpFactory.CreateClient("klinik");
        using var cevap = await http.DeleteAsync($"api/randevular/{id}");
        if (cevap.StatusCode == HttpStatusCode.NoContent)
            return "Randevu iptal edildi. (HTTP 204)";
        var govde = await cevap.Content.ReadAsStringAsync();
        return string.IsNullOrWhiteSpace(govde) ? $"HTTP {(int)cevap.StatusCode}" : govde + $" (HTTP {(int)cevap.StatusCode})";
    }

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