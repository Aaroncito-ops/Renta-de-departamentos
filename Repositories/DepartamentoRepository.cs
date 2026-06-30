using System.Data;
using Microsoft.Data.SqlClient;
using RentaDepartamentosWeb.Data;
using RentaDepartamentosWeb.Models;

namespace RentaDepartamentosWeb.Repositories;

public class DepartamentoRepository : IDepartamentoRepository
{
    private readonly ConexionBD conexionBD;

    public DepartamentoRepository(ConexionBD conexionBD)
    {
        this.conexionBD = conexionBD;
    }

    public void AgregarDepartamento(Departamento departamento)
    {
        using SqlConnection conexion = conexionBD.ObtenerConexion();

        string consulta = @"
            INSERT INTO Departamentos
            (Direccion, Colonia, Ciudad, Habitaciones, Banios, PrecioRenta, Estado, Arrendatario, FechaInicioRenta)
            VALUES
            (@Direccion, @Colonia, @Ciudad, @Habitaciones, @Banios, @PrecioRenta, @Estado, @Arrendatario, @FechaInicioRenta)";

        using SqlCommand comando = new SqlCommand(consulta, conexion);

        AgregarParametrosDepartamento(comando, departamento);

        conexion.Open();
        comando.ExecuteNonQuery();
    }

    public List<Departamento> ObtenerDepartamentos()
    {
        List<Departamento> departamentos = new List<Departamento>();

        using SqlConnection conexion = conexionBD.ObtenerConexion();

        string consulta = @"
            SELECT Id, Direccion, Colonia, Ciudad, Habitaciones, Banios, PrecioRenta, Estado, Arrendatario, FechaInicioRenta
            FROM Departamentos
            ORDER BY Id DESC";

        using SqlCommand comando = new SqlCommand(consulta, conexion);

        conexion.Open();

        using SqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            departamentos.Add(MapearDepartamento(lector));
        }

        return departamentos;
    }

    public Departamento? ObtenerDepartamentoPorId(int id)
    {
        using SqlConnection conexion = conexionBD.ObtenerConexion();

        string consulta = @"
            SELECT Id, Direccion, Colonia, Ciudad, Habitaciones, Banios, PrecioRenta, Estado, Arrendatario, FechaInicioRenta
            FROM Departamentos
            WHERE Id = @Id";

        using SqlCommand comando = new SqlCommand(consulta, conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        conexion.Open();

        using SqlDataReader lector = comando.ExecuteReader();

        if (lector.Read())
        {
            return MapearDepartamento(lector);
        }

        return null;
    }

    public List<Departamento> ObtenerDepartamentosDisponibles()
    {
        List<Departamento> departamentos = new List<Departamento>();

        using SqlConnection conexion = conexionBD.ObtenerConexion();

        string consulta = @"
            SELECT Id, Direccion, Colonia, Ciudad, Habitaciones, Banios, PrecioRenta, Estado, Arrendatario, FechaInicioRenta
            FROM Departamentos
            WHERE Estado = @Estado
            ORDER BY PrecioRenta ASC";

        using SqlCommand comando = new SqlCommand(consulta, conexion);
        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = "Disponible";

        conexion.Open();

        using SqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            departamentos.Add(MapearDepartamento(lector));
        }

        return departamentos;
    }

    public List<Departamento> BuscarDepartamentos(
        string? ciudad,
        string? colonia,
        string? estado,
        decimal? precioMinimo,
        decimal? precioMaximo
    )
    {
        List<Departamento> departamentos = new List<Departamento>();

        using SqlConnection conexion = conexionBD.ObtenerConexion();

        string consulta = @"
            SELECT Id, Direccion, Colonia, Ciudad, Habitaciones, Banios, PrecioRenta, Estado, Arrendatario, FechaInicioRenta
            FROM Departamentos
            WHERE
                (@Ciudad IS NULL OR Ciudad LIKE '%' + @Ciudad + '%')
                AND (@Colonia IS NULL OR Colonia LIKE '%' + @Colonia + '%')
                AND (@Estado IS NULL OR Estado = @Estado)
                AND (@PrecioMinimo IS NULL OR PrecioRenta >= @PrecioMinimo)
                AND (@PrecioMaximo IS NULL OR PrecioRenta <= @PrecioMaximo)
            ORDER BY PrecioRenta ASC";

        using SqlCommand comando = new SqlCommand(consulta, conexion);

        comando.Parameters.Add("@Ciudad", SqlDbType.NVarChar, 100).Value =
            string.IsNullOrWhiteSpace(ciudad) ? DBNull.Value : ciudad;

        comando.Parameters.Add("@Colonia", SqlDbType.NVarChar, 100).Value =
            string.IsNullOrWhiteSpace(colonia) ? DBNull.Value : colonia;

        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value =
            string.IsNullOrWhiteSpace(estado) ? DBNull.Value : estado;

        comando.Parameters.Add("@PrecioMinimo", SqlDbType.Decimal).Value =
            precioMinimo.HasValue ? precioMinimo.Value : DBNull.Value;

        comando.Parameters.Add("@PrecioMaximo", SqlDbType.Decimal).Value =
            precioMaximo.HasValue ? precioMaximo.Value : DBNull.Value;

        conexion.Open();

        using SqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            departamentos.Add(MapearDepartamento(lector));
        }

        return departamentos;
    }

    public void ActualizarDepartamento(Departamento departamento)
    {
        using SqlConnection conexion = conexionBD.ObtenerConexion();

        string consulta = @"
            UPDATE Departamentos
            SET
                Direccion = @Direccion,
                Colonia = @Colonia,
                Ciudad = @Ciudad,
                Habitaciones = @Habitaciones,
                Banios = @Banios,
                PrecioRenta = @PrecioRenta,
                Estado = @Estado,
                Arrendatario = @Arrendatario,
                FechaInicioRenta = @FechaInicioRenta
            WHERE Id = @Id";

        using SqlCommand comando = new SqlCommand(consulta, conexion);

        comando.Parameters.Add("@Id", SqlDbType.Int).Value = departamento.Id;
        AgregarParametrosDepartamento(comando, departamento);

        conexion.Open();
        comando.ExecuteNonQuery();
    }

    public void EliminarDepartamento(int id)
    {
        using SqlConnection conexion = conexionBD.ObtenerConexion();

        string consulta = "DELETE FROM Departamentos WHERE Id = @Id";

        using SqlCommand comando = new SqlCommand(consulta, conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        conexion.Open();
        comando.ExecuteNonQuery();
    }

    public void CambiarEstado(
        int id,
        string estado,
        string? arrendatario,
        DateTime? fechaInicioRenta
    )
    {
        using SqlConnection conexion = conexionBD.ObtenerConexion();

        string consulta = @"
            UPDATE Departamentos
            SET
                Estado = @Estado,
                Arrendatario = @Arrendatario,
                FechaInicioRenta = @FechaInicioRenta
            WHERE Id = @Id";

        using SqlCommand comando = new SqlCommand(consulta, conexion);

        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = estado;
        comando.Parameters.Add("@Arrendatario", SqlDbType.NVarChar, 120).Value =
            string.IsNullOrWhiteSpace(arrendatario) ? DBNull.Value : arrendatario;
        comando.Parameters.Add("@FechaInicioRenta", SqlDbType.Date).Value =
            fechaInicioRenta.HasValue ? fechaInicioRenta.Value : DBNull.Value;

        conexion.Open();
        comando.ExecuteNonQuery();
    }

    private static void AgregarParametrosDepartamento(SqlCommand comando, Departamento departamento)
    {
        comando.Parameters.Add("@Direccion", SqlDbType.NVarChar, 150).Value = departamento.Direccion;
        comando.Parameters.Add("@Colonia", SqlDbType.NVarChar, 100).Value = departamento.Colonia;
        comando.Parameters.Add("@Ciudad", SqlDbType.NVarChar, 100).Value = departamento.Ciudad;
        comando.Parameters.Add("@Habitaciones", SqlDbType.Int).Value = departamento.Habitaciones;
        comando.Parameters.Add("@Banios", SqlDbType.Int).Value = departamento.Banios;
        comando.Parameters.Add("@PrecioRenta", SqlDbType.Decimal).Value = departamento.PrecioRenta;
        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = departamento.Estado;
        comando.Parameters.Add("@Arrendatario", SqlDbType.NVarChar, 120).Value =
            string.IsNullOrWhiteSpace(departamento.Arrendatario) ? DBNull.Value : departamento.Arrendatario;
        comando.Parameters.Add("@FechaInicioRenta", SqlDbType.Date).Value =
            departamento.FechaInicioRenta.HasValue ? departamento.FechaInicioRenta.Value : DBNull.Value;
    }

    private static Departamento MapearDepartamento(SqlDataReader lector)
    {
        return new Departamento
        {
            Id = Convert.ToInt32(lector["Id"]),
            Direccion = lector["Direccion"].ToString() ?? string.Empty,
            Colonia = lector["Colonia"].ToString() ?? string.Empty,
            Ciudad = lector["Ciudad"].ToString() ?? string.Empty,
            Habitaciones = Convert.ToInt32(lector["Habitaciones"]),
            Banios = Convert.ToInt32(lector["Banios"]),
            PrecioRenta = Convert.ToDecimal(lector["PrecioRenta"]),
            Estado = lector["Estado"].ToString() ?? string.Empty,
            Arrendatario = lector["Arrendatario"] == DBNull.Value ? null : lector["Arrendatario"].ToString(),
            FechaInicioRenta = lector["FechaInicioRenta"] == DBNull.Value ? null : Convert.ToDateTime(lector["FechaInicioRenta"])
        };
    }
}