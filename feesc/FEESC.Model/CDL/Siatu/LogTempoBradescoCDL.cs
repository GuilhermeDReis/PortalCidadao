using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    [Serializable]
    public class LogTempoBradescoCDL : GenericCDL
    {
        private DateTime _data;


        public DateTime Data
        {
            get { return _data; }
            set { _data = value; }
        }
    }
}
