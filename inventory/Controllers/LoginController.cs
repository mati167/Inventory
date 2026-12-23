using Inventory.Core.Entities.DTOs.Genre;
using Inventory.Core.Entities.DTOs.Login;
using Inventory.Core.Interfaces.Services;
using Inventory.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Inventory.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : Controller
    {
        private readonly ILogger _log;
        private readonly ILoginService _loginService;
        public LoginController(ILoginService loginService, ILogger<personController> log)
        {
            _loginService = loginService;
            _log = log;
        }
        [AllowAnonymous]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(loginResponse))]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized, Type = typeof(loginResponse))]
        [HttpPost("login")]
        public async Task<IActionResult> Login(loginDTO login)
        {
            var result = await _loginService.LoginAsync(login);
            if (!result.response)
            {
                return Unauthorized(result);
            }
            return Ok(result);
        }
    }
}
