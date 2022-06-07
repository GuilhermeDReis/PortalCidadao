using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    public class MfProcessoCDL : GenericCDL {
        
        private int? _codigo;
        
        private int? _especie;
        
        private string _nome;
        
        private string _endereco;
        
        private int? _processo;
        
        private int? _orgao;
        
        private int? _assunto;
        
        private int? _fotograma;
        
        private int? _filme;
        
        public virtual int? Codigo {
            get {
                return this._codigo;
            }
            set {
                this._codigo = value;
            }
        }
        
        public virtual int? Especie {
            get {
                return this._especie;
            }
            set {
                this._especie = value;
            }
        }
        
        public virtual string Nome {
            get {
                return this._nome;
            }
            set {
                this._nome = value;
            }
        }
        
        public virtual string Endereco {
            get {
                return this._endereco;
            }
            set {
                this._endereco = value;
            }
        }
        
        public virtual int? Processo {
            get {
                return this._processo;
            }
            set {
                this._processo = value;
            }
        }
        
        public virtual int? Orgao {
            get {
                return this._orgao;
            }
            set {
                this._orgao = value;
            }
        }
        
        public virtual int? Assunto {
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
