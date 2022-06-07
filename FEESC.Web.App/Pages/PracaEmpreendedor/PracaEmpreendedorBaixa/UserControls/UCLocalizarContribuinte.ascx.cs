using FEESC.Componentes.Generico;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls
{
    public partial class UCLocalizarContribuinte : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public string RetornaCmcInformado()
        {
            return spinCmc.Text;
        }

        public void LimparCampos()
        {
            spinCmc.Text = string.Empty;
        }
    }
}