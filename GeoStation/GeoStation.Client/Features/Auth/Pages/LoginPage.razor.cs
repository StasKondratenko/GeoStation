using GeoStation.Client.Shared;
using GeoStation.DTOs.Auth;
using GeoStation.Shared.DTOs.Auth;
using GeoStation.Shared.DTOs.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using static System.Net.WebRequestMethods;

namespace GeoStation.Client.Features.Auth.Pages {
    public partial class LoginPage : JsComponentBase<LoginPage> {

        protected override string JsModulePath => "./Features/Auth/Pages/LoginPage.razor.js";
        bool isRegisterMode = false;
        [Inject] HttpClient Http { get; set; } = default!;
        [Inject] NavigationManager Navigation { get; set; } = default!;
        [Inject] ILocalStorageService? LocalStorage { get; set; }
        [Inject] AuthenticationStateProvider? AuthStateProvider { get; set; }
        [Inject] IJSRuntime JS { get; set; } = default!;
        [Inject] IConfiguration Configuration { get; set; } = default!;

        string password = string.Empty;
        string repeatPassword = string.Empty;
        string email = string.Empty;

        string? errorMessage;

        string GoogleClientId => Configuration["Authentication:GoogleClientId"] ?? string.Empty;

        string GoogleLoginUri => $"{Navigation.BaseUri.TrimEnd('/')}/api/auth/google-login";

        void ToggleMode() {
            isRegisterMode = !isRegisterMode;
        }
       
        async Task HandleSubmit() {
            try {
                errorMessage = null;
                HttpResponseMessage response;

                if (isRegisterMode) {
                    var registerDto = new RegisterRequest {
                        Email = email,
                        Password = password
                    };

                    response = await Http.PostAsJsonAsync("api/auth/register", registerDto);
                } else {
                    var loginDto = new LoginRequest {
                        Email = email,
                        Password = password
                    };

                    response = await Http.PostAsJsonAsync("api/auth/login", loginDto);
                }

                await ProcessAuthResponseAsync(response);
            } catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        [JSInvokable]
        public async Task OnGoogleLoginSuccess(string googleCredential) {
            try {
                errorMessage = null;
                var response = await Http.PostAsJsonAsync("api/auth/google-login", new { Credential = googleCredential });

                await ProcessAuthResponseAsync(response);
            } catch (Exception ex) {
                errorMessage = $"Error: {ex.Message}";
            } finally {
                StateHasChanged(); 
            }
        }

        private async Task ProcessAuthResponseAsync(HttpResponseMessage response) {
            if (response.IsSuccessStatusCode) {
                var result = await response.Content.ReadFromJsonAsync<AuthResponse>();

                if (result != null && !string.IsNullOrEmpty(result.Token)) {
                    await LocalStorage.SetItemAsync("authToken", result.Token);
                    await LocalStorage.SetItemAsync("userProfile", result.User);
                    ((CustomAuthStateProvider)AuthStateProvider).NotifyUserAuthentication(result.Token);
                    Navigation.NavigateTo("/");
                }
            } else {
                var content = await response.Content.ReadAsStringAsync();

                if (!string.IsNullOrWhiteSpace(content)) {
                    try {
                        var errorData = System.Text.Json.JsonSerializer.Deserialize<ErrorResponse>(
                            content,
                            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                        );
                        errorMessage = !string.IsNullOrWhiteSpace(errorData?.Message)
                            ? errorData.Message
                            : content;
                    } catch {
                        errorMessage = $"Server error ({(int)response.StatusCode}): {content}";
                    }
                } else {
                    errorMessage = $"Request failed with status {(int)response.StatusCode} ({response.ReasonPhrase}).";
                }
            }
        }
    }
}
