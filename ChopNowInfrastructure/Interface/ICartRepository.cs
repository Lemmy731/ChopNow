using ChopNowDomain.Domain.Entity;
using ChopNowPresentation.GenericResponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowInfrastructure.Interface
{
    public interface ICartRepository
    {
        Task<bool> AddCart(Cart cart);
        Task<ApiResponse<Cart>> GetCart(string id);
    }
}
