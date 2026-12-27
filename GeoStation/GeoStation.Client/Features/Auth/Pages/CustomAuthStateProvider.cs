using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;
using System.Text.Json;

namespace GeoStation.Client.Features.Auth.Pages {
    public class CustomAuthStateProvider : AuthenticationStateProvider {

        readonly ILocalStorageService localStorage;
        readonly AuthenticationState anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

        public CustomAuthStateProvider(ILocalStorageService localStorage) {
            this.localStorage = localStorage;
        }

        public async override Task<AuthenticationState> GetAuthenticationStateAsync() {
            try {
                var token = await localStorage.GetItemAsync<string>("authToken");

                if (string.IsNullOrWhiteSpace(token)) {
                    return anonymous;
                }
                    
                var claims = ParseClaimsFromJwt(token);
                var user = new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"));
                return new AuthenticationState(user);
            } catch {
                return anonymous;
            }
        }

        public async Task NotifyUserLogoutAsync() {
            await localStorage.RemoveItemAsync("authToken");
            await localStorage.RemoveItemAsync("userProfile");
            NotifyAuthenticationStateChanged(Task.FromResult(anonymous));
        }

        public void NotifyUserAuthentication(string token) {
            var claims = ParseClaimsFromJwt(token);
            var authenticatedUser = new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"));
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(authenticatedUser)));
        }

        private static IEnumerable<Claim> ParseClaimsFromJwt(string jwt) {
            var payload = jwt.Split('.')[1];
            var jsonBytes = ParseBase64WithoutPadding(payload);
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);
            return keyValuePairs!.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString()!));
        }

        private static byte[] ParseBase64WithoutPadding(string base64) {
            switch (base64.Length % 4) {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}
