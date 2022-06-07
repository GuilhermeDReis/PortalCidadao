using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu.Boleto;
using System.IO;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Report.Siatu;
using FEESC.Model.BLL;

namespace FEESC.Web.App.Pages.Siatu.Dividas
{
    public partial class DividasBoleto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Session["ImagemBoleto"] é o logo
            if (Session["DocBoleto"] != null)
            {
                if (Session["tipoDocumento"] == "carne")
                    geraBoleto();
                else if (Session["tipoDocumento"] == "guia_recolhimento")
                    geraGuiaRecolhimento();
                else if (Session["tipoDocumento"] == "guia_recolhimentoISS")
                    geraGuiaRecolhimentoISS();
                else if (Session["tipoDocumento"] == "guia_recolhimentoDA")
                    geraGuiaRecolhimentoDA();
                else if (Session["tipoDocumento"] == "parcelamentoDA")
                    geraParcelaDA();
                else if (Session["tipoDocumento"].ToString().Equals("contrib_batalhao"))
                    GeraContribuicaoBatalhao();
                else if (Session["tipoDocumento"].ToString().Equals("GuiaDa"))
                    geraGuiaRecolhimentoGuiaDA();
                else if (Session["tipoDocumento"].ToString().Equals("guia_recolhimento_faema"))
                {
                    GerarBoletoFAEMA();
                }
            }
        }

        private List<byte[]> RetornaImagensBoletos(List<DocArrecadacaoCDL> listaDocArrecadacao, int idTributo)
        {
            List<byte[]> lista = new List<byte[]>();
            foreach (DocArrecadacaoCDL doc in listaDocArrecadacao)
            {
                lista.Add(RetornaImagemBoleto(doc,idTributo));
            }

            return lista;
        }

        private byte[] RetornaImagemBoleto(DocArrecadacaoCDL doc, int idtributo)
        {
            return ApiSiatuDocumentos.Instance.RetornaRelatorio(
                new ParametrosGuiaPadraoMaxicredito()
                {
                    DocArrecadacao = doc,
                    IdPessoa = doc.Pessoa.Id,
                    CpfCnpj = doc.Pessoa.CpfCnpj,
                    IdTributo = idtributo
                }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaImagemBoleto);
        }

        private void GerarBoletoFAEMA()
        {
            GuiaRecolhimentoFAEMA grf = new GuiaRecolhimentoFAEMA();
            DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            grf.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

            DocArrecadacaoCDL doc = (DocArrecadacaoCDL)Session["DocBoleto"];
            grf.Boleto_DocArrecadacao = doc;
            grf.imagemBoleto = new List<byte[]> { RetornaImagemBoleto(doc, Convert.ToInt32(lancamento.IdTributo)) };

            grf.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            grf.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            grf.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            grf.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);
            grf.Titulo = (Session["TituloGuia"] as string);
            grf.ListaLancamentos = Session["LancamentosGuia"] as List<DaParcelamentoCDL.Lancamento>;

            grf.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            grf.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.Flush();
            Response.End();
        }

        private void geraBoleto()
        {
            //ParansBancoFichaCompCDL paransBanco = null;

            //if (Session["ParansBanco"] != null)
            //    paransBanco = (ParansBancoFichaCompCDL)Session["ParansBanco"];

            //IBoletoFEESC boleto = null;

            //if (paransBanco != null && paransBanco.Banco.Codigo.Equals("237"))
            //    boleto = new Boleto2016();
            //else
            //    boleto = new BoletoNovo();

            //boleto.CadastrosParcelamento = (string)Session["Cadastros"];
            //boleto.InformacoesParcelamento = null;
            //boleto.Imagem = (byte[])Session["ImagemBoleto"];
            //boleto.Parcelas = (string)Session["ParcelaSelecionada"];
            //boleto.GerarBoleto(paransBanco, (LancamentoCDL)Session["LancamentoBoleto"], (DocArrecadacaoCDL)Session["DocBoleto"], false, null);

            /*FEESC.Report.Siatu.Boleto.Boleto Boleto = new FEESC.Report.Siatu.Boleto.Boleto();
            Boleto.CadastrosParcelamento = (string)Session["Cadastros"];
            Boleto.InformacoesParcelamento = null;
            Boleto.Imagem = (byte[])Session["ImagemBoleto"];
            Boleto.Parcelas = (string)Session["ParcelaSelecionada"];
            Boleto.GeraBoleto((TributoCDL)Session["TributoBoleto"], (LancamentoCDL)Session["LancamentoBoleto"], (DocArrecadacaoCDL)Session["DocBoleto"], false, null);*/

            //MemoryStream mem = new MemoryStream();
            //boleto.GetXtraReport().ExportToPdf(mem);
            //byte[] rel = mem.ToArray();
            //mem.Flush();
            //mem.Close();
            ParametrosGuiaPadraoMaxicredito parametros = new ParametrosGuiaPadraoMaxicredito() { DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"] };

            byte[] rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(parametros,ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaPdfBoleto);
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }

        private void geraGuiaRecolhimentoGuiaDA()
        {
            byte[] rel = (Session["ByteBoleto"] as byte[]);

            Response.Buffer = true;
            Response.Clear();

            //Response.ContentType = "text/pdf";
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

            Response.BinaryWrite(rel);
            Response.Flush();
            Response.End();
        }

        private void geraGuiaRecolhimento()
        {
            // Osvaldo
            //GuiaRecolhimento gr = new GuiaRecolhimento();
            //DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            //LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            //gr.Carne = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamento(lancamento.Id);
            //gr.Parcelas = Singleton<ParcelaDocArrecadacaoBLL>.Instance.retornaParcelasDocArrecadacao(da.Id);
            //gr.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;
            //gr.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            //gr.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            //gr.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            //gr.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            //gr.Titulo = (Session["TituloGuia"] as string);
            //gr.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);

            //gr.GerarRelatorio();

            //MemoryStream mem = new MemoryStream();
            //gr.ExportToPdf(mem);
            //byte[] rel = mem.ToArray();

            List<ParcelaParametroMaxicredito> listaParcelas = new List<ParcelaParametroMaxicredito>();
            string[] parcelasSelecionadas = (Session["ParcelaSelecionada"] as string).Split(',');
            foreach (var idParcelaSelecionada in parcelasSelecionadas)
            {
                ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(Convert.ToInt32(idParcelaSelecionada));
                listaParcelas.Add(new ParcelaParametroMaxicredito()
                {
                    Vencimento = parc.DataVencimento,
                    Desconto = Convert.ToDouble(parc.Desconto),
                    Juros = Convert.ToDouble(parc.JurosAmortizacao),
                    PrincipalAtualizado = Convert.ToDouble(parc.ValorAutenticado),
                    SubTotal = Convert.ToDouble(parc.ValorAutenticado + parc.JurosAmortizacao - parc.Desconto),
                    NumeroParcela = parc.NroParcela.ToString(),
                });
            }


            byte[] rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
            {
                IdTributo = (Session["TributoBoleto"] as TributoCDL).Id,
                IdPessoa = ((DocArrecadacaoCDL)Session["DocBoleto"]).Id,
                CpfCnpj = ((DocArrecadacaoCDL)Session["DocBoleto"]).Pessoa.CpfCnpj,
                DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"],
                Parcelas = listaParcelas,
                CustasCartorio = 0.00
            }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);


            // Osvaldo
            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

            Response.BinaryWrite(rel);
            Response.Flush();
            Response.End();

            /* mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();*/
        }

        private void geraGuiaRecolhimentoISS()
        {
            //GuiaRecolhimentoISSHomolog gr = new GuiaRecolhimentoISSHomolog();
            //DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            //LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            //int idCarne = (int)Session["idParcelamentoISS"];
            //gr.Carne = Singleton<ViLancamentoCarneBLL>.Instance.RetornaLancamentoCarnePorIdLancamentoIdCarne(lancamento.Id, idCarne);
            //gr.Parcelas = Singleton<ParcelaDocArrecadacaoBLL>.Instance.retornaParcelasDocArrecadacao(da.Id);
            //gr.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;
            //gr.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            //gr.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            //gr.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            //gr.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            //gr.Titulo = (Session["TituloGuia"] as string);
            //gr.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);

            //gr.GerarRelatorio();

            List<ParcelaParametroMaxicredito> listaParcelas = new List<ParcelaParametroMaxicredito>();
            string[] parcelasSelecionadas = (Session["ParcelaSelecionada"] as string).Split(',');
            foreach (var idParcelaSelecionada in parcelasSelecionadas)
            {
                ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(Convert.ToInt32(idParcelaSelecionada));
                listaParcelas.Add(new ParcelaParametroMaxicredito()
                {
                    Vencimento = parc.DataVencimento,
                    Desconto = Convert.ToDouble(parc.Desconto),
                    Juros = Convert.ToDouble(parc.JurosAmortizacao),
                    PrincipalAtualizado = Convert.ToDouble(parc.ValorAutenticado),
                    SubTotal = Convert.ToDouble(parc.ValorAutenticado + parc.JurosAmortizacao - parc.Desconto),
                    NumeroParcela = parc.NroParcela.ToString(),
                });
            }


            byte[] rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
            {
                IdTributo = (Session["TributoBoleto"] as TributoCDL).Id,
                IdPessoa = ((DocArrecadacaoCDL)Session["DocBoleto"]).Id,
                CpfCnpj = ((DocArrecadacaoCDL)Session["DocBoleto"]).Pessoa.CpfCnpj,
                DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"],
                Parcelas = listaParcelas,
                CustasCartorio = 0.00
            },ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);



            //MemoryStream mem = new MemoryStream();
            //gr.ExportToPdf(mem);
            //byte[] rel = mem.ToArray();
            //mem.Flush();
            //mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }

        private void GeraContribuicaoBatalhao()
        {
            //ContribuicaoBatalhao cb = new ContribuicaoBatalhao();
            //DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            //LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            //cb.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

            //cb.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            //cb.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            //cb.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            //cb.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            //cb.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);
            //cb.Titulo = (Session["TituloGuia"] as string);
            //cb.ListaLancamentos = Session["LancamentosGuia"] as List<DaParcelamentoCDL.Lancamento>;

            //cb.GerarRelatorio();

            //MemoryStream mem = new MemoryStream();
            //cb.ExportToPdf(mem);
            //byte[] rel = mem.ToArray();

        }

        private void geraGuiaRecolhimentoDA()
        {
            //GuiaRecolhimentoGuia gr = new GuiaRecolhimentoGuia();
            //DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            //LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            //gr.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;
            //gr.SomenteGuia = true;
            //gr.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            //gr.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            //gr.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            //gr.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            //gr.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);
            //gr.Titulo = (Session["TituloGuia"] as string);
            //gr.ListaLancamentos = Session["LancamentosGuia"] as List<DaParcelamentoCDL.Lancamento>;

            //gr.GerarRelatorio();

            //MemoryStream mem = new MemoryStream();
            //gr.ExportToPdf(mem);
            //byte[] rel = mem.ToArray();

            List<ParcelaParametroMaxicredito> listaParcelas = new List<ParcelaParametroMaxicredito>();
            string[] parcelasSelecionadas = (Session["ParcelaSelecionada"] as string).Split(',');
            foreach (var idParcelaSelecionada in parcelasSelecionadas)
            {
                ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(Convert.ToInt32(idParcelaSelecionada));
                listaParcelas.Add(new ParcelaParametroMaxicredito()
                {
                    Vencimento = parc.DataVencimento,
                    Desconto = Convert.ToDouble(parc.Desconto),
                    Juros = Convert.ToDouble(parc.JurosAmortizacao),
                    PrincipalAtualizado = Convert.ToDouble(parc.ValorAutenticado),
                    SubTotal = Convert.ToDouble(parc.ValorAutenticado + parc.JurosAmortizacao - parc.Desconto),
                    NumeroParcela = parc.NroParcela.ToString(),
                });
            }


            byte[] rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
            {
                IdTributo = (Session["TributoBoleto"] as TributoCDL).Id,
                IdPessoa = ((DocArrecadacaoCDL)Session["DocBoleto"]).Id,
                CpfCnpj = ((DocArrecadacaoCDL)Session["DocBoleto"]).Pessoa.CpfCnpj,
                DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"],
                Parcelas = listaParcelas,
                CustasCartorio = 0.00
            },ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

            Response.BinaryWrite(rel);
            Response.Flush();
            Response.End();

            // ANTIGO
            /*
                        mem.Flush();
                        mem.Close();
                        Response.Clear();
                        Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
                        Response.AddHeader("Content-Length", rel.Length.ToString());
                        Response.ContentType = "application/pdf";
                        Response.BinaryWrite(rel);
                        Response.End();

                        // SAI DAQUI

                        MemoryStream mem = new MemoryStream();
                        gr.ExportToPdf(mem);
                        byte[] rel = mem.ToArray();

                        // Osvaldo
                        Response.Buffer = true;
                        Response.Clear();

                        Response.ContentType = "text/pdf";
                        Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                        Response.BinaryWrite(rel);
                        Response.Flush();
                        Response.End();*/
        }

        private void geraParcelaDA()
        {
            LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            DocArrecadacaoCDL docArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];

            InformacoesBoleto relBoleto = new InformacoesBoleto(lancamento,
                                                                   docArrecadacao,
                                                                    (DaParcelamentoCDL)Session["ParcelamentoBoleto"],
                                                                    1, true, (string)Session["ListaExercicios"]);
            relBoleto.LogoBanco = (Session["ImagemBoleto"] as byte[]);

            List<byte[]> imagens = new List<byte[]>();
            imagens.Add(ApiSiatuDocumentos.Instance.RetornaRelatorio(
                new ParametrosGuiaPadraoMaxicredito()
                {
                    DocArrecadacao = docArrecadacao,
                    IdTributo = Convert.ToInt32(lancamento.IdTributo),
                    IdPessoa = docArrecadacao.Pessoa != null ? docArrecadacao.Pessoa.Id : lancamento.Pessoa.Id
                },
                ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaImagemBoleto));

            relBoleto.imagensBoleto = imagens;

            MemoryStream mem = new MemoryStream();
            relBoleto.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}
