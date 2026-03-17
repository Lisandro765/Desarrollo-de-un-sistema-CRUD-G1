using RegistroUsurios.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace RegistroUsurios.Data
{
    public class UsuarioDAL
    {
       
        public List<Usuario> ObtenerTodos()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection con = new SqlConnection(Conexion.Cadena)) //
            {
                string query = "SELECT Id, Nombres, Apellidos, Correo, Edad, Activo FROM Usuarios"; //
                SqlCommand cmd = new SqlCommand(query, con);

                try
                {
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new Usuario
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombres = dr["Nombres"].ToString(),
                            Apellidos = dr["Apellidos"].ToString(),
                            Correo = dr["Correo"].ToString(),
                            Edad = Convert.ToInt32(dr["Edad"]),
                            Activo = Convert.ToBoolean(dr["Activo"])
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al listar: " + ex.Message);
                }
            }
            return lista;
        }

        // 2. BUSCAR un usuario por ID
        public Usuario ObtenerPorId(int id)
        {
            Usuario usuario = null;
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                string query = "SELECT * FROM Usuarios WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    usuario = new Usuario
                    {
                        Id = (int)dr["Id"],
                        Nombres = dr["Nombres"].ToString(),
                        Apellidos = dr["Apellidos"].ToString(),
                        Correo = dr["Correo"].ToString(),
                        Edad = (int)dr["Edad"],
                        Activo = (bool)dr["Activo"]
                    };
                }
            }
            return usuario;
        }

        // 3. INSERTAR un usuario
        public bool Insertar(Usuario usuario)
        {
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                string query = "INSERT INTO Usuarios (Nombres, Apellidos, Correo, Edad, Activo) VALUES (@Nombres, @Apellidos, @Correo, @Edad, @Activo)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Nombres", usuario.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", usuario.Apellidos);
                cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                cmd.Parameters.AddWithValue("@Edad", usuario.Edad);
                cmd.Parameters.AddWithValue("@Activo", usuario.Activo);

                con.Open();
                int filasAfectadas = cmd.ExecuteNonQuery();
                return filasAfectadas > 0;
            }
        }

        // 4. ACTUALIZAR un usuario
        public bool Actualizar(Usuario usuario)
        {
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                string query = @"UPDATE Usuarios SET Nombres=@Nombres, Apellidos=@Apellidos, 
                                 Correo=@Correo, Edad=@Edad, Activo=@Activo WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", usuario.Id);
                cmd.Parameters.AddWithValue("@Nombres", usuario.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", usuario.Apellidos);
                cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                cmd.Parameters.AddWithValue("@Edad", usuario.Edad);
                cmd.Parameters.AddWithValue("@Activo", usuario.Activo);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 5. ELIMINAR un usuario (Físico)
        public bool Eliminar(int id)
        {
            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                string query = "DELETE FROM Usuarios WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}