using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;
using FEESC.Report.Siatu.Renovar._2017;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Report.Siatu.Boleto.GuiasAtualizadas
{
    public partial class ExtratoLancamentoDA : DevExpress.XtraReports.UI.XtraReport
    {
        public IList<GuiaRecolhimentoDA.LancamentoModel> Lancamentos { get; set; }
        const string MOEDA = "###,###,###,###,##0.00";

        public ExtratoLancamentoDA()
        {
            InitializeComponent();
        }

        public ExtratoLancamentoDA(IList<GuiaRecolhimentoDA.LancamentoModel> lancamentos)
        {
            InitializeComponent();
            Lancamentos = lancamentos;
        }

        private void ExtratoLancamentoDA_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Lancamentos == null || !Lancamentos.Any())
            {
                e.Cancel = true; //cancela a montagem do relatório
                throw new NullReferenceException("Parâmetros não informados ou nulos. (Lancamentos)");
            }

            try
            {
                lblExtratoDADataAtual.Text += DateTime.Now.ToShortDateString();
                PreencherDadosContribuinte();
                PreencherDadosValores();
            }
            catch (Exception ex)
            {
                e.Cancel = true;
                throw new Exception(ex.Message);
            }
        }

        void PreencherDadosContribuinte()
        {
            GuiaRecolhimentoDA.LancamentoModel lancReferencia = Lancamentos.First();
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
            string cpfCnpjFormatado = pessoa.CpfCnpj ?? string.Empty;

            if (cpfCnpjFormatado !="")
            {

                if (pessoa.CpfCnpj.Trim().Length.Equals(11))
                {
                    cpfCnpjFormatado = string.Format("CPF: {0:0##\\.###\\.###-##}", long.Parse(pessoa.CpfCnpj.Trim()));
                }
                else if (pessoa.CpfCnpj.Trim().Length.Equals(14))
                {
                    cpfCnpjFormatado = string.Format("CNPJ: {0:0#\\.###\\.###/####-##}", long.Parse(pessoa.CpfCnpj.Trim()));
                }
            }

            lblCpfCnpj.Text = cpfCnpjFormatado;
            lblProprietario.Text = pessoa.Nome;
            lblInscCadastral.Text = imovel != null ? imovel.InscricaoCadastral : "N/A";

            TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(lancReferencia.IdTributo);

            if (tributo.Id == 1 || tributo.Id == 2 || tributo.Id == 6 || tributo.Id == 46)
            {
                lblCadastroCMC.Text = imovel.NumeroCadastro.ToString();
            }
            else
            {
                lblCadastroCMC.Text = pessoa.Cmc.HasValue ? pessoa.Cmc.Value.ToString() : imovel != null ? imovel.NumeroCadastro.ToString() : "N/A";
            }

            tbcDataInscricao.Text = "DATA DA INSCR.";
            if (tributo.Id == 2)
                tbcDataInscricao.Text = "DT. LANÇAMENTO";

            EnderecoCDL endereco = imovel != null ? Singleton<EnderecoBLL>.Instance.SelectByKey(imovel.IdEnderecoFisico) :
                pessoa.EnderecoFisico ?? pessoa.EnderecoCorrespondencia;

            //TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(lancReferencia.IdTributo);

            //tributos não inscrito em Divida Ativa
            if (tributo.Id == 16 || tributo.Id == 18 || tributo.Id == 27 || tributo.Id == 173)
            {
                lblExtratoDADataAtual.Text = "EXTRATO DA DÍVIDA EM " + DateTime.Now.ToShortDateString();
            }
            lblNatureza.Text = tributo.Descricao.ToUpper();
            lblEndereco.Text = endereco != null ? endereco.ToString("lgr, nrm, cpl - brr/BLUMENAU - CP") : string.Empty;

            IList<Hashtable> cdas = Singleton<ExecucaoCdaBLL>.Instance.GetCDAPorLancamentos(Lancamentos.Select(l => l.Id).ToArray());
            if (cdas.Any())
            {
                for (int i = 0; i < cdas.Count; i++)
                {
                    string cel1 = "";
                    string cel2 = "";

                    if (cdas[i]["CDA"] != null)
                        cel1 = cdas[i]["CDA"].ToString();

                    if (cdas[i]["NRO_PROCESSO_JUDICIAL"] != null)
                        cel2 = cdas[i]["NRO_PROCESSO_JUDICIAL"].ToString();

                    XRTableRow linha = new XRTableRow();
                    linha.Cells.Add(GetCelulaGenerica(tbcCDA.SizeF, cel1));

                    XRTableCell celProcesso = GetCelulaGenerica(tbcProcesso.SizeF, cel2);
                    celProcesso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
                    linha.Cells.Add(celProcesso);
                    tblProcessos.Rows.Add(linha);
                }
            }
            else
            {
                XRTableRow linha = new XRTableRow();
                linha.Cells.Add(GetCelulaGenerica(tbcCDA.SizeF, "NADA CONSTA"));
                XRTableCell celProcesso = GetCelulaGenerica(tbcProcesso.SizeF, "NADA CONSTA");
                celProcesso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
                linha.Cells.Add(celProcesso);
                tblProcessos.Rows.Add(linha);
            }


        }

        void PreencherDadosValores()
        {
            tbcColunaDinamica.Text = Lancamentos.First().DescricaoValorDinamico.ToUpper();
            XRTableRow linhaCabecalho = tblValores.Rows.FirstRow;
            tblValores.Rows.Clear();
            tblValores.Rows.Add(linhaCabecalho);

            double vlrPrincipal = 0, vlrJuros = 0, vlrMulta = 0, vlrSubTotal = 0, vlrDesconto = 0, vlrTotal = 0, vlrPago = 0;

            foreach (GuiaRecolhimentoDA.LancamentoModel lanc in Lancamentos)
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

                XRTableCell celDinamica = GetCelulaGenerica(tbcColunaDinamica.SizeF, lanc.ValorDinamico.Trim());
                celDinamica.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                linha.Cells.Add(celDinamica);
                linha.Cells.Add(GetCelulaGenerica(tbcDataInscricao.SizeF, lanc.DataAceite.HasValue ? lanc.DataAceite.Value.ToString("dd/MM/yyyy") : "-----"));
                linha.Cells.Add(GetCelulaGenerica(tbcPrincipal.SizeF, lanc.SaldoPrincipal.ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcJuros.SizeF, lanc.ValorJuros.ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcMulta.SizeF, lanc.ValorMulta.ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcPago.SizeF, lanc.ValorPago.ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcSubTotal.SizeF, (lanc.SaldoTotal).ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcDesconto.SizeF, (lanc.ValorDesconto).ToString(MOEDA)));
                linha.Cells.Add(GetCelulaGenerica(tbcTotal.SizeF, (lanc.SaldoTotal - lanc.ValorDesconto).ToString(MOEDA)));


                tblValores.Rows.Add(linha);
            }
            XRTableRow linhaTotal = new XRTableRow();
            linhaTotal.SizeF = tblValores.SizeF;

            XRTableCell tbcLancTotal = GetCelulaGenerica(tbcColunaDinamica.SizeF + tbcDataInscricao.SizeF, "TOTAL");
            tbcLancTotal.Font = new System.Drawing.Font(tbcLancTotal.Font, FontStyle.Bold);
            linhaTotal.Cells.Add(tbcLancTotal);
            linhaTotal.Cells.Add(GetCelulaGenerica(tbcPrincipal.SizeF, vlrPrincipal.ToString(MOEDA)));
            linhaTotal.Cells.Add(GetCelulaGenerica(tbcJuros.SizeF, vlrJuros.ToString(MOEDA)));
            linhaTotal.Cells.Add(GetCelulaGenerica(tbcMulta.SizeF, vlrMulta.ToString(MOEDA)));
            linhaTotal.Cells.Add(GetCelulaGenerica(tbcPago.SizeF, vlrPago.ToString(MOEDA)));
            linhaTotal.Cells.Add(GetCelulaGenerica(tbcSubTotal.SizeF, vlrSubTotal.ToString(MOEDA)));
            linhaTotal.Cells.Add(GetCelulaGenerica(tbcDesconto.SizeF, vlrDesconto.ToString(MOEDA)));
            linhaTotal.Cells.Add(GetCelulaGenerica(tbcTotal.SizeF, vlrTotal.ToString(MOEDA)));
            tblValores.Rows.Add(linhaTotal);
        }

        XRTableCell GetCelulaGenerica()
        {
            XRTableCell cell = new XRTableCell();
            cell.Font = new Font("Arial", 9.75f, FontStyle.Regular);
            cell.Borders = DevExpress.XtraPrinting.BorderSide.All;
            cell.BorderWidth = 1f;
            cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(1, 3, 1, 1);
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
    }
}
