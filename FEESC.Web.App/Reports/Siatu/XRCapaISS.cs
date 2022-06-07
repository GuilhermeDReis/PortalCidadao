using System;
using System.Data.OleDb;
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


namespace FEESC.Web.App.Reports.Siatu
{
    public partial class XRCapaISS : DevExpress.XtraReports.UI.XtraReport
    {
        public XRCapaISS()
        {
            InitializeComponent();
        }

        private void XRCapaISS_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

            ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            string conteudoBaseHash = "";


            EnderecoCDL enderecoFisico = Singleton<EnderecoBLL>.Instance.SelectByKey(pessoaLogada.EnderecoFisico.Id);
            EnderecoCDL enderecoCorresp = Singleton<EnderecoBLL>.Instance.SelectByKey(pessoaLogada.EnderecoCorrespondencia.Id);

            xrlNomeContribuite.Text = pessoaLogada.Nome;
            xrlNomeContribuite2.Text = pessoaLogada.Nome;
            xrlConcedido.Text = pessoaLogada.Nome;

            conteudoBaseHash = pessoaLogada.Nome;

            string cmc = pessoaLogada.Cmc != null ? pessoaLogada.Cmc.Trim() : "Não possui";
            xrlInscricao.Text = cmc + " / " + pessoaLogada.CpfCnpj.Trim();
            xrlInscricao2.Text = cmc + " / " + pessoaLogada.CpfCnpj.Trim();
            xrlCadastro.Text = cmc + " / " + pessoaLogada.CpfCnpj.Trim();

            conteudoBaseHash += cmc + " / " + pessoaLogada.CpfCnpj.Trim();

            string endereco = enderecoFisico.Logradouro.LogradouroTipo.Sigla +
                " " +
                enderecoFisico.Logradouro.Descricao +
                ", ";
            endereco += enderecoFisico.Numero == "0" ? "S/N" : enderecoFisico.Numero;
            endereco += " - " +
                enderecoFisico.Bairro.Descricao +
                " - " +
                enderecoFisico.Cep.Substring(0, 5) + "-" + enderecoFisico.Cep.Substring(5, 3);

            xrLEnderecoFisico.Text = endereco + " - " + enderecoFisico.Municipio.Descricao + " " + enderecoFisico.Estado.Sigla;
            xrLEnderecoFisico2.Text = endereco + " - " + enderecoFisico.Municipio.Descricao + " " + enderecoFisico.Estado.Sigla;
            conteudoBaseHash = endereco;
            xrlEndEstabelecimento.Text = enderecoFisico.Logradouro.LogradouroTipo.Sigla +" "+enderecoFisico.Logradouro.Descricao + ", "; 
            xrlEndEstabelecimento.Text += enderecoFisico.Numero == "0" ? "S/N" : enderecoFisico.Numero;
            xrlEndEstabelecimento.Text += " - " + enderecoFisico.Bairro.Descricao;

            //correspondencia

            string endCorresp = enderecoCorresp.Logradouro.LogradouroTipo.Sigla +
                " " +
                enderecoCorresp.Logradouro.Descricao +
                ", ";
            endCorresp += enderecoCorresp.Numero == "0" ? "S/N" : enderecoCorresp.Numero;
            endCorresp += " - " +
                enderecoCorresp.Bairro.Descricao +
                " - " +
                enderecoCorresp.Cep.Substring(0, 5) + "-" + enderecoCorresp.Cep.Substring(5, 3);

            xrlEndEntrega.Text = endCorresp + " - " + enderecoCorresp.Municipio.Descricao + " " + enderecoCorresp.Estado.Sigla;
            xrlEndEntrega2.Text = endCorresp + " - " + enderecoCorresp.Municipio.Descricao + " " + enderecoCorresp.Estado.Sigla;
            conteudoBaseHash = endCorresp;
            //view vi_carne_alvara_linha_a          
            
            IList<ViCarneAlvaraLinhaACDL> lstCarneAlvaraLinhaA = Singleton<ViCarneAlvaraLinhaABLL>.Instance.SelectCarneAlvaraLinhaAporCMC(Convert.ToInt32(pessoaLogada.Cmc));
            xrlCodCobranca.Text = lstCarneAlvaraLinhaA[0].Codigo_cobranca;
            xrLValidade.Text = lstCarneAlvaraLinhaA[0].Validade;
            xrLInicioAtv.Text = lstCarneAlvaraLinhaA[0].Inicio_atividade;
            xrLAtvPrinc.Text = lstCarneAlvaraLinhaA[0].Atividade_principal;
            xrLAtvSecundaria.Text = lstCarneAlvaraLinhaA[0].Atividade_secundaria;
            //siglas tributo
            xrLexercicio.Text = DateTime.Now.Year.ToString();
            int anoAbertura = Convert.ToInt32(lstCarneAlvaraLinhaA[0].Inicio_atividade.Substring(6,4));
            if ((anoAbertura > 0) && (anoAbertura < DateTime.Now.Year))
            {
                xrLsiglaTributo.Text = "ISS/TLF " + DateTime.Now.Year.ToString();
                xrLtipoTributo2.Text = "ISS/TLF " + DateTime.Now.Year.ToString();
                xrCelTrib.Text = "o carnê de ISS/TLF " + DateTime.Now.Year.ToString();
            }
            else
            {
                xrLsiglaTributo.Text = "ISS/TLL " + DateTime.Now.Year.ToString();
                xrLtipoTributo2.Text = "ISS/TLL " + DateTime.Now.Year.ToString();
                xrCelTrib.Text = "o carnê de ISS/TLL " + DateTime.Now.Year.ToString();
            }
        }

    }
}
