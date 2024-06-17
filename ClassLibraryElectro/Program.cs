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


        Deposito deposito = new Deposito(3);
        // Convertimos implícitamente el objeto Electrodomestico a int
        int cantidad = deposito;


        // Cocina cocina = new Cocina("Cocina", 22, 10, 15.5, 4, true, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
        //  Cocina cocina2 = new Cocina("Cocina", 22, 10, 15.5, 4, true, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
        Heladera heladera = new Heladera("Heladera", 100.5, 220, 150, true, false);
        HeladeraConFreezer heladeraConFreezer = new HeladeraConFreezer("Heladera con freezer", 100.5, 220, 150, true, false, true);
      //  Horno horno = new Horno("Horno", 2200, 10,100, EtipoDeUso.Doméstico, EtipoDeConexion.Gas, true, true);
        Licuadora licuadora = new Licuadora("Licuadora", 9000, 220, 3, 2, true);
        Microondas microondas = new Microondas("Micro", 20, 1, 15.7, false, true);
        Tostadora tostadora = new Tostadora("Tostadora", 23.4, 220, 35, true, 3);



        // deposito += cocina;
        //  deposito += horno;

         deposito += tostadora;
         deposito += heladera;
         deposito += heladeraConFreezer;
         deposito += licuadora;       
         deposito += microondas;
    
        // Console.WriteLine(deposito.Mostrar());
        /*
               if( deposito.inlude == cocina)
               {
                    Console.WriteLine("Esta");
               }
        */


      /* List<Electrodomestico> electrodomestico = new List<Electrodomestico>();
        deposito.electrodomesticos.Add(tostadora);
        deposito.electrodomesticos.Add(heladera);
        deposito.electrodomesticos.Add(heladeraConFreezer);*/

       // Console.WriteLine(deposito.electrodomesticos);

        // FileManager fileManager = new FileManager();
        // fileManager.EscribirLista(deposito.electrodomesticos);



        /*
        List<Electrodomestico> electrodomestico = fileManager.LeerLista();
        foreach (Electrodomestico item in electrodomestico)
        {
           // Console.WriteLine(item.Nombre);
           // Console.WriteLine(item.Precio);
            Console.WriteLine(item);
        }*/



        // deposito.OrdenarPorNombreDesc(deposito.Electrodomesticos);
        // deposito.OrdenarPorMenorPrecio();

        // Mostramos el resultado
        Console.WriteLine("Cantidad de electrodomésticos: " + cantidad);
        Console.WriteLine("**********************************");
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

        // Console.WriteLine(deposito.Mostrar());


        /* Serelizar JSON:
        FileManager fileManager1 = new FileManager("electrodomesticos");
        fileManager1.SerializarJSON(deposito.electrodomesticos);*/

        /*Deserializar JSON:
        FileManager fileManager2 = new FileManager();
        List<Electrodomestico> listaElectro = fileManager2.DeserializarElectroJSON();
        foreach (Electrodomestico item in listaElectro)
        {
            Console.WriteLine(item.Mostrar());
        }*/


        //------------ serializar xml-------------------------------------------------------

        // string rutaEscritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        // string rutaArchivo = Path.Combine(rutaEscritorio, "electrodomesticos.json");
        // FileManager fileManager1 = new FileManager();

        // fileManager1.SerializarAXML(rutaArchivo, deposito); // No importa que la instancia sea Electrodomestico
        // o de su propia clase como "Cocina cocina..."
        // al instanciarse, porque lo guarda "igual".
        // TODO: repite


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

        
       
    }
     
}