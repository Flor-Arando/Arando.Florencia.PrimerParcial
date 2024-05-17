using ClassLibraryElectro;
using Entidades;
using System.Diagnostics;

internal class Program
{
    // SE AGREGO REFERENCIA AL PROYECTO, DESPUES DE TESTEAR DESVINCULAR Y BORRAR TEST APP!
    private static void Main(string[] args)
    {
        Deposito deposito = new Deposito(7);

        Cocina cocina = new Cocina("Cocina", 22, 10, 15.5, 4, true, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
      //  Cocina cocina2 = new Cocina("Cocina", 22, 10, 15.5, 4, true, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);

        Heladera heladera = new Heladera("Heladera", 100.5, 220, 150, true, false);
        HeladeraConFreezer heladeraConFreezer = new HeladeraConFreezer("Heladera", 100.5, 220, 150, true, false, true);  
        Horno horno = new Horno("Horno", 2200, 10, 15.5, EtipoDeUso.Doméstico, EtipoDeConexion.Gas, true, true, true);
        Licuadora licuadora = new Licuadora();
        Microondas microondas = new Microondas("Micro", 20,1,15.7,false,true);
        Tostadora tostadora = new Tostadora("Tostadora", 23.4, 220, 35, true, 3);


        deposito += cocina;
        deposito += horno;
        deposito += heladera;
        deposito += heladeraConFreezer;      
        deposito +=  licuadora;     
        deposito += tostadora;
        deposito += microondas;

        // 2 veces horno y 3 heladeras      
        Console.WriteLine(deposito.MostrarEscuela());
        Console.ReadKey();












        /* datos login ok
        FileManager fileManager = new FileManager();
        List<UserLogin> listUser = fileManager.DeserializarJSON();
        foreach (UserLogin item in listUser)
        {
            Console.WriteLine(item.Mostrar());
        } */


    }
}