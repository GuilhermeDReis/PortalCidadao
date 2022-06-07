using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.Util;
using FEESC.Framework;
using System.Text;
using System.IO;
using FEESC.Report.Siatu.CND;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Web.App.Pages.Siatu.CND
{

    public partial class ConsultaCND : System.Web.UI.Page
    {

        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    if (Session["OBJ_CND"] == null)
        //        Response.Redirect("AutenticidadeCND.aspx");

        //    WebCNDCDL wcnd = (WebCNDCDL)Session["OBJ_CND"];
        //    //ViPessoaTodasCDL pes = (ViPessoaTodasCDL)Session["OBJ_PESSOA"];
        //    IList<ViPessoaTodasCDL> pes = null;
        //    if ((IList<ViPessoaTodasCDL>)Session["OBJ_PESSOA"] != null)
        //    {
        //        if (((IList<ViPessoaTodasCDL>)Session["OBJ_PESSOA"]).Count > 0)
        //            pes = (IList<ViPessoaTodasCDL>)Session["OBJ_PESSOA"];
        //    }
        //    ViImovelCDL imovel = (ViImovelCDL)Session["OBJ_IMOVEL"];

        //    WebCNDCDL[] lista = new WebCNDCDL[1];
        //    lista[0] = wcnd;

        //    ReportDataSource ds = new ReportDataSource();
        //    ds.Value = lista;
        //    ds.Name = "WebCNDCDL";

        //    ReportViewerCND.LocalReport.DataSources.Clear();
        //    ReportViewerCND.LocalReport.DataSources.Add(ds);

        //    List<ReportParameter> p = new List<ReportParameter>();
        //    p.Add(new ReportParameter("TipoCertidao", wcnd.TipoWebCND.Descricao));
        //    p.Add(new ReportParameter("HoraEmissao", wcnd.DataEmissao.ToString("HH:mm:ss")));
        //    if (pes != null)
        //    {
        //            p.Add(new ReportParameter("Label_Nome", "Nome:"));
        //            p.Add(new ReportParameter("Nome", pes[0].Nome));


        //            List<string> ListaEndereco = new List<string>();
        //            List<string> ListaCMC = new List<string>();
        //            for (int i = 0; i < pes.Count; i++)
        //            {
        //                String endereco = "";
        //                if (pes[i].EnderecoFisico == null)
        //                {
        //                    endereco = String.Format("{0} {1}", pes[i].EnderecoCorrespondencia.Endereco, pes[i].EnderecoCorrespondencia.Numero);
        //                    if (pes[i].EnderecoCorrespondencia.Complemento != null)
        //                        endereco += ", " + pes[i].EnderecoCorrespondencia.Complemento;
        //                    if (pes[i].EnderecoCorrespondencia.Bairro != null)
        //                        endereco += ", " + pes[i].EnderecoCorrespondencia.Bairro;
        //                    endereco += ", " + pes[i].EnderecoCorrespondencia.Municipio + " - " + pes[i].EnderecoCorrespondencia.Estado;
        //                    if (pes[i].Cep != null)
        //                        endereco += ", CEP " + FormatacaoUtil.FormataCEP(pes[i].EnderecoCorrespondencia.Cep);
        //                }
        //                else
        //                {
        //                    endereco = pes[i].Logradouro + " " + pes[i].Numero;
        //                    if (pes[i].Complemento != null)
        //                        endereco += ", " + pes[i].Complemento;
        //                    if (pes[i].Bairro != null)
        //                        endereco += ", " + pes[i].Bairro;
        //                    endereco += ", " + pes[i].Municipio + " - " + pes[i].Estado;
        //                    if (pes[i].Cep != null)
        //                        endereco += ", CEP " + FormatacaoUtil.FormataCEP(pes[i].Cep);
        //                }

        //                PessoaSituacaoAlvaraCDL PesSitAlvara = Singleton<PessoaSituacaoAlvaraBLL>.Instance.RetornaSituacaoAlvaraPessoa(pes[i].IdPessoaSituacaoAlvara);
        //                if (PesSitAlvara != null)
        //                    endereco = String.Format("{0}  - {1}", endereco, PesSitAlvara.Descricao);
        //                ListaEndereco.Add(endereco);
        //                ListaCMC.Add(pes[i].Cmc);
        //                // {
        //                //     ListaCMC.Add("");
        //                //     p.Add(new ReportParameter("Label_CMC_InscrMunicipal", ""));
        //                //     p.Add(new ReportParameter("CMC_InscrMunicipal", ""));
        //                // }

        //            }

        //            //p.Add(new ReportParameter("Endereco", ListaEndereco.ToArray() ));
        //            p.Add(new ReportParameter("Label_CMC_InscrMunicipal", "CMC:"));
        //            string CmcImpresso = null;
        //            string EndImpresso = null;

        //            foreach (string EndI in ListaEndereco) // Display for verification
        //            {
        //                EndImpresso = EndImpresso + EndI + "\n";
        //            }

        //            if (ListaCMC.Count > 0)
        //            {

        //                foreach (string CmcImp in ListaCMC) // Display for verification
        //                {
        //                    CmcImpresso = CmcImpresso + CmcImp + "\n";
        //                }
        //            }
        //            else
        //            {
        //                p.Add(new ReportParameter("Label_CMC_InscrMunicipal", ""));
        //                p.Add(new ReportParameter("CMC_InscrMunicipal", ""));
        //            }
        //            p.Add(new ReportParameter("CMC_InscrMunicipal", CmcImpresso));
        //            p.Add(new ReportParameter("Endereco", EndImpresso));

        //            if (pes[0].Tipo == "PF" || pes[0].Tipo == "PFC")
        //            {
        //                p.Add(new ReportParameter("Label_Doc_NumCadastro", "CPF:"));
        //                p.Add(new ReportParameter("Doc_NumCadastro", FormatacaoUtil.FormataCpfCnpj(pes[0].CpfCnpj)));
        //            }
        //            else
        //            {
        //                p.Add(new ReportParameter("Label_Doc_NumCadastro", "CNPJ:"));
        //                p.Add(new ReportParameter("Doc_NumCadastro", FormatacaoUtil.FormataCpfCnpj(pes[0].CpfCnpj)));
        //            }

        //    }
        //    else if (imovel != null)
        //    {
        //        p.Add(new ReportParameter("Label_Nome", "Requerente:"));
        //        p.Add(new ReportParameter("Nome", (String)Session["Requerente"]));
        //        p.Add(new ReportParameter("Label_CMC_InscrMunicipal", "Insc. Municipal:"));
        //        p.Add(new ReportParameter("CMC_InscrMunicipal", FormatacaoUtil.FormataInscricaoCadastral(imovel.InscricaoCadastral)));
        //        p.Add(new ReportParameter("Label_Doc_NumCadastro", "Nº Cadastro:"));
        //        p.Add(new ReportParameter("Doc_NumCadastro", imovel.NumeroCadastro.ToString()));

        //        String endereco = imovel.LogradouroImovel + " " + imovel.NumeroImovel;
        //        if (imovel.ComplementoImovel != null)
        //            endereco += ", " + imovel.ComplementoImovel;
        //        if (imovel.BairroImovel != null)
        //            endereco += ", " + imovel.BairroImovel;
        //        endereco += ", " + imovel.CidadeImovel + " - " + imovel.UfImovel;
        //        if (imovel.CepImovel != null)
        //            endereco += ", CEP " + FormatacaoUtil.FormataCEP(imovel.CepImovel);
        //        p.Add(new ReportParameter("Endereco", endereco));
        //    }

        //    string mimeType = null;
        //    string encoding = null;
        //    string fileNameExtension = null;
        //    string[] streams = null;
        //    Warning[] warnings = null;
        //    ReportViewerCND.LocalReport.SetParameters(p);
        //    byte[] bytes = ReportViewerCND.LocalReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

        //    Response.Buffer = true;
        //    Response.Clear();

        //    Response.ContentType = "text/pdf";
        //    Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", wcnd.NumeroCND));

        //    Response.BinaryWrite(bytes);
        //    Response.Flush();
        //    Response.End();


        //    //MemoryStream streamRelatorio = new MemoryStream();
        //    //byte[] bytes;
        //    //Report.WebCND cnd = new Report.WebCND();
        //    //cnd.WebCNDCDL = wcnd;
        //    //cnd.ExportToPdf(streamRelatorio);
        //    //bytes = streamRelatorio.GetBuffer();
        //    //Response.Buffer = true;
        //    //Response.ContentType = "text/pdf";
        //    //Response.AddHeader("Content-Disposition", String.Format("attachment;filename={0}.pdf", wcnd.NumeroCND));
        //    //Response.BinaryWrite(bytes);
        //    //Response.Flush();

        //    //ReportViewerCND.DataBind();
        //    //ReportViewerCND.LocalReport.Refresh();
        //}
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["OBJ_CND"] == null)
                Response.Redirect("AutenticidadeCND.aspx");

            WebCNDCDL wcnd = (WebCNDCDL)Session["OBJ_CND"];

            if (wcnd.IdItbi != null)
            {
                PrintCNDITBIRenovar();
            }
            else
            {
                //ViPessoaTodasCDL pes = (ViPessoaTodasCDL)Session["OBJ_PESSOA"];
                IList<ViPessoaTodasCDL> listaPessoa = null;
                if ((IList<ViPessoaTodasCDL>)Session["OBJ_PESSOA"] != null)
                {
                    if (((IList<ViPessoaTodasCDL>)Session["OBJ_PESSOA"]).Count > 0)
                        listaPessoa = (IList<ViPessoaTodasCDL>)Session["OBJ_PESSOA"];
                }
                ViImovelCDL imovel = (ViImovelCDL)Session["OBJ_IMOVEL"];
                string nomeCnd = "";
                string nomePessoaMatriz = "";
                string docNumeroCadastroCnd = "";
                var tipoRegistroCnd = WebCND.TipoRegistroCND.Pessoa;
                var enderecoCnd = new StringBuilder();
                var enderecoPessoaMatriz = new StringBuilder();
                var cmcCnd = new StringBuilder();
                string situacao = "";

                if (listaPessoa != null)
                {
                    tipoRegistroCnd = WebCND.TipoRegistroCND.Pessoa;
                    nomeCnd = listaPessoa[0].Nome;
                    docNumeroCadastroCnd = FormatacaoUtil.FormataCpfCnpj(listaPessoa[0].CpfCnpj);
                    int qtdPessoaAtiva = 0;
                    foreach (var pes in listaPessoa)
                    {
                        if (pes.IdEnderecoCorrespondencia != 0 || pes.IdEnderecoFisico != 0) 
                        {
                            situacao = String.IsNullOrEmpty(pes.Situacao) ? "ATIVO/NORMAL" : pes.Situacao.ToUpper();


                            //enderecoCnd.AppendLine(enderecoPessoa.ToString());
                            var enderecoPessoa = ObterEnderecoPessoa(pes);

                            //if (enderecoPessoa == null)
                            //{
                            //    (Master as Page).MostrarAviso("Não foi possível gerar a certidão. Não existe endereço físico e/ou de correspondência cadastrado.");
                            //}

                            if (situacao.Equals("ATIVO/NORMAL"))
                            {

                                //4243 - Somente considerar cadastros ativos, indepentente de ser matriz ou não
                                if (pes.IdPessoaCaracteristica == 3)
                                {//matriz
                                    enderecoPessoaMatriz = enderecoPessoa;
                                    nomePessoaMatriz = pes.Nome;
                                }

                                if (pes.IdPessoaSituacaoAlvara == 1)
                                {
                                    qtdPessoaAtiva++;

                                    //  var enderecoPessoa = ObterEnderecoPessoa(pes);

                                    if (qtdPessoaAtiva >= 2 && nomePessoaMatriz != "")
                                    {
                                        nomeCnd = nomePessoaMatriz;
                                        enderecoCnd.Clear();
                                        enderecoCnd.AppendLine(enderecoPessoaMatriz.ToString());
                                    }
                                    else
                                    {
                                        nomeCnd = pes.Nome;
                                        enderecoCnd.AppendLine(enderecoPessoa.ToString());
                                    }

                                    if (cmcCnd.Length == 0)
                                    {
                                        cmcCnd.Append(pes.Cmc);
                                    }
                                    else
                                    {
                                        cmcCnd.Append(string.Concat(", ", pes.Cmc));
                                    }
                                }
                                else
                                {
                                    tipoRegistroCnd = tipoRegistroCnd = WebCND.TipoRegistroCND.Pessoa;
                                    nomeCnd = pes.Nome;
                                    //  var enderecoPessoa = ObterEnderecoPessoa(pes);
                                    enderecoCnd.AppendLine(enderecoPessoa.ToString());
                                }
                            }
                        }
                        
                    }


                    //4243 - Caso todos os cadastros/pessoas estiverem inativos, usar-eles
                    if ((qtdPessoaAtiva == 0) && (enderecoCnd.Length == 0))
                    {
                        enderecoCnd.Clear();
                        foreach (var pes in listaPessoa)
                        {
                            var enderecoPessoa = ObterEnderecoPessoa(pes);
                            if (pes.IdPessoaCaracteristica == 3)
                            {//matriz
                                enderecoPessoaMatriz = enderecoPessoa;
                                nomePessoaMatriz = pes.Nome;
                            }

                            if (pes.IdPessoaSituacaoAlvara == 1)
                            {
                                qtdPessoaAtiva++;

                                //  var enderecoPessoa = ObterEnderecoPessoa(pes);

                                if (qtdPessoaAtiva >= 2 && nomePessoaMatriz != "")
                                {
                                    nomeCnd = nomePessoaMatriz;
                                    enderecoCnd.Clear();
                                    enderecoCnd.AppendLine(enderecoPessoaMatriz.ToString());
                                }
                                else
                                {
                                    nomeCnd = pes.Nome;
                                    enderecoCnd.AppendLine(enderecoPessoa.ToString());
                                }

                                if (cmcCnd.Length == 0)
                                {
                                    cmcCnd.Append(pes.Cmc);
                                }
                                else
                                {
                                    cmcCnd.Append(string.Concat(", ", pes.Cmc));
                                }
                            }
                            else
                            {
                                tipoRegistroCnd = tipoRegistroCnd = WebCND.TipoRegistroCND.Pessoa;
                                nomeCnd = pes.Nome;
                                //  var enderecoPessoa = ObterEnderecoPessoa(pes);
                                enderecoCnd.AppendLine(enderecoPessoa.ToString());

                            }
                        }
                    }


                }
                else if (imovel != null)
                {
                    tipoRegistroCnd = WebCND.TipoRegistroCND.Imovel;
                    nomeCnd = (String)Session["Requerente"];
                    docNumeroCadastroCnd = imovel.NumeroCadastro.ToString();
                    cmcCnd.Append(FormatacaoUtil.FormataInscricaoCadastral(imovel.InscricaoCadastral));
                    enderecoCnd.Append(imovel.LogradouroImovel).Append(" ").Append(imovel.NumeroImovel);
                    if (imovel.ComplementoImovel != null)
                        enderecoCnd.Append(", ").Append(imovel.ComplementoImovel);
                    if (imovel.BairroImovel != null)
                        enderecoCnd.Append(", ").Append(imovel.BairroImovel);
                    enderecoCnd.Append(", ").Append(imovel.CidadeImovel).Append(" - ").Append(imovel.UfImovel);
                    if (imovel.CepImovel != null)
                        enderecoCnd.Append(", CEP ").Append(FormatacaoUtil.FormataCEP(imovel.CepImovel));
                }
                var dadosRel = new WebCND.ReportData(tipoRegistroCnd, wcnd.TipoWebCND.Descricao, nomeCnd, docNumeroCadastroCnd,
                    cmcCnd.ToString(), enderecoCnd.ToString(), wcnd.TextoCND, wcnd.NumeroCND, wcnd.AssinaturaDigital, wcnd.DataEmissao, wcnd.DataValidade);

                MemoryStream streamRelatorio = new MemoryStream();
                byte[] bytes;
                var cnd = new WebCND(dadosRel);
                cnd.ExportToPdf(streamRelatorio);
                bytes = streamRelatorio.GetBuffer();

                Response.Buffer = true;
                Response.Clear();

                Response.ContentType = "text/pdf";
                Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", wcnd.NumeroCND));

                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();


                //MemoryStream streamRelatorio = new MemoryStream();
                //byte[] bytes;
                //Report.WebCND cnd = new Report.WebCND();
                //cnd.WebCNDCDL = wcnd;
                //cnd.ExportToPdf(streamRelatorio);
                //bytes = streamRelatorio.GetBuffer();
                //Response.Buffer = true;
                //Response.ContentType = "text/pdf";
                //Response.AddHeader("Content-Disposition", String.Format("attachment;filename={0}.pdf", wcnd.NumeroCND));
                //Response.BinaryWrite(bytes);
                //Response.Flush();

                //ReportViewerCND.DataBind();
                //ReportViewerCND.LocalReport.Refresh();
            }
        }

        private void PrintCNDITBIRenovar()
        {
            WebCNDCDL wcnd = (WebCNDCDL)Session["OBJ_CND"];
            ImovelCDL imovel = Singleton<ImovelBLL>.Instance.SelectByKey(wcnd.IdImovel);

            ViEnderecoCDL end = Singleton<ViEnderecoBLL>.Instance.GetEnderecoFisicoPorImovel(imovel.Id.ToString());

            string docNumeroCadastroCnd = "";
            var enderecoCnd = new StringBuilder();

            docNumeroCadastroCnd = imovel.NumeroCadastro.ToString();
            enderecoCnd.Append(end.ObjLogradouro.Descricao).Append(" ").Append(end.Numero);
            if (end.Complemento != null)
                enderecoCnd.Append(", ").Append(end.Complemento);
            if (end.ObjBairro != null)
                enderecoCnd.Append(", ").Append(end.ObjBairro.Descricao);
            enderecoCnd.Append(", ").Append(end.Municipio).Append(" - ").Append(end.Estado);
            if (end.Cep != null)
                enderecoCnd.Append(", CEP ").Append(FormatacaoUtil.FormataCEP(end.Cep));

            var dadosRel = new WebCNDITBIRenovar.ReportData(docNumeroCadastroCnd,
                                                            wcnd.IdItbi.ToString(),
                                                            enderecoCnd.ToString(),
                                                            wcnd.TextoCND,
                                                            wcnd.NumeroCND,
                                                            wcnd.AssinaturaDigital,
                                                            wcnd.DataEmissao,
                                                            wcnd.DataValidade);

            MemoryStream streamRelatorio = new MemoryStream();
            byte[] bytes;
            var cnd = new WebCNDITBIRenovar(dadosRel);
            cnd.ExportToPdf(streamRelatorio);
            bytes = streamRelatorio.GetBuffer();

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", wcnd.NumeroCND));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }

        private static StringBuilder ObterEnderecoPessoa(ViPessoaTodasCDL pes)
        {
            var enderecos = new StringBuilder();
            if (pes.EnderecoFisico == null)
            {
                var end = pes.EnderecoCorrespondencia;
                enderecos.Append(end.Endereco.Trim()).Append(" ").Append(end.Numero);

                if (!string.IsNullOrWhiteSpace(end.Complemento))
                    enderecos.Append(", ").Append(end.Complemento.Trim());
                if (!string.IsNullOrWhiteSpace(end.Bairro))
                    enderecos.Append(", ").Append(end.Bairro.Trim());

                if (!string.IsNullOrWhiteSpace(pes.Municipio))
                    enderecos.Append(", ").Append(pes.Municipio.Trim());

                if (!string.IsNullOrWhiteSpace(pes.Estado))
                    enderecos.Append(" - ").Append(pes.Estado.Trim());


                if (!string.IsNullOrWhiteSpace(pes.Cep))
                    enderecos.Append(", CEP ").Append(FormatacaoUtil.FormataCEP(end.Cep).Trim());
            }
            else
            {
                enderecos.Append(pes.Logradouro.Trim()).Append(" ").Append(pes.Numero);
                if (!string.IsNullOrWhiteSpace(pes.Complemento))
                    enderecos.Append(", ").Append(pes.Complemento.Trim());
                if (!string.IsNullOrWhiteSpace(pes.Bairro))
                    enderecos.Append(", ").Append(pes.Bairro.Trim());

                if (!string.IsNullOrWhiteSpace(pes.Municipio))
                    enderecos.Append(", ").Append(pes.Municipio.Trim());

                if (!string.IsNullOrWhiteSpace(pes.Estado))
                    enderecos.Append(" - ").Append(pes.Estado.Trim());

                if (!string.IsNullOrWhiteSpace(pes.Cep))
                    enderecos.Append(", CEP ").Append(FormatacaoUtil.FormataCEP(pes.Cep.Trim()));
            }
            return enderecos;
        }
    }
}