using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.XtraReports.UI;
using System.IO;

namespace FEESC.View.Generico.Download
{
    public partial class UcReportToPDF : System.Web.UI.UserControl
    {
        public XtraReport Relatorio
        {
            get { return (XtraReport)Session["feesc_session_report"]; }
            set { Session["feesc_session_report"] = value; }
        }

        private string _nomeRelatorio;
        public string NomeRelatorio
        {
            get { return _nomeRelatorio; }
            set { _nomeRelatorio = value; }
        }

        public delegate void delGeraRelatorio();

        private delGeraRelatorio _gerarRelatorioClick;
        public delGeraRelatorio GerarRelatorioClick
        {
            get { return _gerarRelatorioClick; }
            set { _gerarRelatorioClick = value; }
        }


        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btGeraPdf_Click(object sender, EventArgs e)
        {
            if (_gerarRelatorioClick != null)
                _gerarRelatorioClick.Invoke();
            if (Relatorio != null)
            {
                if (string.IsNullOrEmpty(_nomeRelatorio))
                    _nomeRelatorio = "Documento";

                MemoryStream mem = new MemoryStream();
                Relatorio.ExportToPdf(mem);
                byte[] rel = mem.ToArray();
                mem.Flush();
                mem.Close();
                Session.Remove("feesc_session_report");
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + _nomeRelatorio + ".pdf");
                Response.AddHeader("Content-Length", rel.Length.ToString());
                Response.ContentType = "application/pdf";
                Response.BinaryWrite(rel);
                Response.End();
            }
        }
    }
}