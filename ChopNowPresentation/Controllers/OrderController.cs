using ChopNowApplication.Service.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ChopNowPresentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        [HttpPost]
        public async Task<IActionResult> Orders()
        {
            var response = await _orderService.AddOrder();
            if(response.StatusCode == StatusCodes.Status200OK)
            {
                return Ok(response);    
            }
            return BadRequest(response);   
        }
        [HttpGet]
        public async Task<IActionResult> OrderGet(string id)
        {
            var response = await _orderService.GetOrder(id);
            if (response.StatusCode == StatusCodes.Status200OK)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
    }
}
