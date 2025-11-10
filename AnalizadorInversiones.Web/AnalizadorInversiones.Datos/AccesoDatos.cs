using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalizadorInversiones.Datos
{
    public class AccesoDatos
    {
        private SqlConnection conexion;
        private SqlCommand comando;
        private SqlDataReader lector;

        public SqlDataReader Lector
        {
            get { return lector; }
        }

        public AccesoDatos()
        {
            conexion = new SqlConnection("server=.\\SQLEXPRESS; database=AnalizadorInversiones; integrated security=true");
            comando = new SqlCommand();
        }

        ///Configura el comando para ejecutar un procedimiento almacenado
        public void setearProcedimiento(string spNombre)
        {
            comando.Parameters.Clear(); // Limpiamos parámetros de usos anteriores
            comando.CommandType = CommandType.StoredProcedure;
            comando.CommandText = spNombre;
        }

        ///Ejecuta una consulta de lectura (SELECT). 
        public void ejecutarLectura()
        {
            comando.Connection = conexion;
            try
            {
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                lector = comando.ExecuteReader();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar lectura: " + ex.Message, ex);
            }
        }

        ///Ejecuta una consulta de acción (INSERT, UPDATE, DELETE).
        public void ejecutarAccion()
        {
            comando.Connection = conexion;
            try
            {
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar acción: " + ex.Message, ex);
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
        }

        ///Setea los paraámetros para el comando SQL.
        public void setearParametro(string nombre, object valor)
        {
            comando.Parameters.AddWithValue(nombre, valor);
        }

        ///Cierra el lector (si está abierto) y la conexión.
        public void cerrarConexion()
        {
            if (lector != null && !lector.IsClosed)
            {
                lector.Close();
            }

            if (conexion.State == ConnectionState.Open)
            {
                conexion.Close();
            }
        }
    }
}
