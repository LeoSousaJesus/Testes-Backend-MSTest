using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace atividade_imc_mstest
{
    [TestClass]
    public class UnitimcTest
    {
        [TestMethod]
        public void Calcular_IMC_DeveRetornar_20_76_para_60_e_1_70()
        {
            // Arrange
            IMC imc = new IMC(60, 1.70);

            // Act
            imc.Calcular_IMC();

            // Assert 
            Assert.AreEqual(20.76, imc.imc, 0.01);
        }

        [TestMethod]
        public void Calcular_IMC_DeveRetornar_26_40_para_71_e_1_64()
        {
            // Arrange
            IMC imc = new IMC(71, 1.64);

            // Act
            imc.Calcular_IMC();

        // Assert
            Assert.AreEqual(26.40, imc.imc, 0.01);
        }

        [DataTestMethod]
        [DataRow(56, 1.75, "Abaixo do peso")]
        [DataRow(80, 1.70, "Sobrepeso")]
        [DataRow(45, 1.58, "Abaixo do peso")]
        [DataRow(78, 1.70, "Sobrepeso")]
        [DataRow(50, 1.50, "Peso normal")]
        [DataRow(100, 2.10, "Peso normal")]
        [DataRow(200, 1.90, "Obesidade Grau III")]
        [DataRow(80, 1.82, "Peso normal")]
        [DataRow(49, 1.73, "Abaixo do peso")]
        public void Classificar_IMC_DeveRetornar_Categoria_Correta(double peso, double altura, string categoriaEsperada)
        {
            // Arrange
            IMC imc = new IMC(peso, altura);
            imc.Calcular_IMC();

            // Act
            imc.Classificar_IMC();

            // Assert
            Assert.AreEqual(categoriaEsperada, imc.categoria);
        }

    }

}
