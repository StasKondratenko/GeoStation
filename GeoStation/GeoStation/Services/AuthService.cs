using GeoStation.Data;
using GeoStation.Entities;
using GeoStation.Shared.DTOs.Auth;
using Google.Apis.Auth;
using Microsoft.EntityFrameworkCore;

namespace GeoStation.Services {
    public class AuthService: IAuthService {

        readonly AppDbContext dbContext;
        readonly IConfiguration config;
        readonly ITokenService tokenService;

        public AuthService(AppDbContext dbContext, IConfiguration config, ITokenService tokenService) {
            this.dbContext = dbContext;
            this.config = config;
            this.tokenService = tokenService;
        }

        public async Task<AuthResultDto> LoginUserAsync(string email, string password) {
            var existUser = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
            if (existUser == null || string.IsNullOrEmpty(existUser.PasswordHash) || !BCrypt.Net.BCrypt.Verify(password, existUser.PasswordHash)) {
                return AuthResultDto.Failure("Invalid email or password.");
            }
            return new AuthResultDto(true, null, tokenService.GenerateToken(existUser), new UserDto(existUser.Id, existUser.Email, existUser.Name));
        }

        public async Task<AuthResultDto> RegisterUserAsync(string email, string password) {
            var existUser = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
            if(existUser != null) {
                return AuthResultDto.Failure("User already exists.");
            }

            existUser = dbContext.Users.Add(new User {
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            }).Entity;
            await dbContext.SaveChangesAsync();

            return new AuthResultDto(true, null, tokenService.GenerateToken(existUser), new UserDto(existUser.Id, existUser.Email, existUser.Name));
        }

        public async Task<AuthResultDto> LoginWithGoogleAsync(string credential) {
            try {
                if(string.IsNullOrEmpty(credential)) {
                    return AuthResultDto.Failure("Google credential is required.");
                }

                var settings = new GoogleJsonWebSignature.ValidationSettings {
                    Audience = new[] { config["Authentication:GoogleClientId"] }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(credential, settings);

                string email = payload.Email;
                string name = payload.Name;
                string googleUserId = payload.Subject;

                var existUser = await dbContext.Users.FirstOrDefaultAsync(x => x.GoogleSubjectId == payload.Subject || x.Email == payload.Email);
                if (existUser == null) {
                    existUser = dbContext.Users.Add(new User {
                        Email = email,
                        Name = name,
                        GoogleSubjectId = googleUserId
                    }).Entity;
                    await dbContext.SaveChangesAsync();
                } else if(string.IsNullOrEmpty(existUser.GoogleSubjectId)) {
                    existUser.GoogleSubjectId = payload.Subject;
                    await dbContext.SaveChangesAsync();
                }
                
                var userDto = new UserDto(existUser.Id, existUser.Email, existUser.Name);
                return new AuthResultDto(true, null, tokenService.GenerateToken(existUser), userDto);
            } catch(Exception ex) {
                return AuthResultDto.Failure(ex.Message);
            }
        }

    }

    public interface IAuthService {
        Task<AuthResultDto> LoginWithGoogleAsync(string credential);
        Task<AuthResultDto> LoginUserAsync(string email, string password);
        Task<AuthResultDto> RegisterUserAsync(string email, string password);
    }
}
