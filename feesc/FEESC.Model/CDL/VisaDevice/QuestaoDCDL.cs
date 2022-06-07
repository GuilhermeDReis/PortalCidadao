using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class QuestaoDCDL
    {
        private int _id;
        private string _texto;
        private int _tipo;
        private bool _ativo;
        private int _idQuestaoClassificacao;
        private int _idDispositivoLegal;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public virtual string Texto
        {
            get { return this._texto; }
            set { this._texto = value; }
        }

        public virtual int Tipo
        {
            get { return this._tipo; }
            set { this._tipo = value; }
        }

        public bool Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }

        public int IdQuestaoClassificacao
        {
            get { return _idQuestaoClassificacao; }
            set { _idQuestaoClassificacao = value; }
        }

        public int IdDispositivoLegal
        {
            get { return _idDispositivoLegal; }
            set { _idDispositivoLegal = value; }
        }
    }
}
