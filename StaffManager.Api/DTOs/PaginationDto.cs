namespace StaffManager.Api.DTOs
{
    // Corresponde ao objeto 'pagination' que o script.js espera
    public class PaginationDto
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
        public int ItemsPerPage { get; set; }
    }
}