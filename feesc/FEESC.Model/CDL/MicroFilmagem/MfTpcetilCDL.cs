using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]    
    
    public class MfTpcetilCDL : GenericCDL {
        
        private string _Arquivo;

        private String _conteudo;
        
        public virtual string Arquivo {
            get {
                return this._Arquivo;
            }
            set {
                this._Arquivo = value;
            }
        }

        public virtual String Conteudo {
            get {
                return this._conteudo;
            }
            set {
                this._conteudo = value;
            }
        }
    }
}
