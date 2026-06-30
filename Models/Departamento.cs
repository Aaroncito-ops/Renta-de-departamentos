namespace RentaDepartamentosWeb.Models;

public class Departamento : Inmueble
{
    public override string MostrarInformacion()
    {
        return $"Departamento {Id}: {Direccion}, {Colonia}, {Ciudad} - ${PrecioRenta} - {Estado}";
    }
}