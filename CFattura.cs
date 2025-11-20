using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsercizioIPayable
{
    
    internal class CFattura : IPayable
    {
        public event EventHandler TotaleElevato;

        private int _quantità;
        private decimal _prezzoarticolo;
        public const decimal massimo = 5000;

        public int Quantità
        {
            get { return _quantità; }
            set { _quantità = value; }
        }

        public decimal PrezzoArticolo
        {
            get { return _prezzoarticolo; }
            set { _prezzoarticolo = value; }
        }

        public CFattura(int quantità, decimal prezzo)
        {
            Quantità = quantità;
            PrezzoArticolo = prezzo;
        }

        protected virtual void OnTotaleElevato()
        {
            TotaleElevato?.Invoke(this, EventArgs.Empty);
        }

        public decimal GetPaymentAmount()
        {
            decimal prezzototale = Quantità * PrezzoArticolo;
            if (prezzototale > massimo)
            {
                OnTotaleElevato();
            }
            return prezzototale;
        }
    }
}
