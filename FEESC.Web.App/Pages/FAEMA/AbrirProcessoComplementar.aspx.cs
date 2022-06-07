using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class AbrirProcessoComplementar : System.Web.UI.Page
    {
        private const string PROCESSO_PAI = "AberturaProcessoComplementar_processoPai";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["processoPai"] != null)
                    Session[PROCESSO_PAI] = int.Parse(Request.QueryString["processoPai"]);
                else
                    Response.Redirect("~/Pages/Faema/AbrirProcessoComplementar.aspx?processoPai=297");

                GnProcessoCDL processoPai = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Request.QueryString["processoPai"]));

                ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectProcessoByIdProcesso(processoPai.IdProcessoSiatu);
                lblNumeroProcesso.Text = proc.Numero + "/" + proc.Exercicio;

                IList<GnConfProcessoComplementarCDL> list =
                    Singleton<GnConfProcessoComplementarBLL>.Instance.Select();

                comboTipoProcesso.DataSource = list;
                comboTipoProcesso.DataBind();
            }
        }

        protected void btAbrirProcesso_Click(object sender, EventArgs e)
        {
            if (comboTipoProcesso.SelectedItem != null)
            {
                int id = (int)comboTipoProcesso.SelectedItem.Value;
                int idProcessoPai = (int)Session[PROCESSO_PAI];

                GnConfProcessoComplementarCDL conf = Singleton<GnConfProcessoComplementarBLL>.Instance.SelectByKey(id);

                //verifica se já existe um processo derivado do mesmo tipo
                if (Singleton<GnProcessoDerivadoBLL>.Instance.existeProjetoDerivado(idProcessoPai, conf.TipoProcessoComplementar.Id))
                {
                    mostrarMensagemErroProcessoDerivado();
                    return;
                }

                Response.Redirect("~/Pages/Faema/" + conf.Url + (conf.Url.IndexOf('?') > 0 ? "&" : "?") + "processoPai=" + Session[PROCESSO_PAI].ToString());
            }
        }

        private void mostrarMensagemErroProcessoDerivado()
        {
            int id = (int)comboTipoProcesso.SelectedItem.Value;
            GnConfProcessoComplementarCDL conf = Singleton<GnConfProcessoComplementarBLL>.Instance.SelectByKey(id);
            SwFiscTipoProcessoCDL tipoProcessoDerivado = conf.TipoProcessoComplementar;

            GnProcessoCDL processoOrigem =
                Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Request.QueryString["processoPai"]));

            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectProcessoByIdProcesso(processoOrigem.IdProcessoSiatu);
            lblErroProcDerivado_numero.Text =
                string.Format("{0:000}/{1:0000}",
                    proc.Numero,
                    proc.Exercicio
                    );
            string idProcesso = Singleton<ClassUCrypt>.Instance.Encrypt(processoOrigem.Id.ToString());
            linkErroProcDerivado_procOrigem.NavigateUrl = "~/Pages/Faema/dadosLicenca.aspx?idProcesso=" + idProcesso;

            lblErroProcDerivado_tipo.Text = tipoProcessoDerivado.AssuntoErp.Assunto;

            multiView.SetActiveView(viewErro);
            pnlErroProcessoDerivadoJaExistente.Visible = true;
        }
    }
}
