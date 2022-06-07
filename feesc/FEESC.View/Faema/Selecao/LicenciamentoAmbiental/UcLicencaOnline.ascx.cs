using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.View.Faema.Selecao.LicenciamentoAmbiental
{
    public partial class UcLicencaOnline : System.Web.UI.UserControl
    {
        public Boolean licencaOnline;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void rblLicencaOnline_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblLicencaOnline.Value.Equals(1))
                licencaOnline = true;
            else
                licencaOnline = false;
        }
    }
}