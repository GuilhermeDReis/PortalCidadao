using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Secretaria;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControls
{
    public partial class UCPracaEmpCNAEs : System.Web.UI.UserControl
    {
        public PracaEmpreendedor Pagina { get { return Page as PracaEmpreendedor; } }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void gvCnaes_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            PreencherGridCnaes();
        }

        public void RetornarInformacoes(BcBoletimInformacaoBLL.GravarBoletimParam boletim)
        {
            var numConsulta = Pagina.RetornarNumeroConsultaViabilidade();
            var tipoServico = Pagina.RetornaTipoServico();

            if (!numConsulta.Equals("") && (tipoServico == 4 || tipoServico == 1 || tipoServico == 6 || tipoServico == 9))
            {
                var listCnaes = Singleton<AtividadeEconomicaCNAEBLL>.Instance.RetornaAtivEconPorNumConsultaParaBicim(numConsulta);
                boletim.CNAEs = listCnaes.Select(item => new BcBoletimInformacaoBLL.CnaesGravarBoletim
                {
                    CNAE = item,
                    Principal = Singleton<CaSefazCnaeSelecionadoBLL>.Instance.VerificaSeCnaeEhOPrincipalPorConsulta(numConsulta, item.Id),
                    ExecutaAtividadeLocal = Singleton<CaSefazCnaeSelecionadoBLL>.Instance.VerificaSeCnaeExecutaAtividadeLocalPorNumeroConsulta(item.Id, numConsulta),
                    IdCnaeAuxiliar = Singleton<CaSefazCnaeSelecionadoBLL>.Instance.RetornaIdCnaeAuxiliarPorCnaeIdNumeroConsulta(numConsulta, item.Id)
                }).ToList();
            }
            else if (!Pagina.RetornaCmcInformado().Equals("") && (tipoServico == 3 || tipoServico == 5))
            {
                var listCnaes = Singleton<AtividadeEconomicaCNAEBLL>.Instance.RetornaAtivEconPorCmcPessoaPjContrib(Pagina.RetornaCmcInformado());
                boletim.CNAEs = listCnaes.Select(item => new BcBoletimInformacaoBLL.CnaesGravarBoletim
                {
                    CNAE = item,
                    Principal = Singleton<PessoaPjContAtivCnaeBLL>.Instance.VerificaSeCnaeEhOPrincipalDoCmc(Pagina.RetornaCmcInformado(), item.Id),
                    ExecutaAtividadeLocal = Singleton<PessoaPjContAtivCnaeBLL>.Instance.VerificaSeCnaeExecutaAtividadeLocalPorCmcContribuinte(item.Id, Pagina.RetornaCmcInformado()),
                    IdCnaeAuxiliar = Singleton<PessoaPjContAtivCnaeBLL>.Instance.RetornaIdCnaeAuxiliarPorCmcCnae(Pagina.RetornaCmcInformado(), item.Id)
                }).ToList();
            }
        }

        public void PreencherGridCnaes()
        {
            var sql = string.Empty;
            switch (Pagina.RetornaTipoServico())
            {
                //Obrigatório informar consulta
                case 1: //Inclusão
                case 4: //Alter. de Endereço/Atividade
                case 6:
                case 9:
                    sql = string.Format(@"SELECT ATV.ID_ATIVIDADE_ECONOMICA_CNAE,
                                                ATV.CODIGO,
                                                ATV.DESCRICAO,
                                                SEFAZ.PRIMARIO PRINCIPAL,
                                                SEFAZ.CNAE_SOMENTE_ESCRITORIO,
                                                SEFAZ.EXECUTA_ATIVIDADE_LOCAL,
                                                (select codigo from siatublu.atividade_cnae_auxiliar
                                                    where id_atividade_cnae_auxiliar = sefaz.id_cnae_auxiliar) atividade_auxiliar
                                            FROM CA_CONSULTA CON
                                            INNER JOIN CA_SEFAZ CSEFAZ
                                            ON CSEFAZ.ID = CON.ID_SEFAZ
                                            INNER JOIN CA_SEFAZ_CNAE SEFAZ
                                            ON SEFAZ.ID_SEFAZ = CSEFAZ.ID
                                            INNER JOIN SIATUBLU.ATIVIDADE_ECONOMICA_CNAE ATV
                                            ON ATV.ID_ATIVIDADE_ECONOMICA_CNAE = SEFAZ.ID_CNAE
                                            WHERE CON.NUMERO_CONSULTA = '{0}'", Pagina.RetornarNumeroConsultaViabilidade());
                    break;
                //Não obrigatório informar consulta
                case 2: //Alteração - Não tem mais
                case 3: //Exclusão 
                case 5: //Alter. de Razão Social/Sócios
                    //case 6: //Reativação
                    sql = string.Format(@"SELECT ATV.ID_ATIVIDADE_ECONOMICA_CNAE,
                                               ATV.CODIGO,
                                               ATV.DESCRICAO,
                                               DECODE(PESSATV.PRINCIPAL, 'S', 1, 0) principal,
                                               (NULL) CNAE_SOMENTE_ESCRITORIO,
                                               (NULL) EXECUTA_ATIVIDADE_LOCAL,
                                               (NULL) atividade_auxiliar
                                          FROM SIATUBLU.ATIVIDADE_ECONOMICA_CNAE ATV
                                         INNER JOIN SIATUBLU.PESSOA_PJ_CONT_ATIV_CNAE PESSATV
                                            ON PESSATV.ID_ATIVIDADE_ECONOMICA_CNAE =
                                               ATV.ID_ATIVIDADE_ECONOMICA_CNAE
                                         INNER JOIN SIATUBLU.PESSOA_PJ_CONTRIBUINTE CONTRIB
                                            ON CONTRIB.ID_PESSOA_PJ_CONTRIBUINTE =
                                               PESSATV.ID_PESSOA_PJ_CONTRIBUINTE
                                         WHERE CONTRIB.CMC = '{0}'", Pagina.RetornaCmcInformado());
                    break;
            }

            fdsCnaeBCIM.SelectCommand = sql;
            gvCnaes.DataBind();
        }
    }
}