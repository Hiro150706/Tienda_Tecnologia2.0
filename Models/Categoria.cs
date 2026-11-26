namespace TiendaTecnologia.Models;

public class Categoria
{
    public int id { get; set; }
    public string nombre { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
    public bool activa { get; set; }
}