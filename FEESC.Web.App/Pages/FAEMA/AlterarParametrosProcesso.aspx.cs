using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Utils;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class AlterarParametrosProcesso : System.Web.UI.Page
    {
        int IdGnProcesso
        {
            get
            {
                if (!hfIdGnProcesso.Contains("IdGnProcesso"))
                {
                    hfIdGnProcesso.Set("IdGnProcesso", Singleton<ClassUCrypt>.Instance.Decrypt(Request.QueryString["processo"]));
                }
                return Convert.ToInt32(hfIdGnProcesso["IdGnProcesso"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GnProcessoCDL proc = Singleton<GnProcessoBLL>.Instance.SelectByKey(IdGnProcesso);
                ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                //Verifica se o processo tem pedido de alteração de parâmetros e se o usuário logado tem permissão no processo
                bool permissaoProcesso = proc.Pessoa.Id.Equals(pessoaLogada.Id) ||
                    Singleton<GnPermissaoVisualizacaoProcBLL>.Instance.UsuarioTemPermissaoProcesso(pessoaLogada, proc);

                if (!Singleton<FmRequerimentoProcessoBLL>.Instance.ExisteRequerimentoIndeferidoPendente(IdGnProcesso))
                {
                    Response.Redirect("~/Default.aspx");
                }
                else if (!permissaoProcesso)
                {
                    Response.Redirect("~/Default.aspx");
                }

                //Pré seleciona os CONSEMAs atuais do processo ao entrar na página
                CarregarAtividadesAtuais(proc);

            }

            //Monta as questões referentes aos CONSEMAs selecionados
            if (!string.IsNullOrEmpty(SelecionaConsema2.GetIdsConsemas()))
            {
                montaformulario();
            }

            btnVoltar.ClientSideEvents.Click =
                string.Format(@"function(s, e){{ window.open('dadosLicenca.aspx?idProcesso={0}', '_self'); }}",
                Request.QueryString["processo"]);
        }

        void CarregarAtividadesAtuais(GnProcessoCDL proc)
        {
            IList<GnAtivProcessoCDL> atividadesAtuais = Singleton<GnAtivProcessoBLL>.Instance.listaDeAtividadesFAEMA(proc);

            if (atividadesAtuais != null)
            {
                ASPxListBox lbConsemas = (ASPxListBox)SelecionaConsema2.FindControl("lbConsemaSelecionados");
                foreach (GnAtivProcessoCDL ativ in atividadesAtuais)
                {
                    lbConsemas.Items.Add(ativ.Consema.Codigo + "; " + ativ.Consema.Descricao, ativ.Atividade);
                }
                lbConsemas.SelectAll();

                ASPxHiddenField hfIdsCOSEMAS = (ASPxHiddenField)SelecionaConsema2.FindControl("hfIdsCOSEMAS");
                hfIdsCOSEMAS.Set("IdsConsemas", string.Join(",", atividadesAtuais.Select(a => a.Atividade)));
            }
        }

        protected void cbpPorte_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            string msg;
            hfTaxaDiferenca.Clear();
            hfRespostas.Clear();
            hfPortePotencial.Clear();
            if (UcFormFactory.CamposValidos(out msg))
            {
                //Calcula o porte e potencial
                string idsConsemas = SelecionaConsema2.GetIdsConsemas();
                CaPorteCDL cp = Singleton<CaPorteBLL>.Instance.GetMaiorPorteConsemas(idsConsemas, UcFormFactory.sFormulario);
                CaPorteCDL potencial = null;
                if (cp == null)
                {
                    //cbpPorte.JSProperties.Add("cpMostraMensagem", true);
                    btnSalvar.ClientEnabled = true;
                    // retornar pequeno quando existir este aviso
                    CaPorteCDL porte = Singleton<CaPorteBLL>.Instance.SelectByKey(26);

                    lblPorteConsemas.Text = "Porte: " + porte.Descricao;
                    hfPortePotencial.Set("porte", porte.Sigla.Trim());
                    FmPotPoluidorConsemaCDL portePoluidor =
                        Singleton<FmPotPoluidorConsemaBLL>.Instance.retornaPotencialPoluidorConsulta(porte.Id, idsConsemas,
                        out potencial);

                    if (portePoluidor != null)
                    {
                        potencial = portePoluidor.Porte;
                        if (potencial.Id.Equals((int)CartografiaConstantes.EnumPorte.FaemaLocal) ||
                        potencial.Id.Equals((int)CartografiaConstantes.EnumPorte.FaemaMinimo))
                        {
                            potencial = Singleton<CaPorteBLL>.Instance.SelectByKey(26);
                        }

                        lblPotencialPoluidor.Text = "Potencial: " + potencial.Descricao;
                        hfPortePotencial.Set("potencial", potencial.Sigla.Trim());
                    }
                    else
                    {
                        potencial = porte;
                        lblPotencialPoluidor.Text = "Potencial: " + porte.Descricao;
                        hfPortePotencial.Set("potencial", porte.Sigla.Trim());
                    }
                    return;
                }
                btnSalvar.ClientEnabled = true;
                lblPorteConsemas.Text = "Porte: <b>" + cp.Descricao + "</b>";
                hfPortePotencial.Set("porte", cp.Sigla.Trim());

                FmPotPoluidorConsemaCDL pp =
                    Singleton<FmPotPoluidorConsemaBLL>.Instance.retornaPotencialPoluidorConsulta(cp.Id, idsConsemas, out potencial);

                lblPotencialPoluidor.Text = "Potencial: <b>" + potencial.Descricao + "</b>";
                hfPortePotencial.Set("potencial", potencial.Sigla.Trim());

                double valorTaxaDiferenca = RetornarTaxaDiferenca(idsConsemas, cp.Sigla, potencial.Sigla);

                lblTaxaComplementar.ClientVisible = valorTaxaDiferenca > 5;
                //Se a nova taxa for maior que a taxa atual, então irá gerar uma taxa complementar com o valor da diferença
                if (valorTaxaDiferenca > 5)
                {
                    hfTaxaDiferenca.Set("taxa", valorTaxaDiferenca);
                    lblTaxaComplementar.Text = "Taxa complementar: <b>" + valorTaxaDiferenca.ToString("C") + "</b>";
                }

                if (UcFormFactory.sFormulario != null)
                {
                    foreach (KeyValuePair<string, string> resposta in UcFormFactory.sFormulario)
                    {
                        hfRespostas.Add(resposta.Key, resposta.Value);
                    }
                }
            }
            else
            {
                Master.MostrarAvisoCallback(msg, (ASPxWebControl)sender);
                cbpPorte.JSProperties.Add("cpEscondeRound", true);
            }
        }

        //Calcula a diferença da taxa atual do processo com a nova taxa,
        double RetornarTaxaDiferenca(string idsConsema, string siglaPorte, string siglaPotencial)
        {
            GnProcessoCDL proc = Singleton<GnProcessoBLL>.Instance.SelectByKey(IdGnProcesso);
            double ufirExercicio = Singleton<UfirBLL>.Instance.GetUfirExercicio(
                proc.DataInclusao.Year >= 2016 ? DateTime.Now.Year : proc.DataInclusao.Year);

            double valorLicenca = 0;
            //Calcula o novo valor da taxa
            if (proc.TipoProcesso.Id.Equals(227) || proc.TipoProcesso.Id.Equals(228))
            {
                valorLicenca =
                    Singleton<GnProcessoBLL>.Instance.
                    RetornaValorTaxaLicAmbientalDilaOrAua(proc.TipoProcesso.Id) * ufirExercicio;
            }
            else
            {
                valorLicenca =
                    Singleton<GnProcessoBLL>.Instance.getPreviaValorTaxaLicAmbiental(
                    new Dictionary<string, string> { {"ID_PORTE", siglaPorte.ToUpper()}, 
                    {"ID_PORTE_POTENCIAL", siglaPotencial.ToUpper()} },
                    null, idsConsema, proc.TipoProcesso,
                    !string.IsNullOrEmpty(proc.EquivaleLP) && proc.EquivaleLP.Trim().ToUpper().Equals("S"),
                    !string.IsNullOrEmpty(proc.EquivaleLI) && proc.EquivaleLI.Trim().ToUpper().Equals("S"))
                    * ufirExercicio;
            }

            //Retorna as taxas atuais no tributo TAXAS FAEMA e soma as taxas atuais
            IList<LancamentoCDL> lancamentos = Singleton<LancamentoBLL>.Instance.GetLancamentosByProcessoSiatu(proc.IdProcessoSiatu);
            double valorTaxaAtual = 0;
            if (lancamentos != null && lancamentos.Any())
            {
                valorTaxaAtual = lancamentos.Where(l => l.Tributo.Id.Equals(172)).ToList().Sum(l => l.ValorLancamento);
            }

            return valorLicenca - valorTaxaAtual; //Calcula a diferença das taxas novas e atuais

        }

        private void montaformulario()
        {
            if (SelecionaConsema2.GetIdsConsemas() != null)
            {
                IList<CaCampoCDL> campos;
                campos = Singleton<CaCampoBLL>.Instance.RetornaCamposFaemaLicenciamentoPorConsema(SelecionaConsema2.GetIdsConsemas());
                if (campos != null)
                {
                    foreach (CaCampoCDL campo in campos)
                    {
                        if (campo.IdentificaCampo != null)
                        {
                            if (campo.IdentificaCampo.Id == (int)CartografiaUtils.IdentificaCampo.AreaUtilizada)
                                campo.Detalhamento += "<br /> Informar o valor em m². O sistema irá converter o valor informado para hectare.";
                        }
                    }
                }
                IList<BaseCampo> baseCampos = Singleton<CaCampoBLL>.Instance.RetornaQuestionarioListaCampos(campos);
                UcFormFactory.eCampos = baseCampos;
                UcFormFactory.ConfigCarregaValoresEntrada = true;
                UcFormFactory.Processamento();

                if (UcFormFactory.eCampos.Count > 0)
                {
                    btResponder.Visible = true;
                    cbpResposta.ClientVisible = true;
                }
                else
                    btResponder.Visible = false;

            }
        }

        //Salva os novos parâmetros preenchidos
        protected void cbSalvarAlteracaoParametro_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            cbSalvarAlteracaoParametro.JSProperties.Clear();

            //Valida os dados preenchidos
            if (string.IsNullOrEmpty(e.Parameter) || !e.Parameter.Contains("semConsema"))
            {
                string msg = ValidarDadosPreenchidos();
                if (!string.IsNullOrEmpty(msg))
                {
                    cbSalvarAlteracaoParametro.JSProperties.Add("cpMsg", "Não foi possível salvar as alterações: <br />" + msg + "<br />Por favor preencha todos os dados corretamente e tente novamente.");
                    return;
                }
            }

            ITransaction trans = Singleton<GnProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                GnProcessoCDL proc = Singleton<GnProcessoBLL>.Instance.SelectByKey(IdGnProcesso);
                if (!string.IsNullOrEmpty(e.Parameter) && e.Parameter.Contains("semConsema"))
                {
                    //625 = DANC
                    //553 = CTA
                    //554 = DCTA
                    if (proc.TipoProcesso.Id == 625 ||
                        proc.TipoProcesso.Id == 553 ||
                        proc.TipoProcesso.Id == 554)
                    {
                        SelecionaConsema2.RemoveTodosConsemas();
                        foreach (var ativ in Singleton<GnAtivProcessoBLL>.Instance.listaDeAtividadesFAEMA(proc))
                        {
                            ativ.Ativo = false;
                            Singleton<GnAtivProcessoBLL>.Instance.Update(ativ);
                        }
                    }
                    else
                    {
                        trans.Rollback();
                        cbSalvarAlteracaoParametro.JSProperties.Add("cpMsg", "Apenas é permitido essa opção para os processos de DANC, CTA e DCTA.");
                        return;
                    }
                }

                AtualizarPortePotencial(); //Atualiza para o novo porte e potencial
                AtualizarCONSEMAs(proc); //Atualiza os novos CONSEMAs selecionados
                AtualizarCamposLicenciamento(proc); //Atualiza os campos preenchidos 
                InserirTaxaComplementar(proc, trans); //Insere a taxa complementar se houver
                AtualizarRequerimentoIndeferido(); //Atualiza o requerimento pendente
                AtualizarStatusProcesso(proc); //Atualiza o status do processo

                //Insere uma ocorrência no processo com status de alteração dos parâmetros do processo
                Singleton<GnOcorrenciaProcessoBLL>.Instance.InseriOcorrenciaInterno(proc,
                    TipoOcorrenciaProcesso.AtualizacaoParamRequerimento,
                    Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                    "Os parâmetros do requerimento foram alterados", null, 5);

                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                LogToken lt = Global.Log(ex);
                cbSalvarAlteracaoParametro.JSProperties.Add("cpMsg",
                    "Ocorreu um erro ao tentar salvar as alterações. Código do erro: " + lt.Token);
                return;
            }
            //Redireciona para a página do processo se todos os dados foram atualizados com sucesso!
            ASPxCallback.RedirectOnCallback("dadosLicenca.aspx?idProcesso=" + Request.QueryString["processo"]);
        }

        string ValidarDadosPreenchidos()
        {
            StringBuilder msgRetorno = new StringBuilder();
            if (string.IsNullOrEmpty(SelecionaConsema2.GetIdsConsemas()))
            {
                msgRetorno.Append("Não foi encontrado nenhum CONSEMA selecionado!<br />");
            }
            if (!hfRespostas.Any())
            {
                msgRetorno.Append("Não foi encontrada a respostas das questões dos CONSEMAs!<br />");
            }

            if (!hfPortePotencial.Any())
            {
                msgRetorno.Append("Não foi encontrado porte e potencial!<br />");
            }
            return msgRetorno.ToString().Trim();
        }

        void AtualizarPortePotencial()
        {
            FmComplementacaoProcessoCDL compl =
                    Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(IdGnProcesso);

            if (compl != null)
            {
                if (hfPortePotencial.Contains("porte"))
                {
                    compl.Porte = hfPortePotencial["porte"].ToString();
                }
                if (hfPortePotencial.Contains("potencial"))
                {
                    compl.Potencial = hfPortePotencial["potencial"].ToString();
                }
                Singleton<FmComplementacaoProcessoBLL>.Instance.Update(compl);
            }
        }

        void AtualizarCONSEMAs(GnProcessoCDL proc)
        {
            if (!string.IsNullOrEmpty(SelecionaConsema2.GetIdsConsemas()))
            {
                IList<int> idsConsema = SelecionaConsema2.GetIdsConsemas().
                    Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

                IList<GnAtivProcessoCDL> atividadesAtuais = Singleton<GnAtivProcessoBLL>.Instance.listaDeAtividadesFAEMA(proc);
                if (atividadesAtuais != null)
                {
                    foreach (GnAtivProcessoCDL ativ in atividadesAtuais)
                    {
                        if (!idsConsema.Any(c => c.Equals(ativ.Atividade)))
                        {
                            ativ.Ativo = false;
                            Singleton<GnAtivProcessoBLL>.Instance.Update(ativ);
                        }
                        idsConsema.Remove(ativ.Atividade);
                    }
                }

                foreach (int consema in idsConsema)
                {
                    GnAtivProcessoCDL ativProc = new GnAtivProcessoCDL();
                    ativProc.GnProcesso = proc;
                    ativProc.Atividade = Singleton<FmConsemaBLL>.Instance.SelectByKey(consema).Id;
                    ativProc.Secretaria = Singleton<GnSecretariaBLL>.Instance.SelectByKey(5);
                    ativProc.Ativo = true;
                    Singleton<GnAtivProcessoBLL>.Instance.Insert(ativProc);
                }

            }
        }

        void AtualizarCamposLicenciamento(GnProcessoCDL proc)
        {
            if (hfRespostas.Any())
            {
                IList<FmCampoLicenciamentoCDL> paramAtuais =
                    Singleton<FmCampoLicenciamentoBLL>.Instance.GetCamposProcesso(proc.Id);

                if (paramAtuais != null)
                {
                    foreach (FmCampoLicenciamentoCDL paramAtual in paramAtuais)
                    {
                        paramAtual.Ativo = false;
                        Singleton<FmCampoLicenciamentoBLL>.Instance.Update(paramAtual);
                    }
                }

                IList<string> campos = hfRespostas.Select(x => x.Key).ToList();
                foreach (string campo in campos)
                {
                    FmCampoLicenciamentoCDL fcl = new FmCampoLicenciamentoCDL();
                    fcl.Ativo = true;
                    fcl.Campo = Singleton<CaCampoBLL>.Instance.SelectByKey(int.Parse(campo));
                    if (fcl.Campo.IdentificaCampo != null)
                    {
                        if (fcl.Campo.IdentificaCampo.Id.Equals((int)CartografiaUtils.IdentificaCampo.AreaUtilizada))
                            fcl.Valor = (double.Parse(hfRespostas[campo].ToString())).ToString();
                        else
                            fcl.Valor = hfRespostas[campo].ToString();
                    }
                    else
                        fcl.Valor = hfRespostas[campo].ToString();
                    fcl.Processo = proc;
                    Singleton<FmCampoLicenciamentoBLL>.Instance.Insert(fcl);
                }

            }
        }

        void InserirTaxaComplementar(GnProcessoCDL proc, ITransaction trans)
        {
            if (hfTaxaDiferenca.Contains("taxa"))
            {
                Singleton<GnProcessoBLL>.Instance.GeraLancamentoComplementarFAEMA(
                proc, Convert.ToDouble(hfTaxaDiferenca["taxa"]), trans);
            }
        }

        void AtualizarRequerimentoIndeferido()
        {
            FmRequerimentoProcessoCDL reqIndeferido =
                    Singleton<FmRequerimentoProcessoBLL>.Instance.RetornarRequerimentoIndeferidoPendente(IdGnProcesso);
            reqIndeferido.DataDevolucao = DateTime.Now;
            reqIndeferido.IdUsuarioPortal = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
            Singleton<FmRequerimentoProcessoBLL>.Instance.Update(reqIndeferido);
        }

        void AtualizarStatusProcesso(GnProcessoCDL proc)
        {
            IList<GnDocProcessoCDL> docPendente =
                    Singleton<GnDocProcessoBLL>.Instance.GetDocumentacaoPendente(proc.Id) ??
                    new List<GnDocProcessoCDL>();

            bool existeTaxaEmAberto = Singleton<LancamentoBLL>.Instance.ExisteLancamentoSituacaoMotivoPorProcesso(proc.Id, 1, 1);

            TipoOcorrenciaProcesso status = docPendente.Any() ?
                TipoOcorrenciaProcesso.AguardCompleUsuario : existeTaxaEmAberto ?
                TipoOcorrenciaProcesso.AguardandoPgto : TipoOcorrenciaProcesso.AguardSetorProtocolo;

            FmRequerimentoProcessoCDL requerimento =
                    Singleton<FmRequerimentoProcessoBLL>.Instance.RetornarRequerimentoIndeferidoPendente(IdGnProcesso);

            GnProcessoSetorCDL procSetor = Singleton<GnProcessoSetorBLL>.Instance.
                GetProcSetorByAnaliseProcesso(requerimento.IdAnaliseProcesso.Value);

            procSetor.StatusProcesso = status.Equals(TipoOcorrenciaProcesso.AguardandoPgto) ?
                Singleton<SwFiscStatusFiscalizacaoBLL>.Instance.SelectByKey((int)TipoOcorrenciaProcesso.AguardCompleUsuario) :
                Singleton<SwFiscStatusFiscalizacaoBLL>.Instance.SelectByKey((int)status);
            Singleton<GnProcessoSetorBLL>.Instance.Update(procSetor);

            proc.StatusProcesso = Singleton<SwFiscStatusFiscalizacaoBLL>.Instance.SelectByKey((int)status);
            Singleton<GnProcessoBLL>.Instance.Update(proc);
        }

        protected void btnSemConsema_Click(object sender, EventArgs e)
        {

        }
    }
}