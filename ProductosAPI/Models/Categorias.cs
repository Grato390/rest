namespace ProductosAPI.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        
        // Propiedad de navegación para los productos de esta categoría
        public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
