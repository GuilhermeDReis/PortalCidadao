using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    [Serializable]
    public class BairroCDL : GenericCDL
    {
        private string _codigo;
        private string _descricao;


        public string Codigo
        {
            get { return _codigo; }
            set { _codigo  = value; }
        }

        public override string ToString() {
            return Descricao;
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }
    }
}
