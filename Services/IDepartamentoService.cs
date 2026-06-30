using RentaDepartamentosWeb.Models;
using RentaDepartamentosWeb.Repositories;

namespace RentaDepartamentosWeb.Services;

public class DepartamentoService : IDepartamentoService
{
    private readonly IDepartamentoRepository departamentoRepository;

    private readonly List<string> estadosPermitidos = new List<string>
    {
        "Disponible",
        "Rentado",
        "Mantenimiento"
    };

    public DepartamentoService(IDepartamentoRepository departamentoRepository)
    {
        this.departamentoRepository = departamentoRepository;
    }

    public void RegistrarDepartamento(Departamento departamento)
    {
        ValidarDepartamento(departamento);
        PrepararDatosSegunEstado(departamento);

        departamentoRepository.AgregarDepartamento(departamento);
    }

    public List<Departamento> ObtenerDepartamentos()
    {
        return departamentoRepository.ObtenerDepartamentos();
    }

    public Departamento? ObtenerDepartamentoPorId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("El ID del departamento no es válido.");
        }

        return departamentoRepository.ObtenerDepartamentoPorId(id);
    }

    public List<Departamento> ObtenerDepartamentosDisponibles()
    {
        return departamentoRepository.ObtenerDepartamentosDisponibles();
    }

    public List<Departamento> BuscarDepartamentos(
        string? ciudad,
        string? colonia,
        string? estado,
        decimal? precioMinimo,
        decimal? precioMaximo
    )
    {
        if (!string.IsNullOrWhiteSpace(estado) && !estadosPermitidos.Contains(estado))
        {
            throw new ArgumentException("El estado seleccionado no es válido.");
        }

        if (precioMinimo.HasValue && precioMinimo.Value < 0)
        {
            throw new ArgumentException("El precio mínimo no puede ser negativo.");
        }

        if (precioMaximo.HasValue && precioMaximo.Value < 0)
        {
            throw new ArgumentException("El precio máximo no puede ser negativo.");
        }

        if (precioMinimo.HasValue && precioMaximo.HasValue && precioMinimo.Value > precioMaximo.Value)
        {
            throw new ArgumentException("El precio mínimo no puede ser mayor que el precio máximo.");
        }

        return departamentoRepository.BuscarDepartamentos(
            ciudad,
            colonia,
            estado,
            precioMinimo,
            precioMaximo
        );
    }

    public void ActualizarDepartamento(Departamento departamento)
    {
        if (departamento.Id <= 0)
        {
            throw new ArgumentException("El ID del departamento no es válido.");
        }

        ValidarDepartamento(departamento);
        PrepararDatosSegunEstado(departamento);

        departamentoRepository.ActualizarDepartamento(departamento);
    }

    public void EliminarDepartamento(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("El ID del departamento no es válido.");
        }

        departamentoRepository.EliminarDepartamento(id);
    }

    public void CambiarEstado(
        int id,
        string estado,
        string? arrendatario,
        DateTime? fechaInicioRenta
    )
    {
        if (id <= 0)
        {
            throw new ArgumentException("El ID del departamento no es válido.");
        }

        if (string.IsNullOrWhiteSpace(estado))
        {
            throw new ArgumentException("El estado es obligatorio.");
        }

        if (!estadosPermitidos.Contains(estado))
        {
            throw new ArgumentException("El estado seleccionado no es válido.");
        }

        if (estado == "Rentado" && string.IsNullOrWhiteSpace(arrendatario))
        {
            throw new ArgumentException("Cuando el departamento está rentado, debe capturarse el arrendatario.");
        }

        if (estado != "Rentado")
        {
            arrendatario = null;
            fechaInicioRenta = null;
        }

        if (estado == "Rentado" && fechaInicioRenta == null)
        {
            fechaInicioRenta = DateTime.Today;
        }

        departamentoRepository.CambiarEstado(id, estado, arrendatario, fechaInicioRenta);
    }

    public List<string> ObtenerEstadosPermitidos()
    {
        return estadosPermitidos;
    }

    private void ValidarDepartamento(Departamento departamento)
    {
        if (departamento == null)
        {
            throw new ArgumentException("El departamento no puede estar vacío.");
        }

        if (string.IsNullOrWhiteSpace(departamento.Direccion))
        {
            throw new ArgumentException("La dirección es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(departamento.Colonia))
        {
            throw new ArgumentException("La colonia es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(departamento.Ciudad))
        {
            throw new ArgumentException("La ciudad es obligatoria.");
        }

        if (departamento.Habitaciones <= 0)
        {
            throw new ArgumentException("El número de habitaciones debe ser mayor a cero.");
        }

        if (departamento.Banios <= 0)
        {
            throw new ArgumentException("El número de baños debe ser mayor a cero.");
        }

        if (departamento.PrecioRenta <= 0)
        {
            throw new ArgumentException("El precio de renta debe ser mayor a cero.");
        }

        if (string.IsNullOrWhiteSpace(departamento.Estado))
        {
            throw new ArgumentException("El estado es obligatorio.");
        }

        if (!estadosPermitidos.Contains(departamento.Estado))
        {
            throw new ArgumentException("El estado debe ser Disponible, Rentado o Mantenimiento.");
        }

        if (departamento.Estado == "Rentado" && string.IsNullOrWhiteSpace(departamento.Arrendatario))
        {
            throw new ArgumentException("Cuando el departamento está rentado, debe capturarse el nombre del arrendatario.");
        }
    }

    private static void PrepararDatosSegunEstado(Departamento departamento)
    {
        if (departamento.Estado != "Rentado")
        {
            departamento.Arrendatario = null;
            departamento.FechaInicioRenta = null;
        }

        if (departamento.Estado == "Rentado" && departamento.FechaInicioRenta == null)
        {
            departamento.FechaInicioRenta = DateTime.Today;
        }
    }
}