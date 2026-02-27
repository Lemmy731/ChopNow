using ChopNowDomain.Domain.Entity;
using ChopNowInfrastructure.Interface;
using ChopNowPresentation.GenericResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowInfrastructure.Implementation
{
    public class LoginRepository: ILoginRepository
    {
        private readonly UserManager<User> _userManager;
        public LoginRepository(UserManager<User> userManager)
        {
            _userManager = userManager;
        }
        public async Task<ApiResponse<User>> Login(LoginDto loginDto)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(loginDto.Email);
                if (user == null)
                {
                    return ApiResponse<User>.Failure(StatusCodes.Status404NotFound, "user not found");
                }
                var checkPassWord = await _userManager.CheckPasswordAsync(user, loginDto.Password);
                if (checkPassWord)
                {
                    return ApiResponse<User>.Success("user found", user); ;
                }
                return ApiResponse<User>.Failure(StatusCodes.Status500InternalServerError, "error");
            }
            catch (Exception ex)
            {
                return ApiResponse<User>.Failure(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }
    }
}
