using ChopNowDomain.Domain.Entity;
using ChopNowPresentation.GenericResponse;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowInfrastructure.Interface
{
    public interface IOrderRepository
    {
        Task<bool> AddOrder(Order order);
        Task<ApiResponse<OrderDto>> GetOrder(string id);
    }
}
