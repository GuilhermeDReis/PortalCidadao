using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    public class MunicipioCDL: GenericCDL
    {
        private string _codigo;
        private string _descricao;
        private string _ordenacao;

        public string Ordenacao
        {
            get { return _ordenacao; }
            set { _ordenacao = value; }
        }

        public virtual string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        public virtual string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }
    }
}
