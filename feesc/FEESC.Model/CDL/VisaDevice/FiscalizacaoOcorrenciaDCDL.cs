using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class FiscalizacaoOcorrenciaDCDL
    {
        private int _id;
        private int _idFiscalizacao;

        private System.DateTime _dataCriacao;

        private System.DateTime? _dataFiscalizacao;

        private string _observacao;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public virtual int IdFiscalizacao
        {
            get
            {
                return this._idFiscalizacao;
            }
            set
            {
                this._idFiscalizacao = value;
            }
        }

        public virtual System.DateTime DataCriacao
        {
            get
            {
                return this._dataCriacao;
            }
            set
            {
                this._dataCriacao = value;
            }
        }

        public virtual System.DateTime? DataFiscalizacao
        {
            get
            {
                return this._dataFiscalizacao;
            }
            set
            {
                this._dataFiscalizacao = value;
            }
        }

        public virtual string Observacao
        {
            get
            {
                return this._observacao;
            }
            set
            {
                this._observacao = value;
            }
        }
    }
}

