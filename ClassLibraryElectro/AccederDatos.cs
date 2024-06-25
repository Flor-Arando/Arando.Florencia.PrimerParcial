using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class AccederDatos
    {
        private static string cadena_conexion;
        private SqlConnection conexion;
        private SqlCommand? comando;
        private SqlDataReader? lector;

        static AccederDatos()
        {
            AccederDatos.cadena_conexion = Properties.Resources.miConexion;
        }

        public AccederDatos()
        {
            this.conexion = new SqlConnection(AccederDatos.cadena_conexion);
        }

        public bool ProbarConexion()
        {
            bool estado = true;

            try
            {
                this.conexion.Open();
            }
            catch (Exception e)
            {
                estado = false;
            }
            finally
            {
                if (this.conexion.State == ConnectionState.Open)
                {
                    this.conexion.Close();
                }
            }

            return estado;
        }
    }
}
