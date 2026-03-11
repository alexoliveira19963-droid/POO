using System;

namespace ConceitosPOO
{
    internal class Conta
    {
        private long _numero;
        public long Numero
        {
            get => _numero;
            private set
            {
                _numero = value;
            }
        }

        private decimal _saldo;
        public decimal Saldo
        {
            get => _saldo;
            private set
            {
                _saldo = value;
            }
        }

        public Conta(long numero, decimal saldo)
        {
            _numero = numero;
            _saldo = saldo;
        }

        public void Deposito(decimal valor)
        {
            if (valor > 0)
            {
                _saldo += valor;
                Console.WriteLine($"Depósito de R${valor} realizado com sucesso. Saldo atual: R${_saldo}");
            }
            else
            {
                Console.WriteLine("Valor de depósito inválido. O valor deve ser positivo.");
            }
        }
        public void Saque(decimal valor)
        {
            if (valor > 0)
            {
                if (_saldo >= valor)
                {
                    _saldo -= valor;
                    Console.WriteLine($"Saque de R${valor} realizado com sucesso. Saldo atual: R${_saldo}");
                }
                else
                {
                    Console.WriteLine("Saldo insuficiente para realizar o saque.");
                }
            }
            else
            {
                Console.WriteLine("Valor de saque inválido. O valor deve ser positivo.");
            }
        }
    }
}


