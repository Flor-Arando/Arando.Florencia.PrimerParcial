using ClassLibraryElectro;
using System.Diagnostics;

internal class Program
{
    private static void Main(string[] args)
    {
        // SE AGREGO REFERENCIA AL PROYECTO, DESPUES DE TESTEAR DESVINCULAR Y BORRAR TEST APP!
        Console.WriteLine("Hello, World!");

        FileManager fileManager = new FileManager();

        List<UserLogin> listUser = fileManager.DeserializarJSON();
      
        foreach (UserLogin item in listUser)
        {
            //Console.WriteLine(item.Mostrar());
            Console.WriteLine(item.Mostrar());
            // hacer sobrecarga 
        }
      //  Console.WriteLine(list.DeserializarJSON());

    }
}