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
    }
}