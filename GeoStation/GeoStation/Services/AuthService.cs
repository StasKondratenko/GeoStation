using GeoStation.Data;
using Google.Apis.Auth;

namespace GeoStation.Services {
    public class AuthService: IAuthService {

        readonly AppDbContext dbContext;
        readonly IConfiguration config;

        public AuthService(AppDbContext dbContext, IConfiguration config) {
            this.dbContext = dbContext;
            this.config = config;
        }   


        public async Task<bool> LoginWithGoogleAsync(string credential) {
            var settings = new GoogleJsonWebSignature.ValidationSettings {
                Audience = new[] { config["Authentication:GoogleClientId"] }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(credential, settings);

            string email = payload.Email;
            string name = payload.Name;
            string googleUserId = payload.Subject;


            throw new NotImplementedException();
        }

    }

    public interface IAuthService {
        Task<bool> LoginWithGoogleAsync(string credential);
    }
}
