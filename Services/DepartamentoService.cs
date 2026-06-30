using RentaDepartamentosWeb.Models;

namespace RentaDepartamentosWeb.Services;

public interface IDepartamentoService
{
    void RegistrarDepartamento(Departamento departamento);

    List<Departamento> ObtenerDepartamentos();

    Departamento? ObtenerDepartamentoPorId(int id);

    List<Departamento> ObtenerDepartamentosDisponibles();

    List<Departamento> BuscarDepartamentos(
        string? ciudad,
        string? colonia,
        string? estado,
        decimal? precioMinimo,
        decimal? precioMaximo
    );

    void ActualizarDepartamento(Departamento departamento);

    void EliminarDepartamento(int id);

    void CambiarEstado(
        int id,
        string estado,
        string? arrendatario,
        DateTime? fechaInicioRenta
    );

    List<string> ObtenerEstadosPermitidos();
}