using System;
using System.Collections.Generic;
using System.Text;

namespace GeoStation.Shared.DTOs.Auth {
    public record AuthResultDto(
        bool IsSuccess,
        string? ErrorMessage = null,
        string? Token = null,
        UserDto? User = null) {

        public static AuthResultDto Success(string token, UserDto user) =>
            new(true, null, token, user);

        public static AuthResultDto Failure(string errorMessage) =>
            new(false, errorMessage);
    }

    public record UserDto(
        Guid Id, 
        string Email,
        string Name
    );
}
