using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using NHibernate;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Cartografia.Consultas;

namespace FEESC.Web.App.Pages.Alvaras
{
    public partial class Alvara : DevExpress.XtraReports.UI.XtraReport
    {
        public Alvara()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            string conteudoBaseHash = "";
            ViPessoaTodasCDL pessoaLogada;

            if (Parameters["idPessoaLogada"] != null)
                pessoaLogada = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(
                    int.Parse(
                        Parameters["idPessoaLogada"].Value.ToString()
                        )
                    );
            else
                pessoaLogada = null;

            GnProcessoCDL processo =
                Singleton<GnProcessoBLL>.Instance.SelectByKey(
                int.Parse(
                    Parameters["idGnProcesso"].Value.ToString()
                    )
            );

            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(processo.Consulta);

            GnRetornoReginCDL retornoRegim = Singleton<GnRetornoReginBLL>.Instance.SelectByConsulta(processo.Consulta);

            ViPessoaPfPjSiatuCDL pessoaEstabelecida =
                Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(retornoRegim.IdPessoaEstabelecida);

            ViPessoaPfPjSiatuCDL pessoaContribuinte = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(consulta.Sefaz.IdRequerente);
            //PessoaPjContribuinteCDL pessoaContribuinte = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(197992);

            EnderecoCDL enderecoFisico = Singleton<EnderecoBLL>.Instance.SelectByKey(pessoaContribuinte.IdEnderecoFisico);

            lblNomeContribuinte.Text = pessoaContribuinte.Nome;
            conteudoBaseHash = pessoaContribuinte.Nome;

            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(processo.IdProcessoSiatu);
            lblNumeroProcesso.Text = proc.ToString() + " - " + processo.TipoProcesso.AssuntoErp.Assunto;

            string cmc = pessoaContribuinte.Cmc != null ? pessoaContribuinte.Cmc.Trim() : "Não possui";
            lblCMCCNPJcontribuinte.Text = cmc + " / " + pessoaContribuinte.CpfCnpj.Trim();
            conteudoBaseHash += cmc + " / " + pessoaContribuinte.CpfCnpj.Trim();

            string endereco = enderecoFisico.Logradouro.LogradouroTipo.Sigla +
                " " +
                enderecoFisico.Logradouro.Descricao +
                ", ";
            endereco += enderecoFisico.Numero == "0" ? "S/N" : enderecoFisico.Numero;
            endereco += " - " +
                enderecoFisico.Bairro.Descricao +
                " - " +
                enderecoFisico.Cep.Substring(0, 5) + "-" + enderecoFisico.Cep.Substring(5, 3);

            lblEnderecoLinha1.Text = endereco + " - " + enderecoFisico.Municipio.Descricao + " " + enderecoFisico.Estado.Sigla;
            conteudoBaseHash = endereco;

            enderecoFisico = Singleton<EnderecoBLL>.Instance.SelectByKey(pessoaEstabelecida.IdEnderecoFisico);
            endereco = enderecoFisico.Logradouro.LogradouroTipo.Sigla +
                " " +
                enderecoFisico.Logradouro.Descricao +
                ", ";
            endereco += enderecoFisico.Numero == "0" ? "S/N" : enderecoFisico.Numero;
            endereco += " - " +
                enderecoFisico.Bairro.Descricao +
                " - " +
                enderecoFisico.Cep.Substring(0, 5) + "-" + enderecoFisico.Cep.Substring(5, 3);

            lblConcedidoA.Text = pessoaEstabelecida.Nome;
            lblEnderecoAlvara.Text = endereco;

            lblIC.Text = consulta.LocalizacaoInscricaoCadastral;
            lblNumeroCadastro.Text = enderecoFisico.NumeroCadastro != 0? enderecoFisico.NumeroCadastro.ToString() : "S/N";

            IList<AtividadeEconomicaCNAECDL> listaCnaePrimarioPessoa =
                Singleton<AtividadeEconomicaCNAEBLL>.Instance.listaCnaePrimarioPessoa(pessoaEstabelecida.IdPessoa);

            lblAtividadePrincipal.Text = listaCnaePrimarioPessoa[0].Codigo + " - " + listaCnaePrimarioPessoa[0].Descricao;

            IList<AtividadeEconomicaCNAECDL> listacnaeSecundarioPessoa =
                Singleton<AtividadeEconomicaCNAEBLL>.Instance.listaCnaeSecundarioPessoa(pessoaEstabelecida.IdPessoa);

            foreach (AtividadeEconomicaCNAECDL cnae in listacnaeSecundarioPessoa)
            {
                if (lblDescricaoCNAE.Text.Length == 0)
                    lblDescricaoCNAE.Text = cnae.Codigo + " - " + cnae.Descricao;
                else
                    lblDescricaoCNAE.Text += "\n" + cnae.Codigo + " - " + cnae.Descricao;
            }

            cmc = pessoaEstabelecida.Cmc != null ? pessoaEstabelecida.Cmc.Trim() : "Não possui";
            lblCadastroAlvara.Text = cmc + " / " + pessoaEstabelecida.CpfCnpj.Trim();

            lblUsuarioImpressao.Text = "Emitido Via Portal Cidadão por: " + pessoaLogada.Nome + " em " + DateTime.Now.ToLocalTime();

            GnLicencaImovelCDL licencaImovel = Singleton<GnLicencaImovelBLL>.Instance.SelectByIdProcesso(processo.Id);
            if (licencaImovel != null)
            {
                Singleton<GnLicencaImovelBLL>.Instance.gravarAlvaraLocalizInstFunc(processo, conteudoBaseHash, 0);
                licencaImovel = Singleton<GnLicencaImovelBLL>.Instance.SelectByIdProcesso(processo.Id);

                //abre um processo de fiscalização
                //Singleton<GnProcessoBLL>.Instance.CriaProcessoFiscalizacaoPosturas(processo);
            }

            lblHash.Text = licencaImovel.Hash;
        }

        private void Alvara_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }
    }
}
