using Microsoft.Data.SqlClient;
using T2_DSW.Models;

namespace T2_DSW.Data
{
    public class OperacionRepository
    {
        private readonly string _cadenaSql;

        public OperacionRepository(IConfiguration configuration)
        {
            _cadenaSql = configuration.GetConnectionString("CadenaSQL")!;
        }

        public List<Operacion> Listar()
        {
            var lista = new List<Operacion>();
            using var cn = new SqlConnection(_cadenaSql);
            string sql = @"SELECT o.IdOperacion, o.CodigoOperacion, o.Descripcion, o.IdCliente, 
                                  ISNULL(c.RazonSocial, 'Operación Interna B2B') AS RazonSocialCliente, o.Estado
                           FROM Operaciones o
                           LEFT JOIN Clientes c ON o.IdCliente = c.IdCliente
                           ORDER BY o.IdOperacion DESC";
            using var cmd = new SqlCommand(sql, cn);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Operacion
                {
                    IdOperacion = Convert.ToInt32(dr["IdOperacion"]),
                    CodigoOperacion = dr["CodigoOperacion"].ToString()!,
                    Descripcion = dr["Descripcion"].ToString()!,
                    IdCliente = dr["IdCliente"] == DBNull.Value ? null : Convert.ToInt32(dr["IdCliente"]),
                    RazonSocialCliente = dr["RazonSocialCliente"].ToString(),
                    Estado = dr["Estado"].ToString()!
                });
            }
            return lista;
        }

        public Operacion? ObtenerPorId(int id)
        {
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("SELECT IdOperacion, CodigoOperacion, Descripcion, IdCliente, Estado FROM Operaciones WHERE IdOperacion = @IdOperacion", cn);
            cmd.Parameters.AddWithValue("@IdOperacion", id);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Operacion
                {
                    IdOperacion = Convert.ToInt32(dr["IdOperacion"]),
                    CodigoOperacion = dr["CodigoOperacion"].ToString()!,
                    Descripcion = dr["Descripcion"].ToString()!,
                    IdCliente = dr["IdCliente"] == DBNull.Value ? null : Convert.ToInt32(dr["IdCliente"]),
                    Estado = dr["Estado"].ToString()!
                };
            }
            return null;
        }

        public bool Registrar(Operacion op)
        {
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("INSERT INTO Operaciones (CodigoOperacion, Descripcion, IdCliente, Estado) VALUES (@CodigoOperacion, @Descripcion, @IdCliente, @Estado)", cn);
            cmd.Parameters.AddWithValue("@CodigoOperacion", op.CodigoOperacion);
            cmd.Parameters.AddWithValue("@Descripcion", op.Descripcion);
            cmd.Parameters.AddWithValue("@IdCliente", (object?)op.IdCliente ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Estado", op.Estado);
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Actualizar(Operacion op)
        {
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("UPDATE Operaciones SET CodigoOperacion = @CodigoOperacion, Descripcion = @Descripcion, IdCliente = @IdCliente, Estado = @Estado WHERE IdOperacion = @IdOperacion", cn);
            cmd.Parameters.AddWithValue("@IdOperacion", op.IdOperacion);
            cmd.Parameters.AddWithValue("@CodigoOperacion", op.CodigoOperacion);
            cmd.Parameters.AddWithValue("@Descripcion", op.Descripcion);
            cmd.Parameters.AddWithValue("@IdCliente", (object?)op.IdCliente ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Estado", op.Estado);
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Cerrar(int id)
        {
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("UPDATE Operaciones SET Estado = 'Cerrada' WHERE IdOperacion = @IdOperacion", cn);
            cmd.Parameters.AddWithValue("@IdOperacion", id);
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
