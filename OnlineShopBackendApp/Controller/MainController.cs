using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineShopBackendApp.Model;

namespace OnlineShopBackendApp.Controller
{
    [Route("api")]
    [ApiController]
    public class MainController : ControllerBase
    {
        [HttpGet]
        public StringMessage Index()
        {
            return new StringMessage(Message: "server is running");
        }

        [HttpGet("ping")]
        public StringMessage Ping()
        {
            return new StringMessage(Message: "pong");
        }
    }
}
