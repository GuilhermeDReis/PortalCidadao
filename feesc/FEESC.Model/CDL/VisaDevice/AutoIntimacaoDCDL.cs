using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class AutoIntimacaoDCDL
    {
        private int _id;
        private int _idFiscalizacaoOcorrencia;
        private int _numeroIntimacao;
        private DateTime _dataIntimacao;
        private DateTime? _dataRetorno;
        private string _observacao;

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

        public int NumeroIntimacao
        {
            get { return _numeroIntimacao; }
            set { _numeroIntimacao = value; }
        }

        public DateTime DataIntimacao
        {
            get { return _dataIntimacao; }
            set { _dataIntimacao = value; }
        }

        public DateTime? DataRetorno
        {
            get { return this._dataRetorno; }
            set { this._dataRetorno = value; }
        }

        public string Observacao
        {
            get { return _observacao; }
            set { _observacao = value; }
        }
    }
}
