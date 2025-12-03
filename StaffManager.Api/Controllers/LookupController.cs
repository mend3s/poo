using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StaffManager.Infrastructure.Data;

namespace StaffManager.Api.Controllers
{
    // [Authorize] no nível da classe protege TODOS os endpoints aqui dentro.
    // O usuário DEVE estar logado para acessar qualquer um deles
    [Authorize]
    [ApiController]
    [Route("api")] // A rota base será "/api"
    public class LookupController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LookupController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/departamentos
        [HttpGet("departamentos")]
        public async Task<IActionResult> GetDepartamentos()
        {
            var data = await _context.Departamentos.ToListAsync();
            // Retornamos no formato { "data": [...] } que o script.js espera
            return Ok(new { data });
        }

        // GET /api/cargos
        [HttpGet("cargos")]
        public async Task<IActionResult> GetCargos()
        {
            var data = await _context.Cargos.ToListAsync();
            return Ok(new { data });
        }

        // GET /api/bancos
        [HttpGet("bancos")]
        public async Task<IActionResult> GetBancos()
        {
            var data = await _context.Bancos.ToListAsync();
            return Ok(new { data });
        }

        // GET /api/senioridades
        [HttpGet("senioridades")]
        public async Task<IActionResult> GetSenioridades()
        {
            var data = await _context.Senioridades.ToListAsync();
            return Ok(new { data });
        }

        // GET /api/beneficios
        [HttpGet("beneficios")]
        public async Task<IActionResult> GetBeneficios()
        {
            var data = await _context.Beneficios.ToListAsync();
            return Ok(new { data });
        }
    }
}