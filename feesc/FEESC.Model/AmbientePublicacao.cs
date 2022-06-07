using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEESC.Model.Enums;
using System.Configuration;

namespace FEESC.Model
{
    public class AmbientePublicacao
    {
        public AmbienteDePublicacao EAmbienteDePublicacao { get; private set; }

        public AmbientePublicacao()
        {
            var retorno = AmbienteDePublicacao.Indefinido;

            var con = ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString;

            if (con.ToUpper().Contains("ORADEV"))
                retorno = AmbienteDePublicacao.OraDev;
            if (con.ToUpper().Contains("ORABLU"))
                retorno = AmbienteDePublicacao.Orablu;
            if (con.ToUpper().Contains("FEESCBLU"))
                retorno = AmbienteDePublicacao.FeescBlu;

            EAmbienteDePublicacao = retorno;
        }

        public static AmbienteDePublicacao VerificaAmbientePublicacao()
        {
            var retorno = AmbienteDePublicacao.Indefinido;

            var con = ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString;

            if (con.ToUpper().Contains("ORADEV"))
                retorno = AmbienteDePublicacao.OraDev;
            if (con.ToUpper().Contains("ORABLU"))
                retorno = AmbienteDePublicacao.Orablu;
            if (con.ToUpper().Contains("FEESCBLU"))
                retorno = AmbienteDePublicacao.FeescBlu;

            return retorno;
        }
    }
}
