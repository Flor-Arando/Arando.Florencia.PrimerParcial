using Entidades;

namespace TestUnitario
{
    [TestClass]
    public class DepositoTest
    {
        [TestMethod]
        public void Test_Agregar_Electrodomestico()
        {
            //Arrange
            Deposito deposito = new Deposito(10);
            Cocina cocina = new Cocina ("Cocina", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);

            //Act
            deposito += cocina;

            //Assert
            Assert.IsTrue(deposito == cocina);          
        }

        [TestMethod]
        public void Test_Eliminar_Electrodomestico()
        {
            //Arrange
            Deposito deposito = new Deposito(10);
            Cocina cocina = new Cocina("Cocina", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);

            //Act
            deposito += cocina;
            deposito -= cocina;

            //Assert
            Assert.IsFalse(deposito == cocina);
        }

        [TestMethod]
        public void Test_Agregar_Capacidad_Excedida()
        {
            //Arrange
            Deposito deposito = new Deposito(1);
            Cocina cocina1 = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
            Horno horno1 = new Horno("Horno1", 22000, 220, 32, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico, true, true);

            //Act
            deposito += cocina1;
            deposito += horno1;

            //Assert
            Assert.IsTrue(deposito == cocina1);
            Assert.IsFalse(deposito == horno1);
        }

        [TestMethod]
        public void Test_Operador_De_Igualdad()
        {
            //Arrange
            Deposito deposito = new Deposito(10);
            Cocina cocina1 = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
            Cocina cocina2 = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);

            //Act
            deposito += cocina1; //            

            //Assert
            Assert.IsTrue(deposito == cocina2);
        }

        [TestMethod]
        public void Test_Operador_De_Desigualdad()
        {
            //Arrange
            Deposito deposito = new Deposito(10);
            Cocina cocina1 = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
            Cocina cocina2 = new Cocina("Cocina2", 30.250, 400, 400, EtipoDeUso.Industrial, EtipoDeConexion.Gas);

            //Act
            deposito += cocina1;

            //Assert
            Assert.IsTrue(deposito != cocina2);
        }

        [TestMethod]
        public void Test_Agregar_Repetido()
        {
            //Arrange
            Deposito deposito = new Deposito(10);
            Cocina cocina = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);

            //Act
            deposito += cocina;
            deposito += cocina;

            //Assert
            Assert.AreEqual(1, deposito.electrodomesticos.Count); // ver valores
        }

        [TestMethod]
        public void Test_Eliminar_Objeto_Inexistente()
        {
            //Arrange
            Deposito deposito = new Deposito(10);
            Cocina cocina = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);

            //Act
            deposito -= cocina;

            //Assert
            Assert.AreEqual(0, deposito.electrodomesticos.Count);
        }

        // Preg si lo podemos implementar lo siguiente; en esta clase DepositoTest.
        [TestMethod]
        public void Test_Equals_Cocinas_Iguales()
        {
            Cocina cocina1 = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
            Cocina cocina2 = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);

            Assert.IsTrue(cocina1.Equals(cocina2));
           
        }
        [TestMethod]
        public void Test_Equals_Cocina_Distintas()
        {
            Cocina cocina1 = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
            Cocina cocina2 = new Cocina("Cocina2", 30.250, 400, 400, EtipoDeUso.Industrial, EtipoDeConexion.Gas);

            Assert.IsFalse(cocina1.Equals(cocina2));
        }

        [TestMethod]
        public void Test_Operador_Igualdad_Atributos()
        {
            Cocina cocina1 = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
            Cocina cocina2 = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);

            Assert.IsTrue(cocina1 == cocina2);
        }

        [TestMethod]
        public void Test_Operador_Desigualdad_Atributos()
        {
            Cocina cocina1 = new Cocina("Cocina1", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);
            Cocina cocina2 = new Cocina("Cocina2", 30.250, 400, 400, EtipoDeUso.Industrial, EtipoDeConexion.Gas);

            Assert.IsTrue(cocina1 != cocina2);
        }




    }
}