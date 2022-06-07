using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    
    public class MfDocumentoDiversosCDL : GenericCDL {
        
        private string _assunto;
        
        private int? _fotograma;
        
        private int? _filme;
        
        public virtual string Assunto {
            get {
                return this._assunto;
            }
            set {
                this._assunto = value;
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
