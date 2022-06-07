using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.DadosRequerente;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Endereco;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.DadosRequerenteContador;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Imovel;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Regin;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Visa;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Seplan;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Faema;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.SIM;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade;
using FEESC.Model.CDL.Cartografia;
using FEESC.Report.Utils;
using FEESC.Model.BLL.ERP;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade
{
    public partial class Principal : DevExpress.XtraReports.UI.XtraReport
    {

        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public delegate string delMensagemTaxaConsulta();
        private delMensagemTaxaConsulta _metodoMensagemTaxaConsulta;
        public delMensagemTaxaConsulta MetodoMensagemTaxaConsulta
        {
            get { return _metodoMensagemTaxaConsulta; }
            set { _metodoMensagemTaxaConsulta = value; }
        }


        public Principal()
        {
            InitializeComponent();
        }

        public void GeraRelatorio()
        {
            try
            {
                ImprimeRelatorioInformativo();
                _metodoMensagemTaxaConsulta = retornaMensagemTaxaComBaseAdequacaoDaConsulta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao gerar o relatório: " + ex.Message);
            }
        }

        private void ImprimeRelatorioInformativo()
        {

            //Cabeçalho
            lblNumeroConsulta.Text = _consultaViabilidade.NumeroConsulta;
            lblDataConsulta.Text = _consultaViabilidade.DataConsulta.ToString();
            lblTipoConsulta.Text = _consultaViabilidade.Finalizada ? "Oficial" : "Informativa";
            lblTipoConsulta.ForeColor = Color.Red;
            lblHash.Text = _consultaViabilidade.Hash;
            lblGeradoEm.Text = DateTime.Now.ToString();

        }

        /*
        private void ImprimeRegin(CartografiaUtils.TipoConsulta tipoConsulta)
        {
            subRequerente dadosRequerente = new subRequerente();
            dadosRequerente.ConsultaViabilidade = _consultaViabilidade;
            dadosRequerente.CarregarDados();
            srDadosRequerente.ReportSource = dadosRequerente;

            subContador dadosContador = new subContador();
            dadosContador.ConsultaViabilidade = _consultaViabilidade;
            dadosContador.CarregarDados();
            srDadosContador.ReportSource = dadosContador;

            subRegin regin = new subRegin();
            regin.ConsultaViabilidade = _consultaViabilidade;
            regin.CarregarDados();
            srRegin.ReportSource = regin;
        }*/


        private bool ExibirFaema()
        {
            if (_consultaViabilidade.AtividadesFaema != null)
                if (_consultaViabilidade.AtividadesFaema.Count > 0)
                {
                    return true;
                }
                else
                    return false;
            else
                return false;
        }

        private bool ExibirVisa()
        {
            if (_consultaViabilidade.AtividadesVisa != null)
                if (_consultaViabilidade.AtividadesVisa.Count > 0)
                {
                    bool nenhumAtoSeAplica = false;
                    foreach (var v in _consultaViabilidade.AtividadesVisa)
                    {
                        if ((v.Ato == null) && (v.NenhumAtoSeAplica))
                            nenhumAtoSeAplica = true;
                    }
                    if (nenhumAtoSeAplica)
                        return false;
                    else
                        return true;
                }
                else
                    return false;
            else
                return false;
        }

        private bool ExibirSim()
        {
            if (_consultaViabilidade.AtividadesSim != null)
                if (_consultaViabilidade.AtividadesSim.Count > 0)
                    return true;
                else
                    return false;
            else
                return false;
        }

        private void srVisa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ExibirVisa())
            {
                subVisa visa = new subVisa();
                visa.ConsultaViabilidade = _consultaViabilidade;
                visa.CarregarDados();
                srVisa.ReportSource = visa;
                e.Cancel = false;
                //pbVisa.Visible = true;
            }
            else
            {
                e.Cancel = true;
                //pbVisa.Visible = false;
            }
        }

        private void srSim_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ExibirSim())
            {
                subSIM sim = new subSIM();
                sim.ConsultaViabilidade = _consultaViabilidade;
                sim.CarregarDados();
                srSim.ReportSource = sim;
                e.Cancel = false;
                //pbSim.Visible = true;
            }
            else
            {
                e.Cancel = true;
                //pbSim.Visible = false;
            }
        }

        private void srFaema_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ExibirFaema())
            {
                subFaema faema = new subFaema();
                faema.ConsultaViabilidade = _consultaViabilidade;
                faema.CarregaDados();
                srFaema.ReportSource = faema;
                e.Cancel = false;
                pbFaema.Visible = true;
            }
            else
            {
                e.Cancel = true;
                pbFaema.Visible = false;
            }
        }

        private void xrSubInterferencia_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            subGeologia geologia = new subGeologia();
            if (_consultaViabilidade.ZonasInterferencia != null)
                if (_consultaViabilidade.ZonasInterferencia.Count > 0)
                {
                    xrSubInterferencia.Visible = true;
                    geologia.ConsultaViabilidade = _consultaViabilidade;
                    geologia.CarregaDados();
                    xrSubInterferencia.ReportSource = geologia;
                }
                else
                    xrSubInterferencia.Visible = false;
            else
                xrSubInterferencia.Visible = false;
        }

        private void lbGeralSituacao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ConsultaViabilidade.Situacao != null)
            {
                lbGeralSituacao.Text = ConsultaViabilidade.Situacao.Descricao;
            }

        }

        private void txtpagtoTaxa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            txtpagtoTaxa.Text = _metodoMensagemTaxaConsulta.Invoke();
        }

        private void txtProtocolo_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ConsultaViabilidade.Finalizada)
            {
                if (ConsultaViabilidade.Lancamento != null)
                {
                    try
                    {
                        txtProtocolo.Text = ProcessoErpBLL.retornaNumeroProtocolo(ConsultaViabilidade.Lancamento.Processo.Id);
                    }
                    catch { }
                }
                else
                {
                    if (ConsultaViabilidade.IdProcesso.HasValue)
                    {
                        txtProtocolo.Text = ProcessoErpBLL.retornaNumeroProtocolo(ConsultaViabilidade.IdProcesso.Value);
                    }
                    else
                        txtProtocolo.Text = "Não se aplica.";

                }

            }
            else
                txtProtocolo.Text = "Não se aplica.";
        }

        private void srEndereco_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            subEndereco endereco = new subEndereco();
            endereco.ConsultaViabilidade = _consultaViabilidade;
            endereco.CarregarDadosConsultaInformativa();
            srEndereco.ReportSource = endereco;
        }

        private void srDadosRequerente_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_consultaViabilidade.Sefaz.IdRequerente > 0)
            {
                e.Cancel = false;
                subRequerente dadosRequerente = new subRequerente();
                dadosRequerente.ConsultaViabilidade = _consultaViabilidade;
                dadosRequerente.CarregarDados();
                srDadosRequerente.ReportSource = dadosRequerente;
            }
            else
                e.Cancel = true;
        }

        private void srDadosContador_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_consultaViabilidade.Sefaz.IdSolicitante > 0)
            {
                e.Cancel = false;
                subContador dadosContador = new subContador();
                dadosContador.ConsultaViabilidade = _consultaViabilidade;
                dadosContador.CarregarDados();
                srDadosContador.ReportSource = dadosContador;
            }
            else
                e.Cancel = true;
        }

        private void srDadosImovel_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            subImovel imovel = new subImovel();
            imovel.ConsultaViabilidade = _consultaViabilidade;
            imovel.CarregarDados();
            srDadosImovel.ReportSource = imovel;
        }

        private void srFazendaSEFAZ_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz.subSefaz sefaz = new FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz.subSefaz();
            sefaz.ConsultaViabilidade = _consultaViabilidade;
            sefaz.CarregarDados();
            srFazendaSEFAZ.ReportSource = sefaz;
        }

        private void srSeplan_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //Seplan
            subSeplan seplan = new subSeplan();
            seplan.ConsultaViabilidade = _consultaViabilidade;
            seplan.CarregarDados();
            srSeplan.ReportSource = seplan;

            subObservacoesGerais observacoes = new subObservacoesGerais();
            observacoes.CarregaDados();
            srObservacoesGerais.ReportSource = observacoes;
        }

        private void srConclusao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                subConclusao conclusao = new subConclusao();
                conclusao.ConsultaViabilidade = _consultaViabilidade;
                conclusao.CarregarDados();
                srConclusao.ReportSource = conclusao;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void txtAtoConsulta_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ConsultaViabilidade.ObjetivoConsulta != null)
            {
                txtAtoConsulta.Text = ConsultaViabilidade.ObjetivoConsulta.Descricao;
            }
            else
                txtAtoConsulta.Text = "Não especificado";
        }

        #region Métodos para implementação do fluxo (delegates)

        private string retornaMensagemTaxaComBaseLancamento()
        {
            if (ConsultaViabilidade.Finalizada)
            {
                if (ConsultaViabilidade.Lancamento != null)
                {
                    return ConsultaViabilidade.Lancamento.LancamentoSituacao.Descricao + "/" + ConsultaViabilidade.Lancamento.LancamentoSituacaoMotivo.Descricao;
                }
                else
                {
                    if (ConsultaViabilidade.Sefaz.TipoEmpresa.Id == CartografiaConstantes.TipoEmpresaMei)
                        return "Consultas para Microempreendedor Individual (MEI) dispensa pagamento de taxa.";
                    else
                        return "Consulta especulativa";
                }
            }
            else
                return "Não se aplica.";
        }

        private string retornaMensagemTaxaComBaseAdequacaoDaConsulta()
        {
            if (ConsultaViabilidade.Finalizada)
            {
                if (ConsultaViabilidade.Lancamento != null)
                    return ConsultaViabilidade.Lancamento.LancamentoSituacao.Descricao + "/" + ConsultaViabilidade.Lancamento.LancamentoSituacaoMotivo.Descricao;
                else
                {
                    if ((ConsultaViabilidade.Sefaz.TipoEmpresa.Id == CartografiaConstantes.TipoEmpresaMei) && (ConsultaViabilidade.ObjetivoConsulta.Id == (int)CartografiaConstantes.EnumObjetivoConsulta.InscricaoInicial))
                        return "Consultas para Microempreendedor Individual (MEI) dispensa pagamento de taxa.";
                    else
                    {
                        if (ConsultaViabilidade.Situacao.Id == (int)CartografiaConstantes.SituacaoConsulta.Inadequada)
                            return "Não foi gerada taxa devido a avaliação resultar em INADEQUADA";
                        else
                            return "Taxa não gerada. Aguardando análise das secretarias responsáveis";
                    }
                }
            }
            else
                return "Não se aplica.";
        }
        #endregion

        private void txtNaturezaConsulta_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ConsultaViabilidade.Sefaz.TipoEmpresa != null)
            {
                txtNaturezaConsulta.Text = ConsultaViabilidade.Sefaz.TipoEmpresa.Descricao;
            }
            else
                txtNaturezaConsulta.Text = "Não especificado";
        }
    }
}
