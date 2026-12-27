using GeoStation.Client.Features.Auth.Pages;
using GeoStation.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using static LeafletForBlazor.RealTimeMap;

namespace GeoStation.Client.Features.Map.Pages {
    public partial class MapPage {
        [Inject]
        private NavigationManager Navigation { get; set; } = default!;
        [Inject]
        AuthenticationStateProvider? AuthStateProvider { get; set; }
        [Inject]
        ILocalStorageService? LocalStorage { get; set; }
        LoadParameters loadParameters = new() {
            location = new Location() { latitude = 48.3794, longitude = 31.1656 },
            zoomLevel = 6,
            basemap = new Basemap() {
                basemapLayers = new List<BasemapLayer>()
                {
                    new BasemapLayer()
                    {
                        url = "https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png",
                        attribution = "© OpenStreetMap",
                        detectRetina = true
                    }
                }
            }
        };

        private string? userEmail;
        protected override async Task OnInitializedAsync() {
            try {
                var user = await LocalStorage.GetItemAsync<UserDto>("userProfile");
                userEmail = user?.Email;
            } catch {
                
            }
        }

        async Task HandleLogout() {
            if (AuthStateProvider is CustomAuthStateProvider customProvider) {
                await customProvider.NotifyUserLogoutAsync();
            }
        }
    }
}
