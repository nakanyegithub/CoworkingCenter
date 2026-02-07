using Microsoft.AspNetCore.Mvc;

namespace CoworkingCenter.Controllers
{
    [ApiController]
    [Route("/")]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                Message = "Coworking Center Management System API",
                Version = "1.0",
                Endpoints = new
                {
                    Workspaces = "/api/workspaces",
                    Clients = "/api/clients",
                    Bookings = "/api/bookings",
                    Payments = "/api/payments",
                    Swagger = "/swagger"
                }
            });
        }
    }
}