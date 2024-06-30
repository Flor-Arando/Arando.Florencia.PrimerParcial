using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Entidades
{
    public class AccederDatos
    {
        private static string cadenaConexion;
        private SqlConnection conexion;

        static AccederDatos()
        {
            AccederDatos.cadenaConexion = Properties.Resources.miConexion;
        }

        public AccederDatos()
        {
            this.conexion = new SqlConnection(AccederDatos.cadenaConexion);
        }

        public bool ProbarConexion()
        {
            bool estado = true;

            try
            {
                this.conexion.Open();
            }
            catch (Exception ex)
            {
                estado = false;
                throw new Exception($"Compruebe la conexión: {ex.Message}");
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
      
        public bool CrearDato(Electrodomestico electro) // no le paso id porq sino no me lo toma en la tabla aunque no deba ir en insert
        {
            bool estado = true;
            string sql;
            try
            {
                if(electro.Id == 0)
                {

                    sql = "INSERT INTO Electrodomestico7 (tipo, nombre, precio, potencia, capacidad, tipoDeUso, tipoDeConexion, dispenserDeAgua, luzInterior, " +
                     "fabricaHielo, noFrost, temporizador, termostato, tienePulsador, cantVelocidades, pantallaTactil, grillElectrico, " +
                     "tieneRanuras, nivelDeTostado) " +
                     "VALUES (@Tipo, @Nombre, @Precio, @Potencia, @Capacidad, @TipoDeUso, @TipoDeConexion, @DispenserDeAgua, @LuzInterior, @FabricaHielo, " +
                     "@NoFrost, @Temporizador, @Termostato, @TienePulsador, @CantVelocidades, @PantallaTactil, @GrillElectrico, @TieneRanuras, @NivelDeTostado)";
                }
                else
                {
                     sql = "SET IDENTITY_INSERT dbo.Electrodomestico7 ON; INSERT INTO Electrodomestico7 (id, tipo, nombre, precio, potencia, capacidad, tipoDeUso, tipoDeConexion, dispenserDeAgua, luzInterior, " +
                     "fabricaHielo, noFrost, temporizador, termostato, tienePulsador, cantVelocidades, pantallaTactil, grillElectrico, " +
                     "tieneRanuras, nivelDeTostado) " +
                     "VALUES (@Id, @Tipo, @Nombre, @Precio, @Potencia, @Capacidad, @TipoDeUso, @TipoDeConexion, @DispenserDeAgua, @LuzInterior, @FabricaHielo, " +
                     "@NoFrost, @Temporizador, @Termostato, @TienePulsador, @CantVelocidades, @PantallaTactil, @GrillElectrico, @TieneRanuras, @NivelDeTostado)";
                   
                }
                
                using (SqlCommand comando = new SqlCommand(sql))
                {
                    if (electro.Id > 0)
                    {
                        comando.Parameters.AddWithValue("@Id", electro.Id);
                    }
                    comando.Parameters.AddWithValue("@Tipo", electro.GetType().Name);
                    comando.Parameters.AddWithValue("@Nombre", electro.Nombre);
                    comando.Parameters.AddWithValue("@Precio", electro.Precio);
                    comando.Parameters.AddWithValue("@Potencia", electro.Potencia);
                    comando.Parameters.AddWithValue("@Capacidad", electro.Capacidad);
                    comando.Parameters.AddWithValue("@TipoDeUso", DBNull.Value);
                    comando.Parameters.AddWithValue("@TipoDeConexion", DBNull.Value);
                    comando.Parameters.AddWithValue("@DispenserDeAgua", DBNull.Value);
                    comando.Parameters.AddWithValue("@LuzInterior", DBNull.Value);
                    comando.Parameters.AddWithValue("@FabricaHielo", DBNull.Value);
                    comando.Parameters.AddWithValue("@NoFrost", DBNull.Value);
                    comando.Parameters.AddWithValue("@Temporizador", DBNull.Value);
                    comando.Parameters.AddWithValue("@Termostato", DBNull.Value);
                    comando.Parameters.AddWithValue("@TienePulsador", DBNull.Value);
                    comando.Parameters.AddWithValue("@CantVelocidades", DBNull.Value);
                    comando.Parameters.AddWithValue("@PantallaTactil", DBNull.Value);
                    comando.Parameters.AddWithValue("@GrillElectrico", DBNull.Value);
                    comando.Parameters.AddWithValue("@TieneRanuras", DBNull.Value);
                    comando.Parameters.AddWithValue("@NivelDeTostado", DBNull.Value);
                    
                    if (electro is HeladeraConFreezer heladeraConFreezer)
                    {
                        comando.Parameters["@DispenserDeAgua"].Value = heladeraConFreezer.TieneDispenserDeAgua;
                        comando.Parameters["@LuzInterior"].Value = heladeraConFreezer.LuzInterior;
                        comando.Parameters["@FabricaHielo"].Value = heladeraConFreezer.FabricaHielo;
                        comando.Parameters["@NoFrost"].Value = heladeraConFreezer.NoFrost;
                    }
                    else if (electro is Licuadora licuadora)
                    {
                        comando.Parameters["@CantVelocidades"].Value = licuadora.CantVelocidades;
                        comando.Parameters["@TienePulsador"].Value = licuadora.TienePulsador;
                    }
                    
                    else if (electro is Horno horno)
                    {
                        comando.Parameters["@TipoDeUso"].Value = horno.EtipoDeUso;
                        comando.Parameters["@TipoDeConexion"].Value = horno.EtipoDeConexion;
                        comando.Parameters["@Temporizador"].Value = horno.Temporizador;
                        comando.Parameters["@Termostato"].Value = horno.Termostato;
                    }
                    else if (electro is Microondas microondas)
                    {
                        comando.Parameters["@PantallaTactil"].Value = microondas.PantallaTactil;
                        comando.Parameters["@GrillElectrico"].Value = microondas.GrillElectrico;
                    }
                    else if (electro is Cocina cocina)
                    {
                        comando.Parameters["@TipoDeUso"].Value = cocina.EtipoDeUso;
                        comando.Parameters["@TipoDeConexion"].Value = cocina.EtipoDeConexion;
                    }
                    else if (electro is Tostadora tostadora)
                    {
                        comando.Parameters["@TieneRanuras"].Value = tostadora.TieneRanuras;
                        comando.Parameters["@NivelDeTostado"].Value = tostadora.NivelDeTostado;
                    }
                    else if (electro is Heladera heladera)
                    {
                        comando.Parameters["@DispenserDeAgua"].Value = heladera.TieneDispenserDeAgua;
                        comando.Parameters["@LuzInterior"].Value = heladera.LuzInterior;
                    }
                    else
                    {
                        throw new ArgumentException("Tipo de objeto no soportado");
                    }

                    comando.Connection = this.conexion;
                    this.conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();
                    estado = filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {             
                estado = false;
                throw new Exception($"No se cargaron los datos. Puede comprobar que los datos no esten repetidos o tener mayor información con: {ex.Message}");
            }
            finally
            {
                this.conexion.Close();
            }

            return estado;
        }


        public bool ActualizarDato(Electrodomestico electro, int id) //ok 
        {   
            electro.Id = id;
            bool estado = true;
            try
            {
                string sql = "UPDATE Electrodomestico7 SET " +
                     "tipo = @Tipo, " +
                     "nombre = @Nombre, " +
                     "precio = @Precio, " +
                     "potencia = @Potencia, " +
                     "capacidad = @Capacidad, " +
                     "tipoDeUso = @TipoDeUso, " +
                     "tipoDeConexion = @TipoDeConexion, " +
                     "dispenserDeAgua = @DispenserDeAgua, " +
                     "luzInterior = @LuzInterior, " +
                     "fabricaHielo = @FabricaHielo, " +
                     "noFrost = @NoFrost, " +
                     "temporizador = @Temporizador, " +
                     "termostato = @Termostato, " +
                     "tienePulsador = @TienePulsador, " +
                     "cantVelocidades = @CantVelocidades, " +
                     "pantallaTactil = @PantallaTactil, " +
                     "grillElectrico = @GrillElectrico, " +
                     "tieneRanuras = @TieneRanuras, " +
                     "nivelDeTostado = @NivelDeTostado " +
                     "WHERE id = @Id";

                using (SqlCommand comando = new SqlCommand(sql))
                {
                    comando.Parameters.AddWithValue("@Id", electro.Id);
                    comando.Parameters.AddWithValue("@Tipo", electro.GetType().Name);
                    comando.Parameters.AddWithValue("@Nombre", electro.Nombre);
                    comando.Parameters.AddWithValue("@Precio", electro.Precio);
                    comando.Parameters.AddWithValue("@Potencia", electro.Potencia);
                    comando.Parameters.AddWithValue("@Capacidad", electro.Capacidad);
                    comando.Parameters.AddWithValue("@TipoDeUso", DBNull.Value);
                    comando.Parameters.AddWithValue("@TipoDeConexion", DBNull.Value);
                    comando.Parameters.AddWithValue("@DispenserDeAgua", DBNull.Value);
                    comando.Parameters.AddWithValue("@LuzInterior", DBNull.Value);
                    comando.Parameters.AddWithValue("@FabricaHielo", DBNull.Value);
                    comando.Parameters.AddWithValue("@NoFrost", DBNull.Value);
                    comando.Parameters.AddWithValue("@Temporizador", DBNull.Value);
                    comando.Parameters.AddWithValue("@Termostato", DBNull.Value);
                    comando.Parameters.AddWithValue("@TienePulsador", DBNull.Value);
                    comando.Parameters.AddWithValue("@CantVelocidades", DBNull.Value);
                    comando.Parameters.AddWithValue("@PantallaTactil", DBNull.Value);
                    comando.Parameters.AddWithValue("@GrillElectrico", DBNull.Value);
                    comando.Parameters.AddWithValue("@TieneRanuras", DBNull.Value);
                    comando.Parameters.AddWithValue("@NivelDeTostado", DBNull.Value);

                    if (electro is Horno horno)
                    {
                        comando.Parameters["@TipoDeUso"].Value = horno.EtipoDeUso;
                        comando.Parameters["@TipoDeConexion"].Value = horno.EtipoDeConexion;
                        comando.Parameters["@Temporizador"].Value = horno.Temporizador;
                        comando.Parameters["@Termostato"].Value = horno.Termostato;
                    }
                    else if (electro is Licuadora licuadora)
                    {                    
                        comando.Parameters["@CantVelocidades"].Value = licuadora.CantVelocidades;
                        comando.Parameters["@TienePulsador"].Value = licuadora.TienePulsador;
                    }
                    else if (electro is Cocina cocina)
                    {
                        comando.Parameters["@TipoDeUso"].Value = cocina.EtipoDeUso;
                        comando.Parameters["@TipoDeConexion"].Value = cocina.EtipoDeConexion;
                    }
                    
                    else if (electro is Microondas microondas)
                    {
                        comando.Parameters["@PantallaTactil"].Value = microondas.PantallaTactil;
                        comando.Parameters["@GrillElectrico"].Value = microondas.GrillElectrico;
                    }
                    else if (electro is HeladeraConFreezer heladeraConFreezer)
                    {
                        comando.Parameters["@DispenserDeAgua"].Value = heladeraConFreezer.TieneDispenserDeAgua;
                        comando.Parameters["@LuzInterior"].Value = heladeraConFreezer.LuzInterior;
                        comando.Parameters["@FabricaHielo"].Value = heladeraConFreezer.FabricaHielo;
                        comando.Parameters["@NoFrost"].Value = heladeraConFreezer.NoFrost;
                    }
                    else if (electro is Tostadora tostadora)
                    {
                        comando.Parameters["@TieneRanuras"].Value = tostadora.TieneRanuras;
                        comando.Parameters["@NivelDeTostado"].Value = tostadora.NivelDeTostado;
                    }
                    else if (electro is Heladera heladera)
                    {
                        comando.Parameters["@DispenserDeAgua"].Value = heladera.TieneDispenserDeAgua;
                        comando.Parameters["@LuzInterior"].Value = heladera.LuzInterior;
                    }
                    else
                    {
                        throw new ArgumentException("Tipo de objeto no soportado");
                    }

                    comando.Connection = this.conexion;
                    this.conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();
                    estado = filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                estado = false;
                throw new Exception($"No se pudo actualizar el electroméstico: {ex.Message}");
            }
            finally
            {
                this.conexion.Close();
            }

            return estado;
        }

        public bool EliminarDato(Electrodomestico electro, int id)
        {
            bool estado = true;
            electro.Id = id;

            try
            {
                string sql = "DELETE FROM Electrodomestico7 WHERE id = @Id";
                using (SqlCommand comando = new SqlCommand(sql))
                {
                    comando.Parameters.AddWithValue("@Id", electro.Id);

                    comando.Connection = this.conexion;
                    this.conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();
                    estado = filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                estado = false;
                throw new Exception($"No se pudo eliminar el electrodoméstico: {ex.Message}");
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

        public List<Electrodomestico> ObtenerTodosLosElectrodomesticos()
        {
            List<Electrodomestico> lista = new List<Electrodomestico>();

            try
            {
                string sql = "SELECT id, tipo, nombre, precio, potencia, capacidad, tipoDeUso, tipoDeConexion, dispenserDeAgua, luzInterior, fabricaHielo, noFrost, temporizador, termostato, tienePulsador, cantVelocidades, pantallaTactil, grillElectrico, tieneRanuras, nivelDeTostado FROM Electrodomestico7";

                using (SqlCommand comando = new SqlCommand(sql, this.conexion))
                {
                    this.conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            string tipo = lector["tipo"].ToString();
                            Electrodomestico electrodomestico = null;

                            switch (tipo)
                            {
                                case "Horno":
                                    electrodomestico = new Horno(
                                        lector["id"] != DBNull.Value ? Convert.ToInt32(lector["id"]) : 0,
                                        lector["tipo"].ToString(),
                                        lector["nombre"] != DBNull.Value ? Convert.ToString(lector["nombre"]) : string.Empty,
                                        lector["precio"] != DBNull.Value ? Convert.ToDouble(lector["precio"]) : 0.0,
                                        lector["potencia"] != DBNull.Value ? Convert.ToInt32(lector["potencia"]) : 0,
                                        lector["capacidad"] != DBNull.Value ? Convert.ToDouble(lector["capacidad"]) : 0.0,
                                        lector["tipoDeUso"] != DBNull.Value ? (EtipoDeUso)Enum.Parse(typeof(EtipoDeUso), lector["tipoDeUso"].ToString()) : default(EtipoDeUso),
                                        lector["tipoDeConexion"] != DBNull.Value ? (EtipoDeConexion)Enum.Parse(typeof(EtipoDeConexion), lector["tipoDeConexion"].ToString()) : default(EtipoDeConexion),
                                        lector["temporizador"] != DBNull.Value ? Convert.ToBoolean(lector["temporizador"]) : false,
                                        lector["termostato"] != DBNull.Value ? Convert.ToBoolean(lector["termostato"]) : false
                                    );
                                    break;

                                case "HeladeraConFreezer":
                                    electrodomestico = new HeladeraConFreezer(
                                        lector["id"] != DBNull.Value ? Convert.ToInt32(lector["id"]) : 0,
                                        lector["tipo"].ToString(),
                                        lector["nombre"] != DBNull.Value ? Convert.ToString(lector["nombre"]) : string.Empty,
                                        lector["precio"] != DBNull.Value ? Convert.ToDouble(lector["precio"]) : 0.0,
                                        lector["potencia"] != DBNull.Value ? Convert.ToInt32(lector["potencia"]) : 0,
                                        lector["capacidad"] != DBNull.Value ? Convert.ToDouble(lector["capacidad"]) : 0.0,
                                        lector["dispenserDeAgua"] != DBNull.Value ? Convert.ToBoolean(lector["dispenserDeAgua"]) : false,
                                        lector["luzInterior"] != DBNull.Value ? Convert.ToBoolean(lector["luzInterior"]) : false,
                                        lector["fabricaHielo"] != DBNull.Value ? Convert.ToBoolean(lector["fabricaHielo"]) : false,
                                        lector["noFrost"] != DBNull.Value ? Convert.ToBoolean(lector["noFrost"]) : false
                                    );
                                    break;

                                case "Licuadora":
                                    electrodomestico = new Licuadora(
                                        lector["id"] != DBNull.Value ? Convert.ToInt32(lector["id"]) : 0,
                                        lector["tipo"].ToString(),
                                        lector["nombre"] != DBNull.Value ? Convert.ToString(lector["nombre"]) : string.Empty,
                                        lector["precio"] != DBNull.Value ? Convert.ToDouble(lector["precio"]) : 0.0,
                                        lector["potencia"] != DBNull.Value ? Convert.ToInt32(lector["potencia"]) : 0,
                                        lector["capacidad"] != DBNull.Value ? Convert.ToDouble(lector["capacidad"]) : 0.0,
                                        lector["tienePulsador"] != DBNull.Value ? Convert.ToBoolean(lector["tienePulsador"]) : false,
                                        lector["cantVelocidades"] != DBNull.Value ? Convert.ToInt32(lector["cantVelocidades"]) : 0
                                    );
                                    break;

                                case "Cocina":
                                    electrodomestico = new Cocina(
                                        lector["id"] != DBNull.Value ? Convert.ToInt32(lector["id"]) : 0,
                                        lector["tipo"].ToString(),
                                        lector["nombre"] != DBNull.Value ? Convert.ToString(lector["nombre"]) : string.Empty,
                                        lector["precio"] != DBNull.Value ? Convert.ToDouble(lector["precio"]) : 0.0,
                                        lector["potencia"] != DBNull.Value ? Convert.ToInt32(lector["potencia"]) : 0,
                                        lector["capacidad"] != DBNull.Value ? Convert.ToDouble(lector["capacidad"]) : 0.0,
                                        lector["tipoDeUso"] != DBNull.Value ? (EtipoDeUso)Enum.Parse(typeof(EtipoDeUso), lector["tipoDeUso"].ToString()) : default(EtipoDeUso),
                                        lector["tipoDeConexion"] != DBNull.Value ? (EtipoDeConexion)Enum.Parse(typeof(EtipoDeConexion), lector["tipoDeConexion"].ToString()) : default(EtipoDeConexion)

                                    );
                                    
                                    break;

                                case "Microondas":
                                    electrodomestico = new Microondas(
                                        lector["id"] != DBNull.Value ? Convert.ToInt32(lector["id"]) : 0,
                                        lector["tipo"].ToString(),
                                        lector["nombre"] != DBNull.Value ? Convert.ToString(lector["nombre"]) : string.Empty,
                                        lector["precio"] != DBNull.Value ? Convert.ToDouble(lector["precio"]) : 0.0,
                                        lector["potencia"] != DBNull.Value ? Convert.ToInt32(lector["potencia"]) : 0,
                                        lector["capacidad"] != DBNull.Value ? Convert.ToDouble(lector["capacidad"]) : 0.0,
                                        lector["pantallaTactil"] != DBNull.Value ? Convert.ToBoolean(lector["pantallaTactil"]) : false,
                                        lector["grillElectrico"] != DBNull.Value ? Convert.ToBoolean(lector["grillElectrico"]) : false
                                    );
                                    
                                    break;

                                case "Tostadora":
                                    electrodomestico = new Tostadora(
                                        lector["id"] != DBNull.Value ? Convert.ToInt32(lector["id"]) : 0,
                                        lector["tipo"].ToString(),
                                        lector["nombre"] != DBNull.Value ? Convert.ToString(lector["nombre"]) : string.Empty,
                                        lector["precio"] != DBNull.Value ? Convert.ToDouble(lector["precio"]) : 0.0,
                                        lector["potencia"] != DBNull.Value ? Convert.ToInt32(lector["potencia"]) : 0,
                                        lector["capacidad"] != DBNull.Value ? Convert.ToDouble(lector["capacidad"]) : 0.0,
                                        lector["tieneRanuras"] != DBNull.Value ? Convert.ToBoolean(lector["tieneRanuras"]) : false,
                                        lector["nivelDeTostado"] != DBNull.Value ? Convert.ToInt32(lector["nivelDeTostado"]) : 0
                                    ); ;
                                   
                                    break;

                                case "Heladera":
                                    electrodomestico = new Heladera(
                                       lector["id"] != DBNull.Value ? Convert.ToInt32(lector["id"]) : 0,
                                        lector["tipo"].ToString(),
                                        lector["nombre"] != DBNull.Value ? Convert.ToString(lector["nombre"]) : string.Empty,
                                        lector["precio"] != DBNull.Value ? Convert.ToDouble(lector["precio"]) : 0.0,
                                        lector["potencia"] != DBNull.Value ? Convert.ToInt32(lector["potencia"]) : 0,
                                        lector["capacidad"] != DBNull.Value ? Convert.ToDouble(lector["capacidad"]) : 0.0,
                                        lector["dispenserDeAgua"] != DBNull.Value ? Convert.ToBoolean(lector["dispenserDeAgua"]) : false,
                                        lector["luzInterior"] != DBNull.Value ? Convert.ToBoolean(lector["luzInterior"]) : false
                                    );

                                    break;

                                    
                            }

                            if (electrodomestico != null)
                            {
                                lista.Add(electrodomestico);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener los electromésticos: {ex.Message}");
            }
            finally
            {
                if (this.conexion.State == ConnectionState.Open)
                {
                    this.conexion.Close();
                }
            }

            return lista;
        }


        public void ImprimirElectrodomesticos() // prueba para verificar la consulta select nada más.
        {
            List<Electrodomestico> listaElectrodomesticos = ObtenerTodosLosElectrodomesticos();

            if (listaElectrodomesticos.Count == 0)
            {
                Console.WriteLine("No se encontraron electrodomésticos LISTA VACÍA.");
            }
            else
            {
                foreach (var electro in listaElectrodomesticos)
                {
                    Console.WriteLine(electro.ToString());
                }
            }
        }

        

    }
}
