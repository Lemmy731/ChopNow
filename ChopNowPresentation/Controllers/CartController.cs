using ChopNowApplication.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO;

namespace ChopNowPresentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }
        [HttpGet]   
        public async Task<IActionResult> CartById(string id)
        {
            if (id != null)
            {
               var response = await _cartService.GetCart(id);
                if (response.StatusCode == StatusCodes.Status200OK)
                {
                    return Ok();
                }
                return BadRequest();    
            } 
            return BadRequest();    
        }
        //[Authorize]
        [HttpPost]
        public async Task<IActionResult> CartAdd(CartDto addCartDto)
        {
            try
            {
                if (addCartDto != null)
                {
                    var response = await _cartService.AddCart(addCartDto);
                    if (response.StatusCode == StatusCodes.Status200OK)
                    {
                        return Ok(response);
                    }
                    return BadRequest(response);
                }
                return BadRequest();
            }
            catch (Exception ex) 
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
