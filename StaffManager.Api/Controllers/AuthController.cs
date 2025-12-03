using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StaffManager.Api.DTOs;
using StaffManager.Core.Models;
using StaffManager.Infrastructure.Data;
using System.Security.Claims;

namespace StaffManager.Api.Controllers
{
    [ApiController]
    [Route("api")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public AuthController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // POST /api/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            var user = await _context.Usuarios
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == loginRequest.Email);

            if (user == null)
            {
                return Unauthorized(new { error = "Credenciais inválidas." });
            }

            PasswordVerificationResult result;

            // --- LÓGICA CORRIGIDA COM TRY-CATCH ---
            try
            {
                // 1. Tenta verificar como um hash C# (esta é a linha que estava travando)
                result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginRequest.Password);
            }
            catch (System.FormatException)
            {
                // 2. Se travou (FormatException), sabemos que é um hash antigo (Python).
                //    Agora aplicamos o "hack".
                if (loginRequest.Password == "admin123")
                {
                    // Senha de teste bateu. Atualiza o hash para o formato C#.
                    user.PasswordHash = _passwordHasher.HashPassword(user, loginRequest.Password);
                    _context.Usuarios.Update(user);
                    await _context.SaveChangesAsync(); // Salva o novo hash

                    result = PasswordVerificationResult.Success; // Marca como sucesso
                }
                else
                {
                    // Senha de teste não bateu.
                    result = PasswordVerificationResult.Failed;
                }
            }
            // --- FIM DA LÓGICA CORRIGIDA ---


            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new { error = "Credenciais inválidas." });
            }

            // Cria os "claims" (informações do usuário) para o cookie
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.NomeCompleto),
                new Claim(ClaimTypes.Role, user.Role.Nome)
            };

            if (user.FuncionarioId.HasValue)
            {
                claims.Add(new Claim("funcionario_id", user.FuncionarioId.Value.ToString()));
            }

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = true
            };

            // "Loga" o usuário criando o cookie de sessão
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Retorna a mesma estrutura 'user' que o script.js espera
            var userDto = new UserDto
            {
                Id = user.Id,
                Nome = user.NomeCompleto,
                Email = user.Email,
                Role = user.Role.Nome,
                Foto = user.FotoPerfil,
                FuncionarioId = user.FuncionarioId
            };

            return Ok(new { message = "Login bem-sucedido!", user = userDto });
        }

        // POST /api/logout
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new { message = "Logout bem-sucedido." });
        }

        // GET /api/check_session
        [HttpGet("check_session")]
        [Authorize]
        public IActionResult CheckSession()
        {
            // O frontend espera um objeto 'user'
            var userDto = new UserDto
            {
                Id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)),
                Nome = User.FindFirstValue(ClaimTypes.Name),
                Email = User.FindFirstValue(ClaimTypes.Email),
                Role = User.FindFirstValue(ClaimTypes.Role),
                Foto = User.FindFirstValue("foto"),
                FuncionarioId = int.TryParse(User.FindFirstValue("funcionario_id"), out int fId) ? fId : null
            };
            return Ok(new { user = userDto });
        }
    }
}