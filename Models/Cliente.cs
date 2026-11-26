namespace TiendaTecnologia.Models;

public class Cliente
{
    public int id { get; set; }
    public string nombre { get; set; } = string.Empty;
    public string apellido { get; set; } = string.Empty;
    public string telefono { get; set; } = string.Empty;
    public string correo { get; set; } = string.Empty;
    public string direccion { get; set; } = string.Empty;
}