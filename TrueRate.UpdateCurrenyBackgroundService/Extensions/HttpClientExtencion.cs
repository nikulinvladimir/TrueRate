namespace TrueRate.UpdateCurrenyBackgroundService.Extensions;

public static class HttpClientExtencion
{

    public static IServiceCollection AddClientForCBR(this IServiceCollection services)
    {
        services.AddHttpClient("cbr", c =>
        {
            c.BaseAddress = new Uri("http://www.cbr.ru/");
            c.Timeout = TimeSpan.FromSeconds(20);
            c.DefaultRequestHeaders.Add("User-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/142.0.0.0 YaBrowser/25.12.0.0 Safari/537.36");
            c.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
            c.DefaultRequestHeaders.Add("accept-encoding", "gzip, deflate");
            c.DefaultRequestHeaders.Add("accept-language", "ru,en;q=0.9,ar;q=0.8");
        })
        .ConfigurePrimaryHttpMessageHandler(() =>
            new HttpClientHandler
            {
                AllowAutoRedirect = false,
                AutomaticDecompression = System.Net.DecompressionMethods.GZip
                                         | System.Net.DecompressionMethods.Deflate
            });

        return services;
    }
}
