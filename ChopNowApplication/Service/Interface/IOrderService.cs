using ChopNowPresentation.GenericResponse;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowApplication.Service.Interface
{
    public interface IOrderService
    {
        Task<ApiResponse<OrderDto>> AddOrder();
        Task<ApiResponse<OrderDto>> GetOrder(string id);
    }
}
