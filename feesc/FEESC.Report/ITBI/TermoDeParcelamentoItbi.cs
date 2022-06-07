using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.ITBI;
using FEESC.Model.CDL.ITBI;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Security;

namespace FEESC.Report.ITBI
{
    public partial class TermoDeParcelamentoItbi : DevExpress.XtraReports.UI.XtraReport
    {
        public int idUsuario = 0;

        public TermoDeParcelamentoItbi(int idItbi)
        {
            InitializeComponent();

            var mes = new CultureInfo("pt-BR").DateTimeFormat.GetMonthName(DateTime.Now.Month);

            lblData.Text = String.Format(lblData.Text, DateTime.Now.Day, mes, DateTime.Now.Year);

            PreencherInformacoesTermo(idItbi);

            PreencherParcelas(idItbi);
        }

        public TermoDeParcelamentoItbi(int idItbi, int pidUsuario)
        {
            InitializeComponent();

            var mes = new CultureInfo("pt-BR").DateTimeFormat.GetMonthName(DateTime.Now.Month);

            lblData.Text = String.Format(lblData.Text, DateTime.Now.Day, mes, DateTime.Now.Year);

            idUsuario = pidUsuario;

            PreencherInformacoesTermo(idItbi);

            PreencherParcelas(idItbi);
        }

        private void PreencherInformacoesTermo(int idItbi)
        {
            LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.GetLancamentoITBI(idItbi);
            int pRequerente = Singleton<ItbiBLL>.Instance.GetAdquirentePrincialItbi(idItbi);
            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(pRequerente);
            ViItbiCDL itbi = Singleton<ViItbiBLL>.Instance.SelectByKey(idItbi);
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectByKey(itbi.IdImovel);
            IList<ParcelaCDL> parc = Singleton<ParcelaBLL>.Instance.GetParcelasLanc(lanc.Id);

            int numero = Singleton<DaParcConfissaoBLL>.Instance.GetNumeroConfissaoItbi(parc[0].Carne.Id);
            int exercicio = Singleton<DaParcConfissaoBLL>.Instance.GetExercicioConfissaoItbi(parc[0].Carne.Id);        

            xrLabel4.Text = "TERMO DE PARCELAMENTO - ITBI - " + numero + "/" + exercicio;

            ViPessoaTodasCDL pessoa2 = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idUsuario);

            xrLabel16.Text = Singleton<FuncionarioBLL>.Instance.RetornaNomeMatricula(idUsuario); ;

            xrContrib.Text = pessoa.Nome;
            xrCpfCnpj.Text = pessoa.CpfCnpjFormatado;

            cellNome.Text = pessoa.Nome;
            cellNumProcesso.Text = idItbi.ToString();
            cellCpfCnpj.Text = pessoa.CpfCnpjFormatado;
            cellInscMunicipal.Text = imovel.NumeroCadastro.ToString();
            cellMatrRegImoveis.Text = imovel.MatriculaCartorio;

            cellValorItbi.Text = ViItbiBLL.ToReal(itbi.ValorImposto, lanc.DataEmissao).ToString("N2");
            cellValorVenal.Text = ViItbiBLL.ToReal(itbi.ValorTotal, lanc.DataEmissao).ToString("N2");
            //xrLabel4.Text += Singleton<ItbiBLL>.Instance.GetNextNumItbiConfissao(parc[0].Carne.Id);
        }

        private void PreencherParcelas(int idItbi)
        {
            LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.GetLancamentoITBI(idItbi);
            List<ParcelaCDL> parcelas = (List<ParcelaCDL>)Singleton<ParcelaBLL>.Instance.GetParcelasLanc(lanc.Id);

            foreach (var parcela in parcelas)
            {
                var linhaParcela = new XRTableRow();

                linhaParcela.Cells.Add(RetornaCellParaTabelaParcelas(parcela.NroParcela.ToString()));
                linhaParcela.Cells.Add(RetornaCellParaTabelaParcelas(parcela.ValorParcela.ToString("N2")));
                linhaParcela.Cells.Add(RetornaCellParaTabelaParcelas(parcela.DataVencimento.ToString("dd/MM/yyyy")));

                tableParcelas.Rows.Add(linhaParcela);
            }

            var posicaoTexto = tableParcelas.LocationF.Y + tableParcelas.SizeF.Height + 20;

            AjustarTextoLocalizadoDepoisDasParcelas(posicaoTexto);
        }

        private void AjustarTextoLocalizadoDepoisDasParcelas(float locationYUltimaParcela)
        {
            lblTexto1.LocationF = new PointF() { Y = locationYUltimaParcela + 20 };
            lblTexto2.LocationF = new PointF() { Y = locationYUltimaParcela + 43 };
        }

        private XRTableCell RetornaCellParaTabelaParcelas(string text)
        {
            var cell = new XRTableCell();
            cell.WidthF = 242.33F;
            cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            cell.Text = text;

            return cell;
        }
    }
}
