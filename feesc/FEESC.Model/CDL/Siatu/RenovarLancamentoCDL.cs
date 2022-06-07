using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Siatu
{
    public class RenovarLancamentoCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _idLancamento;

        private int? _idPessoaContador;

        private int? _idPessoaLogada;

        private int? _idUsuarioSiatu;

        private System.Nullable<System.Double> _vlrSaldoLancamento;

        private System.Nullable<System.Double> _vlrDescMulta;

        private System.Nullable<System.Double> _vlrDescJuros;

        private System.Nullable<System.Double> _vlrHonorarioAdv;

        private System.Nullable<System.DateTime> _data;

        private int? _exercicio;

        public virtual int IdLancamento
        {
            get
            {
                return this._idLancamento;
            }
            set
            {
                this._idLancamento = value;
            }
        }

        public virtual int? IdPessoaContador
        {
            get
            {
                return this._idPessoaContador;
            }
            set
            {
                this._idPessoaContador = value;
            }
        }

        public virtual int? IdPessoaLogada
        {
            get
            {
                return this._idPessoaLogada;
            }
            set
            {
                this._idPessoaLogada = value;
            }
        }

        public virtual int? IdUsuarioSiatu
        {
            get
            {
                return this._idUsuarioSiatu;
            }
            set
            {
                this._idUsuarioSiatu = value;
            }
        }

        public virtual System.Nullable<System.Double> VlrSaldoLancamento
        {
            get
            {
                return this._vlrSaldoLancamento;
            }
            set
            {
                this._vlrSaldoLancamento = value;
            }
        }

        public virtual System.Nullable<System.Double> VlrDescMulta
        {
            get
            {
                return this._vlrDescMulta;
            }
            set
            {
                this._vlrDescMulta = value;
            }
        }

        public virtual System.Nullable<System.Double> VlrDescJuros
        {
            get
            {
                return this._vlrDescJuros;
            }
            set
            {
                this._vlrDescJuros = value;
            }
        }

        public virtual System.Nullable<System.Double> VlrHonorarioAdv
        {
            get
            {
                return this._vlrHonorarioAdv;
            }
            set
            {
                this._vlrHonorarioAdv = value;
            }
        }

        public virtual System.Nullable<System.DateTime> Data
        {
            get
            {
                return this._data;
            }
            set
            {
                this._data = value;
            }
        }

        public int? Exercicio
        {
            get
            {
                return this._exercicio;
            }
            set
            {
                this._exercicio = value;
            }
        }
    }
}
