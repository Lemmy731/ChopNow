using ChopNowPresentation.GenericResponse;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowApplication.Service.Interface
{
    public interface IProductService
    {
        Task<ApiResponse<List<ProductDto>>> GetProduct();
    }
}
