using DevExpress.Web;
using FEESC.Componentes.Log.Token;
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
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte
{
    public partial class InformacoesVeiculo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btProximo_Click(object sender, EventArgs e)
        {
            var existeLicenca = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaPorPlacaERenavam(tbPlaca.Text, tbRenavam.Text);
            if (existeLicenca != null)
            {
                DevExpressMessage.ShowMessage("Ocorreu um problema ao gravar os dados do veículo. Já existe um processo em aberto para este veículo. O processo é " + existeLicenca.Processo.ToString() + " do tipo " + existeLicenca.TipoProcesso.Nome + ".");
                return;
            }

            GravarDadosVeiculo();
            var page = "ConclusaoLicenca.aspx?id=" + Master.GetIdCriptografado(Master.LicencaTrans);
            Response.Redirect(page, false);
        }

        public void GravarDadosVeiculo()
        {
            var trans = Singleton<LicencaTransporteAtoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var licenca = Master.LicencaTrans;
                licenca.Placa = tbPlaca.Text;
                licenca.Renavam = tbRenavam.Text;
                licenca.Modelo = tbMarca.Text;
                licenca.NomeProprietario = tbProprietario.Text;

                Singleton<LicencaTransporteBLL>.Instance.Update(licenca);

                trans.Commit();

            }
            catch (Exception ex)
            {
                LogToken tk = Global.FeescLog.Log(ex);
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um problema ao gravar os dados do veículo. Erro: " + tk.Token + ".");
            }
        }

        protected void btAnterior_Click(object sender, EventArgs e)
        {
            var page = "";
            var listAtos = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(Master.LicencaTrans.Id);
            if (listAtos != null)
                page = "Atos.aspx?id=" + Master.GetIdCriptografado(Master.LicencaTrans);
            else
                page = "Licenca.aspx";
            Response.Redirect(page, false);
        }

        protected void tbPlaca_Init(object sender, EventArgs e)
        {
            ASPxTextBox link = (sender as ASPxTextBox);
            var tbPlaca = link;

            if (Master.LicencaTrans.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao)
            {
                tbPlaca.Value = Master.LicencaTrans.Placa;
                tbPlaca.ClientEnabled = false;
            }
            else if (Master.LicencaTrans.Placa != null)
            {
                tbPlaca.Value = Master.LicencaTrans.Placa;
            }
        }

        protected void tbRenavam_Init(object sender, EventArgs e)
        {
            ASPxTextBox link = (sender as ASPxTextBox);
            var lbRenavam = link;

            if (Master.LicencaTrans.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao)
            {
                lbRenavam.Value = Master.LicencaTrans.Renavam;
                lbRenavam.ClientEnabled = false;
            }
            else if (Master.LicencaTrans.Renavam != null)
            {
                lbRenavam.Value = Master.LicencaTrans.Renavam; 
            }
        }

        protected void tbMarca_Init(object sender, EventArgs e)
        {
            ASPxTextBox link = (sender as ASPxTextBox);
            var tbMarca = link;

            if (Master.LicencaTrans.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao)
            {
                tbMarca.Value = Master.LicencaTrans.Modelo;
                tbMarca.ClientEnabled = false;
            }
            else if (Master.LicencaTrans.Modelo != null)
            {
                tbMarca.Value = Master.LicencaTrans.Modelo;
            }
        }

        protected void tbProprietario_Init(object sender, EventArgs e)
        {
            ASPxTextBox link = (sender as ASPxTextBox);
            var tbProprietario = link;

            if (Master.LicencaTrans.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao)
            {
                tbProprietario.Value = Master.LicencaTrans.NomeProprietario;
                tbProprietario.ClientEnabled = false;
            }
            else if (Master.LicencaTrans.NomeProprietario != null)
            {
                tbProprietario.Value = Master.LicencaTrans.NomeProprietario;
            }
        }
    }
}