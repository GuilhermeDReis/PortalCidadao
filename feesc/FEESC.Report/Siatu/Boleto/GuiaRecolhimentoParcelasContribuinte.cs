using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using System.Text;
using System.Collections.Generic;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoParcelasContribuinte : DevExpress.XtraReports.UI.XtraReport
    {
        const string TITULO_DEFAULT = "Tributária";
        public string Natureza { get; set; }
        public GuiaRecolhimentoParcelasContribuinte()
        {
            InitializeComponent();
        }

        private int _idTributo;
        public int IdTributo
        {
            get { return _idTributo; }
            set { _idTributo = value; }
        }

        private int _Idlancamento;

        public int IDLancamento
        {
            get { return _Idlancamento; }
            set { _Idlancamento = value; }
        }

        private ViLancamentoCarneCDL _carne;
        public ViLancamentoCarneCDL Carne
        {
            get { return _carne; }
            set { _carne = value; }
        }

        private void lblOrigem_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

            LancamentoCDL lanc;
            if (Carne != null)
                lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(Carne.IdLancamento);
            else
                lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(IDLancamento);
            
            TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(lanc.IdTributo);
            lblOrigem.Text = tributo.Descricao;

            /*Não tributos*/
            HashSet<int> nums = new HashSet<int> { 166, 167, 168, 169, 170, 171, 487, 415, 503, 502 };

            lbNatureza.Text = TITULO_DEFAULT;
            if (nums.Contains(tributo.Id))
            {
                lbNatureza.Text = "Não Tributária";
            }



            if (lanc.Imovel != null)
            {
                //ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectPessoaByIdPessoa(lanc.Imovel.IdPessoaProprietDireito);
                PessoaCDL pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(lanc.Imovel.IdPessoaProprietDireito);
                if ((lanc.Imovel.IdPessoaProprietFato > 0) && (pessoa.CpfCnpj == null))
                    pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(lanc.Imovel.IdPessoaProprietFato);

                xrNome.Text = pessoa.Nome;
                xrEndereco.Text = formataEndereco(lanc.Imovel.IdEnderecoFisico);
                xrCadastro.Text = lanc.Imovel.NumeroCadastro.ToString().Trim() + " / " + lanc.Imovel.InscricaoCadastral.Trim();
            }
            else if (lanc.Pessoa != null)
            {
                xrNome.Text = lanc.Pessoa.Nome;
                if (lanc.Pessoa.IdEnderecoCorrespondencia != 0)
                    xrEndereco.Text = formataEndereco(lanc.Pessoa.IdEnderecoCorrespondencia);
                else
                    xrEndereco.Text = formataEndereco(lanc.Pessoa.IdEnderecoFisico);

                xrCadastro.Text = lanc.Pessoa.Cmc + "/" + lanc.Pessoa.CpfCnpj;
            }
            else
            {
                LancamentoSiatuCDL lancSiatu = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(lanc.Id);
                if (lancSiatu.IdTaxa.HasValue)
                {
                    ProcessoCDL processoTaxa = Singleton<ProcessoBLL>.Instance.RetornarProcessoPorTaxa(lancSiatu.IdTaxa.Value);
                    if (processoTaxa != null)
                    {
                        ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(processoTaxa.IdPessoa);
                        xrNome.Text = pessoa.Nome.ToString();
                        if (pessoa.IdEnderecoCorrespondencia != 0)
                            xrEndereco.Text = formataEndereco(pessoa.IdEnderecoCorrespondencia);
                        else
                            xrEndereco.Text = formataEndereco(pessoa.IdEnderecoFisico);

                        xrCadastro.Text = pessoa.Cmc + "/" + pessoa.CpfCnpj;
                    }
                }
            }
        }

        private string formataEndereco(int idEndereco)
        {
            StringBuilder sb = new StringBuilder();
            EnderecoCDL endereco = Singleton<EnderecoBLL>.Instance.SelectByKey(idEndereco);
            if (endereco.Logradouro != null)
                sb.Append(endereco.Logradouro.Descricao);
            else
                sb.Append(endereco.DescLogradouro);
            sb.Append(", ");
            sb.Append(String.IsNullOrEmpty(endereco.Numero) ? "S/N" : endereco.Numero);
            if (!String.IsNullOrEmpty(endereco.Complemento))
            {
                sb.Append(" - ");
                sb.Append(endereco.Complemento);
            }
            sb.Append(" - ");
            if (endereco.Bairro != null)
                sb.AppendLine(endereco.Bairro.Descricao);
            else
                sb.AppendLine(endereco.DescBairro);

            if (!String.IsNullOrEmpty(endereco.Cep) && endereco.Cep.Length >= 8)
                sb.AppendFormat(" {0}-{1}", endereco.Cep.Substring(0, 5), endereco.Cep.Substring(5, 3));

            sb.Append(" - ");
            if (endereco.Municipio != null)
                sb.Append(endereco.Municipio.Descricao);
            else
                sb.Append(endereco.DescMunicipio);
            sb.Append("/");
            if (endereco.Estado != null)
                sb.Append(endereco.Estado.Sigla);
            else
                sb.Append(endereco.Uf);


            return sb.ToString();
        }
    }
}
