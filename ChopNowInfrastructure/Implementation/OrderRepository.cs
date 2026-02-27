using ChopNowDomain.Domain.Entity;
using ChopNowDomain.Domain.Enum;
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
    public class OrderRepository: IOrderRepository
    {
        private readonly ChopDbContext _chopDbContext;
        private readonly ILoginUser _loginUser;
        public OrderRepository(ChopDbContext chopDbContext, ILoginUser loginUser)
        {
            _chopDbContext = chopDbContext;
            _loginUser = loginUser;
        }
        public async Task<bool> AddOrder(Order order)
        {
            
            var response = await _chopDbContext.Carts.Where(x => x.UserId == _loginUser.GetUserId() && x.Status == CartEnums.Active.ToString() && x.Quantity == x.CompareQuantity).ToListAsync();
            if(response == null)
            {
                return false;
            }
            decimal totalAmount = 0;
           
            foreach(var item in response)
            {
                totalAmount = totalAmount + item.TotalAmount;
                item.CompareQuantity = 0;
                item.Status = CartEnums.InActive.ToString();
            }
            order.TotalAmount = totalAmount;    
            var db = await _chopDbContext.Order.AddAsync(order);
            //include payment
            int count = await _chopDbContext.SaveChangesAsync();  
            if(count > 0)
            {
                return true;
            }
            return  false;
        }
        public async Task<ApiResponse<OrderDto>> GetOrder(string id)
        {
            try
            {
                var response = await _chopDbContext.Order.Where(x => x.Id == id).FirstOrDefaultAsync();
                if(response != null)
                {
                    OrderDto orderDto = new OrderDto
                    {
                        UserId = response.UserId,
                        Status = response.Status,
                        DateCreated = response.DateCreated,
                        DateUpdated = response.DateUpdated
                    };
                    return ApiResponse<OrderDto>.Success("success", orderDto);
                }

                return ApiResponse<OrderDto>.Failure(StatusCodes.Status404NotFound, "no data");
            }
            catch (Exception ex)
            {
                return ApiResponse<OrderDto>.Failure(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
