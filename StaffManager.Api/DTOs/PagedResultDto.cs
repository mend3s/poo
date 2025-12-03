namespace StaffManager.Api.DTOs
{
    // <T> significa que esta classe é "genérica"
    // Podemos usá-la para PagedResultDto<FuncionarioListDto> ou PagedResultDto<QualquerCoisa>
    public class PagedResultDto<T>
    {
        public IEnumerable<T> Data { get; set; }
        public PaginationDto Pagination { get; set; }
    }
}