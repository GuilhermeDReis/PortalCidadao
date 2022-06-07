using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using System.Linq;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Report.Siatu.Boleto;
using FEESC.Report.Siatu.Renovar;
using System.Web;
using System.IO;

namespace FEESC.Report.Siatu.Boleto.GuiasAtualizadas
{
    public partial class GuiaRecolhimentoDA : DevExpress.XtraReports.UI.XtraReport
    {
        public class LancamentoModel
        {
            public int Id { get; set; }
            public string Situacao { get; set; }
            public double SaldoTotal { get; set; }
            public double SaldoPrincipal { get; set; }
            public string DescricaoValorDinamico { get; set; }
            public string ValorDinamico { get; set; }
            public int? IdPessoa { get; set; }
            public int? IdImovel { get; set; }
            public string Tributo { get; set; }
            public int IdTributo { get; set; }
            public int? IdMulta { get; set; }
            public int? IdItbi { get; set; }
            public string NomePessoa { get; set; }
            public string CpfCnpj { get; set; }
            public int IdSituacao { get; set; }
            public int IdMotivo { get; set; }
            public double ValorJuros { get; set; }
            public double ValorMulta { get; set; }
            public double ValorDesconto { get; set; }
            public int? CMC { get; set; }
            public int? NumeroCadastro { get; set; }
            public DateTime? DataAceite { get; set; }
            public double ValorPago { get; set; }
        }

        public IList<LancamentoModel> Lancamentos { get; set; }
        public int IdDocArrecadacao { get; set; }
        public string NomeColunaDinamica { get; set; }
        DocArrecadacaoCDL DocArrecadacao { get; set; }
        public double VlrCustasCartorio { get; set; }


        const string MOEDA = "###,###,###,###,##0.00";

        public GuiaRecolhimentoDA()
        {
            InitializeComponent();
        }

        public GuiaRecolhimentoDA(IList<LancamentoModel> lancamentos, int idDocArrecadacao, double vlrCustasCartorio)
        {
            InitializeComponent();
            Lancamentos = lancamentos;
            IdDocArrecadacao = idDocArrecadacao;
            DocArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacao);
            VlrCustasCartorio = vlrCustasCartorio;
        }

        private void GuiaRecolhimentoDA_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Lancamentos == null && DocArrecadacao == null)
            {
                e.Cancel = true; //cancela a montagem do relatório
                throw new NullReferenceException("Parâmetros não informados ou nulos. (Lancamentos, DocArrecadao");
            }

            try
            {
                PreencherDadosContribuinte();
                PreencherDadosValores();
                PreencherBoleto();
            }
            catch (Exception ex)
            {
                e.Cancel = true;
                throw new Exception(ex.Message);
            }

        }

        void PreencherBoleto()
        {

            var paransBanco =
               Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(
                               Singleton<TributoBLL>.Instance.SelectByKey(Lancamentos.First().IdTributo),
                               DateTime.Now.Year);
            BoletoRenovar boleto = new BoletoRenovar();
            boleto.InformacoesParcelamento = null;

            string s = HttpContext.Current.Server.MapPath("~\\Images\\" + paransBanco.Banco.Sigla + ".jpg");

            System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
            BinaryReader sr = new BinaryReader(fs);
            byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

            boleto.Imagem = logo;

            LancamentoCDL lancReferencia = Singleton<LancamentoBLL>.Instance.SelectByKey(Lancamentos.First().Id);
            boleto.GerarBoleto(paransBanco, lancReferencia, DocArrecadacao, false, null);
            srBoleto.ReportSource = boleto.GetXtraReport();
        }

        void PreencherDadosContribuinte()
        {
            LancamentoModel lancReferencia = Lancamentos.First();
            int idPessoa;
            ViImovelCDL imovel = null;
            if (lancReferencia.IdImovel.HasValue)
            {
                imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(lancReferencia.IdImovel.ToString());

                PessoaCDL pessoaLancImov = Singleton<PessoaBLL>.Instance.SelectByKey(imovel.IdPessoaProprietDireito);
                if ((imovel.IdPessoaProprietFato > 0) && (pessoaLancImov.CpfCnpj == null))
                    pessoaLancImov = Singleton<PessoaBLL>.Instance.SelectByKey(imovel.IdPessoaProprietFato);

                idPessoa = pessoaLancImov.Id;
            }
            else
            {
                idPessoa = lancReferencia.IdPessoa.Value;
            }
            PessoaCDL pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(idPessoa);
            if (pessoa == null)
            {
                throw new Exception("Pessoa não encontrada com o código: " + idPessoa);
            }
            string cpfCnpjFormatado = "";
            if (pessoa.CpfCnpj != null)
            {
                cpfCnpjFormatado = pessoa.CpfCnpj;

                if (pessoa.CpfCnpj.Trim().Length.Equals(11))
                {
                    cpfCnpjFormatado = string.Format("CPF: {0:0##\\.###\\.###-##}", long.Parse(pessoa.CpfCnpj.Trim()));
                }
                else if (pessoa.CpfCnpj.Trim().Length.Equals(14))
                {
                    cpfCnpjFormatado = string.Format("CNPJ: {0:0#\\.###\\.###/####-##}", long.Parse(pessoa.CpfCnpj.Trim()));
                }
            }

            lblCadastroCbnt.Text = lblCadastro.Text = imovel != null ? imovel.NumeroCadastro.ToString() : lancReferencia.CMC.ToString();
            lblNomeCbnt.Text = lblNome.Text = pessoa.Nome + " - " + cpfCnpjFormatado;

            EnderecoCDL endereco = imovel != null ? Singleton<EnderecoBLL>.Instance.SelectByKey(imovel.IdEnderecoFisico) :
                pessoa.EnderecoFisico ?? pessoa.EnderecoCorrespondencia;

            TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(lancReferencia.IdTributo);

            lblOrigemCbnt.Text = tributo.Descricao.ToUpper();
            lblEnderecoCbnt.Text = endereco != null ? endereco.ToString("lgr, nrm, cpl - brr - CP") : string.Empty;
            lblVencimento.Text = DocArrecadacao.DataVencimento.ToString("dd/MM/yyyy");
            lblNumeroControle.Text = DocArrecadacao.NumeroControle;
            lblDataDocumento.Text = DocArrecadacao.DataProcessamento.ToShortDateString();
            
            IList<Hashtable> cdas = Singleton<ExecucaoCdaBLL>.Instance.GetCDAPorLancamentos(Lancamentos.Select(l => l.Id).ToArray());
            rtObs.Text = string.IsNullOrEmpty(DocArrecadacao.ObsDocArrecadacao) ? string.Empty : DocArrecadacao.ObsDocArrecadacao;
            if (cdas.Any())
            {
                rtObs.Text += string.Join("\n", cdas.Select(cda => "CDA: " + cda["CDA"] + 
                    (string.IsNullOrWhiteSpace(Convert.ToString(cda["NRO_PROCESSO_JUDICIAL"])) ? "" : " - Processo: " + cda["NRO_PROCESSO_JUDICIAL"])));
            }
        }

        void PreencherDadosValores()
        {
            tbcColunaDinamica.Text = Lancamentos.First().DescricaoValorDinamico;
            XRTableRow linhaCabecalho = tblValores.Rows.FirstRow;
            tblValores.Rows.Clear();
            tblValores.Rows.Add(linhaCabecalho);

            double vlrPrincipal = 0, vlrJuros = 0, vlrMulta = 0, vlrSubTotal = 0, vlrDesconto = 0, vlrTotal = VlrCustasCartorio, vlrPago = 0;

            foreach (LancamentoModel lanc in Lancamentos)
            {
                XRTableRow linha = new XRTableRow();
                linha.SizeF = tblValores.SizeF;
                vlrPrincipal += lanc.SaldoPrincipal;
                vlrMulta += lanc.ValorMulta;
                vlrJuros += lanc.ValorJuros;
                vlrSubTotal += lanc.SaldoTotal;
                vlrDesconto += lanc.ValorDesconto;
                vlrPago += lanc.ValorPago;

                vlrTotal += lanc.SaldoTotal - lanc.ValorDesconto;

                XRTableCell celDinamica = GetCelulaGenerica(tbcColunaDinamica.SizeF, lanc.ValorDinamico);
                celDinamica.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                linha.Cells.Add(celDinamica);
                linha.Cells.Add(GetCelulaGenerica(tbcPrincipal.SizeF, lanc.SaldoPrincipal.ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcJuros.SizeF, lanc.ValorJuros.ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcMulta.SizeF, lanc.ValorMulta.ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcPago.SizeF, lanc.ValorPago.ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcSubTotal.SizeF, lanc.SaldoTotal.ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcDesconto.SizeF, (lanc.ValorDesconto).ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcTotal.SizeF, (lanc.SaldoTotal - lanc.ValorDesconto).ToString(MOEDA)));
                tblValores.Rows.Add(linha);
            }
            lblCustasCartorio.Text = VlrCustasCartorio.ToString(MOEDA);
            lblPrincipal.Text = vlrPrincipal.ToString(MOEDA);
            lblJuros.Text = vlrJuros.ToString(MOEDA);
            lblMulta.Text = vlrMulta.ToString(MOEDA);
            lblPago.Text = vlrPago.ToString(MOEDA);
            lblSubTotal.Text = vlrSubTotal.ToString(MOEDA);
            lblDesconto.Text = vlrDesconto.ToString(MOEDA);
            lblTotal.Text = vlrTotal.ToString(MOEDA);
        }

        XRTableCell GetCelulaGenerica()
        {
            XRTableCell cell = new XRTableCell();
            cell.Font = new Font("Arial", 8.25f, FontStyle.Regular);
            cell.Borders = DevExpress.XtraPrinting.BorderSide.None;
            cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            return cell;
        }

        XRTableCell GetCelulaGenerica(SizeF tamanho)
        {
            XRTableCell cell = GetCelulaGenerica();
            cell.SizeF = tamanho;
            return cell;
        }

        XRTableCell GetCelulaGenerica(SizeF tamanho, string texto)
        {
            XRTableCell cell = GetCelulaGenerica(tamanho);
            cell.Text = texto;
            return cell;
        }

        public void GerarRelatorio()
        {
            CreateDocument(true);
        }

    }
}
