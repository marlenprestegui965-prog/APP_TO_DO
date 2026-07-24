/*
 * Autor: Marlen Prestegui Castro
 * Historia de usuario: Dar de alta usuarios
 * Proyecto: APP_TO_DO
 */

using APP_TO_DO.Models.RegistroUsuario;
using MySql.Data.MySqlClient;

namespace APP_TO_DO.Services
{
    public class RegistroUsuarioService
    {
        private readonly IConfiguration _configuration;

        public RegistroUsuarioService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public RegistroUsuarioResponse Registrar(
            RegistroUsuarioRequest request)
        {
            string conexion =
                _configuration.GetConnectionString("MysqlConnection");

            using MySqlConnection conn =
                new MySqlConnection(conexion);

            conn.Open();

            // Primero revisa si el correo o usuario ya existe.
            string consultaExistente = @"
                SELECT COUNT(*)
                FROM tbl_usuarios
                WHERE usr = @usr";

            using MySqlCommand verificar =
                new MySqlCommand(consultaExistente, conn);

            verificar.Parameters.AddWithValue(
                "@usr",
                request.Email
            );

            int total = Convert.ToInt32(
                verificar.ExecuteScalar()
            );

            if (total > 0)
            {
                return new RegistroUsuarioResponse
                {
                    Success = false,
                    Mensaje = "El usuario ya está registrado",
                    Id = null
                };
            }

            // Registra al nuevo usuario.
            string insertar = @"
                INSERT INTO tbl_usuarios (usr, pwd)
                VALUES (@usr, @pwd)";

            using MySqlCommand cmd =
                new MySqlCommand(insertar, conn);

            cmd.Parameters.AddWithValue(
                "@usr",
                request.Email
            );

            cmd.Parameters.AddWithValue(
                "@pwd",
                request.Password
            );

            int filas = cmd.ExecuteNonQuery();

            if (filas > 0)
            {
                return new RegistroUsuarioResponse
                {
                    Success = true,
                    Mensaje = "Usuario registrado correctamente",
                    Id = null
                };
            }

            return new RegistroUsuarioResponse
            {
                Success = false,
                Mensaje = "No fue posible registrar al usuario",
                Id = null
            };
        }
    }
}