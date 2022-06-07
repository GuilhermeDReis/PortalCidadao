using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    
    public class MfOrcamentoCDL : GenericCDL {
        
        private string _nome;
        
        private string _orgao;
        
        private int? _ano;
        
        private string _unidade;
        
        private string _conta;
        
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
        
        public virtual string Orgao {
            get {
                return this._orgao;
            }
            set {
                this._orgao = value;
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
        
        public virtual string Unidade {
            get {
                return this._unidade;
            }
            set {
                this._unidade = value;
            }
        }
        
        public virtual string Conta {
            get {
                return this._conta;
            }
            set {
                this._conta = value;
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
