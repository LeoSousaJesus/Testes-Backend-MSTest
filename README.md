# Testes-Backend com MSTest

Este repositório contém um projeto de exemplo em **C#** para demonstrar a aplicação de testes de unidade (Unit Tests) em lógica de _backend_ utilizando o _framework_ **MSTest**.

O projeto principal implementa uma classe simples para o cálculo e classificação do Índice de Massa Corporal (IMC), e o projeto de testes garante a precisão e a robustez dessa lógica.

## 🚀 Tecnologias Utilizadas

*   **Linguagem:** C#
*   **Framework de Testes:** MSTest
*   **Plataforma:** .NET 8.0

## 📂 Estrutura do Projeto

O projeto é composto por dois arquivos principais que definem a lógica de negócio e os testes.

| Arquivo | Descrição |
| :--- | :--- |
| `IMC.cs` | Contém a classe `IMC` responsável pela lógica de cálculo e classificação do IMC. |
| `UnitimcTest.cs` | Contém a classe de testes `UnitimcTest` com os casos de teste implementados usando MSTest para validar a classe `IMC`. |

## 💡 Lógica de Negócio (Classe `IMC`)

A classe `IMC` possui os seguintes métodos:

### `IMC(double peso, double altura)`

Construtor que inicializa o objeto com o peso (em kg) e a altura (em metros) do indivíduo.

### `Calcular_IMC()`

Calcula o IMC utilizando a fórmula padrão:

$$
IMC = \frac{Peso}{Altura^2}
$$

O resultado é arredondado para duas casas decimais.

### `Classificar_IMC()`

Classifica o IMC calculado em uma das seguintes categorias:

| Categoria | Faixa de IMC |
| :--- | :--- |
| Abaixo do peso | $< 18.5$ |
| Peso normal | $\ge 18.5$ e $< 25$ |
| Sobrepeso | $\ge 25$ e $< 30$ |
| Obesidade Grau I | $\ge 30$ e $< 35$ |
| Obesidade Grau II | $\ge 35$ e $< 40$ |
| Obesidade Grau III | $\ge 40$ |

## ✅ Testes de Unidade (MSTest)

Os testes de unidade garantem que os métodos `Calcular_IMC` e `Classificar_IMC` funcionem corretamente para diferentes cenários.

### Exemplo de Teste de Cálculo

O teste a seguir verifica se o cálculo do IMC está correto para um peso de 60 kg e uma altura de 1,70 m, que deve resultar em 20.76.

```csharp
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
```

### Exemplo de Teste de Classificação

O teste a seguir verifica se a classificação está correta para um IMC que se enquadra na categoria "Peso normal".

```csharp
[TestMethod]
public void Classificar_IMC_DeveRetornar_PesoNormal_para_IMC_20_76()
{
    // Arrange
    IMC imc = new IMC(0, 0); // Peso e altura não são relevantes para este teste
    imc.imc = 20.76;

    // Act
    imc.Classificar_IMC();

    // Assert
    Assert.AreEqual("Peso normal", imc.categoria);
}
```

## 🛠️ Como Executar os Testes

Para executar os testes de unidade no seu ambiente local, siga os passos abaixo:

1.  **Clone o repositório:**

    ```bash
    git clone https://github.com/LeoSousaJesus/Testes-Backend-MSTest.git
    cd Testes-Backend-MSTest
    ```

2.  **Execute os testes via linha de comando:**

    Certifique-se de ter o SDK do .NET instalado.

    ```bash
    dotnet test
    ```

    O comando `dotnet test` irá compilar o projeto e executar todos os testes definidos na classe `UnitimcTest.cs`, exibindo o resultado no console.

## 📄 Licença

Este projeto está sob a licença [MIT](https://choosealicense.com/licenses/mit/).

