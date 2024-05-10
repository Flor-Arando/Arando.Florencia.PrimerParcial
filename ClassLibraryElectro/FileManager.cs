using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Diagnostics;

namespace ClassLibraryElectro
{
    public class FileManager
    {
        public string path;

        public FileManager() { }


        public List<UserLogin> DeserializarJSON()
        {
            this.path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            this.path += "/serializar FrmCRUD/";

            List<UserLogin> listAuxUsers = new List<UserLogin>();
            using (StreamReader streamReader = new StreamReader(this.path + "MOCK_DATA.json"))
            {
                string jsonProductos = streamReader.ReadToEnd();
                //Console.WriteLine(jsonProductos);
               // listAuxUsers = (List<UserLogin>)JsonSerializer.Deserialize(jsonProductos, typeof(List<UserLogin>));
                listAuxUsers = JsonSerializer.Deserialize<List<UserLogin>>(jsonProductos);
            }
            
            return listAuxUsers;

        }


    }
}
