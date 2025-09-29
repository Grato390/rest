namespace ProductosAPI.Models
{
    public class Alumno
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Edad { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public DateTime FechaInscripcion { get; set; }
        public bool Activo { get; set; } = true;
        
        // Clave foránea para la materia
        public int MateriaId { get; set; }
        
        // Propiedad de navegación para acceder a la materia
        public virtual Materia Materia { get; set; } = null!;
    }
}
