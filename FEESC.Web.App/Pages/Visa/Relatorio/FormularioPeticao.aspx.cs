using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;
using System.IO;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Relatorio
{
    public partial class FormularioPeticao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //CriaRelatorio();
            //CriaRelatorioPDF(ReportViewer1.LocalReport);

            FEESC.Report.Visa.AlvaraSanitario.FormularioPeticao Relatorio =
                new FEESC.Report.Visa.AlvaraSanitario.FormularioPeticao();
            //var a = Request.Params["ID"];
            var tpProc = Request.Params["tpProc"];
            Relatorio.AlvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["ID"])));
            Relatorio.TipoProcesso = (enumTipoProcessoVisa)Convert.ToInt32(tpProc.ToString());
            Relatorio.CarregarDados();

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=FormularioDePeticao.pdf");
            HttpContext.Current.Response.AddHeader("Content-Length", rel.Length.ToString());
            HttpContext.Current.Response.ContentType = "application/octet-stream";
            HttpContext.Current.Response.BinaryWrite(rel);
            HttpContext.Current.Response.End();
        }

        private void CriaRelatorioPDF(LocalReport pRelatorio)
        {
            string mimeType = null;
            string encoding = null;
            string fileNameExtension = null;
            string[] streams = null;
            Warning[] warnings = null;
            byte[] bytes = pRelatorio.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "text/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "Relatório" + this.Page.Title));

            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }

        private ProcessoCDL RetornaProcesso()
        {
            int idProcesso = Convert.ToInt32(Session["Processo_ID"]);
            return Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
        }

        private void CriaRelatorio()
        {
            ProcessoCDL processo = RetornaProcesso();
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(RetornaDataSourcePessoa(processo));
            ReportViewer1.LocalReport.DataSources.Add(RetornaDataSourceResp(processo));
            ReportViewer1.LocalReport.SetParameters(RetornaParametros(processo));
            ReportViewer1.LocalReport.Refresh();
        }

        private IList<ReportParameter> RetornaParametros(ProcessoCDL processo)
        {
            IList<ReportParameter> parametros = new List<ReportParameter>();

            PreencheParametroItens(processo, parametros);

            return parametros;
        }

        private ReportDataSource RetornaDataSourceResp(ProcessoCDL processo)
        {
            IList<AlvaraSanitarioCDL> alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByProcesso(processo);

            ReportDataSource ds = new ReportDataSource();
            IList<ResponsavelTecnicoCDL> dsResp = new List<ResponsavelTecnicoCDL>();
            if (alvara.Count > 0)
            {
                if (alvara[0].Tecnicos != null)
                    foreach (ResponsavelTecnicoCDL resp in alvara[0].Tecnicos)
                    {
                        dsResp.Add(resp);
                    }
                /*
                if (alvara[0].TipoProcesso.Id != 42)
                {
                    foreach (ResponsavelTecnicoCDL resp in alvara[0].Tecnicos)
                    {
                        dsResp.Add(resp);
                    }
                }
                else
                {
                    foreach (ResponsavelTecnicoCDL resp in alvara[0].TecnicosBaixados)
                    {
                        dsResp.Add(resp);
                    }
                }*/
            }
            ds.Name = "ResponsavelTecnicoCDL";
            ds.Value = dsResp;
            return ds;
        }

        private ReportDataSource RetornaDataSourcePessoa(ProcessoCDL processo)
        {
            ViPessoaTodasCDL pes = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(processo.IdPessoa);
            IList<ViPessoaTodasCDL> pessoa = new List<ViPessoaTodasCDL>();
            pessoa.Add(pes);
            ReportDataSource ds = new ReportDataSource("ViPessoaTodasCDL");
            ds.Value = pessoa;
            return ds;
        }

        private void PreencheParametroItens(ProcessoCDL processo, IList<ReportParameter> parametros)
        {
            /*0*/
            parametros.Add(new ReportParameter("tipo1", ""));
            /*1*/
            parametros.Add(new ReportParameter("tipo2", ""));
            /*2*/
            parametros.Add(new ReportParameter("tipo3", ""));
            /*3*/
            parametros.Add(new ReportParameter("tipo4", ""));
            /*4*/
            parametros.Add(new ReportParameter("tipo5", ""));
            /*5*/
            parametros.Add(new ReportParameter("tipo6", ""));
            /*6*/
            parametros.Add(new ReportParameter("tipo7", ""));
            /*7*/
            parametros.Add(new ReportParameter("tipo8", ""));
            /*8*/
            parametros.Add(new ReportParameter("tipo9", ""));
            /*9*/
            parametros.Add(new ReportParameter("tipo10", ""));
            /*10*/
            parametros.Add(new ReportParameter("tipo11", ""));
            /*11*/
            parametros.Add(new ReportParameter("tipo12", ""));
            /*12*/
            parametros.Add(new ReportParameter("tipo13", ""));
            /*13*/
            parametros.Add(new ReportParameter("tipo14", ""));
            /*14*/
            parametros.Add(new ReportParameter("tipo15", ""));
            /*15*/
            parametros.Add(new ReportParameter("tipo16", ""));
            /*16*/
            parametros.Add(new ReportParameter("tipo17", ""));
            /*17*/
            parametros.Add(new ReportParameter("tipo18", ""));
            /*18*/
            parametros.Add(new ReportParameter("tipo19", ""));
            /*19*/
            parametros.Add(new ReportParameter("tipo20", ""));
            /*20*/
            parametros.Add(new ReportParameter("tipo21", ""));
            /*21*/
            parametros.Add(new ReportParameter("tipo22", ""));
            /*22*/
            parametros.Add(new ReportParameter("tipo23", ""));
            /*23*/
            parametros.Add(new ReportParameter("tipo24", ""));
            /*24*/
            parametros.Add(new ReportParameter("tipo25", ""));
            /*25*/
            parametros.Add(new ReportParameter("tipo26", ""));
            /*26*/
            parametros.Add(new ReportParameter("tipoOutros", ""));
            /*27*/
            parametros.Add(new ReportParameter("tipo27", ""));
            /*28*/
            parametros.Add(new ReportParameter("tipo28", ""));
            /*29*/
            parametros.Add(new ReportParameter("tipo29", ""));
            /*30*/
            parametros.Add(new ReportParameter("tipo30", ""));
            /*31*/
            parametros.Add(new ReportParameter("tipo31", ""));
            /*32*/
            parametros.Add(new ReportParameter("tipo32", ""));
            /*33*/
            parametros.Add(new ReportParameter("tipo33", ""));
            /*34*/
            parametros.Add(new ReportParameter("tipo34", ""));
            /*35*/
            parametros.Add(new ReportParameter("tipo35", ""));
            /*36*/
            parametros.Add(new ReportParameter("tipo36", ""));
            /*37*/
            parametros.Add(new ReportParameter("tipo37", ""));
            /*38*/
            parametros.Add(new ReportParameter("tipo38", ""));
            /*39*/
            parametros.Add(new ReportParameter("tipo39", ""));
            /*40*/
            parametros.Add(new ReportParameter("tipo40", ""));
            /*41*/
            parametros.Add(new ReportParameter("tipo41", ""));
            /*42*/
            parametros.Add(new ReportParameter("tipo42", ""));
            /*43*/
            parametros.Add(new ReportParameter("tipo43", ""));
            /*44*/
            parametros.Add(new ReportParameter("tipo44", ""));
            /*45*/
            parametros.Add(new ReportParameter("tipo45", ""));
            /*46*/
            parametros.Add(new ReportParameter("NumAlvara", ""));
            /*47*/
            parametros.Add(new ReportParameter("DataEmissao", ""));
            /*48*/
            parametros.Add(new ReportParameter("DataValidade", ""));
            /*49*/
            parametros.Add(new ReportParameter("Atos", ""));
            /*50*/
            parametros.Add(new ReportParameter("RepresentanteLegal1", ""));
            /*51*/
            parametros.Add(new ReportParameter("CPF1", ""));
            /*52*/
            parametros.Add(new ReportParameter("RepresentanteLegal2", ""));
            /*53*/
            parametros.Add(new ReportParameter("CPF2", ""));
            /*54*/
            parametros.Add(new ReportParameter("Contabilidade", ""));
            /*55*/
            parametros.Add(new ReportParameter("FoneContabilidade", ""));
            /*56*/
            parametros.Add(new ReportParameter("CPFPESSOA", ""));
            /*57*/
            parametros.Add(new ReportParameter("CNPJPESSOA", ""));
            /*58*/
            parametros.Add(new ReportParameter("PLACA", ""));
            /*59*/
            parametros.Add(new ReportParameter("MODELO", ""));
            /*60*/
            parametros.Add(new ReportParameter("RENAVAM", ""));

            IList<AlvaraSanitarioCDL> alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByProcesso(processo);
            IList<LicencaTransporteCDL> licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByProcesso(processo);

            //classe de produtos que a empresa irá trabalhar
            IList<VsClasseProdutoEmpresaCDL> listaclasse = Singleton<VsClasseProdutoEmpresaBLL>.Instance.ListaClasseProcesso(processo.Id);
            foreach (VsClasseProdutoEmpresaCDL classe in listaclasse)
            {
                parametros[classe.Id - 1].Values[0] = "x";
            }

            string outraclasse = Singleton<VsClasseProdutoEmpresaBLL>.Instance.OutraClasseProcesso(processo.Id);
            if (!String.IsNullOrEmpty(outraclasse))
            {
                parametros[25].Values[0] = "x";
                parametros[26].Values[0] = outraclasse.ToString();
            }

            int idcontador = 0;
            if (alvara.Count > 0)
            {
                idcontador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alvara[0].Pessoa.Id);

                //tipo processo
                if ((alvara[0].TipoProcesso.Id == 2) || (alvara[0].TipoProcesso.Id == 3))
                    parametros[38].Values[0] = "x";
                else if (alvara[0].TipoProcesso.Id == 7)
                    parametros[39].Values[0] = "x";
                else if ((alvara[0].TipoProcesso.Id == 42) || (alvara[0].TipoProcesso.Id == 61) || (alvara[0].TipoProcesso.Id == 10))
                    parametros[40].Values[0] = "x";

                //assunto
                if (alvara[0].TipoProcesso.Id == 2)
                    parametros[27].Values[0] = "x";
                else if (alvara[0].TipoProcesso.Id == 3)
                    parametros[28].Values[0] = "x";
                else if (alvara[0].TipoProcesso.Id == 7)
                    parametros[29].Values[0] = "x";
                else if (alvara[0].TipoProcesso.Id == 42)
                    parametros[33].Values[0] = "x";
                else if (alvara[0].TipoProcesso.Id == 10)
                    parametros[32].Values[0] = "x";

                //identificação da empresa
                if (alvara[0].NumeroAlvara != null)
                    parametros[46].Values[0] = alvara[0].NumeroAlvara.ToString() + "/" + alvara[0].Exercicio.ToString();

                if (alvara[0].DataEmissao != null)
                    parametros[47].Values[0] = alvara[0].DataEmissao.Value.Date.ToString("dd/MM/yyyy");

                if (alvara[0].DataValidade != null)
                    parametros[48].Values[0] = alvara[0].DataValidade.Value.Date.ToString("dd/MM/yyyy");

                if ((alvara[0].Pessoa.Tipo == "PJC") || (alvara[0].Pessoa.Tipo == "PJ"))
                    parametros[57].Values[0] = alvara[0].Pessoa.CpfCnpjFormatado.ToString();
                else
                    parametros[56].Values[0] = alvara[0].Pessoa.CpfCnpjFormatado.ToString();

                //caracterização da empresa
                parametros[49].Values[0] = CriaParametrosListaAtos(alvara[0], null);

                //representação legal
                if (alvara[0].Pessoa.Socios != null)
                {
                    int cont = 1;
                    foreach (ViPessoaTodasCDL socio in alvara[0].Pessoa.Socios)
                    {
                        if (cont == 1)
                        {
                            parametros[50].Values[0] = socio.Nome;
                            if (socio.CpfCnpjFormatado != null)
                                parametros[51].Values[0] = socio.CpfCnpjFormatado;
                        }
                        else if (cont == 2)
                        {
                            parametros[52].Values[0] = socio.Nome;
                            if (socio.CpfCnpjFormatado != null)
                                parametros[53].Values[0] = socio.CpfCnpjFormatado;
                        }
                        else
                            break;
                        cont++;
                    }
                }
            }
            else if (licenca.Count > 0)
            {
                idcontador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(licenca[0].Pessoa.Id);

                //tipo processo
                if ((licenca[0].TipoProcesso.Id == 12)
                    || (licenca[0].TipoProcesso.Id == 29))
                    parametros[38].Values[0] = "x";
                else if (licenca[0].TipoProcesso.Id == 21)
                    parametros[39].Values[0] = "x";
                else if ((licenca[0].TipoProcesso.Id == 42) || (licenca[0].TipoProcesso.Id == 61)
                    || (licenca[0].TipoProcesso.Id == 10))
                    parametros[40].Values[0] = "x";

                //assunto
                if (licenca[0].TipoProcesso.Id == 12)
                    parametros[30].Values[0] = "x";
                else if (licenca[0].TipoProcesso.Id == 29)
                    parametros[28].Values[0] = "x";
                else if (licenca[0].TipoProcesso.Id == 21)
                    parametros[29].Values[0] = "x";
                else if (licenca[0].TipoProcesso.Id == 42)
                    parametros[33].Values[0] = "x";
                else if (licenca[0].TipoProcesso.Id == 10)
                    parametros[32].Values[0] = "x";

                //tipo carga
                /* if (licenca[0].TipoCarga == 1)
                     parametros[41].Values[0] = "x";
                 else if (licenca[0].TipoCarga == 2)
                     parametros[42].Values[0] = "x";
                 else if (licenca[0].TipoCarga == 3)
                     parametros[43].Values[0] = "x";
                 else if (licenca[0].TipoCarga == 4)
                     parametros[44].Values[0] = "x";
                 */
                //identificação da empresa
                if (licenca[0].NumeroLicenca != null)
                    parametros[46].Values[0] = licenca[0].NumeroLicenca.ToString() + "/" + licenca[0].Exercicio.ToString();

                if (licenca[0].DataEmissao != null)
                    parametros[47].Values[0] = licenca[0].DataEmissao.Value.Date.ToString("dd/MM/yyyy");
                else
                    parametros[47].Values[0] = "";

                if (licenca[0].DataValidade != null)
                    parametros[48].Values[0] = licenca[0].DataValidade.Value.Date.ToString("dd/MM/yyyy");

                if ((licenca[0].Pessoa.Tipo == "PJC") || (licenca[0].Pessoa.Tipo == "PJ"))
                    parametros[57].Values[0] = licenca[0].Pessoa.CpfCnpjFormatado.ToString();
                else
                    parametros[56].Values[0] = licenca[0].Pessoa.CpfCnpjFormatado.ToString();

                //caracterização da empresa
                parametros[49].Values[0] = CriaParametrosListaAtos(null, licenca[0]);

                //dados do veículo
                if (licenca[0].Placa != null)
                    parametros[58].Values[0] = licenca[0].Placa.ToString();
                if (licenca[0].Modelo != null)
                    parametros[59].Values[0] = licenca[0].Modelo.ToString();
                if (licenca[0].Renavam != null)
                    parametros[60].Values[0] = licenca[0].Renavam.ToString();

                //representação legal
                if (licenca[0].Pessoa.Socios != null)
                {
                    int cont = 1;
                    foreach (ViPessoaTodasCDL socio in licenca[0].Pessoa.Socios)
                    {
                        if (cont == 1)
                        {
                            parametros[50].Values[0] = socio.Nome;
                            if (socio.CpfCnpjFormatado != null)
                                parametros[51].Values[0] = socio.CpfCnpjFormatado;
                        }
                        else if (cont == 2)
                        {
                            parametros[52].Values[0] = socio.Nome;
                            if (socio.CpfCnpjFormatado != null)
                                parametros[53].Values[0] = socio.CpfCnpjFormatado;
                        }
                        else
                            break;
                        cont++;
                    }
                }
            }
            //contabilidade
            if (idcontador > 0)
            {
                ViPessoaTodasCDL contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idcontador);
                if (contador != null)
                {
                    parametros[54].Values[0] = contador.Nome.ToString();
                    if (contador.Telefone != null)
                        parametros[55].Values[0] = contador.Telefone.ToString();
                    else
                        parametros[55].Values[0] = "";
                }
            }
        }

        private String CriaParametrosListaAtos(AlvaraSanitarioCDL alvara, LicencaTransporteCDL licenca)
        {
            String listaAtos = "";
            if (alvara != null)
            {
                if (alvara.Atos != null)
                {
                    foreach (AtoCDL ato in alvara.Atos)
                    {
                        listaAtos += ato.Descricao + "; ";
                    }
                }
            }
            else if (licenca != null)
            {
                IList<AtoCDL> listaAtoLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(licenca.Id);
                if (listaAtoLicenca != null)
                {
                    foreach (AtoCDL ato in listaAtoLicenca)
                    {
                        listaAtos += ato.Descricao + "; ";
                    }
                }
            }
            return listaAtos;
        }
    }
}
