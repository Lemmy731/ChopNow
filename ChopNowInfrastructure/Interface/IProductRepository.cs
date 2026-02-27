using ChopNowDomain.Domain.Entity;
using ChopNowPresentation.GenericResponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowInfrastructure.Interface
{
    public interface IProductRepository
    {
        Task<ApiResponse<List<Product>>> GetProduct();
    }
}
