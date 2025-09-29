namespace ProductosAPI.Models
{
    public class Materia
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public int Creditos { get; set; }
        public string Profesor { get; set; } = string.Empty;
        public bool Activa { get; set; } = true;
        
        // Propiedad de navegación para los alumnos de esta materia
        public virtual ICollection<Alumno> Alumnos { get; set; } = new List<Alumno>();
    }
}
