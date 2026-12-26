using static LeafletForBlazor.RealTimeMap;

namespace GeoStation.Client.Features.Map.Pages {
    public partial class MapPage {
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

        void HandleLogout() {


        }
    }
}
