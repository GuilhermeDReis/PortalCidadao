using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.PoliciaMilitar;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.PoliciaMilitar;
using FEESC.Model.BLL;
using FEESC.Report.Genérico;
using FEESC.Model;
using FEESC.Report.Siatu.Boleto;
using CodigoDeBarras;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using System.Collections.Generic;

namespace FEESC.Report.PoliciaMilitar
{
    public partial class NotificacaoDeImposicao : DevExpress.XtraReports.UI.XtraReport
    {
        public PmPsiuAutoConstatacaoCDL RetornaAutoConstatacao { get; set; }
        public GuiaRecolhimentoGuia GuiaRecolhimento { get; set; }

        private DocArrecadacaoCDL _docArrecadacao { get; set; }
        private LancamentoCDL _lancamento { get; set; }
        private TributoCDL _tributo { get; set; }
        private MultaCDL _multa { get; set; }
        private bool _comAvisoDeRecebimento { get; set; }
        private bool _comBoleto { get; set; }

        public NotificacaoDeImposicao()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            if (RetornaAutoConstatacao == null)
                throw new Exception("É necessário a passagem de um PmPsiuAutoConstatacaoCDL para a propriedade RetornaAutoConstatacao");

            bsPmPsiuAutoConstatacaoNotifica.DataSource = RetornaAutoConstatacao;

            CarregarMultaTributoLancamentoEDocArrecadacao();
        }

        public void GerarRelatorio(int numeroDaVia, bool comAvisoDeRecebimento, bool comBoleto)
        {
            if (RetornaAutoConstatacao == null)
                throw new Exception("É necessário a passagem de um PmPsiuAutoConstatacaoCDL para a propriedade RetornaAutoConstatacao");

            _comAvisoDeRecebimento = comAvisoDeRecebimento;
            _comBoleto = comBoleto;
            lblVia.Text = numeroDaVia + "ª VIA";
            bsPmPsiuAutoConstatacaoNotifica.DataSource = RetornaAutoConstatacao;

            CarregarMultaTributoLancamentoEDocArrecadacao();

            if (_comBoleto && GuiaRecolhimento != null)
            {
                subReportGuiaRecolhimento.ReportSource = GuiaRecolhimento;
                Bands[BandKind.Detail].Controls.Add(new XRPageBreak() { LocationF = new PointF(0, imageGuiaRecolhimento.LocationF.Y - 5) });

                imageGuiaRecolhimento.Visible = true;
                lblMunicipioGuiaRecolhimento.Visible = true;
                lblSecretariaGuiaRecolhimento.Visible = true;
            }
            else
            {
                subReportGuiaRecolhimento.Visible = false;
                imageGuiaRecolhimento.Visible = false;
                lblMunicipioGuiaRecolhimento.Visible = false;
                lblSecretariaGuiaRecolhimento.Visible = false;
            }
        }

        private void CarregarMultaTributoLancamentoEDocArrecadacao()
        {
            _multa = Singleton<MultaBLL>.Instance.SelectByKey(RetornaAutoConstatacao.Multa.Id);
            _lancamento = Singleton<LancamentoBLL>.Instance.RetornaLancamentoPorIdMulta(_multa.Id);
            _tributo = Singleton<TributoBLL>.Instance.SelectByKey(_lancamento.IdTributo);
            _docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.RetornaMaxIdDocArrecadacaoGuiaPorIdLancamento(_lancamento.Id);
        }

        private void lbOrgaoAutuador_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            string orgaoAutuaStr = "";

            orgaoAutuaStr = RetornaAutoConstatacao.OrgaoAutuador.ToString();

            if (orgaoAutuaStr.Equals("BPM10"))
            {
                lbOrgaoAutuador.Text = "10º BPM";
            }
            else
            {
                lbOrgaoAutuador.Text = "PMB";
            }
        }

        private void lbRG_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var constatacao = (PmPsiuAutoConstatacaoCDL)GetCurrentRow();

            //PessoaTipo - 1 = Pessoa Física
            //PessoaTipo - 3 = Pessoa Física Contribuinte
            if (constatacao.Pessoa.PessoaTipo == 1)
            {
                var pessoa = Singleton<PessoaPfBLL>.Instance.SelectByKey(constatacao.Pessoa.Id);
                lbRG.Text = pessoa.Rg;
            }
            else if (constatacao.Pessoa.PessoaTipo == 3)
            {
                var pessoa = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(constatacao.Pessoa.Id);
                lbRG.Text = pessoa.Rg;
            }
            else
                lbRG.Text = "";
        }

        private void lbDadosInfracao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var autoConst = RetornaAutoConstatacao;
            int idEndereco = autoConst.Endereco.Id;

            EnderecoCDL endereco = Singleton<EnderecoBLL>.Instance.SelectByKey(idEndereco);

            if (endereco.Logradouro != null)
            {
                lbLocalInfracao.Text = (endereco.Logradouro.LogradouroTipo.Descricao + " " + endereco.Logradouro.Descricao);
            }
            else
            {
                lbLocalInfracao.Text = (endereco.DescLogradouro);
            }
            lbNumLocalInfracao.Text = endereco.Numero;

            if (!String.IsNullOrEmpty(endereco.Complemento))
            {
                lbComplementoInfracao.Text = endereco.Complemento;
            }

            if (endereco.Bairro != null)
                lbBairroInfracao.Text = endereco.Bairro.Descricao;
            else
                lbBairroInfracao.Text = endereco.DescBairro;

            //kkkkkkkkkkkkkkkk
            //PELO AMOR DE DEUS                                \/            ¬¬
            if (endereco.Cep != null && endereco.Cep.Equals("        "))
            {
                //lbCepInfracao.Text = endereco.Cep;
                lbCepInfracao.Text = Convert.ToUInt64(endereco.Cep).ToString(@"00000\-000");
            }

            if (autoConst.Data != null)
            {
                lbDataInfracao.Text = Convert.ToDateTime(autoConst.Data).ToString("dd/MM/yyyy");
                lbHoraInfracao.Text = Convert.ToDateTime(autoConst.Data).ToString("HH:mm");
            }
        }

        private void lbIdentificacaoInfrator_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            string cpf = RetornaAutoConstatacao.Pessoa.CpfCnpj.Replace(".", "").Replace("-", "");
            var retornaPessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(cpf);

            if (retornaPessoa.EnderecoFisico != null)
            {
                if (retornaPessoa.EnderecoFisico.Logradouro != null)
                {
                    lbEnderecoPessoa.Text = (retornaPessoa.EnderecoFisico.Logradouro.LogradouroTipo.Descricao
                        + " "
                        + retornaPessoa.EnderecoFisico.Logradouro.Descricao);
                }
                else
                {
                    lbEnderecoPessoa.Text = (retornaPessoa.EnderecoFisico.DescLogradouro);
                }
                lbNumPessoa.Text = retornaPessoa.EnderecoFisico.Numero;

                if (!String.IsNullOrEmpty(retornaPessoa.EnderecoFisico.Complemento))
                {
                    lbComplementoPessoa.Text = retornaPessoa.EnderecoFisico.Complemento;
                }

                if (retornaPessoa.EnderecoFisico.Bairro != null)
                    lbBairroPessoa.Text = retornaPessoa.EnderecoFisico.Bairro.Descricao;
                else
                    lbBairroPessoa.Text = retornaPessoa.EnderecoFisico.DescBairro;

                if (retornaPessoa.EnderecoFisico.Cep != null)
                {
                    lbCepPessoa.Text = Convert.ToUInt64(retornaPessoa.EnderecoFisico.Cep).ToString(@"00000\-000");
                }
            }
            else
            {
                if (retornaPessoa.EnderecoCorrespondencia.Logradouro != null)
                {
                    lbEnderecoPessoa.Text = (retornaPessoa.EnderecoCorrespondencia.Logradouro.LogradouroTipo.Descricao
                        + " "
                        + retornaPessoa.EnderecoCorrespondencia.Logradouro.Descricao);
                }
                else
                {
                    lbEnderecoPessoa.Text = (retornaPessoa.EnderecoCorrespondencia.DescLogradouro);
                }
                lbNumPessoa.Text = retornaPessoa.EnderecoCorrespondencia.Numero;

                if (!String.IsNullOrEmpty(retornaPessoa.EnderecoCorrespondencia.Complemento))
                {
                    lbComplementoPessoa.Text = retornaPessoa.EnderecoCorrespondencia.Complemento;
                }

                if (retornaPessoa.EnderecoCorrespondencia.Bairro != null)
                    lbBairroPessoa.Text = retornaPessoa.EnderecoCorrespondencia.Bairro.Descricao;
                else
                    lbBairroPessoa.Text = retornaPessoa.EnderecoCorrespondencia.DescBairro;

                if (retornaPessoa.EnderecoCorrespondencia.Cep != null)
                {
                    lbCepPessoa.Text = Convert.ToUInt64(retornaPessoa.EnderecoCorrespondencia.Cep).ToString(@"00000\-000");
                }
            }
        }

        /*private void lbCepInfracao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbCepInfracao.Text = Convert.ToUInt64(lbCepInfracao.Text).ToString(@"00000\-000");
        }
        */
        private void lbCpfPessoa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbCpfPessoa.Text = Convert.ToUInt64(lbCpfPessoa.Text).ToString(@"000\.000\.000\-00");
        }
        /*
        private void lbCepPessoa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbCepPessoa.Text = Convert.ToUInt64(lbCepPessoa.Text).ToString(@"00000\-000");
        }*/

        private void rtDataPagar_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            DateTime startDate = DateTime.Parse(RetornaAutoConstatacao.Data.ToString());
            DateTime expiryDate = startDate.AddDays(30);
            var dataAuto = expiryDate.ToString("dd/MM/yyyy");

            rtDataPagar.Text = dataAuto;
        }

        private void srArAvisoDeRecebimento_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (!_comAvisoDeRecebimento)
                return;

            Genérico.arAvisoDeRecebimento avisoRecebimento = new Genérico.arAvisoDeRecebimento();
            var constatacao = (PmPsiuAutoConstatacaoCDL)GetCurrentRow();

            RemetenteAr remetente = new RemetenteAr();

            avisoRecebimento.Endereco = constatacao.Endereco;
            avisoRecebimento.Pessoa = constatacao.Pessoa;
            avisoRecebimento.NumeroNotificao = constatacao.Numero;

            remetente.NomeRemetente = "CLAUDIA EGGERT, sala 20";
            remetente.Secretaria = "Secretária de Planejamento Urbano - Diretoria de Fiscalização de Obras e Posturas";
            remetente.Complemento = "";
            remetente.Numero = 02;
            remetente.Logradouro = "PRAÇA VICTOR KONDER";
            remetente.Bairro = "CENTRO";
            remetente.Cidade = "BLUMENAU";
            remetente.Uf = "SC";
            remetente.Cep = "89010-904";

            avisoRecebimento.EnderecoRemetente = remetente;

            srArAvisoDeRecebimento.ReportSource = avisoRecebimento;
        }

        private void xrRichText1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var qtdInfracoes = Singleton<PmPsiuAutoConstatacaoBLL>.Instance.RetornaCountAutoConstPorPessoa(RetornaAutoConstatacao.Pessoa.Id);

            xrRichText1.Text = xrRichText1.Text.Replace("{0}", qtdInfracoes.Count.ToString());

            var datasAutosPassados = string.Empty;

            foreach (var item in qtdInfracoes)
            {
                datasAutosPassados += string.IsNullOrEmpty(datasAutosPassados) ?
                    string.Format("{0:dd/MM/yyyy}", item.Data) :
                    ", " + string.Format("{0:dd/MM/yyyy}", item.Data);
            }

            xrRichText1.Text = xrRichText1.Text.Replace("{1}", datasAutosPassados);

            var valorBoleto = (_docArrecadacao.VlrPrincipal + _docArrecadacao.CorrecaoPre).ToString("#,0.00");

            xrRichText1.Text = xrRichText1.Text.Replace("{VALOR}", valorBoleto);

            xrRichText1.Text = xrRichText1.Text.Replace("{VALOR_EXTENSO}", Util.ValorPorExtenso(valorBoleto));
        }

    }
}
