using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StaffManager.Api.DTOs; // Importa o DTO que acabamos de criar
using StaffManager.Core.Models;
using StaffManager.Infrastructure.Data;

namespace StaffManager.Api.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public UsuariosController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // POST /api/usuarios
        [HttpPost]
        [Authorize(Policy = "AdminOnly")] // Só Admins podem criar usuários
        public async Task<IActionResult> CreateUser([FromBody] UserCreateRequestDto request)
        {
            // 1. Validação dos dados (similar ao Python)
            if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 6)
            {
                return BadRequest(new { error = "A senha provisória deve ter no mínimo 6 caracteres." });
            }

            // 2. Encontra a Role (permissão)
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Nome == request.RoleNome);
            if (role == null)
            {
                // Este erro 400 é o mesmo que o 'ValueError' no seu Python
                return BadRequest(new { error = $"Role '{request.RoleNome}' não encontrada." });
            }

            // 3. Verifica se o email já existe
            var existingUser = await _context.Usuarios.AnyAsync(u => u.Email == request.Email);
            if (existingUser)
            {
                // Retorna 409 Conflict, igual ao Python
                return Conflict(new { error = $"O email '{request.Email}' já está cadastrado." });
            }

            // 4. Cria o novo objeto Usuário
            var newUser = new Usuario
            {
                NomeCompleto = request.NomeCompleto,
                Email = request.Email,
                RoleId = role.Id
            };

            // 5. Gera o hash da senha (usando o formato .NET)
            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, request.Password);

            // 6. Salva no banco de dados
            _context.Usuarios.Add(newUser);
            await _context.SaveChangesAsync();

            // Retorna 201 Created, igual ao Python
            return CreatedAtAction(
                nameof(CreateUser),
                new { id = newUser.Id },
                new { message = "Usuário criado com sucesso!", id = newUser.Id }
            );
        }
    }
}