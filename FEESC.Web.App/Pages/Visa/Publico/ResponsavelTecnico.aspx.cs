using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;
using FEESC.Framework.Web.Report;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using CodigoDeBarras;
using System.Text;
using Coolite.Ext.Web;
using FEESC.Model.BLL.Erp;

namespace FEESC.Web.App.Pages.Visa.Peticoes
{
    public partial class ResponsavelTecnico : System.Web.UI.Page
    {

        #region variáveis de sessão
        public bool EhPessoaFisica
        {
            get { return (bool)Session["ehPessoaFisica"]; }
            set { Session["ehPessoaFisica"] = value; }
        }

        public AlvaraSanitarioCDL UltimoAlvara
        {
            get { return (AlvaraSanitarioCDL)Session["uAlvara"]; }
            set { Session["uAlvara"] = value; }
        }

        public ResponsavelTecnicoCDL PessoaPFTecnico
        {
            get { return (ResponsavelTecnicoCDL)Session["sPessoaPF"]; }
            set { Session["sPessoaPF"] = value; }
        }

        //Boleto para impressão
        public string HTMLBoletoSession
        {
            get { return (string)Session["boleto"]; }
            set { Session["boleto"] = value; }
        }

        #endregion

        #region Métodos da página
        protected void Page_Load(object sender, EventArgs e)
        {
            /*if (Session["USUARIO_PRACA"] == null)
            {
                Master.MostrarErro("Usuário não autorizado");
                MultiViewRespTecnico.ActiveViewIndex = -1;
            }*/
            if (!IsPostBack)
            {
                btnAnterior.Visible = false;
                if (Session["Manutencao"] == "S")
                    btnAnterior.Visible = true;

                NumberFieldERP.Text = "";
                NumberFieldCPF.Text = "";
                NumberFieldERP.Enabled = true;
                NumberFieldCPF.Enabled = true;
                BtValidaPf.Enabled = true;

                if ((Session["Contador"] != null) && (Session["EmpresaLogada"] != null) || (Session["EmpresaLogada"] != null))
                {
                    NumberFieldERP.Text = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id).ToString(); ;
                    NumberFieldERP.Enabled = false;
                    NumberFieldCPF.Enabled = false;
                    BtValidaPf.Enabled = false;
                    BuscaResponsavelTecnico();
                }
            }
        }
        #endregion

        #region Valida login

        protected void btValidaDadosEntrada_Click(object sender, EventArgs e)
        {
            BuscaResponsavelTecnico();
        }

        public void BuscaResponsavelTecnico()
        {
            bool Valido = false;

            //Criação da mensagem para o usuário
            CooliteMsg msg = new CooliteMsg("Informe os campos necessários!", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
            msg.AdicionaBotao("Ok", TipoBotao.Ok);

            //Validando a pessoa Física
            if (String.IsNullOrEmpty(NumberFieldERP.Text))
            {   //Teste campos CPF e CNPJ
                if (!String.IsNullOrEmpty(NumberFieldCPF.Text))
                {
                    //Verifica se foi selecionado um valor do grid de alvarás
                    if (GridViewAlvarasPessoaFisica.SelectedRow != null)
                    {
                        GetUltimoAlvaraPF(Convert.ToInt32(GridViewAlvarasPessoaFisica.SelectedValue));
                        if (UltimoAlvara != null)
                            Valido = true;
                        //Valida a situação do alvará
                        /*if (Singleton<AlvaraSanitarioBLL>.Instance.ValidaAlvaraParaBaixaRespTecnico(UltimoAlvara))
                            Valido = true;
                        else
                        {
                            msg.Mensagem = "Alvará baixado ou em andamento.";
                            msg.ShowMessage();
                        }*/
                        else
                        {
                            msg.Mensagem = "Não foi localizado o último alvará";
                            msg.ShowMessage();
                        }
                    }
                    else
                    {
                        msg.Mensagem = "Escolha o alvará no qual será realizado o processo de baixa.";
                        msg.ShowMessage();
                    }
                }
                else
                {
                    msg.ShowMessage();
                }
                // Valida a pessoa Jurídica
            }
            else
            {
                Valido = true;
                EhPessoaFisica = false;
                UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(Singleton<PessoaLogada>.Instance.GetPessoaLogada());
                //if (ValidaInscricaoERP(NumberFieldERP.Text))
                //{
                //    if (UltimoAlvara != null)
                //        Valido = true;
                //    else
                //    {
                //        msg.Mensagem = "Não foi localizado o último alvará";
                //        msg.ShowMessage();
                //    }
                //}
                //else
                //{
                //    msg.Mensagem = "Inscrição inválida";
                //    msg.ShowMessage();
                //}
            }
            if (Valido)
                MultiViewRespTecnico.ActiveViewIndex = 1;
        }

        /// <summary>
        /// Valida uma pessoa jurídica
        /// </summary>
        /// <param name="pInscricao"></param>
        /// <returns></returns>
        private bool ValidaInscricaoERP(string pInscricao)
        {
            ViPessoaTodasCDL pessoa;
            EhPessoaFisica = false;

            //Valida o parâmetro
            try
            {
                int valida = int.Parse(pInscricao);
            }
            catch
            {
                return false;
            }
            bool retorno = Singleton<ViPessoaTodasBLL>.Instance.ValidaPessoa(int.Parse(pInscricao), "f4m1l14", out pessoa);
            if (pessoa != null)
            {
                UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvara(pessoa);
            }
            return retorno;
        }

        /// <summary>
        /// Valida pessoa física
        /// </summary>
        /// <param name="pCNPJ"></param>
        /// <param name="pCPF"></param>
        /// <returns></returns>
        private void ValidaPessoaFisica(string pCPF)
        {
            //Identifica que é pessoa física
            EhPessoaFisica = true;
            IList<AlvaraSanitarioCDL> AlvarasDoResponsavel = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvarasDoTecnico(pCPF);

            //listas os alvarás validos do responsável
            GridViewAlvarasPessoaFisica.DataSource = AlvarasDoResponsavel;
            GridViewAlvarasPessoaFisica.DataBind();

            //Configura o responsável técnico pesquisado
            PessoaPFTecnico = Singleton<ResponsavelTecnicoBLL>.Instance.GetTecnicoByCPF(pCPF);
        }

        private bool GetUltimoAlvaraPF(int idAlvara)
        {
            UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlvara);
            if (UltimoAlvara != null)
                return true;
            return false;
        }

        #endregion

        #region Baixa do responsável técnico

        protected void ViewResponsavelTecnico_Activate(object sender, EventArgs e)
        {
        List<ResponsavelTecnicoCDL> ListaTecnicos = new List<ResponsavelTecnicoCDL>();
            IList<ResponsavelTecnicoCDL> ListaTecnicosAlvara = new List<ResponsavelTecnicoCDL>();
            if (EhPessoaFisica)
            {
                ListaTecnicosAlvara = PesquisaTecnicoPF(UltimoAlvara, PessoaPFTecnico);
            }
            else
                ListaTecnicosAlvara = UltimoAlvara.Tecnicos;

            if (ListaTecnicosAlvara.Count > 0)
            {
                foreach (ResponsavelTecnicoCDL tecnico in ListaTecnicosAlvara)
                {
                    bool RespSemBaixa = Singleton<AlvaraSanitarioBLL>.Instance.ProcessoBaixaRT(UltimoAlvara.Pessoa.Id, tecnico.Id);
                    if (!RespSemBaixa)
                        ListaTecnicos.Add(tecnico);
                }
            }

            IList<AlvaraSanitarioCDL> listaAlvaras =
                Singleton<AlvaraSanitarioBLL>.Instance.retornaAlvarasInclusaoBaixaRT(
                    Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id
                    );

            if (listaAlvaras != null)
            {
                foreach (var a in listaAlvaras)
                {
                    if (a.TipoProcesso.Id == 10)//inclusão RT
                    {
                        foreach (var t in a.Tecnicos)
                            if (!ListaTecnicos.Exists(x => x.Id == t.Id))
                                ListaTecnicos.Add(t);
                    }
                    else if (a.TipoProcesso.Id == 42) //baixa RT
                    {
                        foreach (var t in a.TecnicosBaixados)
                            if (ListaTecnicos.Exists(x => x.Id == t.Id))
                                ListaTecnicos.Remove(t);
                    }
                }
            }

            GridViewTecnicos.DataSource = ListaTecnicos;
            GridViewTecnicos.DataBind();
        }

        /// <summary>
        /// Retorna uma lista contendo somente o técnico PF.
        /// </summary>
        /// <param name="UltimoAlvara"></param>
        /// <param name="PessoaPF"></param>
        /// <returns></returns>
        private IList<ResponsavelTecnicoCDL> PesquisaTecnicoPF(AlvaraSanitarioCDL UltimoAlvara, ResponsavelTecnicoCDL PessoaPFTecnico)
        {
            IList<ResponsavelTecnicoCDL> responsavelRetorno = new List<ResponsavelTecnicoCDL>();
            foreach (ResponsavelTecnicoCDL resp in UltimoAlvara.Tecnicos)
            {
                if (resp.Id == PessoaPFTecnico.Id)
                {
                    responsavelRetorno.Add(resp);
                    break;
                }
            }
            return responsavelRetorno;
        }

        protected void btBaixaAlvara_Click(object sender, EventArgs e)
        {
            Singleton<ResponsavelTecnicoBLL>.Instance.CurrentSession.Clear();
            if (GridViewTecnicos.SelectedRow != null)
            {
                btBaixaAlvara.Visible = false;
                ResponsavelTecnicoCDL tecnico = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(GridViewTecnicos.SelectedValue);
                string msgRetorno = string.Empty;
                bool tecnicoBaixado = false;
                AlvaraSanitarioCDL AlvRetorno = new AlvaraSanitarioCDL();

                if (UltimoAlvara.TipoProcesso.Id == 125)
                {

                    tecnicoBaixado = Singleton<AlvaraSanitarioBLL>.Instance.AtualizaBaixaResposavelTecnicoAlvara(UltimoAlvara, tecnico, out msgRetorno, chkSolicitarUsoSaldo.Checked);
                }
                else
                    tecnicoBaixado = Singleton<AlvaraSanitarioBLL>.Instance.BaixaResposavelTecnicoAlvara(UltimoAlvara, tecnico, out msgRetorno, out AlvRetorno, chkSolicitarUsoSaldo.Checked);

                UltimoAlvara = AlvRetorno;

                CooliteMsg mensagem = new CooliteMsg(msgRetorno, "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("Ok", TipoBotao.Ok);
                if (tecnicoBaixado)
                {
                    mensagem.ShowMessage();
                    MultiViewRespTecnico.ActiveViewIndex = 2;
                }
                else
                {
                    mensagem.Mensagem = msgRetorno;
                    mensagem.ShowMessage();
                }
            }
            else
            {
                CooliteMsg errorMessage = new CooliteMsg("Selecione um responsável técnico para efeturar baixa.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO);
            }
        }

        protected void btRetornar_Click(object sender, EventArgs e)
        {
            MultiViewRespTecnico.ActiveViewIndex = 0;
        }

        #endregion

        #region Impressão do Carne

        private void CriaRelatorio(AlvaraSanitarioCDL UltimoAlvara)
        {
            ResponseReport Relatorio = CriaRelatorio("~/Reports/InfoProcesso.rdlc");
            ReportParameter[] RptParameters = SetParameters();
            SetDataSouce(UltimoAlvara, Relatorio);
            Relatorio.Render(ResponseReport.ReportFormat.PDF, RptParameters);
        }

        /*      private void SetDataSouce(AlvaraSanitarioCDL UltimoAlvara, ResponseReport Relatorio)
              {
                  Relatorio.Report.DataSources.Clear();
                  ReportDataSource dsAlvara = new ReportDataSource();
                  ReportDataSource dsImovelunidade = new ReportDataSource();
                  ReportDataSource dsAtosAlvara = new ReportDataSource();
                  ReportDataSource dsDocumentos = new ReportDataSource();
                  ReportDataSource dsRespTecnico = new ReportDataSource();

                  List<AlvaraSanitarioCDL> alvara = new List<AlvaraSanitarioCDL>();
                  List<ViImovelUnidadeCDL> imovelUnidade = new List<ViImovelUnidadeCDL>();
                  List<AtoCDL> atoAlvara = new List<AtoCDL>();
                  List<DocumentoCDL> documentos = new List<DocumentoCDL>();

                  IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(UltimoAlvara.TipoProcesso.Documentos, UltimoAlvara.Atos);
                  alvara.Add(UltimoAlvara);
                  dsRespTecnico.Name = "ResponsavelTecnicoCDL";
                  //Se for baixa, mostra no relatório o responsável baixado
                  if (UltimoAlvara.TipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_baixa)
                  {
                      dsRespTecnico.Value = alvara[0].TecnicosBaixados;
                  }
                  else
                      dsRespTecnico.Value = alvara[0].Tecnicos;
                  dsDocumentos.Name = "DocumentoCDL";
                  dsDocumentos.Value = docs;
                  dsImovelunidade.Name = "ViImovelUnidadeCDL";
                  List<ViImovelUnidadeCDL> list = new List<ViImovelUnidadeCDL>();
                  if (alvara[0].ImovelUnidade != null)
                      alvara[0].ImovelUnidade.Imovel.CpfCnpjProprietarioDireito = FEESC.Framework.Util.FormatacaoUtil.FormataCpfCnpj(alvara[0].ImovelUnidade.Imovel.CpfCnpjProprietarioDireito);
                  else
                      alvara[0].ImovelUnidade = null;

                  list.Add(alvara[0].ImovelUnidade);
                  dsAtosAlvara.Name = "AtoCDL";
                  dsAtosAlvara.Value = alvara[0].Atos;
                  dsImovelunidade.Name = "ViImovelUnidadeCDL";
                  dsImovelunidade.Value = list;
                  dsAlvara.Name = "AlvaraSanitarioCDL";
                  dsAlvara.Value = alvara;

                  Relatorio.Report.DataSources.Add(dsAtosAlvara);
                  Relatorio.Report.DataSources.Add(dsAlvara);
                  Relatorio.Report.DataSources.Add(dsImovelunidade);
                  Relatorio.Report.DataSources.Add(dsDocumentos);
                  Relatorio.Report.DataSources.Add(dsRespTecnico);
              }*/

        private static void SetDataSouce(AlvaraSanitarioCDL UltimoAlvara, ResponseReport Relatorio)
        {
            Relatorio.Report.DataSources.Clear();
            ReportDataSource dsAlvara = new ReportDataSource();
            ReportDataSource dsImovelunidade = new ReportDataSource();
            ReportDataSource dsAtosAlvara = new ReportDataSource();
            ReportDataSource dsDocumentos = new ReportDataSource();
            ReportDataSource dsHistorico = new ReportDataSource();
            ReportDataSource dsRespTecnico = new ReportDataSource();

            List<AlvaraSanitarioCDL> alvara = new List<AlvaraSanitarioCDL>();
            List<ViImovelUnidadeCDL> imovelUnidade = new List<ViImovelUnidadeCDL>();
            List<AtoCDL> atoAlvara = new List<AtoCDL>();
            List<DocumentoCDL> documentos = new List<DocumentoCDL>();
            TipoProcessoCDL proc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(UltimoAlvara.TipoProcesso.Id);
            IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(proc.Documentos, UltimoAlvara.Atos);
            IList<HistoricoCDL> historico = Singleton<HistoricoBLL>.Instance.GetHistoricoProcesso(UltimoAlvara.Processo.Id);

            //IList<DocumentoCDL> docs = Singleton<DocumentoBLL>.Instance.GetDocumentos(UltimoAlvara.TipoProcesso.Documentos, UltimoAlvara.Atos);
            alvara.Add(UltimoAlvara);
            dsRespTecnico.Name = "ResponsavelTecnicoCDL";
            //Se for baixa, mostra no relatório o responsável baixado
            if (UltimoAlvara.TipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_baixa)
            {
                dsRespTecnico.Value = alvara[0].TecnicosBaixados;
            }
            else
                dsRespTecnico.Value = alvara[0].Tecnicos;
            dsDocumentos.Name = "DocumentoCDL";
            dsDocumentos.Value = docs;

            dsHistorico.Name = "HistoricoCDL";
            dsHistorico.Value = historico;

            dsImovelunidade.Name = "ViImovelUnidadeCDL";
            List<ViImovelUnidadeCDL> list = new List<ViImovelUnidadeCDL>();
            if (alvara[0].ImovelUnidade != null)
                alvara[0].ImovelUnidade.Imovel.CpfCnpjProprietarioDireito = FEESC.Framework.Util.FormatacaoUtil.FormataCpfCnpj(alvara[0].ImovelUnidade.Imovel.CpfCnpjProprietarioDireito);
            else
                alvara[0].ImovelUnidade = null;

            list.Add(alvara[0].ImovelUnidade);
            dsAtosAlvara.Name = "AtoCDL";
            dsAtosAlvara.Value = alvara[0].Atos;
            dsImovelunidade.Name = "ViImovelUnidadeCDL";
            dsImovelunidade.Value = list;
            dsAlvara.Name = "AlvaraSanitarioCDL";
            dsAlvara.Value = alvara;

            Relatorio.Report.DataSources.Add(dsAtosAlvara);
            Relatorio.Report.DataSources.Add(dsAlvara);
            Relatorio.Report.DataSources.Add(dsImovelunidade);
            Relatorio.Report.DataSources.Add(dsDocumentos);
            Relatorio.Report.DataSources.Add(dsHistorico);
            Relatorio.Report.DataSources.Add(dsRespTecnico);
        }

        private ResponseReport CriaRelatorio(string pRelatorio)
        {
            ResponseReport Relatorio = new ResponseReport(pRelatorio);
            return Relatorio;
        }

        private ReportParameter[] SetParameters()
        {
            ReportParameter[] RptParameters = new ReportParameter[1];
            //SisUsuarioCDL usuariologado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            RptParameters[0] = new ReportParameter("USUARIO_LOGADO", UltimoAlvara.Pessoa.Nome);
            return RptParameters;
        }

        public void CriaDocArrecadacao(AlvaraSanitarioCDL alvara)
        {
            LancamentoCDL lancamento = alvara.Lancamentos[0];
            DocArrecadacaoCDL docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
                lancamento,
                UltimoAlvara.Pessoa.Id,
                "EMISSAO DE BAIXA DE RESPONSÁVEL TÉCNICO", Singleton<PessoaLogada>.Instance.RetornaIdUsuarioSiatuPracaLogado(), DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO);

            if (docArrecadacao != null)
            {
                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);
                BoletoCDL boleto = Singleton<BoletoBLL>.Instance.AddBoleto(lancamento, docArrecadacao, paransBanco);
                StringBuilder boletoHTML = new StringBuilder();
                HTMLBoleto geraBoleto = new HTMLBoleto();
                geraBoleto.ImagesFolder = "\\..\\Images\\CodigoDeBarras";
                geraBoleto.MontaInicioArquivo(boletoHTML);
                geraBoleto.AddBoleto(boleto, boletoHTML);
                HTMLBoletoSession = boletoHTML.ToString();

                System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Boletos", "window.open('../../../Pages/Visa/Publico/ImpressaoBoleto.aspx');", true);
            }
        }

        #endregion

        #region Finalizar Baixa

        protected void btBoleto_Click(object sender, EventArgs e)
        {
            CriaDocArrecadacao(UltimoAlvara);
        }

        protected void btResumo_Click(object sender, EventArgs e)
        {
            CriaRelatorio(UltimoAlvara);
        }

        protected void BtFinalizar_Click(object sender, EventArgs e)
        {
            CooliteMsg mensage = new CooliteMsg("Importante: Recomendamos a impressão do boleto antes de finalizar o processo, caso contrário, ele só poderá ser impresso novamente através da tela de Taxas. Deseja realmente sair da tela de baixa?", "IMPORTANTE!", Coolite.Ext.Web.MessageBox.Button.YESNO, Coolite.Ext.Web.MessageBox.Icon.WARNING);
            mensage.AdicionaBotao("Sim", "SairDaBaixa()", TipoBotao.Yes);
            mensage.AdicionaBotao("Não", "NaoSair()", TipoBotao.No);
            mensage.ShowMessage();
        }

        [AjaxMethod]
        public void SairDaBaixa()
        {
            Session.Remove("ehPessoaFisica");
            Session.Remove("uAlvara");
            Session.Remove("boleto");
            MultiViewRespTecnico.ActiveViewIndex = 0;
        }

        [AjaxMethod]
        public void NaoSair()
        {
            return;
        }

        #endregion

        protected void BtValidaPf_Click1(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(NumberFieldCPF.Text))
                ValidaPessoaFisica(NumberFieldCPF.Text);
            else
            {
                CooliteMsg msg = new CooliteMsg("Informar o CPF.", "Aviso", MessageBox.Button.OK, MessageBox.Icon.INFO);
                msg.AdicionaBotao("Ok", TipoBotao.Ok);
                msg.ShowMessage();
            }
        }

        protected void GridViewAlvarasPessoaFisica_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                AlvaraSanitarioCDL alvara = (AlvaraSanitarioCDL)e.Row.DataItem;

                System.Web.UI.WebControls.Label lbNome = (System.Web.UI.WebControls.Label)e.Row.FindControl("lbNome");
                System.Web.UI.WebControls.Label lbLogradouro = (System.Web.UI.WebControls.Label)e.Row.FindControl("lbLog");
                System.Web.UI.WebControls.Label lbNumero = (System.Web.UI.WebControls.Label)e.Row.FindControl("lbNumero");

                lbNome.Text = alvara.Pessoa.Nome;
                lbLogradouro.Text = alvara.Pessoa.Logradouro;
                lbNumero.Text = alvara.Pessoa.Numero;
            }

        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            Session["Manutencao"] = "N";
            Response.Redirect("~/Pages/Visa/Peticoes/Alvara.aspx");
        }

        protected void GridViewTecnicos_SelectedIndexChanged(object sender, EventArgs e)
        {
            chkSolicitarUsoSaldo.Checked = false;

            ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (pessoa != null)
            {
                VsSaldoDevolucaoTaxaCDL saldo = Singleton<VsSaldoDevolucaoTaxaBLL>.Instance.retornaSaldoPorPessoa(pessoa.Id);
                if (saldo != null)
                {
                    if (saldo.Saldo > 0)
                        pnlSolicitacaoUsoSaldo.Visible = true;
                    else
                        pnlSolicitacaoUsoSaldo.Visible = false;
                }
                else
                    pnlSolicitacaoUsoSaldo.Visible = false;
            }
            else
                pnlSolicitacaoUsoSaldo.Visible = false;

            btBaixaAlvara.Visible = true;
        }
    }
}
