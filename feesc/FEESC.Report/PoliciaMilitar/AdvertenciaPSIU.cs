using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.PoliciaMilitar;
using FEESC.Framework;
using FEESC.Model.BLL.PoliciaMilitar;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Genérico;

namespace FEESC.Report.PoliciaMilitar
{
    public partial class AdvertenciaPSIU : DevExpress.XtraReports.UI.XtraReport
    {
        public PmPsiuAutoConstatacaoCDL RetornaAutoConstatacao { get; set; }

        private bool _comAvisoDeRecebimento { get; set; }

        public AdvertenciaPSIU()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsPmPsiuAutoConstatacao.DataSource = RetornaAutoConstatacao;
        }

        public void GerarRelatorio(int numeroDaVia, bool comAvisoDeRecebimento)
        {
            _comAvisoDeRecebimento = comAvisoDeRecebimento;
            lblVia.Text = numeroDaVia + "ª VIA";
            bsPmPsiuAutoConstatacao.DataSource = RetornaAutoConstatacao;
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

            lbCepInfracao.Text = endereco.Cep;

            lbDataInfracao.Text = Convert.ToDateTime(autoConst.Data).ToString("dd/MM/yyyy");
            lbHoraInfracao.Text = Convert.ToDateTime(autoConst.Data).ToString("HH:mm");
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

                lbCepPessoa.Text = retornaPessoa.EnderecoFisico.Cep;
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

                lbCepPessoa.Text = retornaPessoa.EnderecoCorrespondencia.Cep;
            }
        }

        private void lbCepInfracao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbCepInfracao.Text = Convert.ToUInt64(lbCepInfracao.Text).ToString(@"00000\-000");
        }

        private void lbCpfPessoa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbCpfPessoa.Text = Convert.ToUInt64(lbCpfPessoa.Text).ToString(@"000\.000\.000\-00");
        }

        private void lbCepPessoa_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lbCepPessoa.Text = Convert.ToUInt64(lbCepPessoa.Text).ToString(@"00000\-000");
        }

        private void subReportAvisoDeRecebimento_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (!_comAvisoDeRecebimento)
                return;

            Genérico.arAvisoDeRecebimento avisoRecebimento = new Genérico.arAvisoDeRecebimento();
            var constatacao = (PmPsiuAutoConstatacaoCDL)GetCurrentRow();

            RemetenteAr remetente = new RemetenteAr();
            avisoRecebimento.Endereco = constatacao.Endereco;
            avisoRecebimento.Pessoa = constatacao.Pessoa;
            avisoRecebimento.NumeroNotificao = constatacao.Numero;

            remetente.NomeRemetente = "CLAUDIA EGGERT";
            remetente.Secretaria = "Secretária de Planejamento Urbano - Diretoria de Fiscalização de Obras e Posturas";
            remetente.Complemento = "Sala 12 - 1° Andar";
            remetente.Numero = 02;
            remetente.Logradouro = "PRAÇA VICTOR KONDER";
            remetente.Bairro = "CENTRO";
            remetente.Cidade = "BLUMENAU";
            remetente.Uf = "SC";
            remetente.Cep = "89010-904";

            avisoRecebimento.EnderecoRemetente = remetente;

            subReportAvisoDeRecebimento.ReportSource = avisoRecebimento;
        }

        private void lbVeiculo_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RetornaAutoConstatacao.Placa))
            {
                captionVeiculo.Visible = false;
                lbVeiculo.Visible = false;
                captionPlacaVeiculo.Visible = false;
                lbPlacaVeiculo.Visible = false;
                captionRenavamVeiculo.Visible = false;
                lbRenavamVeiculo.Visible = false;
            }
            else
            {
                lbVeiculo.Text = RetornaAutoConstatacao.MarcaVeiculo + "\\ " + RetornaAutoConstatacao.ModeloVeiculo;
                lbPlacaVeiculo.Text = RetornaAutoConstatacao.Placa;
                lbRenavamVeiculo.Text = RetornaAutoConstatacao.Renavam;
            }
        }
    }
}
