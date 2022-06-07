using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    
    
    public class MfBoletimPontoCDL : GenericCDL {
        
       
        private string _nome;

        private int? _referencia;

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

        public virtual int? Referencia {
            get {
                return this._referencia;
            }
            set {
                this._referencia = value;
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
