using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsercizioIPayable
{
    internal class CImpiegato : IPayable
    {
        private string _nome;
        private string _cognome;
        private decimal _salariosettimanale;
        public const decimal massimo = 5000; 

        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        public string Cognome
        {
            get { return _cognome; }
            set { _cognome = value; }
        }

        public decimal SalarioSettimanale
        {
            get { return _salariosettimanale; }
            set { _salariosettimanale = value; }
        }

        public CImpiegato (string nome, string cognome, decimal salario)
        {
            Nome = nome;
            Cognome = cognome;
            SalarioSettimanale = salario;
        }

        public decimal GetPaymentAmount()
        {
            decimal stipendiomensile = SalarioSettimanale * 4;
            return stipendiomensile;
        }
    }
}
