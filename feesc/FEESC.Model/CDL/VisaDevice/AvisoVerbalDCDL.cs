using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class AvisoVerbalDCDL
    {
        private int _id;
        private int _idFiscalizacaoOcorrencia;
        private string _observacao;
        private DateTime? _dataRetorno;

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

        public string Observacao
        {
            get { return _observacao; }
            set { _observacao = value; }
        }

        public DateTime? DataRetorno
        {
            get { return this._dataRetorno; }
            set { this._dataRetorno = value; }
        }
    }
}
