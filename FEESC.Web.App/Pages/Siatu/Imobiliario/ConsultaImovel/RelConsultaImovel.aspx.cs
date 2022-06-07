using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.List;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.Text;


namespace FEESC.Web.App.Pages.Siatu.Imobiliario.ConsultaImovel {
    public partial class RelConsultaImovel : System.Web.UI.Page {
        protected void Page_Load(object sender, EventArgs e) {
            CriaReportDatasource();
            }

        private void CriaReportDatasource() {
            List<ViImovelCDL> listimovel = new List<ViImovelCDL>();
            List<ViLoteCDL> listLote = new List<ViLoteCDL>();
            List<ViImovelUnidadeCDL> listUnidades = new List<ViImovelUnidadeCDL>();
            IList<ViImovelUnidadeCDL> unidadesImob = new List<ViImovelUnidadeCDL>();
            listimovel.Add(RetornaImovel());
            if (listimovel.Count > 0) {
                ReportDataSource dsImovel = new ReportDataSource();
                ReportDataSource dsLote = new ReportDataSource();
                ReportDataSource dsUnidade = new ReportDataSource();
                listLote.Add(Singleton<ViLoteBLL>.Instance.SelectByKey(listimovel[0].IdLote));
                unidadesImob = Singleton<ViImovelUnidadeBLL>.Instance.SelectUnidadeAtivaByImovel(listimovel[0].Id);

                foreach (ViImovelUnidadeCDL unid in unidadesImob) {
                    listUnidades.Add(unid);
                    }

                StringBuilder str = new StringBuilder();
                str.Append("Testada Principal: " + listLote[0].LogradouroTestada1.Descricao + "  -  metragem: " + listLote[0].TestadaPrincipal.ToString());

                if (listLote[0].LogradouroTestada2 != null) {
                    str.AppendLine();
                    str.Append("Testada 2: " + listLote[0].LogradouroTestada2.Descricao + "  -  metragem: " + listLote[0].MedidaTestada2.ToString());
                    }

                if (listLote[0].LogradouroTestada3 != null) {
                    str.AppendLine();
                    str.Append("Testada 3: " + listLote[0].LogradouroTestada3.Descricao + "  -  metragem: " + listLote[0].MedidaTestada3.ToString());
                    }

                if (listLote[0].LogradouroTestada4 != null) {
                    str.AppendLine();
                    str.Append("Testada 4: " + listLote[0].LogradouroTestada4.Descricao + "  -  metragem: " + listLote[0].MedidaTestada4.ToString());
                    }

                dsImovel.Value = listimovel;
                dsImovel.Name = "ViImovelCDL";
                dsLote.Value = listLote;
                dsLote.Name = "ViLoteCDL";
                dsUnidade.Value = listUnidades;
                dsUnidade.Name = "ViImovelUnidadeCDL";

                ReportParameter[] RptParameters = new ReportParameter[1];
                RptParameters[0] = new ReportParameter("strTestada", str.ToString());
                ReportViewer1.LocalReport.SetParameters(RptParameters);

                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(dsImovel);
                ReportViewer1.LocalReport.DataSources.Add(dsLote);
                ReportViewer1.LocalReport.DataSources.Add(dsUnidade);
                ReportViewer1.DataBind();
                ReportViewer1.LocalReport.Refresh();


                string mimeType = null;
                string encoding = null;
                string fileNameExtension = null;
                string[] streams = null;
                Warning[] warnings = null;

                //ReportViewer1.LocalReport.SetParameters(RptParameters);
                byte[] bytes = ReportViewer1.LocalReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
                Response.Buffer = true;
                Response.Clear();

                Response.ContentType = "text/pdf";
                Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}.pdf", "Relatório de Imóveis"));

                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();

                }
            }
        private ViImovelCDL RetornaImovel() {
            int idImovel = Convert.ToInt32(this.Page.Request.Params["ID"]);
            if (idImovel != 0)
                return Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());
            return null;
            }
        }
    }
