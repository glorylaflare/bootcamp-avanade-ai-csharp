namespace ExemploFundamentos.Common.Models;

public class Calculadora
{
    public void Somar(int a, int b, out int resultado)
    {
        resultado = a + b;
    }
    public void Subtrair(int a, int b, out int resultado)
    {
        resultado = a - b;
    }
    public void Multiplicar(int a, int b, out int resultado)
    {
        resultado = a * b;
    }
    public void Dividir(int a, int b, out int resultado)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Divisão por zero não é permitida.");
        }
        resultado = a / b;
    }
    public void Potencia(int baseNum, int expoente, out int resultado)
    {
        resultado = (int)Math.Pow(baseNum, expoente);
    }
}
