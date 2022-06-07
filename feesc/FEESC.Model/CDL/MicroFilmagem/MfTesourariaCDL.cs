using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]
    public class MfTesourariaCDL : GenericCDL {

        private int? _ano;
        private int? _fotograma;
        private int? _filme;

        public virtual int? Ano {
            get {
                return _ano;
            }
            set {
                _ano = value;
            }
        }

        public virtual int? Fotograma {
            get {
                return _fotograma;
            }
            set {
                _fotograma = value;
            }
        }

        public virtual int? Filme {
            get {
                return _filme;
            }
            set {
                _filme = value;
            }
        }
    }
}
