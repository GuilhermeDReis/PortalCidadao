using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class LicencaTransporteAtoDCDL
    {
        private int _id;
        private int _idLicencaTransporte;
        private int _idAto;
        private int _status;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public virtual int IdLicencaTransporte
        {
            get { return _idLicencaTransporte; }
            set { _idLicencaTransporte = value; }
        }

        public virtual int IdAto
        {
            get { return _idAto; }
            set { _idAto = value; }
        }

        public int Status
        {
            get { return _status; }
            set { _status = value; }
        }
    }
}
