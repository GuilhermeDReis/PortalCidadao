using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControls
{
    public class PracaEmpreendedorException : Exception
    {
        public PracaEmpreendedorException(string msg)
            : base(msg)
        {

        }
    }
}