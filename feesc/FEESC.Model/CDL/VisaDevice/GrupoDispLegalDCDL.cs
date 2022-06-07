
namespace FEESC.Model.CDL.VisaDevice
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    
    public class GrupoDispLegalDCDL
    {
        private int _id;
        private string _sigla;
        private string _descricao;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Sigla
        {
            get { return _sigla; }
            set { _sigla = value; }
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }
    }
}
