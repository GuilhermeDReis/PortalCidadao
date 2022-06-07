using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls
{
    public partial class UCAtividadesEconomicas : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(string cmc)
        {
            gvCnaes.DataSource = Singleton<AtividadeEconomicaCNAEBLL>.Instance.RetornaAtivEconPorCmcPessoaPjContrib(cmc);
            gvCnaes.DataBind();
        }

        public void PegarInformacoes(BcBoletimInformacaoBLL.GravarBoletimParam boletim, string cmc)
        {
            var listCnaes = Singleton<AtividadeEconomicaCNAEBLL>.Instance.RetornaAtivEconPorCmcPessoaPjContrib(cmc);
            boletim.CNAEs = listCnaes.Select(item => new BcBoletimInformacaoBLL.CnaesGravarBoletim
            {
                CNAE = item,
                Principal = Singleton<PessoaPjContAtivCnaeBLL>.Instance.VerificaSeCnaeEhOPrincipalDoCmc(cmc, item.Id),
                ExecutaAtividadeLocal = Singleton<PessoaPjContAtivCnaeBLL>.Instance.VerificaSeCnaeExecutaAtividadeLocalPorCmcContribuinte(item.Id, cmc),
                IdCnaeAuxiliar = Singleton<PessoaPjContAtivCnaeBLL>.Instance.RetornaIdCnaeAuxiliarPorCmcCnae(cmc, item.Id)
            }).ToList();
        }

        public void LimparGrid()
        {
            gvCnaes.DataSource = new List<AtividadeEconomicaCNAECDL>();
            gvCnaes.DataBind();
        }
    }
}