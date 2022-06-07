using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    
    public class MfRescisoesContratoCDL : GenericCDL {
        
        private string _nome;
        
        private int? _ano;
        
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
        
        public virtual int? Ano {
            get {
                return this._ano;
            }
            set {
                this._ano = value;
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
