using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace RentaDepartamentosWeb.Data;

public class ConexionBD
{
    private readonly string cadenaConexion;

    public ConexionBD(IConfiguration configuration)
    {
        cadenaConexion = configuration.GetConnectionString("ConexionSQL") ?? string.Empty;
    }

    public SqlConnection ObtenerConexion()
    {
        return new SqlConnection(cadenaConexion);
    }
}