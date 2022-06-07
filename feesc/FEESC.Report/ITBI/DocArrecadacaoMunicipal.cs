using DevExpress.XtraReports.UI;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.ITBI;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.ITBI;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.ITBI.SubReportsDam;
using FEESC.Report.Siatu.Boleto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

namespace FEESC.Report.ITBI
{
    public partial class DocArrecadacaoMunicipal : DevExpress.XtraReports.UI.XtraReport
    {
        private string auditor = "";

        public DocArrecadacaoMunicipal(int idItbi, bool comBoleto, int idUsuarioLogado, byte[] logoBancoBoleto)
        {
            InitializeComponent();

            if (idItbi == 0)
                return;

            var auditorItbi = Singleton<AuditorItbiBLL>.Instance.RetornaAuditorAtivo();

            var funcionario = Singleton<FuncionarioBLL>.Instance.SelectByKey(auditorItbi.IdFuncionario);

            lblAuditor.Text += funcionario.Nome + " - Matrícula nº " + funcionario.Matricula;

            PreencherRelatorio(idItbi, comBoleto, idUsuarioLogado, logoBancoBoleto);
        }

        private void PreencherRelatorio(int idItbi, bool comBoleto, int idUsuarioLogado, byte[] logoBancoBoleto)
        {
            ViItbiCDL itbi = null;
            itbi = Singleton<ViItbiBLL>.Instance.SelectByKey(idItbi);

            if (itbi == null)
                throw new ApplicationException("Número do Processo Não Encontrado");

            lblNumProcPmb.Text += "\n" + itbi.ProcessoErp;
            lblNumDamItbi.Text += "\n" + itbi.Id.ToString();

            if (itbi.Zona.Equals("R"))
                cellZonaImovel.Text += " Rural";
            else
                cellZonaImovel.Text += " Urbana";

            DateTime aDataCorrecao;
            cellObservacoesImovel.Text += " " + itbi.ObsPrefeitura;
            lblDataEmissao.Text += DateTime.Now.ToString("dd/MM/yyyy");

            if (itbi.CadastroIncra != null)
                cellCadIncImovel.Text += " " + itbi.CadastroIncra.ToString();

            cellLogradouroImovel.Text += " " + itbi.Logradouro;

            if (!itbi.ApenasSobreTerreno.Equals("S"))
            {
                if (itbi.MostrarComplemento == 1)
                    cellComplementeImovel.Text += " " + itbi.Complemento;

                cellCadMunImovel.Text += " " + itbi.NumeroCadastro;
                cellLoteamentoImovel.Text += " " + itbi.Loteamento;
            }

            cellBairroImovel.Text += " " + itbi.Bairro;

            var valorFinanciado = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(itbi.ValorFinanciado, itbi.DataInclusao.Year);
            var valorDeclarado = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(itbi.ValorDeclarado, itbi.DataInclusao.Year);

            var valorTotal = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(itbi.ValorTotal, itbi.DataInclusao.Year);
            var valorImposto = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(itbi.ValorImposto, itbi.DataInclusao.Year);

            if (itbi.ValorFinanciado > 0)
            {
                cellValorFinanciadoFgts.Text += " " + valorFinanciado.ToString("C");
                cellValorFinanciadoFgtsItbi.Text += " " + (valorFinanciado * 0.01).ToString("C");
            }

            if (itbi.ValorDeclarado > 0)
            {
                double valorRecProprios = valorTotal - valorFinanciado;
                cellValorRecursosProprios.Text += " " + valorRecProprios.ToString("C");
                if (!itbi.CohabSc.Equals("S"))
                    cellValorRecPropriosItbi.Text += " " + (valorRecProprios * 0.02).ToString("C");
                else
                {
                    cellValorRecursosProprios.Text = " ";
                }
            }

            if (itbi.CohabSc.Equals("S"))
            {
                cellValorArt252.Text += " " + valorTotal.ToString("C");
                cellValorArt252Itbi.Text += " " + (valorTotal * 0.001).ToString("C");
            }

            cellValorTotalDadosOperacao.Text += " " + valorTotal.ToString("C");
            cellValorTotalDadOpItbi.Text += " " + valorImposto.ToString("C");

            var itbiPessoasAdquirentes = Singleton<ViItbiPessoaAdquirenteBLL>.Instance.RetornaItbiPessoasAdquirentesPorIdItbi(itbi.Id);

            subReportAdquirentes.ReportSource = new ItbiAdquirentes(itbiPessoasAdquirentes);

            var itbiPessoasTransmitentes = Singleton<ViItbiPessoaTransmitenteBLL>.Instance.RetornaItbiPessoasTransmitentesPorIdItbi(itbi.Id);

            subReportTransmitentes.ReportSource = new ItbiTransmitentes(itbiPessoasTransmitentes);

            if (itbi.IncideImposto.Equals("S") && comBoleto)
            {
                var dataServidor = Singleton<ItbiBLL>.Instance.RetornaDataServidor();
                aDataCorrecao = dataServidor;
                string data = null;
                data = dataServidor.ToString("dd/MM/yyyy");

                if (itbi.DataAvaliacao.Year < DateTime.Now.Year)
                    data = null;
                Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacao(Convert.ToDateTime(data), itbi.IdCarne, idUsuarioLogado, itbi.IdImovel, aDataCorrecao);

                IList<ParcelaCDL> parcelas = new List<ParcelaCDL>();
                //parcelas = Singleton<ViItbiLinhaEBLL>.Instance.RetornaItbiLinhaEPorIdItbi(itbi.Id);
                parcelas = Singleton<ParcelaBLL>.Instance.GetParcelasItbiCarne(itbi.Id);

                string vEnderecoEntrega1, vEnderecoEntrega2;

                vEnderecoEntrega1 = itbi.Logradouro;
                if (itbi.Numero != null)
                    vEnderecoEntrega1 = vEnderecoEntrega1 + ", " + itbi.Numero.ToString();

                if (itbi.Complemento != null && itbi.Complemento.Length > 0)
                    vEnderecoEntrega1 = vEnderecoEntrega1 + "/" + itbi.Complemento;

                vEnderecoEntrega1 = vEnderecoEntrega1 + " - " + itbi.Bairro;
                vEnderecoEntrega2 = " BLUMENAU";
                vEnderecoEntrega2 = vEnderecoEntrega2 + " SC";

                XtraReport subRepBoleto = new XtraReport();

                subRepBoleto.Bands.Add(new DetailBand());

                float location = 0;

                for (int i = 0; i < parcelas.Count; i++)
                {
                    XRSubreport sub = new XRSubreport();
                    var boleto = LoadBoleto(itbi, vEnderecoEntrega1, vEnderecoEntrega2, parcelas[i], logoBancoBoleto);

                    if (i == 0 && this.Pages.Count == 1)
                        boleto.EsconderLinhaDeCorte();

                    sub.ReportSource = boleto.GetXtraReport();
                    subRepBoleto.Report.Bands[BandKind.Detail].Controls.Add(sub);
                    sub.LocationF = new PointF() { Y = location, X = 16F };
                    location += sub.SizeF.Height + 10;
                }

                subReportBoleto.ReportSource = subRepBoleto;
            }
        }

        private IBoletoFEESC LoadBoleto(ViItbiCDL itbi, string pEnderecoEntrega1, string pEnderecoEntrega2, ParcelaCDL parcela, byte[] logoBancoBoleto)
        {
            var lancamento = Singleton<LancamentoBLL>.Instance.RetornaLancamentosPorItbi(itbi.Id);

            var docArrecadac = Singleton<DocArrecadacaoBLL>.Instance.RetornaDocArrecadacaoPorIdLancamentoIdParcela(lancamento.Id, parcela.Id);

            var tributo = Singleton<TributoBLL>.Instance.SelectByKey(22);

            var paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(tributo, DateTime.Now.Year);
            IBoletoFEESC boleto = new Boleto2016();
            if (paransBanco.Banco.Codigo == "237")//Bradesco
            {
                boleto = new Boleto2016();
            }
            else
            {
                boleto = new BoletoNovo();
            }
            boleto.InserirImagem(logoBancoBoleto);
            boleto.GerarBoleto(paransBanco, lancamento, docArrecadac, false, parcela.NroParcela);
            return boleto;
        }

        private void lblAuditor_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
            (sender as XRLabel).Visible = e.PageIndex == 0;
        }
    }
}