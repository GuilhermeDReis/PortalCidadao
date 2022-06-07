using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    public class MfDiversosTransitoCDL : GenericCDL {
        
        private string _nome;
        
        private string _numero;

        private int? _tipo;

        private int? _fotograma;

        private int? _filme;
        
        public virtual string Nome {
            get {
                return this._nome;
            }
            set {
                this._nome = value;
            }
        }
        
        public virtual string Numero {
            get {
                return this._numero;
            }
            set {
                this._numero = value;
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
