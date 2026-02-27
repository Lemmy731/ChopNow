using ChopNowApplication.Service.Interface;
using ChopNowDomain.Domain.Entity;
using ChopNowDomain.Domain.Enum;
using ChopNowInfrastructure.Implementation;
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
    public class OrderService: IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ILoginUser _loginUser;

        public OrderService(IOrderRepository orderRepository, ILoginUser loginUser)
        {
            _orderRepository = orderRepository;
            _loginUser = loginUser;
        }
        public async Task<ApiResponse<OrderDto>> AddOrder()
        {
            try
            {
                Order order = new Order
                {
                    UserId = _loginUser.GetUserId(),
                    Status = OrderEnum.Processing.ToString(),
                    DateCreated = DateTime.Now,
                    DateUpdated = DateTime.Now
                };
                var response = await _orderRepository.AddOrder(order);
                if(!response)
                {
                    return ApiResponse<OrderDto>.Failure(StatusCodes.Status400BadRequest, "unable to create order");
                }
                OrderDto orderDto = new OrderDto
                {
                    UserId = _loginUser.GetUserId(),
                    Status = order.Status
                };
                return ApiResponse<OrderDto>.Success("success", orderDto);
            }
            catch (Exception ex) 
            {
                return ApiResponse<OrderDto>.Failure(StatusCodes.Status400BadRequest, "an error occurred");
            }
        }
        public async Task<ApiResponse<OrderDto>> GetOrder(string id)
        {
            try
            {
                var response = await _orderRepository.GetOrder(id);
               if(response.StatusCode == StatusCodes.Status200OK)
                {
                    return ApiResponse<OrderDto>.Success("success", response.Data);
                }
                return ApiResponse<OrderDto>.Failure(response.StatusCode, response.Message);

            }
            catch (Exception ex)
            {
                return ApiResponse<OrderDto>.Failure(StatusCodes.Status400BadRequest, ex.Message);
            }
        }
    }
}
