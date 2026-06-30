namespace RentaDepartamentosWeb.Models;

public abstract class Inmueble
{
    public int Id { get; set; }

    public string Direccion { get; set; } = string.Empty;

    public string Colonia { get; set; } = string.Empty;

    public string Ciudad { get; set; } = string.Empty;

    public int Habitaciones { get; set; }

    public int Banios { get; set; }

    public decimal PrecioRenta { get; set; }

    public string Estado { get; set; } = "Disponible";

    public string? Arrendatario { get; set; }

    public DateTime? FechaInicioRenta { get; set; }

    public virtual string MostrarInformacion()
    {
        return $"{Direccion}, {Colonia}, {Ciudad} - {Estado}";
    }
}