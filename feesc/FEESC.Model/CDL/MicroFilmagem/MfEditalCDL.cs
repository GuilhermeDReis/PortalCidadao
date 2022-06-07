using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    public class MfEditalCDL : GenericCDL {
        
        private string _numero;
        
        private int? _fotograma;
        
        private int? _filme;
        
        public virtual string Numero {
            get {
                return this._numero;
            }
            set {
                this._numero = value;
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
