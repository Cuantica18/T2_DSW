using Microsoft.Data.SqlClient;
using T2_DSW.Models;

namespace T2_DSW.Data
{
    public class ClienteRepository
    {
        private readonly string _cadenaSql;

        public ClienteRepository(IConfiguration configuration)
        {
            _cadenaSql = configuration.GetConnectionString("CadenaSQL")!;
        }

        public List<Cliente> Listar()
        {
            var lista = new List<Cliente>();
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("SELECT IdCliente, RUC, RazonSocial, Contacto, Correo, Telefono, Activo FROM Clientes WHERE Activo = 1 ORDER BY IdCliente DESC", cn);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Cliente
                {
                    IdCliente = Convert.ToInt32(dr["IdCliente"]),
                    RUC = dr["RUC"].ToString()!,
                    RazonSocial = dr["RazonSocial"].ToString()!,
                    Contacto = dr["Contacto"].ToString()!,
                    Correo = dr["Correo"].ToString()!,
                    Telefono = dr["Telefono"].ToString()!,
                    Activo = Convert.ToBoolean(dr["Activo"])
                });
            }
            return lista;
        }

        public Cliente? ObtenerPorId(int id)
        {
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("SELECT IdCliente, RUC, RazonSocial, Contacto, Correo, Telefono, Activo FROM Clientes WHERE IdCliente = @IdCliente", cn);
            cmd.Parameters.AddWithValue("@IdCliente", id);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Cliente
                {
                    IdCliente = Convert.ToInt32(dr["IdCliente"]),
                    RUC = dr["RUC"].ToString()!,
                    RazonSocial = dr["RazonSocial"].ToString()!,
                    Contacto = dr["Contacto"].ToString()!,
                    Correo = dr["Correo"].ToString()!,
                    Telefono = dr["Telefono"].ToString()!,
                    Activo = Convert.ToBoolean(dr["Activo"])
                };
            }
            return null;
        }

        public bool Registrar(Cliente c)
        {
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("INSERT INTO Clientes (RUC, RazonSocial, Contacto, Correo, Telefono) VALUES (@RUC, @RazonSocial, @Contacto, @Correo, @Telefono)", cn);
            cmd.Parameters.AddWithValue("@RUC", c.RUC);
            cmd.Parameters.AddWithValue("@RazonSocial", c.RazonSocial);
            cmd.Parameters.AddWithValue("@Contacto", c.Contacto);
            cmd.Parameters.AddWithValue("@Correo", c.Correo);
            cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Actualizar(Cliente c)
        {
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("UPDATE Clientes SET RUC = @RUC, RazonSocial = @RazonSocial, Contacto = @Contacto, Correo = @Correo, Telefono = @Telefono WHERE IdCliente = @IdCliente", cn);
            cmd.Parameters.AddWithValue("@IdCliente", c.IdCliente);
            cmd.Parameters.AddWithValue("@RUC", c.RUC);
            cmd.Parameters.AddWithValue("@RazonSocial", c.RazonSocial);
            cmd.Parameters.AddWithValue("@Contacto", c.Contacto);
            cmd.Parameters.AddWithValue("@Correo", c.Correo);
            cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("UPDATE Clientes SET Activo = 0 WHERE IdCliente = @IdCliente", cn);
            cmd.Parameters.AddWithValue("@IdCliente", id);
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
