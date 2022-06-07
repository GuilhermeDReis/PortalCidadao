using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class FmDeterminacaoDCDL
    {
        private int _id;
        private string _descricao;
        private bool _ativo;

        public bool Ativo 
        {
            get { return _ativo; }
            set { _ativo = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public virtual string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }
    }
}
