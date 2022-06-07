using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    public class MfRelatoriosDrhCDL : GenericCDL {
        
        private string _descricao;
        
        private int? _referencia;
        
        private string _empresa;
        
        private int? _fotograma;
        
        private int? _filme;
        
        public virtual string Descricao {
            get {
                return this._descricao;
            }
            set {
                this._descricao = value;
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
        
        public virtual string Empresa {
            get {
                return this._empresa;
            }
            set {
                this._empresa = value;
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
