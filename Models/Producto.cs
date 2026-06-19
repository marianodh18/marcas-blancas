namespace marcas_blancas.Models
{
    public class Producto
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; } = "";
        public string Categoria { get; set; } = "";
        public string TipoMarca { get; set; } = "";
        public decimal Precio { get; set; }
        public string Descripcion { get; set; } = "";
    }
}