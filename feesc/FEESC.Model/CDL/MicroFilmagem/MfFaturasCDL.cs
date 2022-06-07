using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    public class MfFaturasCDL : GenericCDL {
        
        private string _nome;
        
        private DateTime _data;
        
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
        
        public virtual DateTime Data {
            get {
                return this._data;
            }
            set {
                this._data = value;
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
