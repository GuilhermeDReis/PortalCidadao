using DevExpress.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.View.Generico.Display
{
    public partial class UcPopupAviso : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void MostrarAvisoCallback(string msg, ASPxWebControl control)
        {
            FPopupAvisoCallback1.MostraAvisoPopupCallback(msg, control);
        }

        public void MostrarAviso(string msg)
        {
            FPopupAvisoCallback1.MostraAvisoPopupPostback(msg);
        }
    }
}