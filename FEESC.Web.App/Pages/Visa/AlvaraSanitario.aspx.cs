using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Visa
{
    public partial class AlvaraSanitario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");

            var naoTemPessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null;
            if (naoTemPessoaLogada)
            {
                if (IsPostBack || !IsPostBack && !IsCallback)
                    Response.Redirect("~/Default.aspx");
                else if (IsCallback)
                    ASPxWebControl.RedirectOnCallback("~/Default.aspx");
            }

            FsqlProcesso.SelectCommand = MontaSql();

            gvProcessos.DataBind();
        }

        string MontaSql()
        {
            /*var flFiltro = nvOpcoesEmissao.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            var rblSituacao = flFiltro.FindControl("rblSituacao") as ASPxRadioButtonList;
            var cbProcPagos = flFiltro.FindControl("cbProcPagos") as ASPxCheckBox;
            var cbSemEmail = flFiltro.FindControl("cbSemEmail") as ASPxCheckBox;
            var txtProcessoString = flFiltro.FindControl("txtProcessoString") as ASPxTextBox;*/

            //string condicaoProcesso = string.IsNullOrEmpty(txtProcessoString.Text) ? string.Empty : " and processo = '" + txtProcessoString.Text + "'";
            //string andSemEmail = " and (email is null or email = ';') ";

            string sql = @"select *
                from (" + Select() + @"        
            union               

            --inclusão de RT
                " + SelectInclusaoDeRT() + @"        
            union
        
            --Inclusao atividade
                " + SelectInclusaoDeAtividade() + @"        
            union
        
            --baixa de RT
                " + SelectBaixaDeRT() + @"       
            union
        
            --Licenças
                 " + SelectLicencas();

            sql += SegundaVia();

            sql += ") where data_emissao is not null";

            //sql += ") where 1 = 1 " + condicaoProcesso + (cbSemEmail.Checked ? andSemEmail : "");

            return sql;

        }

        string Select()
        {
            return @"select pro.id_processo,
                       pro.numero || '/' || pro.exercicio processo,
                       p.cmc,
                       tp.Nome tipo_processo,
                       tp.id id_tipo_processo,
                       alvara.data_emissao data_emissao,
                       alvara.data_validade data_validade,
                       null veiculo_placa 
                  from vs_fiscalizacao vfisc
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = vfisc.id_processo
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo " +
                CondicaoSQL(TipoSelect.Select) +
                 RetornaWhereCmcPessoaLogada();

        }

        string SelectInclusaoDeRT()
        {
            return @"select pro.id_processo,
               pro.numero || '/' || pro.exercicio processo,
               p.cmc,
               'Inclusão de responsável técnico' tipo_processo,
               10 id_tipo_processo,
               vai.data_emissao data_emissao,
               alvara.data_validade data_validade,
               null veiculo_placa
          from vs_fiscalizacao vfisc
         inner join vs_alvara_sanit_inc_rt vai
            on vai.id_processo = vfisc.id_processo
         inner join vs_alvara_sanitario vas
            on vas.id = vai.id_alvara_sanitario
         inner join siatublu.pessoa p
            on p.id_pessoa = vas.id_pessoa " +
        CondicaoSQL(TipoSelect.SelectInclusaoDeRT) +
                 RetornaWhereCmcPessoaLogada();

        }

        string SelectInclusaoDeAtividade()
        {
            return @"select pro.id_processo,
               pro.numero || '/' || pro.exercicio processo,
               p.cmc,
               'Inclusão de atividade' tipo_processo,
               61 id_tipo_processo,
               inc.data_emissao data_emissao,
               alvara.data_validade data_validade,
               null veiculo_placa
          from vs_fiscalizacao vfisc
         inner join vs_alvara_inclusao_atividade inc
            on inc.id_processo = vfisc.id_processo
         inner join vs_alvara_sanitario vas
            on vas.id_processo = inc.id_processo_original
         inner join siatublu.pessoa p
            on p.id_pessoa = vas.id_pessoa" +
         CondicaoSQL(TipoSelect.SelectInclusaoDeAtividade) +
                 RetornaWhereCmcPessoaLogada();

        }

        string SelectBaixaDeRT()
        {
            return @"select pro.id_processo,
               pro.numero || '/' || pro.exercicio processo,
               p.cmc,
               'Baixa de responsável técnico' tipo_processo,
               42 id_tipo_processo,
               vab.data_emissao data_emissao,
               alvara.data_validade data_validade,
               null veiculo_placa
          from vs_fiscalizacao vfisc
         inner join vs_alvara_sanit_baixa_rt vab
            on vab.id_processo = vfisc.id_processo
         inner join vs_alvara_sanitario vas
            on vas.id = vab.id_alvara_sanitario
         inner join siatublu.pessoa p
            on p.id_pessoa = vas.id_pessoa" +
        CondicaoSQL(TipoSelect.SelectBaixaDeRT) +
                 RetornaWhereCmcPessoaLogada();

        }

        string SelectLicencas()
        {
            return @"select pro.id_processo,
               pro.numero || '/' || pro.exercicio processo,
               p.cmc,
               tp.Nome tipo_processo,
               tp.id id_tipo_processo,
               licenca.data_emissao data_emissao,
               licenca.data_validade data_validade,
                       licenca.placa veiculo_placa
                  from vs_fiscalizacao vfisc
                 inner join vs_licenca_transporte vas
                    on vas.id_processo = vfisc.id_processo
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo " +
                 CondicaoSQL(TipoSelect.SelectLicencas) +
                 RetornaWhereCmcPessoaLogada();

        }

        string CondicaoSQL(TipoSelect tipoSelect)
        {
            var somenteAtivos = string.Empty;

            switch (tipoSelect)
            {
                case TipoSelect.Select:
                    somenteAtivos = " and vas.ativo = 'S' ";
                    break;

                case TipoSelect.SelectInclusaoDeRT:
                    somenteAtivos = " and vai.ativo = 'S' ";
                    break;

                case TipoSelect.SelectInclusaoDeAtividade:
                    somenteAtivos = " and inc.ativo = 'S' ";
                    break;

                case TipoSelect.SelectBaixaDeRT:
                    somenteAtivos = " and vab.ativo = 'S' ";
                    break;

                case TipoSelect.SelectLicencas:
                    somenteAtivos = " and vas.ativo = 'S' ";
                    break;
            }

            /*var where = situacao == 4 ?
                 @"
                   --and vfisc.data_conclusao is not null 
                   --and vfisc.status_fiscalizacao in (" + statusFisc + @")

                 " + somenteAtivos + DefinePesquisaSomentePagos(processosPagos)

                : @" 
                    where  not exists (select 0 from vs_fiscalizacao vsf 
                                                where vsf.id_processo = pro.id_processo
                                                and vsf.data_conclusao is null
                                                and vsf.status_fiscalizacao in (" + statusFisc + @"))
                    and vfisc.data_conclusao is not null                    
                   " + somenteAtivos + dataEmissao + @"
                   and vfisc.status_fiscalizacao in (" + statusFisc + @")
                 " + DefinePesquisaControleDataRetirada(situacao) + " " + DefinePesquisaSomentePagos(processosPagos);*/

            return @" inner join siatublu.processo pro
                    on pro.id_processo = vfisc.id_processo
                 inner join siatublu.endereco endereco
                    on endereco.id_endereco = p.id_endereco_fisico
                 left join vs_controle_entrega_alvara controle
                    on controle.id_processo = vfisc.id_processo
                 left join vs_alvara_sanitario alvara
                    on vfisc.id_processo = alvara.id_processo
                 left join vs_licenca_transporte licenca
                    on vfisc.id_processo = licenca.id_processo
                 where 1 = 1 " + somenteAtivos;
            //+ where;
        }

        string SegundaVia()
        {
            //string colunaEmailPessoa = ColunaEmailPessoa();
            var ligacaoDeControle = "left";// LigacaoDeControle(situacao);

            return @"  union
                    
                    select pro.id_processo,
                                   pro.numero || '/' || pro.exercicio processo,
                                   p.cmc,
                                   'Segunda via de alvará sanitário' tipo_processo,
                                   123 id_tipo_processo,
                                   seg.data_emissao data_emissao,
                                   alvara.data_validade data_validade,
                                   null veiculo_placa
                           from vs_solicitacao_segunda_via seg
                         inner join vs_alvara_sanitario alvara
                            on alvara.id_processo = seg.id_processo_original
                         inner join siatublu.pessoa p
                            on p.id_pessoa = alvara.id_pessoa
                         inner join siatublu.processo pro
                            on pro.id_processo = seg.id_processo
                         inner join siatublu.endereco endereco
                            on endereco.id_endereco = p.id_endereco_fisico
                          " + ligacaoDeControle + @" join vs_controle_entrega_alvara controle
                            on controle.id_processo = seg.id_processo
                            where seg.id_processo_original is not null and alvara.ativo = 'S'"
                            + RetornaWhereCmcPessoaLogada();
            // + DefinePesquisaSituacao(situacao) + @"
            // + DefinePesquisaControleDataRetirada(situacao);

        }

        string RetornaWhereCmcPessoaLogada()
        {
            var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            var where = " and p.cmc = '" + pessoaLogada.Cmc + "'";

            return where;
        }

        protected void cbImprimirMult_Callback(object source, CallbackEventArgs e)
        {
            ITransaction trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                MultItensImpressao listItens = new MultItensImpressao();
                listItens.ListaBaixaRt = new List<int>();
                listItens.ListaAlvaraIncRt = new List<int>();
                listItens.ListaAlvaraBaixa = new List<int>();
                listItens.ListaAlvara = new List<int>();
                listItens.ListaLicen = new List<int>();
                listItens.ListaAlvaraBaixaRtAntiga = new List<int>();

                List<object> itensPrint = gvProcessos.GetSelectedFieldValues("ID_TIPO_PROCESSO", "ID_PROCESSO", "PROCESSO");

                foreach (object[] items in itensPrint)
                {
                    int idTipoProc = Convert.ToInt32(items[0]);
                    int idProcesso = Convert.ToInt32(items[1]);

                    var proc = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                    var tpProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(idTipoProc);

                    string processo = items[2].ToString();

                    var taxas = Singleton<LancamentoSiatuBLL>.Instance.RetornaLancamentosPorProcesso(idProcesso);
                    foreach (var taxa in taxas)
                    {
                        if (taxa.LancamentoSituacao.Id == 1)
                        {
                            cbImprimirMult.JSProperties["cpMensagemErro"] = "O processo " + processo + " possui lançamentos em aberto.";
                            trans.Rollback();
                            return;
                        }
                    }

                    switch (idTipoProc)
                    {
                        case 2:
                        case 3:
                        case 7:
                            var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                            if (alv.DataEmissao == null && alv.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial)
                            {
                                alv.DataEmissao = DateTime.Now;
                                if (alv.Hash == null)
                                    Singleton<AlvaraSanitarioBLL>.Instance.AtribuirHashParaAlvaraSanitario(alv);
                                var atosAlvara = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectAlvarasSanitariosAtos(alv.Id);
                                var validade = DateTime.MinValue;
                                foreach (var ato in atosAlvara.Select(c => c.Ato).Where(c => c.ValidadeAlvaraInicial > DateTime.MinValue))
                                {
                                    var dataAux = new DateTime(DateTime.Now.Year, ato.ValidadeAlvaraInicial.Month, ato.ValidadeAlvaraInicial.Day);

                                    if (validade == DateTime.MinValue)
                                        validade = dataAux;
                                    else if (dataAux < validade)
                                        validade = dataAux;
                                }

                                if (validade > DateTime.MinValue)
                                    if (DateTime.Now.AddDays(60) > validade)
                                        alv.DataValidade = validade.AddYears(1);
                                    else
                                        alv.DataValidade = validade;
                                else
                                {
                                    if (!idTipoProc.Equals(3) || (idTipoProc.Equals(3) && alv.AlvaraSanitarioAnterior == null))
                                    {
                                        DateTime dataVal = new DateTime();
                                        var dataAux = alv.DataEmissao.Value.AddYears(1);
                                        dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                        dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                        dataVal = dataVal.AddYears(dataAux.Year - 1);
                                        alv.DataValidade = dataVal;
                                    }
                                    else
                                    {
                                        DateTime dataVal = new DateTime();
                                        var dataAux = alv.AlvaraSanitarioAnterior.DataValidade.Value;
                                        dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                        dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                        dataVal = dataVal.AddYears(DateTime.Now.Year);
                                        alv.DataValidade = dataVal;
                                    }

                                    if (DateTime.Now.AddDays(60) > alv.DataValidade)
                                        alv.DataValidade = alv.DataValidade.Value.AddYears(1);

                                }
                            }
                            else if (alv.DataEmissao == null)
                            {
                                alv.DataEmissao = DateTime.Now;
                                if (alv.Hash == null)
                                    Singleton<AlvaraSanitarioBLL>.Instance.AtribuirHashParaAlvaraSanitario(alv);

                                if (alv.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa && alv.AlvaraSanitarioAnterior != null)
                                {
                                    var alvAnterior = alv.AlvaraSanitarioAnterior;
                                    alvAnterior.Ativo = "N";
                                    alvAnterior.AlvaraSanitarioAtual = false;
                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvAnterior);
                                }

                            }

                            var razSocPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);

                            if (!String.IsNullOrEmpty(razSocPessoa))
                                alv.RazaoSocial = razSocPessoa;

                            Singleton<AlvaraSanitarioBLL>.Instance.Update(alv);

                            CriaControle(alv.Processo, alv);

                            if (idTipoProc.Equals(7))
                                listItens.ListaAlvaraBaixa.Add(alv.Id);
                            else
                                listItens.ListaAlvara.Add(alv.Id);

                            break;
                        case 10: var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(idProcesso);
                            if (inclusao != null)
                            {
                                if (inclusao.DataEmissao == null)
                                {
                                    inclusao.DataEmissao = DateTime.Now;
                                    inclusao.Situacao = EnumSituacaoInclusaoRT.Aprovado;

                                    if (!inclusao.AlvaraSanitario.RazaoSocial.Equals(inclusao.AlvaraSanitario.Pessoa.Nome))
                                    {
                                        inclusao.AlvaraSanitario.RazaoSocial = inclusao.AlvaraSanitario.Pessoa.Nome;
                                        Singleton<AlvaraSanitarioBLL>.Instance.Update(inclusao.AlvaraSanitario);
                                    }

                                    Singleton<VsAlvaraSanitIncRtBLL>.Instance.Update(inclusao);
                                    var listIncTec = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(inclusao.Id);
                                    foreach (var tec in listIncTec)
                                    {
                                        AlvaraSanitarioTecnicoCDL alvTec = new AlvaraSanitarioTecnicoCDL();
                                        alvTec.Alvara = inclusao.AlvaraSanitario;
                                        alvTec.ResponsavelTecnico = tec.ResponsavelTecnico;
                                        Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(alvTec);
                                    }
                                }

                                if (inclusao.AlvaraSanitario.DataEmissao == null)
                                {
                                    var listIncTec = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(inclusao.Id);
                                    foreach (var tec in listIncTec)
                                    {
                                        if (inclusao.AlvaraSanitario.AlvaraSanitarioAnterior == null)
                                        {
                                            cbImprimirMult.JSProperties["cpMensagemErro"] = "O alvará da petição de inclusão de responsável técnico ainda não foi emitido, e o mesmo não possui um alvará anterior.";
                                            trans.Rollback();
                                            return;
                                        }
                                        AlvaraSanitarioTecnicoCDL alvTec = new AlvaraSanitarioTecnicoCDL();
                                        alvTec.Alvara = inclusao.AlvaraSanitario.AlvaraSanitarioAnterior;
                                        alvTec.ResponsavelTecnico = tec.ResponsavelTecnico;
                                        Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(alvTec);
                                    }
                                    listItens.ListaAlvaraIncRt.Add(inclusao.AlvaraSanitario.AlvaraSanitarioAnterior.Id);
                                }
                                else
                                    listItens.ListaAlvaraIncRt.Add(inclusao.AlvaraSanitario.Id);

                                CriaControle(inclusao.Processo, inclusao.AlvaraSanitario);
                            }
                            else
                            {
                                var alvaraIncRt = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);

                                if (alvaraIncRt.DataEmissao == null)
                                {
                                    alvaraIncRt.DataEmissao = DateTime.Now;

                                    var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);
                                    if (!alvaraIncRt.RazaoSocial.Equals(razSocialPessoa) && !String.IsNullOrEmpty(razSocialPessoa))
                                        alvaraIncRt.RazaoSocial = razSocialPessoa;

                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraIncRt);
                                    CriaControle(alvaraIncRt.Processo, alvaraIncRt);
                                }

                                listItens.ListaAlvara.Add(alvaraIncRt.Id);
                            }
                            break;
                        case 12:
                        case 21:
                        case 29:
                            var lic = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(idProcesso);
                            if (lic.DataEmissao == null && lic.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_inicial || lic.DataEmissao == null && lic.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao)
                            {
                                lic.DataEmissao = DateTime.Now;
                                if (lic.Hash == null)
                                    Singleton<LicencaTransporteBLL>.Instance.AtribuirHashParaLicencaTransporte(lic);

                                var atosLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.RetornaAtosAtivosDoLicenca(lic.Id);
                                var validade = DateTime.MinValue;
                                foreach (var ato in atosLicenca.Select(c => c.Ato).Where(c => c.ValidadeAlvaraInicial > DateTime.MinValue))
                                {
                                    var dataAux = new DateTime(DateTime.Now.Year, ato.ValidadeAlvaraInicial.Month, ato.ValidadeAlvaraInicial.Day);

                                    if (validade == DateTime.MinValue)
                                        validade = dataAux;
                                    else if (dataAux < validade)
                                        validade = dataAux;
                                }

                                if (validade > DateTime.MinValue && lic.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_inicial)
                                {
                                    if (DateTime.Now.AddDays(60) > validade)
                                        lic.DataValidade = validade.AddYears(1);
                                    else
                                        lic.DataValidade = validade;
                                }
                                else
                                {
                                    if (!idTipoProc.Equals(29) || (idTipoProc.Equals(29) && lic.LicencaAnterior == null))
                                    {
                                        DateTime dataVal = new DateTime();
                                        var dataAux = lic.DataEmissao.Value.AddYears(1);
                                        dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                        dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                        dataVal = dataVal.AddYears(dataAux.Year - 1);
                                        lic.DataValidade = dataVal;
                                    }
                                    else
                                    {
                                        if (lic.LicencaAnterior.DataValidade == null)
                                        {
                                            cbImprimirMult.JSProperties["cpMensagemErro"] = "Atenção: O processo " + lic.Processo.ToString() + " não pode ser emitido pois o processo anterior " + lic.LicencaAnterior.Processo.ToString() + " ainda está aguardando emissão.";
                                            trans.Rollback();
                                            return;
                                        }

                                        DateTime dataVal = new DateTime();
                                        var dataAux = lic.LicencaAnterior.DataValidade.Value;
                                        dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                        dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                        dataVal = dataVal.AddYears(DateTime.Now.Year);
                                        lic.DataValidade = dataVal;
                                    }

                                    if (DateTime.Now.AddDays(60) > lic.DataValidade)
                                        lic.DataValidade = lic.DataValidade.Value.AddYears(1);
                                }

                                var razSocialPessoa = Singleton<LicencaTransporteBLL>.Instance.RetornaRazaoSocialDaLicencDeTransportePorIdProcesso(idProcesso);

                                if (!String.IsNullOrEmpty(razSocialPessoa))
                                    lic.RazaoSocial = razSocialPessoa;

                                Singleton<LicencaTransporteBLL>.Instance.Update(lic);

                                var controle = new VsControleEntregaAlvaraCDL();
                                controle.Processo = lic.Processo;
                                controle.DataRetirada = null;
                                controle.DataAssinatura = null;
                                Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
                                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Encaminhado aguardando assinatura.");
                            }

                            else if (lic.DataEmissao == null)
                            {
                                lic.DataEmissao = DateTime.Now;

                                if (lic.Hash == null)
                                    Singleton<LicencaTransporteBLL>.Instance.AtribuirHashParaLicencaTransporte(lic);

                                var razSocialPessoa = Singleton<LicencaTransporteBLL>.Instance.RetornaRazaoSocialDaLicencDeTransportePorIdProcesso(idProcesso);

                                if (!String.IsNullOrEmpty(razSocialPessoa))
                                    lic.RazaoSocial = razSocialPessoa;

                                Singleton<LicencaTransporteBLL>.Instance.Update(lic);

                                var controle = new VsControleEntregaAlvaraCDL();
                                controle.Processo = lic.Processo;
                                controle.DataRetirada = null;
                                controle.DataAssinatura = null;
                                Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
                                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Encaminhado aguardando assinatura.");
                            }

                            listItens.ListaLicen.Add(lic.Id);
                            break;
                        case 42: var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(idProcesso);
                            if (baixa != null)
                            {
                                if (baixa.DataEmissao == null)
                                {
                                    baixa.DataEmissao = DateTime.Now;
                                    baixa.Situacao = EnumSituacaoBaixaRT.Aprovado;

                                    if (baixa.Hash == null)
                                        Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.AtribuirHashParaBaixaRt(baixa);

                                    if (!baixa.AlvaraSanitario.RazaoSocial.Equals(baixa.AlvaraSanitario.Pessoa.Nome))
                                    {
                                        baixa.AlvaraSanitario.RazaoSocial = baixa.AlvaraSanitario.Pessoa.Nome;
                                        Singleton<AlvaraSanitarioBLL>.Instance.Update(baixa.AlvaraSanitario);
                                    }

                                    Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.Update(baixa);
                                    var listBaixaTec = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosResponsaveis(baixa.Id);
                                    foreach (var tec in listBaixaTec)
                                    {
                                        Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RemoverTecnicoAlvara(baixa.AlvaraSanitario.Id, tec.ResponsavelTecnico.Id);
                                    }


                                    CriaControle(baixa.Processo, baixa.AlvaraSanitario);
                                }

                                listItens.ListaBaixaRt.Add(baixa.Id);
                            }
                            else
                            {
                                var alvaraBaixaRt = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                                if (alvaraBaixaRt.DataEmissao == null)
                                {
                                    alvaraBaixaRt.DataEmissao = DateTime.Now;
                                    if (alvaraBaixaRt.Hash == null)
                                        Singleton<AlvaraSanitarioBLL>.Instance.AtribuirHashParaAlvaraSanitario(alvaraBaixaRt);

                                    var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);
                                    if (!alvaraBaixaRt.RazaoSocial.Equals(razSocialPessoa) && !String.IsNullOrEmpty(razSocialPessoa))
                                    {
                                        alvaraBaixaRt.RazaoSocial = razSocialPessoa;
                                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraBaixaRt);
                                    }

                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraBaixaRt);
                                    CriaControle(alvaraBaixaRt.Processo, alvaraBaixaRt);
                                }

                                listItens.ListaAlvaraBaixaRtAntiga.Add(alvaraBaixaRt.Id);
                            }
                            break;
                        case 61: var inclusaoAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(idProcesso);
                            if (inclusaoAtiv != null)
                            {
                                var alvaraIncAtiv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(inclusaoAtiv.ProcessoOriginal.Id);

                                if (alvaraIncAtiv.DataEmissao == null)
                                {
                                    cbImprimirMult.JSProperties["cpMensagemErro"] = "Atenção: O processo " + inclusaoAtiv.Processo.ToString() + " não pode ser emitido pois o processo em que se está fazendo a inclusão ainda não foi emitido.";
                                    trans.Rollback();
                                    return;
                                }

                                if (inclusaoAtiv.DataEmissao == null)
                                {
                                    inclusaoAtiv.DataEmissao = DateTime.Now;
                                    Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.Update(inclusaoAtiv);

                                    var novosAtos = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(inclusaoAtiv.Id);
                                    foreach (var ato in novosAtos)
                                    {
                                        var novoAlvAto = new AlvaraSanitarioAtoCDL();
                                        novoAlvAto.AlvaraSanitario = alvaraIncAtiv;
                                        novoAlvAto.Ato = ato.Ato;
                                        novoAlvAto.Qtde = ato.Quantidade;
                                        novoAlvAto.Status = 1;//ATIVO
                                        Singleton<AlvaraSanitarioAtoBLL>.Instance.Insert(novoAlvAto);
                                        CriaControle(inclusaoAtiv.Processo, alvaraIncAtiv);
                                    }
                                }

                                var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(inclusaoAtiv.ProcessoOriginal.Id);
                                if (!alvaraIncAtiv.RazaoSocial.Equals(razSocialPessoa) && !String.IsNullOrEmpty(razSocialPessoa))
                                {
                                    alvaraIncAtiv.RazaoSocial = razSocialPessoa;
                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraIncAtiv);
                                }

                                listItens.ListaAlvara.Add(alvaraIncAtiv.Id);
                            }
                            else
                            {
                                var alvIncAtiv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);

                                if (alvIncAtiv.DataEmissao == null)
                                {
                                    alvIncAtiv.DataEmissao = DateTime.Now;
                                    CriaControle(alvIncAtiv.Processo, alvIncAtiv);
                                }

                                var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(inclusaoAtiv.ProcessoOriginal.Id);
                                if (!alvIncAtiv.RazaoSocial.Equals(razSocialPessoa) && !String.IsNullOrEmpty(razSocialPessoa))
                                {
                                    alvIncAtiv.RazaoSocial = razSocialPessoa;
                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvIncAtiv);
                                }

                                listItens.ListaAlvara.Add(alvIncAtiv.Id);
                            }
                            break;
                        case 123:
                            var solicitacao = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(idProcesso);
                            solicitacao.DataEmissao = DateTime.Now;
                            Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Update(solicitacao);
                            CriaControle(solicitacao.Processo, null);
                            var alva = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(solicitacao.ProcessoOriginal.Id);

                            var razaoSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(solicitacao.ProcessoOriginal.Id);

                            if (!alva.RazaoSocial.Equals(razaoSocialPessoa) && !String.IsNullOrEmpty(razaoSocialPessoa))
                            {
                                alva.RazaoSocial = razaoSocialPessoa;
                                Singleton<AlvaraSanitarioBLL>.Instance.Update(alva);
                            }

                            if (idTipoProc.Equals(7))
                                listItens.ListaAlvaraBaixa.Add(alva.Id);
                            else
                                listItens.ListaAlvara.Add(alva.Id);
                            break;

                    }

                    Session["listaMult"] = listItens;
                }

                trans.Commit();
                //cbImprimirMult.JSProperties["cpMensagem"] = "Os processos foram enviados com sucesso.";
                cbImprimirMult.JSProperties["cpRedirect"] = "MultImpressaoItens.aspx";

            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                cbImprimirMult.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao emitir os alvarás. Código do erro: " + token;
                trans.Rollback();
            }
        }

        protected void gvProcessos_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            if (e.VisibleIndex == -1)
                return;
            string processoId = gvProcessos.GetRowValues(e.VisibleIndex, "ID_PROCESSO").ToString();
            if (String.IsNullOrEmpty(processoId))
                return;

            var vencido = Convert.ToString(gvProcessos.GetRowValues(e.VisibleIndex, "DATA_VALIDADE"));
            if (!String.IsNullOrEmpty(vencido) && Convert.ToDateTime(vencido) < DateTime.Now)
                e.Row.BackColor = System.Drawing.Color.LightGoldenrodYellow;

        }

        protected void verificaVencidos_Callback(object source, CallbackEventArgs e)
        {
            List<object> itensPrint = gvProcessos.GetSelectedFieldValues("ID_TIPO_PROCESSO", "ID_PROCESSO", "PROCESSO");
            foreach (object[] items in itensPrint)
            {
                int idTipoProc = Convert.ToInt32(items[0]);
                int idProcesso = Convert.ToInt32(items[1]);

                switch (idTipoProc)
                {
                    case 2:
                    case 3:
                    case 7:
                        var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                        if (alv.DataValidade < DateTime.Now)
                        {
                            verificaVencidos.JSProperties["cpExiste"] = "T";
                            return;
                        }
                        break;
                    case 12:
                    case 21:
                    case 29:
                        var lic = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(idProcesso);
                        if (lic.DataValidade < DateTime.Now)
                        {
                            verificaVencidos.JSProperties["cpExiste"] = "T";
                            return;
                        }
                        break;
                }
            }
        }

        public void CriaControle(ProcessoCDL processo, AlvaraSanitarioCDL alvara)
        {
            if (Singleton<VsControleEntregaAlvaraBLL>.Instance.ExisteControleParaProcesso(processo.Id))
                return;

            var controle = new VsControleEntregaAlvaraCDL();
            controle.Processo = processo;
            controle.DataRetirada = null;
            controle.DataAssinatura = null;
            controle.AlvaraSanitario = alvara;
            Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Processo " + processo.ToString() + " foi emitido, agora aguarda assinatura ou envio por email.", null);
            ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
            Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, 16587, 16587, "Encaminhado aguardando assinatura.");
        }
    }

    enum TipoSelect
    {
        Select,
        SelectInclusaoDeRT,
        SelectInclusaoDeAtividade,
        SelectBaixaDeRT,
        SelectLicencas,
    }
}