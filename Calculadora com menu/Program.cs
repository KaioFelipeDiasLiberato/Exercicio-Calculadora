using System.ComponentModel.DataAnnotations;

namespace Calculadora;
class Program
{
    enum Operações { somar = 1, Subtrair, Multiplicar, Dividir }

    public static void Main()
    {
        char PrimeiraLetra = 's';
        while (PrimeiraLetra == 's')
        {
            // base do codigo 
            Console.WriteLine("     Calculadora ");
            Console.WriteLine("---------------------------");
            Console.Write("Digite o primeiro número: ");
            double numero1 = double.Parse(Console.ReadLine());
            Console.Write("digite o segundo numero: ");
            double numero2 = double.Parse(Console.ReadLine());
            Console.WriteLine("---------------------------");
            Thread.Sleep(1000);
            Console.Clear();

            
            int EscolhaOperação ;
            while (true)
            {
                Console.Write($"qual operação você ira escolher para calcular os valores {numero1} e {numero2} :\n 1- Soma \n 2- Subtrair \n 3- Multiplicar \n 4- Dividir \nEscolha: ");
                 EscolhaOperação = int.Parse(Console.ReadLine());
                Console.WriteLine("---------------------------------");

                // verificando as operações se é true ou false
                if (EscolhaOperação >= 1 && EscolhaOperação <= 4)
                {
                    Thread.Sleep(1000);
                    Console.Clear();
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("---------------------------------");
                    Console.WriteLine("Valor inválido. Digite novamente");
                    Console.WriteLine("---------------------------------");
                    Thread.Sleep(1000);
                    Console.Clear();
                }
                
            }
            // chamada da função 
            calculando(numero1, numero2, EscolhaOperação);

            // continuar [S/N]
            while (true)
            {
                Console.Write("Deseja realizar outro cálculo? [S/N]: ");
                string continuação = Console.ReadLine().ToLower();
                 PrimeiraLetra = continuação[0];
                Console.WriteLine("---------------------------------");
                if (PrimeiraLetra == 'n' || PrimeiraLetra == 's')
                {
                    Thread.Sleep(3000);
                    Console.Clear();
                    break;
                }
                else 
                {
                    Console.WriteLine("valor invalido. digita somete o valor [SIM/NAO]");
                    Thread.Sleep(3000);
                    Console.Clear();
                    Console.WriteLine("---------------------------------");

                }
                    
            }
            if (PrimeiraLetra == 'n')
            {
                Console.WriteLine("OBRIGADO! VOLTE SEMPRE...");
                Thread.Sleep(3000);
                Console.Clear();
                break;
            }

            
        }

    }
    // função de calculo
    static void calculando(double numero1, double numero2, int EscolhaOperação)
    {
        Operações operaçãoSelecionada = (Operações)EscolhaOperação;
        Console.WriteLine("---------------------------");

        // calculando...
        switch (operaçãoSelecionada)
        {
            case Operações.somar:
                Console.WriteLine($" a soma dos valores {numero1} + {numero2} = {numero1 + numero2}");
                Thread.Sleep(3000);
                break;

            case Operações.Subtrair:
                Console.WriteLine($"a subtração dos valores {numero1} - {numero2} = {numero1 - numero2}");
                Thread.Sleep(3000);
                break;

            case Operações.Multiplicar:
                Console.WriteLine($"a multiplicação dos valores: {numero1} X {numero2} = {numero1 * numero2}");
                Thread.Sleep(3000);
                break;

            case Operações.Dividir:
                if (numero2 == 0 || numero1 == 0 )
                {
                    Console.WriteLine("Não é possível dividir por zero.");
                }
                else
                {
                    Console.WriteLine($"a divisão dos valores: {numero1} / {numero2} = {numero1 / numero2}");
                }
                Thread.Sleep(3000);
                break;
        }
        Console.Clear();
    }
}
