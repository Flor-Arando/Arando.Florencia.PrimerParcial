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
            Cocina cocina = new Cocina (0,"Cocina", "Cocina Hilux 50" ,10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);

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
            Tostadora tostadora = new Tostadora(0, "Tostadora", "Tostadora Philips Acero Inoxidable", 22, 220, 1.5, true, 7);

            //Act
            deposito += tostadora;
            deposito -= tostadora;

            //Assert
            Assert.IsFalse(deposito == tostadora);
        }

        [TestMethod]
        public void Test_Agregar_Capacidad_Excedida()
        {
            //Arrange
            Deposito deposito = new Deposito(1);
            Cocina cocina = new Cocina(0, "Cocina", "Cocina Hilux 50", 10.500, 220, 150, EtipoDeUso.Profesional, EtipoDeConexion.Gas);
            Horno horno = new Horno(0,"Horno","Hornito Daewoo" , 22000, 220, 32, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico, true, true);

            //Act
            deposito += cocina;
            deposito += horno;

            //Assert
            Assert.IsTrue(deposito == cocina);
            Assert.IsFalse(deposito == horno);
        }

        [TestMethod]
        public void Test_Operador_De_Igualdad()
        {
            //Arrange
            Deposito deposito = new Deposito(10);
            Cocina cocina1 = new Cocina(0, "Cocina", "Cocina Hilux 50", 10.500, 220, 300, EtipoDeUso.Industrial, EtipoDeConexion.Gas);
            Cocina cocina2 = new Cocina(0, "Cocina", "Cocina Hilux 50", 10.500, 220, 300, EtipoDeUso.Industrial, EtipoDeConexion.Gas);

            //Act
            deposito += cocina1;          

            //Assert
            Assert.IsTrue(deposito == cocina2);
        }

        [TestMethod]
        public void Test_Operador_De_Desigualdad()
        {
            //Arrange
            Deposito deposito = new Deposito(10);
            Cocina cocina1 = new Cocina(0, "Cocina", "Cocina Hilux 50", 10.500, 220, 300, EtipoDeUso.Industrial, EtipoDeConexion.Gas);
            Cocina cocina2 = new Cocina(0, "Cocina", "Cocina Liliana", 10.500, 220, 300, EtipoDeUso.Doméstico, EtipoDeConexion.Eléctrico);

            //Act
            deposito += cocina1;

            //Assert
            Assert.IsTrue(deposito != cocina2);
        }

        [TestMethod]
        public void Test_Agregar_Cocina_Repetida()
        {
            //Arrange
            Deposito deposito = new Deposito(10);
            Cocina cocina = new Cocina(0, "Cocina" ,"Cocina Volcan Familiar", 10.500, 220, 150, EtipoDeUso.Doméstico, EtipoDeConexion.MultiGas);

            //Act
            deposito += cocina;
            deposito += cocina;

            //Assert
            Assert.AreEqual(1, deposito.electrodomesticos.Count);
        }

        [TestMethod]
        public void Test_Eliminar_Objeto_Inexistente()
        {
            //Arrange
            Deposito deposito = new Deposito(10);
            HeladeraConFreezer heladeraConFreezer = new HeladeraConFreezer(0, "HeladeraConFreezer", "Heladera Familiar Premium", 100.5, 220, 150, true, false, true);

            //Act
            deposito -= heladeraConFreezer;

            //Assert
            Assert.AreEqual(0, deposito.electrodomesticos.Count);
        }

        [TestMethod]
        public void Test_Equals_Heladeras_Iguales()
        {
            Heladera heladera1 = new Heladera(0, "Heladera", "Heladera Gafa Familiar", 100.5, 220, 150, true, false);
            Heladera heladera2 = new Heladera(0, "Heladera", "Heladera Gafa Familiar", 100.5, 220, 150, true, false);

            Assert.IsTrue(heladera1.Equals(heladera2));
           
        }
        [TestMethod]
        public void Test_Equals_Licuadoras_Distintas()
        {
            Licuadora licuadora1 = new Licuadora(0, "Licuadora", "Licuadora Philips", 9000, 220, 1.5, true, 5);
            Licuadora licuadora2 = new Licuadora(0, "Licuadora" ,"Licuadora Philips", 9000, 220, 1.5, false, 15);

            Assert.IsFalse(licuadora1.Equals(licuadora2));
        }

        [TestMethod]
        public void Test_Operador_Igualdad_Atributos()
        {
            Microondas microondas1 = new Microondas(0, "Microondas", "Microondas Samsung ", 20, 1, 15.7, false, true);
            Microondas microondas2 = new Microondas(0, "Microondas", "Microondas Samsung ", 20, 1, 15.7, false, true);

            Assert.IsTrue(microondas1 == microondas2);
        }

        [TestMethod]
        public void Test_Operador_Desigualdad_Atributos()
        {
            Microondas microondas1 = new Microondas(0, "Microondas", "Microondas Samsung ", 20, 1, 15.7, true, true);
            Microondas microondas2 = new Microondas(0, "Microondas", "Microondas LG ", 20, 1, 15.7, false, true);

            Assert.IsTrue(microondas1 != microondas2);
        }




    }
}