using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;

namespace FEESC.View.Faema
{
    public partial class ImovelProcessos : System.Web.UI.UserControl
    {

        private DataTable ProcessosLista
        {
            get { return Session["ListaProcessosImovel"] == null ? null : (DataTable)Session["ListaProcessosImovel"]; }
            set { Session["ListaProcessosImovel"] = value; }
        }

        public string InscricaoCadastral
        {
            get { return Session["IC"] == null ? null : (string)Session["IC"]; }
            set { Session["IC"] = value; }
        }

        public string IdPessoa
        {
            get { return Session["idPessoa"] == null ? null : (string)Session["idPessoa"]; }
            set { Session["idPessoa"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            gdvProcessosImovel.DataSource = ProcessosLista;
            gdvProcessosImovel.DataBind();
        }

        public void CarregaPorIC()
        {
            ProcessosLista = Singleton<ProcessoBLL>.Instance.RetornaProcessosDoImovelPorIC(InscricaoCadastral);
            gdvProcessosImovel.SettingsText.EmptyDataRow = "Nenhum processo encontrado para imóvel";
            gdvProcessosImovel.SettingsText.Title = "Processos do imóvel";
            gdvProcessosImovel.GroupBy(gdvProcessosImovel.Columns["Assunto"]);
            gdvProcessosImovel.GroupBy(gdvProcessosImovel.Columns["Processo"]);
            gdvProcessosImovel.DataSource = ProcessosLista;
            gdvProcessosImovel.DataBind();
        }

        public void CarregaPorIdPessoa()
        {
            ProcessosLista = Singleton<ProcessoBLL>.Instance.RetornaProcessosDoImovelPorIC(IdPessoa);
            gdvProcessosImovel.SettingsText.EmptyDataRow = "Nenhum processo encontrado para este requerente";
            gdvProcessosImovel.SettingsText.Title = "Processos do requerente";
            gdvProcessosImovel.GroupBy(gdvProcessosImovel.Columns["Assunto"]);
            gdvProcessosImovel.GroupBy(gdvProcessosImovel.Columns["Processo"]);
            gdvProcessosImovel.DataSource = ProcessosLista;
            gdvProcessosImovel.DataBind();
        }
    }
}