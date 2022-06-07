using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class AtoDCDL
    {
        private int _id;
        private string _codigo;
        private string _descricao;
        private double _valor;     
        private bool _ativo;
        private bool _requerTecnico;
        private bool _requerAnalise;
        private bool _atoPessoaFisica;
        private bool _atoTransporte;
        private int _idGrupoAto;
        private int _idQuestionario;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public virtual string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        public virtual double Valor
        {
            get { return this._valor; }
            set { this._valor = value; }
        }

        public virtual bool Ativo
        {
            get { return this._ativo; }
            set { this._ativo = value; }
        }

        public bool RequerTecnico
        {
            get { return _requerTecnico; }
            set { _requerTecnico = value; }
        }

        public bool RequerAnalise
        {
            get { return _requerAnalise; }
            set { _requerAnalise = value; }
        }

        public virtual bool AtoPessoaFisica
        {
            get { return this._atoPessoaFisica; }
            set { this._atoPessoaFisica = value; }
        }

        public bool AtoTransporte
        {
            get { return _atoTransporte; }
            set { _atoTransporte = value; }
        }

        public int IdGrupoAto
        {
            get { return _idGrupoAto; }
            set { _idGrupoAto = value; }
        } 

        public int IdQuestionario
        {
            get { return _idQuestionario; }
            set { _idQuestionario = value; }
        }
    }
}
