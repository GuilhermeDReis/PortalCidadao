using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Classes.Siatu
{
    public class Multa
    {
        private int idMulta;

        public int IdMulta
        {
            get { return idMulta; }
            set { idMulta = value; }
        }
        private int idMotivoMulta;

        public int IdMotivoMulta
        {
            get { return idMotivoMulta; }
            set { idMotivoMulta = value; }
        }
        private int idPessoa;

        public int IdPessoa
        {
            get { return idPessoa; }
            set { idPessoa = value; }
        }
        private int numeroMulta;

        public int NumeroMulta
        {
            get { return numeroMulta; }
            set { numeroMulta = value; }
        }
        private int valor;

        public int Valor
        {
            get { return valor; }
            set { valor = value; }
        }
    }
    
}
