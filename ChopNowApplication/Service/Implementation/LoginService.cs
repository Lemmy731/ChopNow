using ChopNowApplication.Service.Interface;
using ChopNowInfrastructure.Interface;
using ChopNowPresentation.GenericResponse;
using Microsoft.AspNetCore.Http;
using Shared.Auth;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowApplication.Service.Implementation
{
    public class LoginService: ILoginService
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IJwtTokenService _jwtTokenService;
        public LoginService(IJwtTokenService jwtTokenService, ILoginRepository loginRepository)
        {
            _jwtTokenService = jwtTokenService;
            _loginRepository = loginRepository;
        }
        public async Task<ApiResponse<string>> Login(LoginDto loginDto)
        {
            var user = await _loginRepository.Login(loginDto);
            if (user.StatusCode == StatusCodes.Status200OK)
            {
                var jwtClaims = new JwtClaimsModel
                {
                    UserId = user.Data.Id,
                    Email = user.Data.Email
                };
                var accessToken = _jwtTokenService.GenerateAccessTokenAsync(jwtClaims);
                if (accessToken != null)
                {
                    return ApiResponse<string>.Success("jwt token generated", accessToken);
                }
            }
            return ApiResponse<string>.Failure(StatusCodes.Status404NotFound, "no user found");
        }
    }
}
