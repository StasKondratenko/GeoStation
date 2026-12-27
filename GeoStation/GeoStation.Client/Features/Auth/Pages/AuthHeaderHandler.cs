using Microsoft.JSInterop;
using System.Net.Http.Headers;

namespace GeoStation.Client.Features.Auth.Pages {
    public class AuthHeaderHandler : DelegatingHandler {
        private readonly ILocalStorageService localStorage;

        public AuthHeaderHandler(ILocalStorageService localStorage) {
            this.localStorage = localStorage;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            var token = await localStorage.GetItemAsync<string>("authToken");

            if (!string.IsNullOrWhiteSpace(token)) {
                token = token.Trim('"');
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken);
        }


    }
}
