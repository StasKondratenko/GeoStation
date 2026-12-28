


GeoStation

GeoStation is a full-stack web application designed for real-time monitoring, management, and booking of stations on an interactive map. Built with a clean feature-based architecture, it provides seamless authentication and live spatial data visualization.
🌐 Live Demo: https://your-app-name.azurewebsites.net](https://geostation-erbye9f2bpc5e8gr.polandcentral-01.azurewebsites.net

🚀 Features

• Interactive Map Visualization: Real-time station status tracking and location display powered by Leaflet and OpenStreetMap.
• Authentication & Authorization: Secure user registration and login flow supporting both standard credentials (JWT) and Google OAuth 2.0 (Google Identity Services).
• Station Booking: Ability to view station availability and reserve stations directly through the map interface.
• Feature-Based Architecture: Modular project structure organized by domain features (Auth, Stations) across both client and server for better maintainability and scalability.
• Shared Contracts: Common DTOs and models centralized in GeoStation.Shared to ensure type safety between frontend and backend.
• Automated CI/CD Pipeline: Configured GitHub Actions workflow that automatically builds, tests, and deploys updates to Microsoft Azure App Service on every push to main.

🛠 Tech Stack

• Backend: ASP.NET Core Web API (.NET), Entity Framework Core
• Frontend: Blazor Web App / WebAssembly, Bootstrap, Leaflet (LeafletForBlazor)
• Database: PostgreSQL
• Authentication: JWT Bearer, Google Identity Services (gsi/client)
• Cloud & DevOps: Microsoft Azure App Service, GitHub Actions CI/CD

⚙️ Getting Started

Prerequisites

• .NET SDK (latest version used in the solution)
• PostgreSQL
• Google Cloud Console credentials (for Google OAuth)

Setup & Installation

1. Clone the repository:bash
git clone https://github.com/StasKondratenko/GeoStation.git
cd GeoStation

3. Configure application settings:
Update appsettings.Development.json (or use .NET User Secrets) in the main project with your database connection string, JWT key, and Google Client ID:json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=geostation;Username=postgres;Password=your_password"
  },
  "Jwt": {
    "Key": "your_super_secret_jwt_key_here",
    "Issuer": "GeoStation",
    "Audience": "GeoStationClient"
  },
  "Authentication": {
    "Google": {
      "ClientId": "your_google_client_id.apps.googleusercontent.com"
    }
  }
}

4. Apply database migrations:bash
dotnet ef database update --project GeoStation

5. Run the application:bash
dotnet run --project GeoStation

The application will be available at https://localhost:<port>.

📄 License

This project is created for portfolio and demonstration purposes.
