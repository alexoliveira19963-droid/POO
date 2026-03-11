// See https://aka.ms/new-console-template for more information
using ConceitosPOO;
using System.Linq;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;

Console.WriteLine("Hello, World!");

Cliente cliente;
Console.WriteLine("Digite seu nome: ");
string nome = Console.ReadLine();
Console.WriteLine("Digite seu cpf: ");
string cpf = Console.ReadLine();
    while (true)
    {
        Console.WriteLine("Digite seu cpf: ");
        cpf = Console.ReadLine();

        if (cpf.Length == 11)
        {
            string cpfFormatado = Convert.ToUInt64(cpf)
                .ToString(@"000\.000\.000\-00");

            Console.WriteLine($"CPF do cliente: {cpfFormatado}");
            break; 
        }
        else
        {
            Console.WriteLine("CPF inválido! CPF deve ter 11 digitos!");
        }
    }
cliente = new Cliente(nome, cpf);
// cliente.Nome = "";
Console.WriteLine($"Nome do cliente: {cliente.Nome}");


Agencia agencia = new Agencia(13);
Console.WriteLine("Digite o nome da agencia: ");
agencia.Nome = Console.ReadLine();
Console.WriteLine($"Nome da agencia: {agencia.Nome}");

Console.WriteLine("Digite o Telefone da agencia: ");
agencia.Telefone = Console.ReadLine();
Console.WriteLine($"Telefone da agencia: {agencia.Telefone}");
Console.WriteLine($"Numero da agencia: {agencia.Numero}");

Console.WriteLine("Digite o numero da conta: ");
long numero = Convert.ToInt64(Console.ReadLine());
Console.WriteLine($"informe o saldo inicial da conta { numero}: " );
decimal saldoInicial = Convert.ToDecimal(Console.ReadLine());

// imprimir os dados da conta
Conta conta = new Conta(numero, saldoInicial);
Console.WriteLine();
Console.WriteLine("=== Dados da conta ===");
Console.WriteLine($"Número: {conta.Numero}");
Console.WriteLine($"Saldo inicial: R${conta.Saldo:F2}");


// depositar 1000 na conta
conta.Deposito(1000);
Console.WriteLine($"Saldo após depósito de R$1000,00: R${conta.Saldo:F2}");






// exibir o saldo

Console.WriteLine();
Console.WriteLine("=== Exibir Saldo ===");
Console.WriteLine($"Saldo atual da conta: R${conta.Saldo:F2}");


// sacar 500 da conta

conta.Saque(500);
Console.WriteLine ($"Saldo após saque de R$500,00: R${conta.Saldo:F2}");
Console.WriteLine ();
Console.WriteLine( conta.Saldo >= 2000 ? "Saldo suficiente para saque de R$2000,00" : "Saldo insuficiente para saque de R$2000,00");
Console.WriteLine();

// exibir o saldo
