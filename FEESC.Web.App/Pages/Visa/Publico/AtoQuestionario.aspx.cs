using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;

namespace FEESC.Web.App.Pages.Visa.Publico
{
    public partial class AtoQuestionario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void DataViewLookupAtos_SelectedValueChanged(object sender, EventArgs e)
        {
            Session["IdQuestionarioAto"] = null;
            TabContainerQuestionarios.Visible = false;
            TabContainerQuestoes.Visible = false;

            lbDescricao.Text = "";
            if (!DataViewLookupAtos.SelectedValue.Equals(""))
            {
                AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(DataViewLookupAtos.SelectedValue.ToString()));
                if (ato.Questionario != null)
                {
                    Session["IdQuestionarioAto"] = ato.Questionario.Id;
                    TabContainerQuestionarios.Visible = true;
                    TabContainerQuestoes.Visible = true;
                }
                lbDescricao.Text = ato.Descricao;
            }
        }
    }
}
