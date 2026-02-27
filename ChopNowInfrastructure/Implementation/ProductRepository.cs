using ChopNowDomain.Domain.Entity;
using ChopNowInfrastructure.DataContext;
using ChopNowInfrastructure.Interface;
using ChopNowPresentation.GenericResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowInfrastructure.Implementation
{
    public class ProductRepository: IProductRepository
    {
        private readonly ChopDbContext _chopDbContext;
        public ProductRepository(ChopDbContext chopDbContext)
        {
            _chopDbContext = chopDbContext;
        }
        public async Task<ApiResponse<List<Product>>> GetProduct()
        {
            try
            {
                var response = await _chopDbContext.Products.ToListAsync();
                if (response.Count > 0)
                {
                    return ApiResponse<List<Product>>.Success("success", response);
                }
                return ApiResponse<List<Product>>.Failure(StatusCodes.Status404NotFound, "not found");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<Product>>.Failure(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
