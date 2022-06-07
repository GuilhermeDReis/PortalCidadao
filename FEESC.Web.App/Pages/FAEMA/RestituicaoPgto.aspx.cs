using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using NHibernate;
using FEESC.Framework.DAL;
using FEESC.Framework.CooliteTool.MessageFactory;
using System.Text;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using NHibernate.Criterion;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class RestituicaoPgto : System.Web.UI.Page
    {
        private const string DETALHES_PROCESSO = "CertidoesDiversas_DetalhesProcesso";

        private const int TIPO_PROCESSO_RESTITUICAO = 233;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LimparSessao();
            }
        }

        private void LimparSessao()
        {
            Session.Remove(DETALHES_PROCESSO);
        }

        protected void btProsseguir2_Click(object sender, EventArgs e)
        {
            Session[DETALHES_PROCESSO] = memoDetalhesProcesso.Text;
            lblResumo_DetalhesProcesso.Text = Session[DETALHES_PROCESSO].ToString();

            //double valorTaxa =
            //    Singleton<FmTabelaValorClassificacaoBLL>.Instance.getValorClassificacaoQuantidade(
            //        classificacao,
            //        quantidade
            //    );
            //Session[VALOR_TAXA] = valorTaxa;
            //double valorTaxa = (double)Session[VALOR_TAXA];
            //lblResumo_Taxa.Text = valorTaxa.ToString();

            ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            lblRequerente_cpfcnpj.Text = pessoa.CpfCnpj;
            lblRequerente_email.Text = pessoa.Email;
            lblRequerente_Nome.Text = pessoa.Nome;
            lblRequerente_telefone.Text = pessoa.Telefone;
            lblRequerente_endereco.Text =
                pessoa.EnderecoFisico.Endereco +
                (String.IsNullOrEmpty(pessoa.EnderecoFisico.Numero) ? "" : ", " + pessoa.EnderecoFisico.Numero) +
                " - " + pessoa.EnderecoFisico.Bairro;

            mvAberturaDetalhes.SetActiveView(viewResumoProcesso);
        }

        protected void btcriarProcesso_Click(object sender, EventArgs e)
        {
            ITransaction trans = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                int idProcesso =
                    Singleton<GnProcessoBLL>.Instance.inserirProcessoSemConsulta(
                        GnProcessoTipo.LicencaAmbiental,
                        TIPO_PROCESSO_RESTITUICAO,
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada(),
                        new GnClassificacaoCDL(),
                        new List<GnFinalidadeCDL>(),
                        Session[DETALHES_PROCESSO].ToString(),
                        trans
                    );
                GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(idProcesso);

                //gerar lançamento da taxa
                //double valorLancamento = (double)Session[VALOR_TAXA];
                //Singleton<GnProcessoBLL>.Instance.gerarTaxaLicenciamentoGenericoSemConsulta(
                //    processo,
                //    valorLancamento,
                //    processo.TipoProcesso,
                //    "",
                //    trans
                //    );

                //verificar se o tipo do processo exige taxa diversa
                SwFiscParamTipoProcessoCDL param = Singleton<SwFiscParamTipoProcessoBLL>.Instance.ParamByTipoProcesso(processo.TipoProcesso);
                if (param == null)
                {
                    throw new Exception("Não existe parametrização para o tipo de processo.");
                }
                else
                {
                    if (param.EmiteTxExpediente)
                    {
                        Singleton<GnProcessoBLL>.Instance.gerarLancamentoTaxasDiversas(processo, trans);
                    }
                }

                trans.Commit();

                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(idProcesso.ToString());
                Response.Redirect("~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript);
            }
            catch (Exception ex)
            {
                if (trans.IsActive)
                    trans.Rollback();
                CooliteMsg.ShowMessageAviso("Ocorreu um problema ao abrir o processo: " + ex.Message);
            }
        }
    }
}
