
using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class AutoIntimacaoIrregularidadeDCDL
    {
        private int _id;
        private int _idAutoIntimacao;
        private string _descricao;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int IdAutoIntimacao
        {
            get { return _idAutoIntimacao; }
            set { _idAutoIntimacao = value; }
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }        
    }
}
