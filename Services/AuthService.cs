using MySql.Data.MySqlClient;

namespace APP_TO_DO.Services
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool ValidarUsuario(string usuario, string password)
        {
            string conexion = _configuration.GetConnectionString("MySqlConnection");

            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                conn.Open();

                string sql = @"SELECT COUNT(*)
                               FROM tbl_usuarios
                               WHERE usr=@usr
                               AND pwd=@pwd";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@usr", usuario);
                cmd.Parameters.AddWithValue("@pwd", password);

                int total = Convert.ToInt32(cmd.ExecuteScalar());

                return total > 0;
            }
        }
    }
}
