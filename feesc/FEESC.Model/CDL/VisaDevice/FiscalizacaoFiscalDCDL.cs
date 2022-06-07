using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class FiscalizacaoFiscalDCDL
    {
        private int _id;
        private int _idFiscalizacaoOcorrencia;
        private int _idUsuario;


        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public virtual int IdFiscalizacaoOcorrencia
        {
            get
            {
                return this._idFiscalizacaoOcorrencia;
            }
            set
            {
                this._idFiscalizacaoOcorrencia = value;
            }
        }

        public virtual int IdUsuario
        {
            get
            {
                return this._idUsuario;
            }
            set
            {
                this._idUsuario = value;
            }
        }
    }
}
