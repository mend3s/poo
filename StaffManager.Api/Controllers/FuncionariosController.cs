using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StaffManager.Api.DTOs;
using StaffManager.Core.Models;
using StaffManager.Infrastructure.Data;
using System.Linq.Expressions;

namespace StaffManager.Api.Controllers
{
    [Authorize] // Protege todos os endpoints deste controller
    [ApiController]
    [Route("api/funcionarios")]
    public class FuncionariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FuncionariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/funcionarios
        // Substitui read_all_funcionarios
        [HttpGet]
        public async Task<IActionResult> GetFuncionarios(
            [FromQuery] int page = 1,
            [FromQuery] int limit = 10,
            [FromQuery] string? id_str = null,
            [FromQuery] string? nome = null,
            [FromQuery] string? cargo_nome = null,
            [FromQuery] string sort_by = "id",
            [FromQuery] string order = "ASC")
        {
            // Começa com uma consulta "IQueryable", que não vai ao banco ainda
            var query = _context.Funcionarios
                .Include(f => f.Cargo)
                .Include(f => f.Departamento)
                .AsQueryable();

            // --- 1. Filtragem (igual ao Python) ---
            if (!string.IsNullOrEmpty(id_str))
            {
                if (int.TryParse(id_str, out int id))
                {
                    query = query.Where(f => f.Id == id);
                }
            }
            if (!string.IsNullOrEmpty(nome))
            {
                query = query.Where(f => f.Nome.ToLower().Contains(nome.ToLower()));
            }
            if (!string.IsNullOrEmpty(cargo_nome))
            {
                query = query.Where(f => f.Cargo != null && f.Cargo.Nome.ToLower().Contains(cargo_nome.ToLower()));
            }

            // --- 2. Contagem Total (para Paginação) ---
            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)limit);

            // --- 3. Ordenação (igual ao Python) ---
            // Mapeia os nomes da API para as propriedades do C#
            var sortExpression = GetSortExpression(sort_by);

            if (order.ToUpper() == "DESC")
            {
                query = query.OrderByDescending(sortExpression);
            }
            else
            {
                query = query.OrderBy(sortExpression);
            }

            // --- 4. Paginação ---
            var funcionarios = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .Select(f => new FuncionarioListDto // Projeta para o DTO de Lista
                {
                    Id = f.Id,
                    Nome = f.Nome,
                    Email = f.Email,
                    CargoNome = f.Cargo != null ? f.Cargo.Nome : null,
                    DepartamentoNome = f.Departamento != null ? f.Departamento.Nome : null,
                    DataAdmissao = f.DataAdmissao,
                    Status = f.Status
                })
                .ToListAsync();

            // --- 5. Monta a Resposta (igual ao Python) ---
            var paginationDto = new PaginationDto
            {
                CurrentPage = page,
                TotalPages = totalPages,
                TotalItems = totalItems,
                ItemsPerPage = limit
            };

            return Ok(new PagedResultDto<FuncionarioListDto> { Data = funcionarios, Pagination = paginationDto });
        }

        // GET: /api/funcionarios/nomes
        // Substitui read_all_funcionarios_nomes
        [HttpGet("nomes")]
        public async Task<IActionResult> GetFuncionariosNomes()
        {
            var data = await _context.Funcionarios
                .Where(f => f.Status == "Ativo")
                .OrderBy(f => f.Nome)
                .Select(f => new FuncionarioNomeDto // Projeta para o DTO de Nomes
                {
                    Id = f.Id,
                    Nome = f.Nome,
                    SaldoFerias = f.SaldoFerias
                })
                .ToListAsync();

            return Ok(new { data }); // Retorna { "data": [...] }
        }

        // GET: /api/funcionarios/{id}
        // Substitui read_funcionario_by_id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFuncionarioById(int id)
        {
            var funcionario = await _context.Funcionarios
                .Include(f => f.FuncionarioBeneficios) // Traz a tabela de junção
                .FirstOrDefaultAsync(f => f.Id == id);

            if (funcionario == null)
            {
                return NotFound(new { error = $"Funcionário com ID {id} não encontrado." });
            }

            // Mapeia para o DTO de Detalhe para preencher o modal
            var data = new FuncionarioDetailDto
            {
                Id = funcionario.Id,
                Nome = funcionario.Nome,
                Status = funcionario.Status,
                DataAdmissao = funcionario.DataAdmissao,
                DepartamentoId = funcionario.DepartamentoId,
                CargoId = funcionario.CargoId,
                SenioridadeId = funcionario.SenioridadeId,
                Salario = funcionario.Salario,
                Email = funcionario.Email,
                Telefone = funcionario.Telefone,
                Endereco = funcionario.Endereco,
                Cidade = funcionario.Cidade,
                Estado = funcionario.Estado,
                Cep = funcionario.Cep,
                Pais = funcionario.Pais,
                DataNascimento = funcionario.DataNascimento,
                Genero = funcionario.Genero,
                Nacionalidade = funcionario.Nacionalidade,
                NumeroIdentificacao = funcionario.NumeroIdentificacao,
                BancoId = funcionario.BancoId,
                Agencia = funcionario.Agencia,
                Conta = funcionario.Conta,
                TipoContrato = funcionario.TipoContrato,
                JornadaTrabalho = funcionario.JornadaTrabalho,
                Observacoes = funcionario.Observacoes,
                // Pega apenas os IDs dos benefícios
                Beneficios = funcionario.FuncionarioBeneficios.Select(fb => fb.BeneficioId).ToList()
            };

            return Ok(new { data }); // Retorna { "data": {...} }
        }

        // POST: /api/funcionarios
        // Substitui create_funcionario
        [HttpPost]
        [Authorize(Policy = "AdminOnly")] // Apenas Admins
        public async Task<IActionResult> CreateFuncionario([FromBody] FuncionarioCreateUpdateDto dto)
        {
            // Mapeia o DTO para o Modelo 'Funcionario'
            var novoFuncionario = MapDtoToFuncionario(new Funcionario(), dto);

            _context.Funcionarios.Add(novoFuncionario);
            await _context.SaveChangesAsync(); // Salva para obter o 'novoFuncionario.Id'

            return CreatedAtAction(nameof(GetFuncionarioById), new { id = novoFuncionario.Id }, new { message = "Funcionário criado com sucesso!", id = novoFuncionario.Id });
        }

        // PUT: /api/funcionarios/{id}
        // Substitui update_funcionario
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")] // Apenas Admins
        public async Task<IActionResult> UpdateFuncionario(int id, [FromBody] FuncionarioCreateUpdateDto dto)
        {
            var funcionario = await _context.Funcionarios
                .Include(f => f.FuncionarioBeneficios) // Traz os benefícios atuais
                .FirstOrDefaultAsync(f => f.Id == id);

            if (funcionario == null)
            {
                return NotFound(new { error = $"Funcionário com ID {id} não encontrado." });
            }

            // Mapeia os dados do DTO para o modelo existente
            funcionario = MapDtoToFuncionario(funcionario, dto);

            // Lógica para atualizar a lista de benefícios (Muitos-para-Muitos)
            UpdateFuncionarioBeneficios(funcionario, dto.Beneficios);

            _context.Funcionarios.Update(funcionario);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Funcionário com ID {id} atualizado." });
        }

        // DELETE: /api/funcionarios/{id}
        // Substitui delete_funcionario (que na verdade é um UPDATE)
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")] // Apenas Admins
        public async Task<IActionResult> DeleteFuncionario(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);

            if (funcionario == null)
            {
                return NotFound(new { error = $"Funcionário com ID {id} não encontrado." });
            }

            // A lógica de negócio é inativar, não deletar
            funcionario.Status = "Inativo";
            _context.Funcionarios.Update(funcionario);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Funcionário com ID {id} inativado." });
        }


        // --- Métodos Privados de Ajuda ---

        /// <summary>
        /// Mapeia os nomes de ordenação da API para expressões LINQ
        /// </summary>
        private Expression<Func<Funcionario, object>> GetSortExpression(string sortBy)
        {
            // Mapeia as strings do 'sort_by' para as propriedades C#
            return sortBy.ToLower() switch
            {
                "nome" => f => f.Nome,
                "email" => f => f.Email,
                "cargo" => f => (f.Cargo != null ? f.Cargo.Nome : ""),
                "depto" => f => (f.Departamento != null ? f.Departamento.Nome : ""),
                "admissao" => f => f.DataAdmissao,
                "status" => f => f.Status,
                _ => f => f.Id // Padrão é ordenar por ID
            };
        }

        /// <summary>
        /// Mapeia um DTO de Criação/Update para um modelo Funcionario
        /// </summary>
        private Funcionario MapDtoToFuncionario(Funcionario funcionario, FuncionarioCreateUpdateDto dto)
        {
            funcionario.Nome = dto.Nome;
            funcionario.Status = dto.Status;
            funcionario.DataAdmissao = dto.DataAdmissao;
            funcionario.DepartamentoId = dto.DepartamentoId;
            funcionario.CargoId = dto.CargoId;
            funcionario.SenioridadeId = dto.SenioridadeId;
            funcionario.Salario = dto.Salario;
            funcionario.Email = dto.Email;
            funcionario.Telefone = dto.Telefone;
            funcionario.Endereco = dto.Endereco;
            funcionario.Cidade = dto.Cidade;
            funcionario.Estado = dto.Estado;
            funcionario.Cep = dto.Cep;
            funcionario.Pais = dto.Pais;
            funcionario.DataNascimento = dto.DataNascimento;
            funcionario.Genero = dto.Genero;
            funcionario.Nacionalidade = dto.Nacionalidade;
            funcionario.NumeroIdentificacao = dto.NumeroIdentificacao;
            funcionario.BancoId = dto.BancoId;
            funcionario.Agencia = dto.Agencia;
            funcionario.Conta = dto.Conta;
            funcionario.TipoContrato = dto.TipoContrato;
            funcionario.JornadaTrabalho = dto.JornadaTrabalho;
            funcionario.Observacoes = dto.Observacoes;

            // Os benefícios são tratados separadamente (abaixo)
            return funcionario;
        }

        /// <summary>
        /// Compara a lista de IDs de benefícios do DTO com a lista
        /// atual do funcionário e adiciona/remove da tabela de junção.
        /// </summary>
        private void UpdateFuncionarioBeneficios(Funcionario funcionario, List<int> beneficiosDtoIds)
        {
            var beneficiosAtuais = funcionario.FuncionarioBeneficios.Select(fb => fb.BeneficioId).ToList();

            // 1. Benefícios para remover
            var beneficiosParaRemover = funcionario.FuncionarioBeneficios
                .Where(fb => !beneficiosDtoIds.Contains(fb.BeneficioId))
                .ToList();

            foreach (var fb in beneficiosParaRemover)
            {
                _context.FuncionarioBeneficios.Remove(fb);
            }

            // 2. Benefícios para adicionar
            var beneficiosParaAdicionarIds = beneficiosDtoIds
                .Where(id => !beneficiosAtuais.Contains(id))
                .ToList();

            foreach (var id in beneficiosParaAdicionarIds)
            {
                _context.FuncionarioBeneficios.Add(new FuncionarioBeneficio
                {
                    FuncionarioId = funcionario.Id,
                    BeneficioId = id
                });
            }
        }
    }
}