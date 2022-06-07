using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NHibernate.Mapping;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Framework.CooliteTool.MessageFactory;

namespace FEESC.Web.App.WebUserControls
{
    public partial class SelecionarFinalidades : System.Web.UI.UserControl
    {

        const string FINALIDADE = "selecionarFinalidades_Finalidades";

        public List<GnFinalidadeCDL> ListaFinalidades
        {
            get
            {
                if (Session[FINALIDADE] == null)
                    Session.Add(FINALIDADE, new List<GnFinalidadeCDL>());
                return (List<GnFinalidadeCDL>)Session[FINALIDADE];
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            IList<GnFinalidadeCDL> finalidades = Singleton<GnFinalidadeBLL>.Instance.listaFinalidades();
            combo.DataSource = finalidades;
            combo.DataBind();

            gridFinalidades.DataSource = ListaFinalidades;
            gridFinalidades.DataBind();

            if (!IsPostBack)
            {
                Session.Remove(FINALIDADE);
            }
        }

        protected void combo_ButtonClick(object source, DevExpress.Web.ButtonEditClickEventArgs e)
        {
            if (combo.SelectedItem != null)
            {
                bool inclui = false;
                GnFinalidadeCDL finalidade = Singleton<GnFinalidadeBLL>.Instance.SelectByKey(int.Parse(combo.SelectedItem.Value.ToString()));
                if (ListaFinalidades.Count == 0)
                    inclui = true;
                else
                {                    
                    if (!ListaFinalidades.Exists(delegate(GnFinalidadeCDL f) {return f.Id == finalidade.Id;}))
                        inclui = true;
                }
                if (inclui)
                {
                    ListaFinalidades.Add(finalidade);
                    gridFinalidades.DataSource = ListaFinalidades;
                    gridFinalidades.DataBind();
                }
            }
        }

        protected void gridFinalidades_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (ListaFinalidades.Count > 0)
            {
                List<GnFinalidadeCDL> fin = new List<GnFinalidadeCDL>();
                foreach (GnFinalidadeCDL gf in ListaFinalidades)
                    fin.Add(gf);

                ListaFinalidades.Clear();
                GnFinalidadeCDL f = Singleton<GnFinalidadeBLL>.Instance.SelectByKey(int.Parse(e.CommandArgument.ToString()));
                foreach (GnFinalidadeCDL finalidade in fin)
                {
                    if (finalidade.Id != f.Id)
                    {
                        ListaFinalidades.Add(finalidade);
                    }
                    gridFinalidades.DataSource = ListaFinalidades;
                    gridFinalidades.DataBind();
                }
            }
        }
    }
}