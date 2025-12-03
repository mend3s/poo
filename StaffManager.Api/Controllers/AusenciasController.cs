using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StaffManager.Api.DTOs;
using StaffManager.Core.Models;
using StaffManager.Infrastructure.Data;
using System.Linq.Expressions;
using System.Security.Claims;

namespace StaffManager.Api.Controllers
{
    [Authorize] // Protege todos os endpoints
    [ApiController]
    [Route("api/ausencias")]
    public class AusenciasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AusenciasController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/ausencias/tipos
        // Endpoint para preencher o dropdown de tipos
        [HttpGet("tipos")]
        public async Task<IActionResult> GetTiposAusencia()
        {
            var data = await _context.TiposAusencia
                .OrderBy(t => t.Nome)
                .ToListAsync();

            return Ok(new { data }); // Retorna { "data": [...] }
        }

        // GET /api/ausencias/solicitacoes
        // Lista todas as solicitações
        [HttpGet("solicitacoes")]
        public async Task<IActionResult> GetSolicitacoes(
            [FromQuery] string sort_by = "data_solicitacao",
            [FromQuery] string order = "DESC")
        {
            var query = _context.SolicitacoesAusencia
                .Include(s => s.Funcionario)
                .Include(s => s.TipoAusencia)
                .Include(s => s.Gestor)
                .AsQueryable();

            // --- Lógica de Ordenação ---
            var sortExpression = GetSortExpression(sort_by);
            if (order.ToUpper() == "DESC")
            {
                query = query.OrderByDescending(sortExpression);
            }
            else
            {
                query = query.OrderBy(sortExpression);
            }

            // Projeta para o DTO de Lista
            var data = await query.Select(s => new SolicitacaoListDto
            {
                Id = s.Id,
                FuncionarioId = s.FuncionarioId,
                FuncionarioNome = s.Funcionario.Nome,
                TipoAusenciaNome = s.TipoAusencia.Nome,
                DataInicio = s.DataInicio,
                DataFim = s.DataFim,
                DiasSolicitados = s.DiasSolicitados,
                Status = s.Status,
                GestorNome = s.Gestor != null ? s.Gestor.NomeCompleto : null,
                JustificativaGestor = s.JustificativaGestor
            }).ToListAsync();

            return Ok(new { data });
        }

        // POST /api/ausencias/solicitacoes
        // Cria uma nova solicitação
        [HttpPost("solicitacoes")]
        public async Task<IActionResult> CreateSolicitacao([FromBody] SolicitacaoCreateDto dto)
        {
            // Validação das datas (igual ao Python)
            if (dto.DataFim < dto.DataInicio)
            {
                return BadRequest(new { error = "A data final deve ser maior ou igual à data inicial." });
            }

            // Calcula os dias (igual ao Python)
            // Adiciona 1 dia pois (Ex: 20/10 a 20/10 é 1 dia, não 0)
            var diasSolicitados = (decimal)(dto.DataFim - dto.DataInicio).TotalDays + 1;

            var novaSolicitacao = new SolicitacaoAusencia
            {
                FuncionarioId = dto.FuncionarioId,
                TipoAusenciaId = dto.TipoAusenciaId,
                DataInicio = dto.DataInicio,
                DataFim = dto.DataFim,
                MotivoSolicitante = dto.MotivoSolicitante,
                DiasSolicitados = diasSolicitados,
                DataSolicitacao = DateTime.UtcNow,
                Status = "Pendente"
            };

            _context.SolicitacoesAusencia.Add(novaSolicitacao);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(CreateSolicitacao),
                new { id = novaSolicitacao.Id },
                new { message = "Solicitação criada com sucesso!", id = novaSolicitacao.Id }
            );
        }

        // PUT /api/ausencias/solicitacoes/{id}/status
        // Aprova ou Recusa uma solicitação
        [HttpPut("solicitacoes/{id}/status")]
        [Authorize(Policy = "GestorOrAdmin")] // Apenas Gestores ou Admins
        public async Task<IActionResult> UpdateSolicitacaoStatus(int id, [FromBody] StatusUpdateRequestDto request)
        {
            // Pega o ID do usuário (gestor) logado a partir do cookie
            var gestorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var solicitacao = await _context.SolicitacoesAusencia
                .Include(s => s.TipoAusencia) // Precisa do Tipo para saber se desconta saldo
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitacao == null)
            {
                return NotFound(new { error = "Solicitação não encontrada." });
            }

            if (request.Status != "Aprovado" && request.Status != "Recusado")
            {
                return BadRequest(new { error = "Status inválido." });
            }

            // Lógica de Saldo (tirada do database.py)
            var funcionario = await _context.Funcionarios.FindAsync(solicitacao.FuncionarioId);
            if (funcionario == null)
            {
                return NotFound(new { error = "Funcionário associado não encontrado." });
            }

            // Se o tipo de ausência desconta saldo...
            if (solicitacao.TipoAusencia.DescontaSaldo)
            {
                // Se está APROVANDO agora
                if (request.Status == "Aprovado" && solicitacao.Status != "Aprovado")
                {
                    if (funcionario.SaldoFerias < solicitacao.DiasSolicitados)
                    {
                        return Conflict(new { error = $"Saldo insuficiente. Saldo atual: {funcionario.SaldoFerias} dias." });
                    }
                    funcionario.SaldoFerias -= solicitacao.DiasSolicitados;
                }
                // Se estava APROVADO antes e agora está sendo Recusado
                else if (solicitacao.Status == "Aprovado" && request.Status != "Aprovado")
                {
                    // Devolve o saldo
                    funcionario.SaldoFerias += solicitacao.DiasSolicitados;
                }
            }

            // Atualiza a solicitação
            solicitacao.Status = request.Status;
            solicitacao.GestorId = gestorId;
            solicitacao.JustificativaGestor = request.JustificativaGestor;
            solicitacao.DataDecisao = DateTime.UtcNow;

            _context.SolicitacoesAusencia.Update(solicitacao);
            _context.Funcionarios.Update(funcionario); // Atualiza o saldo do funcionário se mudou
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Solicitação {id} foi atualizada para {request.Status}." });
        }

        // PUT /api/ausencias/solicitacoes/{id}/cancel
        // Novo endpoint (não estava no Python) exigido pelo script.js
        [HttpPut("solicitacoes/{id}/cancel")]
        public async Task<IActionResult> CancelSolicitacao(int id)
        {
            var solicitacao = await _context.SolicitacoesAusencia
                .Include(s => s.TipoAusencia)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitacao == null)
            {
                return NotFound(new { error = "Solicitação não encontrada." });
            }

            // --- Regra de Segurança ---
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var userFuncionarioId = int.TryParse(User.FindFirstValue("funcionario_id"), out int fId) ? fId : (int?)null;

            // Só pode cancelar se:
            // 1. For um Admin
            // 2. For o próprio funcionário que solicitou E a solicitação ainda estiver Pendente
            if (userRole != "Administrador" &&
                !(solicitacao.FuncionarioId == userFuncionarioId && solicitacao.Status == "Pendente"))
            {
                return Forbid(); // 403 Forbidden
            }

            // Se já estava Aprovado e desconta saldo, devolve o saldo
            if (solicitacao.Status == "Aprovado" && solicitacao.TipoAusencia.DescontaSaldo)
            {
                var funcionario = await _context.Funcionarios.FindAsync(solicitacao.FuncionarioId);
                if (funcionario != null)
                {
                    funcionario.SaldoFerias += solicitacao.DiasSolicitados;
                    _context.Funcionarios.Update(funcionario);
                }
            }

            solicitacao.Status = "Cancelado";
            solicitacao.DataDecisao = DateTime.UtcNow;

            _context.SolicitacoesAusencia.Update(solicitacao);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Solicitação {id} foi cancelada." });
        }


        // --- Métodos Privados de Ajuda ---

        /// <summary>
        /// Mapeia os nomes de ordenação da API para expressões LINQ
        /// </summary>
        private Expression<Func<SolicitacaoAusencia, object>> GetSortExpression(string sortBy)
        {
            // Mapeia as strings do 'sort_by' para as propriedades C#
            return sortBy.ToLower() switch
            {
                "funcionario" => s => s.Funcionario.Nome,
                "tipo" => s => s.TipoAusencia.Nome,
                "inicio" => s => s.DataInicio,
                "fim" => s => s.DataFim,
                "dias" => s => s.DiasSolicitados,
                "status" => s => s.Status,
                _ => s => s.DataSolicitacao // Padrão
            };
        }
    }
}