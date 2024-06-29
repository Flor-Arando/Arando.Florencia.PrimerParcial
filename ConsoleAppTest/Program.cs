//using ClassLibraryElectro;
using Entidades;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
public class Program
{
    // SE AGREGO REFERENCIA AL PROYECTO, DESPUES DE TESTEAR DESVINCULAR Y BORRAR TEST APP!
    private static void Main(string[] args)
    {


        //  Deposito deposito = new Deposito(5);
        // Convertimos implícitamente el objeto Electrodomestico a int
        // int cantidad = deposito;

        /*
        Cocina cocina1 = new Cocina("Cocina", 22, 10, 125.5, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
        Cocina cocina2 = new Cocina("Cocina", 22, 100, 125.5, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
        Cocina cocina3 = new Cocina("Cocina", 227, 10, 15.5, EtipoDeUso.Industrial, EtipoDeConexion.MultiGas);
        Heladera heladera = new Heladera("Heladera", 100.5, 220, 150, true, false);
        HeladeraConFreezer heladeraConFreezer = new HeladeraConFreezer("Heladera con freezer", 100.5, 220, 150, true, false, true);
        //  Horno horno = new Horno("Horno", 2200, 10,100, EtipoDeUso.Doméstico, EtipoDeConexion.Gas, true, true);
        Licuadora licuadora = new Licuadora("Licuadora", 9000, 220, 100, true, 5);
        Microondas microondas = new Microondas("Micro", 20, 1, 15.7, false, true);
        //  Tostadora tostadora = new Tostadora("Tostadora", 23.4, 220, 35, true, 3);
        Tostadora tostadora = new Tostadora("Cocina", 22, 10, 125.5, true, 3);*/


        //  deposito += cocina1;
        //  deposito += cocina2;

        //   string nombre = cocina1;

        // deposito += heladera;
        //  deposito += horno;
        // deposito -= cocina1;
        //deposito -= licuadora;


        // Intentar agregar un objeto duplicado
        // deposito += cocina3;

        // deposito += heladera;
        // deposito += heladeraConFreezer;
        // deposito += licuadora;       
        // deposito += microondas;
        //   deposito += tostadora;

        /*
        Console.WriteLine("--------------------microondas---------------------");
        Console.WriteLine($"1 parametro:{microondas.CalcularTiempoCalentamiento(450)}");
        Console.WriteLine($"2 param: {microondas.CalcularTiempoCalentamiento(500, EtipoComida.Líquido)}");
        Console.WriteLine("------------------fin--microondas---------------------");
        Console.WriteLine("agregamos cocina1,2 y t:");
        Console.WriteLine(deposito.Mostrar());*/




        //  Console.WriteLine($"---------------cocina1: -----{nombre}---------------------");

        /*
         // Verificar si un objeto está en la colección
         bool contieneCocina1 = deposito == cocina1;
         bool contieneCocina2 = deposito == cocina2;
         bool contieneCocina3 = deposito == cocina3;
         bool contieneTostadora = deposito == tostadora;
         Console.WriteLine($"¿La colección contiene cocina1? {contieneCocina1}");
         Console.WriteLine($"¿La colección contiene cocina2? {contieneCocina2}");
         Console.WriteLine($"¿La colección contiene cocina3? {contieneCocina3}");
         Console.WriteLine($"¿La colección contiene tostadora con mismos datos que cocina3? {contieneTostadora}");
         Console.WriteLine(deposito.Mostrar());
         // Agregar objetos a la colección*/


        /* Console.WriteLine(deposito.Mostrar());
        
               if( deposito.electrodomesticos == cocina1)
               {
                    Console.WriteLine("Esta");
               }*/



        /* List<Electrodomestico> electrodomestico = new List<Electrodomestico>();
          deposito.electrodomesticos.Add(tostadora);
          deposito.electrodomesticos.Add(heladera);
          deposito.electrodomesticos.Add(heladeraConFreezer);*/

        // Console.WriteLine(deposito.electrodomesticos);

        // FileManager fileManager = new FileManager();
        // fileManager.EscribirLista(deposito.electrodomesticos);






        // deposito.OrdenarPorNombreDesc(deposito.Electrodomesticos);
        // deposito.OrdenarPorMenorPrecio();

        // Mostramos el resultado
        // Console.WriteLine("Cantidad de electrodomésticos: " + cantidad);
        Console.WriteLine("**********************************");
        //   Console.WriteLine($"tostadora.Equals(cocina3): {tostadora.Equals(cocina3)}"); // false xq los 4 atributos no son iguales.
        // Console.WriteLine($"cocina1.Equals(cocina2): {cocina1.Equals(cocina2)}");
        // Console.WriteLine($"cocina2.Equals(cocina3): {cocina2.Equals(cocina3)}");

        /* Console.WriteLine(deposito == cocina1);  // True
         Console.WriteLine(deposito == licuadora); // true
         Console.WriteLine(deposito == microondas); // true*/


        // Deposito deposito2 = new Deposito(7);
        //  deposito2 = deposito;

        //deposito -= cocina;
        /*  deposito2 -= horno;
          deposito2 -= heladera;
          deposito2 -= heladeraConFreezer;
          deposito2 -= licuadora;
          deposito2 -= tostadora;*/
        //deposito2 -= microondas;*/
        //Console.WriteLine(deposito2.Mostrar());



        //------------ serializar xml-------------------------------------------------------

        // string rutaEscritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        // string rutaArchivo = Path.Combine(rutaEscritorio, "electrodomesticos.json");
        // FileManager fileManager1 = new FileManager();

        // fileManager1.SerializarAXML(rutaArchivo, deposito);


        //--------------------- deserializar xml -------------------------
        /*
          FileManager fileManager2 = new FileManager();
          Deposito electrodomestico = fileManager2.DeserializarAXML<Deposito>(rutaArchivo);

          Console.WriteLine(electrodomestico);
          */

        /* datos login ok
        FileManager fileManager = new FileManager();
        List<UserLogin> listUser = fileManager.DeserializarJSON();
        foreach (UserLogin item in listUser)
        {
            Console.WriteLine(item.Mostrar());
        } */


        AccederDatos ado = new AccederDatos();

        if (ado.ProbarConexion())
        {
            Console.WriteLine("Se conectó!!!");
        }
        else
        {
            Console.WriteLine("No se conectó.");
        }


        Horno hornito = new Horno(0,"Horno","hornito", 22, 10, 125.5, EtipoDeUso.Profesional, EtipoDeConexion.MultiGas, false, false);
        Microondas microondas = new Microondas(0,"Microondas", "Micro", 20, 1, 15.7, false, true);
        HeladeraConFreezer free = new HeladeraConFreezer(0,"HeladeraConFreezer", "freezer solo", 110.5, 500, 300, true, true, true,true);
       // Console.WriteLine(free.ToString());
       // Console.WriteLine(microondas.ToString());

     //  microondas.Nombre = "Microondas";
       /* hornito.Nombre = "honito";
        hornito.Temporizador = false;
        hornito.Termostato = false;*/

      //  ado.ImprimirElectrodomesticos();
        //  ado.ObtenerTodosLosElectrodomesticos();
       // ado.EliminarDato(free, 3);
        ado.ActualizarDato(free, 4);
     //  ado.CrearDato(free);
        ado.ImprimirElectrodomesticos();

    }
}
        
        
        
         

        /*
        bool elimino = ado.EliminarDato();

        if (elimino)
        {
            Console.WriteLine("Se eliminó!!!");
        }
        else
        {
            Console.WriteLine("No se eliminó.");
        }


        bool agrego = ado.CrearDato(licuadora);

        if (agrego)
        {
            Console.WriteLine("Se agregó!!!");
        }
        else
        {
            Console.WriteLine("No se agregó.");
        }

        bool modifico = ado.ModificarDato(licuadora);

        if (modifico)
        {
            Console.WriteLine("Se modificó!!!");
        }
        else
        {
            Console.WriteLine("No se modificó.");
        }



       

        List<Electrodomestico> lista = ado.ObtenerListaDato();

        foreach (Dato item in lista)
        {
            Console.WriteLine(item);
        }*/
