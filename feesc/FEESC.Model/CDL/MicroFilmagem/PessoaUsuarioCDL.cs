using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.MicroFilmagem {

    [Serializable]  
    public class PessoaUsuarioCDL : GenericCDL {

        private string _nome;
        private string _login;
        private string _senha;

        public string Nome {
            get { return _nome; }
            set { _nome = value; }
        }

        public string Login {
            get { return _login; }
            set { _login = value; }
        }

        public string Senha {
            get { return _senha; }
            set { _senha = value; }
        }
    }       
    }
