using Inventory.Core.Entities.DTOs.Login;
using Inventory.Core.Interfaces.Repository;
using Inventory.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;
using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Core.Services
{
    public class loginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IJwtService _jwtService;
        private readonly ILogger<loginService> _log;

        public loginService(ILoginRepository loginRepository, IJwtService jwtService, ILogger<loginService> logger)
        {
            _loginRepository = loginRepository;
            _jwtService = jwtService;
            _log = logger;
        }
        public async Task<loginResponse> LoginAsync(loginDTO login)
        {
            loginResponse respuesta = new loginResponse();
            try
            {
                var res = await _loginRepository.getUsernameAsync(login.UserName);
                if (res == null)
                {
                    respuesta.response = false;
                    return respuesta;
                }
                bool esValido = BCrypt.Net.BCrypt.Verify(login.Password, res.PasswordHash);
                respuesta.response = esValido;

                if (esValido)
                {
                    var (token, expiration) = _jwtService.GenerateToken(res);
                    respuesta.token = token;
                    respuesta.expiration = expiration;
                    respuesta.username = res.Username;
                }

                return respuesta;
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "An error occurred while trying to log in.");
                throw;
            }
        }
    }
}