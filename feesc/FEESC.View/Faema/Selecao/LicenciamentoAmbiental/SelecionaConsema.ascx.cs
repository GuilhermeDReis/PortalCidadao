using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL;
using FEESC.Framework;
using FEESC.Model.CDL.Faema;

namespace FEESC.View.Faema.Selecao.LicenciamentoAmbiental
{
    public partial class SelecionaConsema : System.Web.UI.UserControl
    {

        public IList<FmConsemaCDL> SessionConsulta
        {
            set { Session["Sessionconsemas"] = value; }
            get { return (IList<FmConsemaCDL>)Session["Sessionconsemas"]; }
        }
        public IList<FmConsemaCDL> Consemas;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Consemas = Singleton<FmConsemaBLL>.Instance.SelectConsemaAtivos();
                SessionConsulta = Consemas;
                CmbConsema.DataSource = Consemas;
                CmbConsema.DataBind();
            }
            else {
                Consemas = SessionConsulta;
                CmbConsema.DataSource = Consemas;
                CmbConsema.DataBind();            
            }
        }

        public string GetIdsConsemas()
        {
            if (hfIdsCOSEMAS.Count > 0)
                return hfIdsCOSEMAS.Get("IdsConsemas").ToString();
            else return string.Empty;
        }

        public void RemoveTodosConsemas()
        {
            if (hfIdsCOSEMAS.Count > 0)
                hfIdsCOSEMAS.Set("IdsConsemas", string.Empty);
        }  
    }
}