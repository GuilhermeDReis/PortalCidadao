using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using System.Runtime.Serialization;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.IFe;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;


namespace FEESC.Model.CDL.Siatu
{

    [Serializable]
    public class ViRegistroBradescoCDL : FEESC.Framework.CDL.GenericCDL
    {

        private int _id_pessoa;
        private string _sigla;
        private string _municipio;
        private string _bairro;
        private string _num_logradouro;
        private string _logradouro;
        private string _complemento_log;
        private string _cpf_cnpj;
        private string _nome;
        private string _complemento;
        private string _cep;
        private int _tipo_endereco;

        public virtual int Id_pessoa
        {
            get
            {
                return this._id_pessoa;
            }
            set
            {
                this._id_pessoa = value;
            }
        }

        public virtual string Sigla
        {
            get
            {
                return this._sigla;
            }
            set
            {
                this._sigla = value;
            }
        }

        public virtual string Municipio
        {
            get
            {
                return this._municipio;
            }
            set
            {
                this._municipio = value;
            }
        }

        public virtual string Bairro
        {
            get
            {
                return this._bairro;
            }
            set
            {
                this._bairro = value;
            }
        }

        public virtual string Num_logradouro
        {
            get
            {
                return this._num_logradouro;
            }
            set
            {
                this._num_logradouro = value;
            }
        }

        public virtual string Logradouro
        {
            get
            {
                return this._logradouro;
            }
            set
            {
                this._logradouro = value;
            }
        }

        public virtual string Complemento_log
        {
            get
            {
                return this._complemento_log;
            }
            set
            {
                this._complemento_log = value;
            }
        }

        public virtual string Cpf_cnpj
        {
            get
            {
                return this._cpf_cnpj;
            }
            set
            {
                this._cpf_cnpj = value;
            }
        }

        public virtual string Nome
        {
            get
            {
                return this._nome;
            }
            set
            {
                this._nome = value;
            }
        }

        public virtual string Complemento
        {
            get
            {
                return this._complemento;
            }
            set
            {
                this._complemento = value;
            }
        }

        public virtual string Cep
        {
            get
            {
                return this._cep;
            }
            set
            {
                this._cep = value;
            }
        }

        public virtual int Tipo_endereco
        {
            get
            {
                return this._tipo_endereco;
            }
            set
            {
                this._tipo_endereco = value;
            }
        }
    }
}
