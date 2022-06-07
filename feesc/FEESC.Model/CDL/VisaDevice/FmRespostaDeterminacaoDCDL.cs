using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class FmRespostaDeterminacaoDCDL
    {
        private int _id;
        private bool _ativo;
        private String _observacao;
        private int _idTipoNotificacao;
        private int _numDias;
        private int _idDeterminacao;

        public int IdDeterminacao
        {
            get { return _idDeterminacao; }
            set { _idDeterminacao = value; }
        }


        public String Observacao
        {
            get { return _observacao; }
            set { _observacao = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }      

        public bool Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }

        public int IdTipoNotificacao
        {
            get { return _idTipoNotificacao; }
            set { _idTipoNotificacao = value; }
        }

        public int NumDias
        {
            get { return _numDias; }
            set { _numDias = value; }
        }
    }
}
