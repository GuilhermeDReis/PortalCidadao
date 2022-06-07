using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class AutoInfracaoDCDL
    {
        private int _id;
        private int _idFiscalizacaoOcorrencia;
        private int _numeroInfracao;
        private DateTime _dataInfracao;
        private string _observacao;
        private string _enquadramento;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int IdFiscalizacaoOcorrencia
        {
            get { return _idFiscalizacaoOcorrencia; }
            set { _idFiscalizacaoOcorrencia = value; }
        }

        public int NumeroInfracao
        {
            get { return _numeroInfracao; }
            set { _numeroInfracao = value; }
        }

        public DateTime DataInfracao
        {
            get { return _dataInfracao; }
            set { _dataInfracao = value; }
        }

        public string Observacao
        {
            get { return _observacao; }
            set { _observacao = value; }
        }

        public string Enquadramento
        {
            get { return _enquadramento; }
            set { _enquadramento = value; }
        }
    }
}
