using ChopNowDomain.Domain.Entity;
using ChopNowInfrastructure.DataContext;
using ChopNowInfrastructure.Interface;
using ChopNowPresentation.GenericResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowInfrastructure.Implementation
{
    public class CartRepository: ICartRepository
    {
        private readonly ChopDbContext _chopDbContext;
        public CartRepository(ChopDbContext chopDbContext)
        {
            _chopDbContext = chopDbContext;
        }
        public async Task<bool> AddCart(Cart cart)
        {
            try
            {
                var dbCart = await _chopDbContext.Carts.Where(x => x.ProductId == cart.ProductId && x.UserId == cart.UserId && x.Quantity == x.CompareQuantity).FirstOrDefaultAsync();
                if (dbCart == null)
                {
                    await _chopDbContext.Carts.AddAsync(cart);
                }
                else
                {
                    dbCart.Quantity = dbCart.Quantity + 1;
                    dbCart.CompareQuantity = dbCart.Quantity;
                    dbCart.TotalAmount = dbCart.Quantity * dbCart.Price;
                    _chopDbContext.Carts.Update(dbCart);
                }
                var response = await _chopDbContext.SaveChangesAsync();
                if (response > 0)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<ApiResponse<Cart>> GetCart(string id)
        {
            try
            {
                var cart = await _chopDbContext.Carts.Where(x => x.Id == id).FirstOrDefaultAsync();
                if (!string.IsNullOrEmpty(cart.Id))
                {
                    return ApiResponse<Cart>.Success("success",cart);
                }
                return ApiResponse<Cart>.Failure(StatusCodes.Status404NotFound, "not found");
            }
            catch (Exception ex)
            {
                return ApiResponse<Cart>.Failure(StatusCodes.Status500InternalServerError, ex.Message); ;
            }
        }
    }
}
