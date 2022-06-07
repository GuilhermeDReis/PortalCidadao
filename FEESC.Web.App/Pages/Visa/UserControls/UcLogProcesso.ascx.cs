using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.Visa.UserControls
{
    public partial class UcLogProcesso : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gvAndamentosProc_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("ProcessoStr"))
            {
                var proc = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(e.GetListSourceFieldValue("Processo")));
                e.Value = proc.ToString();
            }
            else if (e.Column.FieldName.Equals("Usuario"))
            {
                var idUser = Convert.ToInt32(e.GetListSourceFieldValue("IdUsuario"));
                if (idUser > 0)
                    e.Value = Singleton<SisUsuarioBLL>.Instance.SelectByKey(idUser).Nome;
            }
        }

        protected void callbackPanelGridAndamentosProcesso_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            gvAndamentosProc.DataSource = Singleton<VsVisaLogBLL>.Instance.RetornaLogsVisaDoProcesso(Convert.ToInt32(e.Parameter));
            gvAndamentosProc.DataBind();
        }
    }
}