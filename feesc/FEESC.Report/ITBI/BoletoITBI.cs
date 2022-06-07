using DevExpress.XtraReports.UI;
using FEESC.Framework;
using FEESC.Model.BLL.ITBI;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.ITBI;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu.Boleto;
using System;
using System.Collections;
using System.Collections.Generic;

namespace FEESC.Report.ITBI
{
    public partial class BoletoITBI : DevExpress.XtraReports.UI.XtraReport
    {

        public const string VALORFORMATADO = "#,0.00";
        public IList<ParcelaCDL> listaParcela;
        string CadastrosParcelamento;
        public byte[] LogoBanco { get; set; }

        private ParansBancoFichaCompCDL _paransBanco;

        public ParansBancoFichaCompCDL ParansBanco
        {
            get
            {
                if (_paransBanco == null)
                {
                    _paransBanco = ObterParansBanco();
                }
                return _paransBanco;
            }
            set { _paransBanco = value; }
        }


        ViItbiCDL ObjItbi;
        LancamentoCDL lancamentoBoleto;
        DocArrecadacaoCDL docArrecadacaoBoleto;
        private Boolean ehRenovar;
        private int cont;
        private XRSubreport subBoleto;
        private ViParcRefisAbertoPessoaCDL parcelamentoBoleto;
        Boolean ehLote;

        public BoletoITBI(ViItbiCDL itbi, LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao,
            byte[] imagem, Boolean ehRenovar, int cont, XRSubreport boleto, Boolean ehLote)
        {
            // TODO: Complete member initialization
            ObjItbi = itbi;
            lancamentoBoleto = lancamento;
            this.docArrecadacaoBoleto = docArrecadacao;
            LogoBanco = imagem;
            this.ehRenovar = ehRenovar;
            this.cont = cont;
            this.subBoleto = boleto;
            this.ehLote = ehLote;
            InitializeComponent();
        }

        public BoletoITBI()
        {
            // TODO: Complete member initialization
        }



        private void BoletoITBI_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrNumeroProcesso.Text = "Número de Processo \n" + ObjItbi.Id.ToString();

            // Preenchendo os campos do relatório pai
            xrZonaText.Text = ObjItbi.Zona;
            xrInscCadastralText.Text = ObjItbi.InscCadastral;
            xrLogradouroText.Text = ObjItbi.Logradouro;
            xrNroCadastroText.Text = ObjItbi.NumeroCadastro;
            xrComplementoText.Text = ObjItbi.Complemento;
            xrBairroText.Text = ObjItbi.Bairro;
            xrLoteamentoText.Text = ObjItbi.Loteamento;
            xrTituloAquisitivo.Text = ObjItbi.TituloAquisitivo;

            CarneCDL carne = Singleton<CarneBLL>.Instance.SelectByKey(ObjItbi.IdCarne);

            string nat = Singleton<ViItbiBLL>.Instance.RetornaNaturezaTransmissao(ObjItbi.Id);
            double aliquota = Singleton<ViItbiBLL>.Instance.RetornaPercentualAliquota(ObjItbi.Id);

            xrNatTransmissaoText.Text = nat;
            xrAliquotaText.Text = aliquota.ToString() + "%";

            xrValorDeclaradoText.Text = "R$" + (ViItbiBLL.ToReal(ObjItbi.ValorDeclarado, carne.DataGeracao)).ToString(VALORFORMATADO);
            xrValorFinanciadoText.Text = "R$" + (ViItbiBLL.ToReal(ObjItbi.ValorFinanciado, carne.DataGeracao)).ToString(VALORFORMATADO);
            xrTotalText.Text = "R$" + (ViItbiBLL.ToReal(ObjItbi.ValorTotal, carne.DataGeracao)).ToString(VALORFORMATADO);
            xrImpostoText.Text = "R$" + (ViItbiBLL.ToReal(ObjItbi.ValorImposto, carne.DataGeracao)).ToString(VALORFORMATADO);
            xrCadIncraText.Text = ObjItbi.CadastroIncra;
            listaParcela = Singleton<ParcelaBLL>.Instance.RetornaParcelasPorCarne(ObjItbi.IdCarne);
            xrQtdParcelasText.Text = listaParcela.Count.ToString();
            xrModalidadeText.Text = "CARNE";
            xrLegislacaoText.Text = "LC 632/2007";
            xrObservacoesText.Text = ObjItbi.ObsPrefeitura;


        }

        public XRSubreport PreencheDetail(XRSubreport sub)
        {
            return sub;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ehRenovar)
            {
                IList<ITBIAdquirenteCDL> adquirente = Singleton<ITBIAdquirenteBLL>.Instance.GetPessoaPropeietariosITBI(ObjItbi.Id.ToString());
                BoletoITBIAdquirente bAdquirente = new BoletoITBIAdquirente();
                bAdquirente.CarregarDadosAdquirente(adquirente);
                xrSbAdquientes.ReportSource = bAdquirente;

                IList<ITBITransmitenteCDL> transmitente = Singleton<ITBITransmitenteBLL>.Instance.RetornaTransmitentesITBI(ObjItbi.Id.ToString());
                BoletoITBITransmitente btransmitente = new BoletoITBITransmitente();
                btransmitente.CarregarDadosTrasmitente(transmitente);
                xrSbTransmitente.ReportSource = btransmitente;

                IList<ViItbiUnidadeCDL> unidade = Singleton<ViItbiUnidadesBLL>.Instance.RetornaUnidadesITBI(ObjItbi.IdImovel.ToString());
                DadosUnidade bunidade = new DadosUnidade();
                bunidade.CarregarDadosUnidade(unidade);
                xrSbUnidade.ReportSource = bunidade;

                BoletoITBI boletoEnvia = new BoletoITBI();
                XRSubreport xrBoleto = new XRSubreport();
                int i = 0;
                xrSbBoleto1.ReportSource = ObterNovoBoletoFEESC(docArrecadacaoBoleto).GetXtraReport();
                xrSbBoleto1.LeftF = 30;

                if (i == 0)
                {
                    // boletoEnvia.PreencheDetail(xrBoleto);
                    // Não faça nada

                }
                else
                {
                    xrSbBoleto1.Controls.Add(xrBoleto);
                }
                i++;

            }
            else
            {
                if (cont == 0)
                {
                    IList<ITBIAdquirenteCDL> adquirente = Singleton<ITBIAdquirenteBLL>.Instance.GetPessoaPropeietariosITBI(ObjItbi.Id.ToString());
                    BoletoITBIAdquirente bAdquirente = new BoletoITBIAdquirente();
                    bAdquirente.CarregarDadosAdquirente(adquirente);
                    xrSbAdquientes.ReportSource = bAdquirente;

                    IList<ITBITransmitenteCDL> transmitente = Singleton<ITBITransmitenteBLL>.Instance.RetornaTransmitentesITBI(ObjItbi.Id.ToString());
                    BoletoITBITransmitente btransmitente = new BoletoITBITransmitente();
                    btransmitente.CarregarDadosTrasmitente(transmitente);
                    xrSbTransmitente.ReportSource = btransmitente;

                    IList<ViItbiUnidadeCDL> unidade = Singleton<ViItbiUnidadesBLL>.Instance.RetornaUnidadesITBI(ObjItbi.IdImovel.ToString());
                    DadosUnidade bunidade = new DadosUnidade();
                    bunidade.CarregarDadosUnidade(unidade);
                    xrSbUnidade.ReportSource = bunidade;
                    xrSbBoleto1.ReportSource = ObterNovoBoletoFEESC(docArrecadacaoBoleto).GetXtraReport();

                } // Faz apenas uma vez os dados acima, e o boleto todas que precisar.


                /*  BoletoNovo boleto;
                  boleto = new BoletoNovo();
                  boleto.GeraBoleto(lancamentoBoleto.Tributo, lancamentoBoleto, docArrecadacaoBoleto, false, 1);

                  boleto.InseriImagem(LogoBanco);

                  //boleto.Imagem = LogoBanco;
                  xrSbBoleto1.ReportSource = boleto; */
            }

        }
        private IBoletoFEESC ObterNovoBoletoFEESC(DocArrecadacaoCDL doc)
        {
            IBoletoFEESC boleto;
            if (ParansBanco.Banco.Codigo == "237")//Bradesco
            {
                boleto = new Boleto2016();
            }
            else
            {
                boleto = new BoletoNovo();
            }
            boleto.CadastrosParcelamento = CadastrosParcelamento;
            boleto.InformacoesParcelamento = parcelamentoBoleto;
            boleto.Imagem = LogoBanco;
            boleto.GerarBoleto(ParansBanco, lancamentoBoleto, doc, parcelamentoBoleto != null, 1);
            boleto.InserirImagem(LogoBanco);
            return boleto;
        }
        private ParansBancoFichaCompCDL ObterParansBanco()
        {
            if (lancamentoBoleto.Tributo == null)
            {
                return null;
            }
            return Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamentoBoleto.Tributo, DateTime.Now.Year);
        }
    }
}
