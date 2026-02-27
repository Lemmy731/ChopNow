using ChopNowApplication.Service.Interface;
using ChopNowDomain.Domain.Entity;
using ChopNowDomain.Domain.Enum;
using ChopNowInfrastructure.Interface;
using ChopNowPresentation.GenericResponse;
using Microsoft.AspNetCore.Http;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowApplication.Service.Implementation
{
    public class CartService: ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly ILoginUser _loginUser;
        public CartService(ICartRepository cartRepository, ILoginUser loginUser)
        {
            _cartRepository = cartRepository;
            _loginUser = loginUser;
        }
        public async Task<ApiResponse<CartDto>> AddCart(CartDto addCartDto)
        {
            try
            {
                Cart cart = new Cart
                {
                    Id = Guid.NewGuid().ToString(),
                    ProductId = addCartDto.ProductId,
                    Quantity = addCartDto.Quantity,
                    UserId = _loginUser.GetUserId(),
                    Status = CartEnums.Active.ToString(),
                    CreatedDate = DateTime.Now, 
                    UpdatedDate = DateTime.Now,
                    ProductName = addCartDto.ProductName,
                    Price = addCartDto.Price,
                    TotalAmount = addCartDto.Quantity * addCartDto.Price,
                    CompareQuantity = addCartDto.Quantity
                };
                var response = await _cartRepository.AddCart(cart);
                if (response)
                {
                    return ApiResponse<CartDto>.Success("item added to cart", addCartDto);
                }
                return ApiResponse<CartDto>.Failure(StatusCodes.Status400BadRequest, "unable to add");
            }
            catch (Exception ex)
            {
                return ApiResponse<CartDto>.Failure(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<CartDto>> GetCart(string id)
        {
            try
            {
                var response = await _cartRepository.GetCart(id);   
                if (response.StatusCode == StatusCodes.Status200OK)
                {
                    CartDto cartDto = new CartDto
                    {
                        ProductId = response.Data.ProductId,
                        Quantity = response.Data.Quantity,
                        Price = response.Data.Price,
                        ProductName = response.Data.ProductName,
                        UserId = _loginUser.GetUserId()
                    };
                    return ApiResponse<CartDto>.Success("item added to cart",cartDto);
                }
                return ApiResponse<CartDto>.Failure(StatusCodes.Status400BadRequest, "unable to add");
            }
            catch (Exception ex)
            {
                return ApiResponse<CartDto>.Failure(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
