using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using DevExpress.Web;
using System.Configuration;
using UCrypt.vb.ClassUCrypt;
using System.Data;

namespace FEESC.Web.App.Pages.Siatu.Dividas.novo
{
    public partial class DividasTributarias : System.Web.UI.Page
    {

        bool podeContribuir10BPM;
        /* private IList<ViDividasTributariasCDL> SessionDividasTributarias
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
         }*/


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
            {
                //REGRA NOVA, PORÉM DESABILITADA NO MOMENTO 13/12/2017
                //Response.Redirect("~/AcessoContribuinteContador.aspx?ReturnUrl=" + HttpUtility.UrlEncode(this.AppRelativeVirtualPath));
                
                //REGRA ANTIGA
                Response.Redirect("~/PageLoginNovo.aspx");
            }

            if (Session["Contador"] == null && Session["USUARIO_PRACA"] == null)
            {
                lnkVoltarSelecionarPessoa.ClientVisible = false;
            }

            //Contribuição do 10BPM
            configuraBanner10BPM();

            IList<ViDividasTributariasCDL> lista = Singleton<ViDividasTributariasBLL>.Instance.GetDividasNaoParceladasTributariasPorPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            IList<int> ListaIdTributos = lista.Select(x => x.IdTributo).Distinct().ToList<int>();
            List<int> nova = new List<int>();

            foreach (var x in ListaIdTributos)
            {
                string pagina = ConfigurationSettings.AppSettings[x.ToString()];
                if (pagina != null)
                    nova.Add(x);
            }

            //  SessionDividasTributarias = lista;
            gridTributos.DataSource = Singleton<TributoBLL>.Instance.InstanciaListaPorId(nova);
            gridTributos.DataBind();

            divParcelamento.Visible = nova.Count > 0;


            lista = Singleton<ViDividasTributariasBLL>.Instance.GetDividasParceladasTributariasPorPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            ListaIdTributos = lista.Select(x => x.IdTributo).Distinct().ToList<int>();
            nova = new List<int>();

            foreach (var x in ListaIdTributos)
            {
                string pagina = ConfigurationSettings.AppSettings[x.ToString()];
                if (pagina != null)
                    nova.Add(x);
            }

            //   SessionDividasTributarias = lista;
            gridTributosParcelados.DataSource = Singleton<TributoBLL>.Instance.InstanciaListaPorId(nova);
            gridTributosParcelados.DataBind();

            divParcelados.Visible = nova.Count > 0;


            lista = Singleton<ViDividasTributariasBLL>.Instance.GetDividasRenovarBlumenauPorPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            ListaIdTributos = lista.Select(x => x.IdTributo).Distinct().ToList<int>();
            nova = new List<int>();

            foreach (var x in ListaIdTributos)
            {
                nova.Add(x);
            }

            //   SessionDividasTributarias = lista;
            gridTributosRenovar.DataSource = Singleton<TributoBLL>.Instance.InstanciaListaPorId(nova);
            gridTributosRenovar.DataBind();

            divRenovarBlumenau.Visible = nova.Count > 0;

            FSqlDs.SelectCommand = Singleton<ViDividasTributariasBLL>.Instance.RetornaMotivosLancamentosPortributo(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            Session["listaMotivos"] = FSqlDs.Select(DataSourceSelectArguments.Empty);
            gridTributosTodos.DataSource = Session["listaMotivos"];
            gridTributosTodos.DataBind();
            gridTributosTodos.Visible = ((DataView)Session["listaMotivos"]).Count > 0;
        }

        private void configuraBanner10BPM()
        {
            podeContribuir10BPM = false;

            ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (pessoaLogada != null)
            {
                PessoaPjContribuinteCDL pessoaPj = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(pessoaLogada.Id);
                PessoaPfContribuinteCDL pessoaPf = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(pessoaLogada.Id);
                if (pessoaPj != null || pessoaPf != null)
                {
                    podeContribuir10BPM = true;
                    //podeContribuir10BPM = pessoaPj.IdPessoaAtividadeEconomica.HasValue;
                }
            }
        }

        protected void gridTributos_HtmlRowPrepared(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            ASPxHyperLink link = (ASPxHyperLink)gridTributos.FindRowCellTemplateControl(e.VisibleIndex, gridTributos.Columns["link"] as GridViewDataColumn, "link");
            // ASPxLabel label = (ASPxLabel)gridTributos.FindRowCellTemplateControl(e.VisibleIndex, gridTributos.Columns["link"] as GridViewDataColumn, "label");

            if (e.GetValue("Id") == null)
                return;

            var idTributo = Convert.ToInt32(e.GetValue("Id"));
            string pagina = ConfigurationSettings.AppSettings[idTributo.ToString()];
            if (pagina != null)
            {
                switch (idTributo)
                {
                    case 2:
                    case 4:
                        // case 21:
                        pagina += "?t=" + new ClassUCrypt().Encrypt(idTributo.ToString());
                        break;
                    //Amigos do batalhão
                    case 354:
                        LancamentoSiatuCDL lancamento = Singleton<LancamentoSiatuBLL>.Instance.retornaLancamentoContribuicaoBatalhaoPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id, DateTime.Now.Year);
                        if (lancamento != null)
                        {
                            if (lancamento.LancamentoSituacao.Id == 2 && lancamento.LancamentoSituacaoMotivo.Id == 2)
                            {
                                link.Text = "Clique aqui para imprimir o certificado de Amigo do Batalhão";
                            }
                            else if (lancamento.LancamentoSituacao.Id == 1 && lancamento.LancamentoSituacaoMotivo.Id == 1)
                            {
                                link.Text = "Clique aqui para ver/emitir";
                                pagina = "~/Pages/PoliciaMilitar/AmigosDoBatalhao/EmissaoContribuicaoBatalhao.aspx";
                            }
                        }
                        else
                        {
                            link.Text = "Opcional. Clique aqui para mais informações";
                            //o link já vem configurado do web.config, tributo 354
                        }
                        break;
                }
                link.NavigateUrl = pagina;
            }
            //  label.Visible = pagina == null;
            link.Visible = pagina != null;
        }

        protected void gridTributosTodos_PageIndexChanged(object sender, EventArgs e)
        {
            gridTributosTodos.DataSource = Session["listaMotivos"];
            gridTributosTodos.DataBind();
        }

        protected void gridTributosParcelados_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            ASPxHyperLink link = (ASPxHyperLink)gridTributosParcelados.FindRowCellTemplateControl(e.VisibleIndex, gridTributosParcelados.Columns["link"] as GridViewDataColumn, "link1");

            if (e.GetValue("Id") == null)
                return;

            var idTributo = Convert.ToInt32(e.GetValue("Id"));
            string pagina = ConfigurationSettings.AppSettings[idTributo.ToString()];
            if (pagina != null)
            {
                if (idTributo == 2 || idTributo == 4)
                    pagina = "~/Pages/Siatu/Dividas/Novo/DividasEmissaoParcelasDA.aspx";
                else if (idTributo == 16 || idTributo == 173 || idTributo == 348)
                    pagina = "~/Pages/Siatu/Dividas/novo/DividasEmissaoParcelaIssHomologado.aspx";

                switch (idTributo)
                {
                    case 2:
                    case 4:
                    case 16:
                    case 173:
                    case 348:
                        pagina += "?t=" + new ClassUCrypt().Encrypt(idTributo.ToString());
                        break;
                }
                link.NavigateUrl = pagina;
            }
            link.Visible = pagina != null;
        }

        protected void gridTributosRenovar_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            ASPxHyperLink link = (ASPxHyperLink)gridTributosRenovar.FindRowCellTemplateControl(e.VisibleIndex, gridTributosRenovar.Columns["link"] as GridViewDataColumn, "link2");

            string pagina = "~/Pages/Siatu/Dividas/novo/DividasRenovarBlumenau.aspx";
            link.NavigateUrl = pagina;
        }
        protected void pnlBannerPM_Load(object sender, EventArgs e)
        {
            pnlBannerPM.Visible = podeContribuir10BPM;
        }
    }
}
