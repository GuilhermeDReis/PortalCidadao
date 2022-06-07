using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Siatu.IPTU_ISS
{
    public partial class dadoscadastrais : System.Web.UI.Page
    {
        public new Page Master
        {
            get { return (Page)(Page.Master); }
        }

        public ImovelCDL imovel
        {
            get
            {
                if (Session["imovelCDL"] != null)
                    return (ImovelCDL)Session["imovelCDL"];
                else
                    return null;
            }
        }

        public ViPessoaTodasCDL pessoa
        {
            get
            {
                if (Session["viPessoasTodasCDL"] != null)
                    return (ViPessoaTodasCDL)Session["viPessoasTodasCDL"];
                else
                    return null;

            }
        }

        private ViImovelCDL _viImovel { get; set; }

        public ViImovelCDL viImovel
        {
            get
            {
                if (_viImovel == null)
                    _viImovel = Singleton<ViImovelBLL>.Instance.RetornaPeloId(imovel.Id);

                return _viImovel;
            }
            set { _viImovel = value; }

        }

        /// <summary>
        /// Carne solicitado: IPTU ou Iss TLL
        /// </summary>
        public string carneIPTU
        {
            get { return Session["carneIPTU"].ToString(); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            txtContribuinte.Text = pessoa.Nome;
            txtCpfCnpj.Text = pessoa.CpfCnpj;

            if (bool.Parse(carneIPTU) == true)
            {
                txtCadastro.Text = imovel.NumeroCadastro.ToString();
                txtIncricaoCadastral.Text = imovel.InscricaoCadastral;

                txtProprietarioDireto.Text = viImovel.ProprietarioDireito;
                txtCpfCnpjProprietarioDireto.Text = viImovel.CpfCnpjProprietarioDireito;

                txtLogradouro.Text = viImovel.LogradouroImovel;
                txtNumero.Text = viImovel.NumeroImovel;
                txtBairro.Text = viImovel.BairroImovel;
                txtCep.Text = viImovel.CepImovel;
                txtCaixaPostal.Text = viImovel.CaixaPostalImovel;
                txtComplemento.Text = viImovel.ComplementoImovel;

            }
            else
            {
                txtCadastro.Text = pessoa.Cmc;
                //Esconder informações de propriedade direto e colocar atividade principal
                lblCadastro4.Visible = false;
                txtCpfCnpjProprietarioDireto.Visible = false;
                lblCadastro2.Text = "Atividade";
                txtProprietarioDireto.Text = Singleton<AtividadeEconomicaAtualBLL>.Instance.RetornaDescricaoAtividadeEconomicaPf(pessoa.Id);

                txtLogradouro.Text = pessoa.Logradouro;
                txtNumero.Text = pessoa.Numero;
                txtBairro.Text = pessoa.Bairro;
                txtCep.Text = pessoa.Cep;
                txtCaixaPostal.Text = pessoa.CxPostal;
                txtComplemento.Text = pessoa.Complemento;
            }


        }

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            byte[] rel = null;

            if (bool.Parse(carneIPTU) == true)
            {
                int? idLanc = Singleton<LancamentoBLL>.Instance.RetornaIdLancamentoImovel(imovel.Id, 2022);
                LancamentoSiatuCDL lancamento = null;

                if (idLanc != null)
                {
                   lancamento = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(idLanc);
                }
                else
                {
                    Master.MostrarAviso("Não há IPTU para o período.");
                    return;
                }

                if (lancamento.LancamentoSituacaoMotivo.Descricao == "PAGA")
                {
                    Master.MostrarAviso("Situação do processo: " + lancamento.LancamentoSituacao.Descricao + " / " + lancamento.LancamentoSituacaoMotivo.Descricao);
                    return;
                }
                else
                {
                    rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                    {
                        CpfCnpj = pessoa.CpfCnpj,
                        IdPessoa = pessoa.Id,
                        IdTributo = 1,
                        IdImovel = imovel.Id
                    }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaCarneIPTU);
                }
            }
            else
            {
                LancamentoSiatuCDL lancamento = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(Singleton<LancamentoBLL>.Instance.RetornaIdLancamentoIdPessoa(pessoa.Id, DateTime.Now.Year, 3));

                if (lancamento.LancamentoSituacaoMotivo.Descricao == "PAGA")
                {
                    Master.MostrarAviso("Situação do processo de " + lancamento.OrigemLancamento.Descricao + ": " + lancamento.LancamentoSituacao.Descricao + " / " + lancamento.LancamentoSituacaoMotivo.Descricao);
                    return;
                }
                else
                {
                    rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                    {
                        CpfCnpj = pessoa.CpfCnpj,
                        IdPessoa = pessoa.Id,
                        IdTributo = 3
                    }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaIssTlf);
                }
            }

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Carne " + (bool.Parse(carneIPTU) == true ? "Iptu" + imovel.NumeroCadastro : "ISS_TLL" + pessoa.Cmc) + ".pdf");

            Response.BinaryWrite(rel);
            Response.Flush();
            Response.End();
        }
    }
}
