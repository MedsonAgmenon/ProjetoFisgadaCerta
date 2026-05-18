using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FisgadaCerta.Dominio.Entidade;
using FisgadaCerta.Dominio.Enumeradores;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace FisgadaCerta.Api.Services
{
    public class TokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GerarToken(Usuario usuario)
        {
            var chave = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Chave"]!));
            var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.TipoUsuario == TipoUsuario.Administrador ? "Admin" : "Usuario")
            };

            var expiracao = DateTime.UtcNow.AddHours(
                double.Parse(_configuration["Jwt:ExpiracaoHoras"] ?? "8"));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Emissor"],
                audience: _configuration["Jwt:Publico"],
                claims: claims,
                expires: expiracao,
                signingCredentials: credenciais);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
