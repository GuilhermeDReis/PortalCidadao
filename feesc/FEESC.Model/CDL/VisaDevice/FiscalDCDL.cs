using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class FiscalDCDL
    {
        private int _idUsuario;
        private string _login;
        private string _nome;
        private string _senha;

        public string Senha
        {
            get { return _senha; }
            set { _senha = value; }
        }

        public int IdUsuario
        {
            get { return _idUsuario; }
            set { _idUsuario = value; }
        }

        public string Login
        {
            get { return _login; }
            set { _login = value; }
        }
       
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

    }
}
