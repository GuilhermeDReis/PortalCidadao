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
using DevExpress.XtraReports;

namespace FEESC.Web.App.Reports.Siatu
{
    public partial class XRCapaIptu : DevExpress.XtraReports.UI.XtraReport
    {
        int idImovel = 0;

        ViCarneLinhaBCDL _consultaCarneLinhaB = null;

        public ViCarneLinhaBCDL ConsultaCarneLinhaB
        {
            get { return _consultaCarneLinhaB; }
            set { _consultaCarneLinhaB = value; }
        }


        public XRCapaIptu(int idImovelSession)
        {
            idImovel = idImovelSession;
            //IList<ViCarneLinhaBCDL> listaUnidade = Singleton<ViCarneLinhaBBLL>.Instance.SelectCarneLinhaBporIDImovel(idImovel);
            InitializeComponent();
        }

        private void XRCapaIptu_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ViPessoaTodasCDL pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            IList<ViCarneLinhaACDL> listaCarneLinhaA = Singleton<ViCarneLinhaABLL>.Instance.SelectCarneLinhaAporIDImovel(idImovel);

            //string conteudoBaseHash = "";

            //EnderecoCDL enderecoFisico = Singleton<EnderecoBLL>.Instance.SelectByKey(pessoaLogada.EnderecoFisico.Id);
            //EnderecoCDL enderecoCorresp = Singleton<EnderecoBLL>.Instance.SelectByKey(pessoaLogada.EnderecoCorrespondencia.Id);

//            xrlNomeContribuite.Text  = listaCarneLinhaA[0].NOME_CONTRIBUINTE;
            xrlNomeContribuite2.Text = listaCarneLinhaA[0].NOME_CONTRIBUINTE;
            xrLNomContribuinte3.Text = listaCarneLinhaA[0].NOME_CONTRIBUINTE;
            //xrlNomProprietario.Text  = listaCarneLinhaA[0].NOME_PROPRIETARIO;
            xrlNomProprietario2.Text = listaCarneLinhaA[0].NOME_PROPRIETARIO;
            xrLNomProprietario3.Text = listaCarneLinhaA[0].NOME_PROPRIETARIO;
            
//            conteudoBaseHash = pessoaLogada.Nome;

            //xrLNumCadatro.Text = listaCarneLinhaA[0].NUMERO_CADASTRO+" / "+ listaCarneLinhaA[0].INSCRICAO_CADASTRAL;
            xrLCadastro2.Text  = listaCarneLinhaA[0].NUMERO_CADASTRO + " / " + listaCarneLinhaA[0].INSCRICAO_CADASTRAL;
            xrLCadstro3.Text = listaCarneLinhaA[0].NUMERO_CADASTRO + " / " + listaCarneLinhaA[0].INSCRICAO_CADASTRAL;
            xrLCadstro4.Text = listaCarneLinhaA[0].NUMERO_CADASTRO + " / " + listaCarneLinhaA[0].INSCRICAO_CADASTRAL;
            //conteudoBaseHash += NumCadastro;

            string endereco  = listaCarneLinhaA[0].LOGRADOURO_IMOVEL +", ";
                   endereco += listaCarneLinhaA[0].NUMERO_IMOVEL == "0" ? "S/N" : listaCarneLinhaA[0].NUMERO_IMOVEL;
                   endereco += " - " + listaCarneLinhaA[0].BAIRRO_IMOVEL + " - " + listaCarneLinhaA[0].CEP_IMOVEL+ " ";
                   endereco += listaCarneLinhaA[0].CIDADE_IMOVEL + " " + listaCarneLinhaA[0].UF_IMOVEL;
//            xrLEnderecoFisico.Text = endereco;
            xrLEnderecoFisico2.Text = endereco;
            //conteudoBaseHash = endereco;

            string enderecoCorresp = listaCarneLinhaA[0].LOGRADOURO_ENTREGA + ", ";
                   enderecoCorresp += listaCarneLinhaA[0].NUMERO_ENTREGA == "0" ? "S/N" : listaCarneLinhaA[0].NUMERO_ENTREGA;
                   enderecoCorresp += " - " + listaCarneLinhaA[0].BAIRRO_ENTREGA + " - " + listaCarneLinhaA[0].CEP_ENTREGA+ " ";
                   enderecoCorresp += listaCarneLinhaA[0].CIDADE_ENTREGA + " " + listaCarneLinhaA[0].UF_ENTREGA;
            //xrlEndEntrega.Text = enderecoCorresp;
            xrlEndEntrega2.Text = enderecoCorresp;
//            conteudoBaseHash = endCorresp;
            
            //siglas tributo
            //xrLsiglaTributo.Text = "IPTU " + DateTime.Now.Year.ToString();
            xrLtipoTributo2.Text = "IPTU " + DateTime.Now.Year.ToString();
            ////xrlTributo3.Text = " - IPTU " + DateTime.Now.Year.ToString();
            xrlTributo4.Text = " - IPTU " + DateTime.Now.Year.ToString();
            //xrCelTrib.Text = "o carnê de IPTU " + DateTime.Now.Year.ToString();

            xrLvlrVenalPredial.Text = listaCarneLinhaA[0].VALOR_VENAL_PREDIAL;
            xrLvlrVenalTerreno.Text = listaCarneLinhaA[0].VALOR_VENAL_TERRENO;
            xrLVlrVenalTotalImovel.Text = listaCarneLinhaA[0].VALOR_VENAL_IMOVEL;
            xrLDescrBomPagado.Text = "Desconto Bom Pagador ("+(DateTime.Now.Year - 1).ToString()+")";
            xrImpTerritorial.Text = listaCarneLinhaA[0].VALOR_IMPOSTO_TERRENO;
            xrLImpPredial.Text = listaCarneLinhaA[0].VALOR_IMPOSTO_PREDIAL;
            xrLTolatImposto.Text = listaCarneLinhaA[0].VALOR_IMPOSTO_TOTAL;
            xrLtaxaIlumPublica.Text = listaCarneLinhaA[0].TAXA_ILUMINACAO;
            xrLDescNotaBlu.Text = listaCarneLinhaA[0].DESCONTO_NOTA_BLU;
            xrLDescBomPagador.Text = listaCarneLinhaA[0].DESCONTO_BOM_PAGADOR;
            xrLTotalGeralDevido.Text = listaCarneLinhaA[0].TOTAL_GERAL_IMPOSTO;
            xrLAreaTerreno.Text = listaCarneLinhaA[0].AREA_TERRENO;
            xrLFracaoIdealTerreno.Text = listaCarneLinhaA[0].FRACAO_IDEAL;
            xrLTestadaPrincipal.Text = listaCarneLinhaA[0].TESTADA_PRINCIPAL;
            xrLZonaFiscal.Text = listaCarneLinhaA[0].ZONA_FISCAL + "/" + listaCarneLinhaA[0].SETOR;
            xrLLocalizacao.Text = listaCarneLinhaA[0].SITUACAO;
            xrLTopografia.Text = listaCarneLinhaA[0].TOPOGRAFIA;
            xrLCotaInundacao.Text = listaCarneLinhaA[0].QUOTA_INUNDACAO;
            xrLPedologia.Text = listaCarneLinhaA[0].PEDOLOGIA;
            xrLGeometria.Text = listaCarneLinhaA[0].GEOMETRIA;

            xrLbInformacoesPrediais.Text = "Informações Prediais : " + listaCarneLinhaA[0].OBSERVACOES_PREDIAIS;

            ParamGeralCDL ParamGeral = Singleton<ParamGeralBLL>.Instance.BuscaVersaoDesIf(DateTime.Now.Year);
            xrLlocalAtenIptu.Text = "";
            if (ParamGeral != null)
            {
                if (DateTime.Now.ToOADate() <= ParamGeral.dtcontestariptufim.ToOADate())
                    xrLlocalAtenIptu.Text = "DIRIJA-SE À CENTRAL DE ATENDIMENTO DO IPTU ->" + ParamGeral.endatendiptu;
                else
                    xrLlocalAtenIptu.Text = "DIRIJA-SE À PRAÇA DO CIDADÃO";
                xrLInIptu.Text = ParamGeral.dtcontestariptuin.ToString("dd/MM/yyyy");
                xrLfimIPTI.Text = ParamGeral.dtcontestariptufim.ToString("dd/MM/yyyy");

            }

        }

        private void xrSUnidadeImovel_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRCapaIPTUSub CapaIPTUSub = new XRCapaIPTUSub();
            CapaIPTUSub.ConsultaCarneLinhaB = _consultaCarneLinhaB;
            CapaIPTUSub.CarregarDados(idImovel);
            xrSUnidadeImovel.ReportSource = CapaIPTUSub;
        }




    }
}
