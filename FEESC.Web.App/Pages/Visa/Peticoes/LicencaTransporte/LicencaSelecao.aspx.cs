using FEESC.Framework;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte
{
    public partial class LicencaSelecao : System.Web.UI.Page
    {
        private bool LoginContadorPraca()
        {
            if (Session["contador"] != null)
            {
                if (Session["contador"] == Session["PESSOA_LOGADA_PORTAL"])
                    return false;
            }
            if (Session["USUARIO_PRACA"] != null)
            {
                if (Session["PESSOA_LOGADA_PORTAL"] == null)
                    return false;
            }
            return true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            var mostrar = Request.Params["mostrarTodos"];
            var mostrarTodos = Convert.ToBoolean(mostrar);

            if (!mostrarTodos)
            {
                if (!LoginContadorPraca())
                {
                    Response.Redirect("~/Default.aspx");
                    return;
                }

                IList<LicencaTransporteCDL> listaLicenca = Singleton<LicencaTransporteBLL>.Instance.GetListaLicencaPorIdPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);

                ////se já tem um alvará atual não deveria estar aqui
                if (listaLicenca.Any(item => item.LicencaAtual))
                {
                    Response.Redirect("Licenca.aspx");
                    return;
                }

                gvLicenca.DataSource = listaLicenca;
                gvLicenca.DataBind();
            }
            else
            {
                IList<LicencaTransporteCDL> listaLicentaNaoAtual = Singleton<LicencaTransporteBLL>.Instance.GetListaLicencaNaoAtuaisPorIdPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
                gvLicenca.DataSource = listaLicentaNaoAtual;
                gvLicenca.DataBind();
            }
        }

        protected void btnSelecionar_Click(object sender, EventArgs e)
        {
            if (gvLicenca.Selection == null || gvLicenca.Selection.Count == 0)
            {
                DevExpressMessage.ShowMessage("Selecione ao menos um alvará!");
                return;
            }

            foreach (var id in gvLicenca.GetSelectedFieldValues("Id"))
            {
                var licencaSelecionado = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(id.ToString()));
                Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                if (licencaSelecionado != null)
                {
                    licencaSelecionado.LicencaAtual = true;
                    Singleton<LicencaTransporteBLL>.Instance.Update(licencaSelecionado);
                }
            }

            Response.Redirect("Licenca.aspx");
        }

        protected void gvLicenca_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            IList<LicencaTransporteCDL> listaLicenca = Singleton<LicencaTransporteBLL>.Instance.GetListaLicencaPorIdPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);

            //se já tem um alvará atual não deveria estar aqui
            if (listaLicenca.Any(item => item.LicencaAtual) || listaLicenca.Count == 0)
            {
                Response.Redirect("Licenca.aspx");
                return;
            }
            gvLicenca.DataSource = listaLicenca;
            gvLicenca.DataBind();
        }

        protected void gvLicenca_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "StatusAlv")
            {
                int enumStatus = (int)e.GetListSourceFieldValue("Status");
                if (enumStatus == 0)
                    e.Value = "Não Informado";
                else
                {
                    EnumStatusAlvara stats = (EnumStatusAlvara)enumStatus;
                    e.Value = stats.ToString();
                }
            }
        }
    }
}