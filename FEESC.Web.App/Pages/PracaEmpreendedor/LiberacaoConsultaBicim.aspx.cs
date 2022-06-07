using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia;
using FEESC.Model.BLL.Siatu;
using System;

namespace FEESC.Web.App.Pages.PracaEmpreendedor
{
    public partial class LiberacaoConsultaBicim : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                if (Singleton<CaCadastroAvisoBLL>.Instance.ExisteAvisoAtivo(13, DateTime.Now))
                    pupAviso.ShowOnPageLoad = true;

            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null && Session["Contador"] == null)
                Response.Redirect("~/Default.aspx");
        }

        protected void gridConsultas_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("USUARIO_LIBERACAO"))
            {
                var idPessoaCadastro = gridConsultas.GetRowValues(e.ListSourceRowIndex, "IdPessoaCadastro");

                if (idPessoaCadastro != null)
                    e.Value = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(idPessoaCadastro)).Nome;
            }
        }

        protected void pupAviso_Init(object sender, EventArgs e)
        {
            var aviso = Singleton<CaCadastroAvisoBLL>.Instance.RetornaAvisosAtivosPorAplicacao(13);
            if (aviso != null)
            {
                bimConteudo.ContentBytes = aviso.Conteudo;

                System.Drawing.Image image = System.Drawing.Image.FromStream(new System.IO.MemoryStream(aviso.Conteudo));

                var width = image.Width;
                var height = image.Height;


                while (width > 1000 || height > 1000)
                {
                    width = width / 2;
                    height = height / 2;
                }

                pupAviso.JSProperties.Add("cpSize", width + "|" + height);
            }
        }

        protected void odsConsultasLiberadas_Selecting(object sender, System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["dataMinima"] = dateEditMinima.Date;
            e.InputParameters["dataMaxima"] = dateEditMaxima.Date;
            e.InputParameters["numeroConsulta"] = tbxNumConsulta.Text;
        }
    }
}