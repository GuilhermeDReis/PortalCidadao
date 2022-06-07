using DevExpress.Utils;
using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Web.App.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NHibernate;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Report.Siatu.Boleto.GuiasAtualizadas;


namespace FEESC.Web.App.Pages.Siatu.EmissaoGuiasAtualizadas
{
    public partial class GuiasAtualizadas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cbxTributos.Items.Add("Guias do exercício", 0);
                cbxTributos.Items.Add("Guias dívida ativa", 1);
                cbxTributos.Items.Add("Parcelamentos", 2);
                cbxTributos.Items.Add("Parcelamentos dívida ativa", 3);
            }
        }

        protected void cbxTributos_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (cbxTributos.SelectedIndex == 0)
            {
                iFrameGuias.Attributes["src"] = "LancamentosDoExercicio.aspx";
            }
            else if (cbxTributos.SelectedIndex == 1)
            {
                iFrameGuias.Attributes["src"] = "LancamentosDividaAtiva.aspx";
            }
            else if (cbxTributos.SelectedIndex == 2)
            {
                iFrameGuias.Attributes["src"] = "ParcelamentoNaoDividaAtiva.aspx";
            }
            else
            {
                iFrameGuias.Attributes["src"] = "ParcelamentoDividaAtiva.aspx";
            }
        }

        protected void rndpnlTributo_ContentCallback(object source, RoundPanelContentCallbackEventArgs e)
        {

        }
    }
}