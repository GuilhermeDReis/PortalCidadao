using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class AlvaraSanitarioDCDL
    {
        private int _id;
        private string _numeroalvara;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public virtual string NumeroAlvara
        {
            get { return _numeroalvara; }
            set { _numeroalvara = value; }
        }
    }
}
