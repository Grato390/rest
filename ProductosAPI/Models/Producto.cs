namespace ProductosAPI.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion {  get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        
        // Clave foránea para la categoría
        public int CategoriaId { get; set; }
        
        // Propiedad de navegación para acceder a la categoría
        public virtual Categoria Categoria { get; set; } = null!;
    }
}
