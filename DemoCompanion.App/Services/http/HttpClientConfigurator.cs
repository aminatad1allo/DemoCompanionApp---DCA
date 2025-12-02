namespace DemoCompanionApp.Services.http
{
    /// <summary>
    /// Configures a named HttpClient for API communication, with optional dev-time certificate bypass.
    /// </summary>
    public static class HttpClientConfigurator
    {
        /// <summary>
        /// Registers and configures an HttpClient named "ApiClient" with the given base URL.
        /// </summary>
        /// <param name="services">The DI service collection to add the client to.</param>
        /// <param name="baseUrl">The base URL for API requests.</param>
        public static void Configure(IServiceCollection services, string baseUrl)
        {
            services.AddHttpClient("ApiClient", client =>
            {
                client.BaseAddress = new Uri(baseUrl);
            })
                //ONDERSTAANDE verwijderen voor deployment naar productie omgeving
#if DEBUG
            .ConfigurePrimaryHttpMessageHandler(() =>
                new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                });
#endif
            ;
        }
    }
}
