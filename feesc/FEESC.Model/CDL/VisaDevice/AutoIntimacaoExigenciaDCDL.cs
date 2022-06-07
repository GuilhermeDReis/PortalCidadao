
using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class AutoIntimacaoExigenciaDCDL
    {
        private int _id;
        private int _idAutoIntimacao;
        private int _ordem;
        private string _descricao;
        private bool _prazoImediato;
        private int _prazoDias;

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

        public int Ordem
        {
            get { return _ordem; }
            set { _ordem = value; }
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }
        
        public virtual bool PrazoImediato
        {
            get { return _prazoImediato; }
            set { _prazoImediato = value; }
        }

        public virtual int PrazoDias
        {
            get { return _prazoDias; }
            set { _prazoDias = value; }
        }
    }
}
