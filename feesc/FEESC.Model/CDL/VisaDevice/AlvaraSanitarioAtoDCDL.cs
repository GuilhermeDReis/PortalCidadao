using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class AlvaraSanitarioAtoDCDL
    {
        private int _id;
        private int _idAlvaraSanitario;
        private int _idAto;
        private int _status;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public virtual int IdAlvaraSanitario
        {
            get { return _idAlvaraSanitario; }
            set { _idAlvaraSanitario = value; }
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
