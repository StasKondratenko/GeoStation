using Microsoft.AspNetCore.Components.Authorization;

namespace GeoStation.Client.Features.Auth.Pages {
    public class CustomAuthStateProvider : AuthenticationStateProvider {
        public override Task<AuthenticationState> GetAuthenticationStateAsync() {
            return new Task<AuthenticationState>(() => {
                var identity = new System.Security.Claims.ClaimsIdentity();
                var user = new System.Security.Claims.ClaimsPrincipal(identity);
                return new AuthenticationState(user);
            });
        }
    }
}
