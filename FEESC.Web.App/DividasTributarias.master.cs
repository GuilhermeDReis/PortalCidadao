using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System.Configuration;

namespace FEESC.Web.App
{
    public partial class DividasTributarias : System.Web.UI.MasterPage
    {
        private IList<ViDividasTributariasCDL> SessionDividasTributarias
        {
            get
            {
                if (Session["SessionDividasTributarias"] == null)
                    Session["SessionDividasTributarias"] = new List<ViDividasTributariasCDL>();
                return (IList<ViDividasTributariasCDL>)Session["SessionDividasTributarias"];
            }

            set
            {
                Session["SessionDividasTributarias"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
          //  if (SessionDividasTributarias.Count == 0)
                //SessionDividasTributarias = Singleton<ViDividasTributariasBLL>.Instance.GetDividasTributariasPorPessoa(197334);//666639,370915,196932,196932, 13323

            IList<int> ListaIdTributos = (SessionDividasTributarias as List<ViDividasTributariasCDL>).Select(x => x.IdTributo).Distinct().ToList<int>();

            UcSelecaoTributo1.ListaEntrada = Singleton<TributoBLL>.Instance.InstanciaListaPorId(ListaIdTributos);
            UcSelecaoTributo1.MultiSelecao = false;
            UcSelecaoTributo1.Processamento();
            UcSelecaoTributo1.Visible = UcSelecaoTributo1.ListaEntrada.Count > 0;
            UcSelecaoTributo1.DelegateIndexChange += IndexChangeSelecaoTributo;


            Mensagem.Visible = UcSelecaoTributo1.ListaEntrada.Count > 0;
            if (UcSelecaoTributo1.ListaEntrada.Count == 0)
                lbMensagem.Text = "Não exitem parcelas/lançamentos para serem emitidos.";
            else
                lbMensagem.Text = "Emissão de Carnês/Guias";

            Session.Remove("SessionDividasTributariasIPTU");
            Session.Remove("SessionParcelasIPTU");
        }

        private void IndexChangeSelecaoTributo()
        {
            string pagina = ConfigurationSettings.AppSettings[UcSelecaoTributo1.Selecionado.ToString()];

            if (pagina != null)
                Response.Redirect(pagina);
            else
                Response.Redirect("~/Pages/Siatu/Dividas/NaoDisponivel.aspx");
        }
    }
}
