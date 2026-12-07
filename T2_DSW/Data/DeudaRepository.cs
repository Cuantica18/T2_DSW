using Microsoft.Data.SqlClient;
using T2_DSW.Models;

namespace T2_DSW.Data
{
    public class DeudaRepository
    {
        private readonly string _cadenaSql;

        public DeudaRepository(IConfiguration configuration)
        {
            _cadenaSql = configuration.GetConnectionString("CadenaSQL")!;
        }

        public List<Deuda> Listar()
        {
            var lista = new List<Deuda>();
            using var cn = new SqlConnection(_cadenaSql);
            string sql = @"SELECT d.IdDeuda, d.IdOperacion, o.CodigoOperacion, d.IdConcepto, 
                                  c.Nombre AS NombreConcepto, d.Periodo, d.Monto, d.FechaEmision, d.Estado
                           FROM Deudas d
                           INNER JOIN Operaciones o ON d.IdOperacion = o.IdOperacion
                           INNER JOIN ConceptosCobro c ON d.IdConcepto = c.IdConcepto
                           ORDER BY d.Estado DESC, d.IdDeuda DESC";
            using var cmd = new SqlCommand(sql, cn);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Deuda
                {
                    IdDeuda = Convert.ToInt32(dr["IdDeuda"]),
                    IdOperacion = Convert.ToInt32(dr["IdOperacion"]),
                    CodigoOperacion = dr["CodigoOperacion"].ToString(),
                    IdConcepto = Convert.ToInt32(dr["IdConcepto"]),
                    NombreConcepto = dr["NombreConcepto"].ToString(),
                    Periodo = dr["Periodo"].ToString()!,
                    Monto = Convert.ToDecimal(dr["Monto"]),
                    FechaEmision = Convert.ToDateTime(dr["FechaEmision"]),
                    Estado = dr["Estado"].ToString()!
                });
            }
            return lista;
        }

        public List<(int IdConcepto, string Descripcion)> ListarConceptos()
        {
            var lista = new List<(int, string)>();
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("SELECT IdConcepto, Nombre, MontoBase FROM ConceptosCobro WHERE Activo = 1", cn);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add((
                    Convert.ToInt32(dr["IdConcepto"]),
                    $"{dr["Nombre"]} (S/ {Convert.ToDecimal(dr["MontoBase"]):N2})"
                ));
            }
            return lista;
        }

        public bool Registrar(Deuda d)
        {
            using var cn = new SqlConnection(_cadenaSql);
            using var cmd = new SqlCommand("INSERT INTO Deudas (IdOperacion, IdConcepto, Periodo, Monto, Estado) VALUES (@IdOperacion, @IdConcepto, @Periodo, @Monto, 'Pendiente')", cn);
            cmd.Parameters.AddWithValue("@IdOperacion", d.IdOperacion);
            cmd.Parameters.AddWithValue("@IdConcepto", d.IdConcepto);
            cmd.Parameters.AddWithValue("@Periodo", d.Periodo);
            cmd.Parameters.AddWithValue("@Monto", d.Monto);
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool LiquidarDeuda(int idDeuda, string metodoPago)
        {
            using var cn = new SqlConnection(_cadenaSql);
            cn.Open();
            using var tx = cn.BeginTransaction();

            try
            {
                // 1. Obtener monto de la deuda pendiente
                decimal monto = 0;
                using (var cmdGet = new SqlCommand("SELECT Monto FROM Deudas WHERE IdDeuda = @IdDeuda AND Estado = 'Pendiente'", cn, tx))
                {
                    cmdGet.Parameters.AddWithValue("@IdDeuda", idDeuda);
                    var res = cmdGet.ExecuteScalar();
                    if (res == null) return false;
                    monto = Convert.ToDecimal(res);
                }

                // 2. Insertar cabecera en Pagos y obtener IdPago
                int idPago;
                using (var cmdPago = new SqlCommand("INSERT INTO Pagos (MetodoPago, MontoTotal, Observacion) OUTPUT INSERTED.IdPago VALUES (@MetodoPago, @MontoTotal, @Obs)", cn, tx))
                {
                    cmdPago.Parameters.AddWithValue("@MetodoPago", metodoPago);
                    cmdPago.Parameters.AddWithValue("@MontoTotal", monto);
                    cmdPago.Parameters.AddWithValue("@Obs", $"Liquidación directa Deuda #{idDeuda}");
                    idPago = Convert.ToInt32(cmdPago.ExecuteScalar());
                }

                // 3. Registrar DetallePagos (evita doble cobro por restricción UNIQUE)
                using (var cmdDet = new SqlCommand("INSERT INTO DetallePagos (IdPago, IdDeuda) VALUES (@IdPago, @IdDeuda)", cn, tx))
                {
                    cmdDet.Parameters.AddWithValue("@IdPago", idPago);
                    cmdDet.Parameters.AddWithValue("@IdDeuda", idDeuda);
                    cmdDet.ExecuteNonQuery();
                }

                // 4. Actualizar estado de la deuda a Pagado
                using (var cmdUpd = new SqlCommand("UPDATE Deudas SET Estado = 'Pagado' WHERE IdDeuda = @IdDeuda", cn, tx))
                {
                    cmdUpd.Parameters.AddWithValue("@IdDeuda", idDeuda);
                    cmdUpd.ExecuteNonQuery();
                }

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
