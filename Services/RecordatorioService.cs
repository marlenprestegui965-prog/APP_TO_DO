using MySql.Data.MySqlClient;
using APP_TO_DO.Models;

namespace APP_TO_DO.Services
{
    public class RecordatorioService
    {
        private readonly IConfiguration _configuration;

        public RecordatorioService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Agregar un nuevo recordatorio
        public void AgregarRecordatorio(Recordatorio recordatorio)
        {
            string conexion = _configuration.GetConnectionString("MySqlConnection");

            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                conn.Open();

                string sql = @"INSERT INTO tbl_recordatorios
                               (titulo, descripcion, fecha, completado, usuario_id)
                               VALUES
                               (@titulo, @descripcion, @fecha, @completado, @usuario_id)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@titulo", recordatorio.Titulo);
                cmd.Parameters.AddWithValue("@descripcion", recordatorio.Descripcion);
                cmd.Parameters.AddWithValue("@fecha", recordatorio.Fecha);
                cmd.Parameters.AddWithValue("@completado", recordatorio.Completado);
                cmd.Parameters.AddWithValue("@usuario_id", recordatorio.UsuarioId);

                cmd.ExecuteNonQuery();
            }
        }

        // Obtener todos los recordatorios
        public List<Recordatorio> ObtenerRecordatorios()
        {
            List<Recordatorio> lista = new List<Recordatorio>();

            string conexion = _configuration.GetConnectionString("MySqlConnection");

            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                conn.Open();

                string sql = "SELECT * FROM tbl_recordatorios";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                MySqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Recordatorio
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        Titulo = dr["titulo"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Fecha = Convert.ToDateTime(dr["fecha"]),
                        Completado = Convert.ToBoolean(dr["completado"]),
                        UsuarioId = Convert.ToInt32(dr["usuario_id"])
                    });
                }
            }

            return lista;
        }
    }
}