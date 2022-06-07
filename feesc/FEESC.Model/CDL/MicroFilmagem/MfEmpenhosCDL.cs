using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    
    public class MfEmpenhosCDL :GenericCDL {
        
        private string _fornecedor;

        private int? _nroemp;

        private int? _tipo;
        
        private DateTime _pgto;

        private int? _fotograma;

        private int? _filme;
        
        public virtual string Fornecedor {
            get {
                return this._fornecedor;
            }
            set {
                this._fornecedor = value;
            }
        }

        public virtual int? Nroemp {
            get {
                return this._nroemp;
            }
            set {
                this._nroemp = value;
            }
        }

        public virtual int? Tipo {
            get {
                return this._tipo;
            }
            set {
                this._tipo = value;
            }
        }
        
        public virtual DateTime Pgto {
            get {
                return this._pgto;
            }
            set {
                this._pgto = value;
            }
        }

        public virtual int? Fotograma {
            get {
                return this._fotograma;
            }
            set {
                this._fotograma = value;
            }
        }

        public virtual int? Filme {
            get {
                return this._filme;
            }
            set {
                this._filme = value;
            }
        }
    }
}
