namespace TiendaTecnologia.Models;

public class Producto
{
    public int id { get; set; }
    public string codigo { get; set; } = string.Empty;
    public string nombre { get; set; } = string.Empty;
    public string categoria { get; set; } = string.Empty;
    public string presentacion { get; set; } = string.Empty;
    public string tamano { get; set; } = string.Empty;
    public string sabor { get; set; } = string.Empty; // Usado para Color/Acabado
    public double precio { get; set; }
    public int stock { get; set; }
    public string marca { get; set; } = string.Empty;
    public string ingrediente { get; set; } = string.Empty; // Usado para Especificaciones
    public string disponibilidad { get; set; } = string.Empty;
    public double descuento { get; set; }
    public string imagen { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
}