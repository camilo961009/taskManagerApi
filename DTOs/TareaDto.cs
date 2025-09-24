namespace TaskManagerApi.DTOs
{
    public class TareaDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool Completada { get; set; }
        public int UsuarioId { get; set; }
        // Puedes agregar más campos según necesidad
    }
}