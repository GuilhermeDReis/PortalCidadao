using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControlsVisualizarBoletim
{
    public partial class VisualizarSocios : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(BcBoletimInformacaoCDL boletim)
        {
            gridSocios.DataSource = Singleton<BcSocioBLL>.Instance.RetornarSociosBoletim(boletim.Id);
            gridSocios.DataBind();
        }
    }
}