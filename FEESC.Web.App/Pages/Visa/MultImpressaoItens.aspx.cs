using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Visa;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Visa
{
    public partial class MultImpressaoItens : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FEESC.Report.Visa.AlvaraSanitario.MultItemImpressao Relatorio =
           new FEESC.Report.Visa.AlvaraSanitario.MultItemImpressao();
            var parametro = (MultItensImpressao)(Session["listaMult"]);

            List<LicencaTransporteCDL> listLicen = new List<LicencaTransporteCDL>();
            List<AlvaraSanitarioCDL> listAlvBaixa = new List<AlvaraSanitarioCDL>();
            List<AlvaraSanitarioCDL> listAlvIncRt = new List<AlvaraSanitarioCDL>();
            List<AlvaraSanitarioCDL> listAlv = new List<AlvaraSanitarioCDL>();
            List<VsAlvsanRespTecBaixaCDL> listAlvBaixaRt = new List<VsAlvsanRespTecBaixaCDL>();
            List<AlvaraSanitarioCDL> listBaixaRtAntiga = new List<AlvaraSanitarioCDL>();

            if (parametro.ListaLicen.Count > 0)
                listLicen = (List<LicencaTransporteCDL>)Singleton<LicencaTransporteBLL>.Instance.InstanciaListaPorId(parametro.ListaLicen);
            if (parametro.ListaAlvaraBaixa.Count > 0)
                listAlvBaixa = (List<AlvaraSanitarioCDL>)Singleton<AlvaraSanitarioBLL>.Instance.InstanciaListaPorId(parametro.ListaAlvaraBaixa);
            if (parametro.ListaAlvaraIncRt.Count > 0)
                listAlvIncRt = (List<AlvaraSanitarioCDL>)Singleton<AlvaraSanitarioBLL>.Instance.InstanciaListaPorId(parametro.ListaAlvaraIncRt);
            if (parametro.ListaAlvara.Count > 0)
                listAlv = (List<AlvaraSanitarioCDL>)Singleton<AlvaraSanitarioBLL>.Instance.InstanciaListaPorId(parametro.ListaAlvara);
            if (parametro.ListaBaixaRt.Count > 0)
            {
                List<int> rts = new List<int>();
                foreach (var item in parametro.ListaBaixaRt)
                {
                    var list = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosBaixa(item);
                    foreach (var tec in list)
                        rts.Add(tec.Id);
                }
                listAlvBaixaRt = (List<VsAlvsanRespTecBaixaCDL>)Singleton<VsAlvsanRespTecBaixaBLL>.Instance.InstanciaListaPorId(rts);
            }
            if(parametro.ListaAlvaraBaixaRtAntiga.Count > 0)
            {
                listBaixaRtAntiga = (List<AlvaraSanitarioCDL>)Singleton<AlvaraSanitarioBLL>.Instance.InstanciaListaPorId(parametro.ListaAlvaraBaixaRtAntiga);
            }

            Relatorio.ListaLicen = listLicen;
            Relatorio.ListaAlvaraBaixa = listAlvBaixa;
            Relatorio.ListaAlvaraIncRt = listAlvIncRt;
            Relatorio.ListaAlvara = listAlv;
            Relatorio.ListaBaixaRt = listAlvBaixaRt;
            Relatorio.ListaAlvaraBaixaRtAntiga = listBaixaRtAntiga;

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=Processos.pdf");
            HttpContext.Current.Response.AddHeader("Content-Length", rel.Length.ToString());
            HttpContext.Current.Response.ContentType = "application/octet-stream";
            HttpContext.Current.Response.BinaryWrite(rel);
            HttpContext.Current.Response.End();
        }
    }
}