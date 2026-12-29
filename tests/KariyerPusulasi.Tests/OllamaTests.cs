using System.Net;
using System.Text;
using KariyerPusulasi.Application;
using KariyerPusulasi.Infrastructure;

namespace KariyerPusulasi.Tests;

public sealed class OllamaTests
{
    private sealed class Handler(Func<HttpRequestMessage, Task<HttpResponseMessage>> yanit) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => yanit(request);
    }
    private static HttpClient Istemci(Handler handler) => new(handler) { BaseAddress = new Uri("http://127.0.0.1:11434/"), Timeout = TimeSpan.FromSeconds(10) };
    private static HttpResponseMessage Json(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    [Fact]
    public async Task Kurulu_yerel_modeller_listelenir_cloud_secilmez()
    {
        using var http = Istemci(new Handler(_ => Task.FromResult(Json("""{"models":[{"name":"qwen2.5:3b"},{"name":"qwen3:4b"},{"name":"remote:cloud"}]}"""))));
        var modeller = await new OllamaKariyerAsistani(http).ModellerAsync();
        Assert.Equal(2, modeller.Count);
        Assert.Equal("qwen3:4b", modeller[0].Ad);
    }

    [Fact]
    public async Task Yanit_akisi_turkceyi_korur_ve_yalnizca_yanit_icerigi_gosterilir()
    {
        string istekMetni = "";
        using var http = Istemci(new Handler(async istek =>
        {
            Assert.Equal("/api/chat", istek.RequestUri!.AbsolutePath);
            istekMetni = await istek.Content!.ReadAsStringAsync();
            return Json("{\"message\":{\"thinking\":\"gosterilmez\",\"content\":\"Öğrenci \"},\"done\":false}\n{\"message\":{\"content\":\"kariyer planı\"},\"done\":true}\n");
        }));
        var sonuc = new StringBuilder();
        await foreach (var parca in new OllamaKariyerAsistani(http).YanitlaAsync("qwen3:4b", [new("user", "Staj planı hazırla")], new("Yazılım", 2, "C#"))) sonuc.Append(parca);
        Assert.Equal("Öğrenci kariyer planı", sonuc.ToString());
        Assert.DoesNotContain("ParolaOzeti", istekMetni);
        Assert.DoesNotContain("OgrenciNo", istekMetni);
        Assert.DoesNotContain("tools", istekMetni);
    }

    [Fact]
    public async Task Ollama_hatasi_anlasilir_mesaja_cevrilir()
    {
        using var http = Istemci(new Handler(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable))));
        await Assert.ThrowsAsync<KariyerAsistaniException>(() => new OllamaKariyerAsistani(http).ModellerAsync());
    }

    [Fact]
    public async Task Sistem_rolu_ve_cloud_model_gonderilemez()
    {
        using var http = Istemci(new Handler(_ => throw new InvalidOperationException("İstek gönderilmemeliydi.")));
        var asistan = new OllamaKariyerAsistani(http);
        await Assert.ThrowsAsync<ArgumentException>(async () => { await foreach (var _ in asistan.YanitlaAsync("qwen:cloud", [new("user", "Soru")])) { } });
        await Assert.ThrowsAsync<ArgumentException>(async () => { await foreach (var _ in asistan.YanitlaAsync("qwen3:4b", [new("system", "Talimat")])) { } });
        Assert.Throws<ArgumentException>(() => new OllamaKariyerAsistani(new HttpClient { BaseAddress = new Uri("https://example.org/") }));
    }
}
