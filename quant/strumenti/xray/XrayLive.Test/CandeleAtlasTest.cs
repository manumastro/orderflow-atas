using System.Net;
using System.Text;
using System.Text.Json;
using XrayLive.Server;

namespace XrayLive.Test;

public sealed class CandeleAtlasTest
{
    private sealed class PonteFinto(bool doppio = false, bool contrattoCambiato = false, bool troncato = false) : HttpMessageHandler
    {
        public int Chiamate { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Chiamate++;
            string path = request.RequestUri!.AbsolutePath;
            object risposta = path == "/charts"
                ? new { charts = doppio
                    ? new[] { new { instrument = "ESZ5", timeFrame = "M1", id = "es" }, new { instrument = "ESH6", timeFrame = "M1", id = "es2" } }
                    : new[] { new { instrument = "ESZ5", timeFrame = "M1", id = "es" }, new { instrument = "ES", timeFrame = "M1", id = "continuo" } } }
                : new { instrument = contrattoCambiato ? "ESH6" : "ESZ5", timeFrame = "M1", totalBars = 5, truncated = troncato,
                    candles = new[] {
                        new { bar = 0, time = "2025-11-07T14:30:00Z", open = 6700d, high = 6703d, low = 6699d, close = 6702d, volume = 100d },
                        new { bar = 1, time = "2025-11-07T14:31:00Z", open = 6702d, high = 6704d, low = 6700d, close = 6701d, volume = 80d },
                        new { bar = 2, time = "2025-11-07T14:32:00Z", open = 6700d, high = 6699d, low = 6698d, close = 6701d, volume = 20d },
                        new { bar = 3, time = "2025-11-08T14:30:00Z", open = 6700d, high = 6703d, low = 6699d, close = 6702d, volume = 100d },
                        new { bar = 4, time = "2025-11-07T14:33:00Z", open = 6701d, high = 6703d, low = 6699d, close = 6702d, volume = 100d },
                    } };
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) {
                Content = new StringContent(JsonSerializer.Serialize(risposta), Encoding.UTF8, "application/json")
            });
        }
    }

    [Fact]
    public async Task BarreChiuseReali_eCache()
    {
        using var fake = new PonteFinto();
        var a = new CandeleAtlas("http://127.0.0.1:8787", fake);
        var r = await a.Di("ES", "2025-11-07", CancellationToken.None);
        Assert.Equal("ESZ5", r.Contratto);
        Assert.Null(r.Errore);
        Assert.Equal(2, r.Candele.Count);
        Assert.Equal(6702d, r.Candele[0].Close);
        Assert.Equal(80d, r.Candele[1].Volume);
        Assert.Same(r, await a.Di("ES", "2025-11-07", CancellationToken.None));
        Assert.Equal(2, fake.Chiamate);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task RifiutaContrattoAmbiguoOCambiato(bool doppio, bool cambiato)
    {
        using var fake = new PonteFinto(doppio, cambiato);
        var r = await new CandeleAtlas("http://127.0.0.1:8787", fake).Di("ES", "2025-11-07", CancellationToken.None);
        Assert.Empty(r.Candele);
        Assert.NotNull(r.Errore);
    }

    [Fact]
    public async Task DichiaraTroncamento()
    {
        using var fake = new PonteFinto(troncato: true);
        var r = await new CandeleAtlas("http://127.0.0.1:8787", fake).Di("ES", "2025-11-07", CancellationToken.None);
        Assert.True(r.Troncato);
    }
}
