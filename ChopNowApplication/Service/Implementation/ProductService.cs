using ChopNowApplication.Service.Interface;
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
    public class ProductService: IProductService
    {
        private readonly IProductRepository _repository;
        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }
        public async Task<ApiResponse<List<ProductDto>>> GetProduct()
        {
            try
            {
                var response = await _repository.GetProduct();
                List<ProductDto> products = new List<ProductDto>();
                if (response.StatusCode == StatusCodes.Status200OK)
                {
                    foreach (var item in response.Data)
                    {
                        var productDto = new ProductDto
                        {
                            Id = item.Id,
                            Name = item.Name,
                            Price = item.Price,
                            ImageUrl = item.ImageUrl,
                            Description = item.Description,
                            Quantity = item.TotalQuantity
                        };
                        products.Add(productDto);
                    }
                 
                    return ApiResponse<List<ProductDto>>.Success("success", products);
                }
                return ApiResponse<List<ProductDto>>.Failure(StatusCodes.Status404NotFound, "not found");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<ProductDto>>.Failure(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
