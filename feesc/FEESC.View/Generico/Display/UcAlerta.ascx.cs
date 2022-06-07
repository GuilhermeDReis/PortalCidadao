using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;
using System.Web.UI.HtmlControls;

namespace FEESC.View.Generico.Display
{
    public partial class UcAlerta : System.Web.UI.UserControl
    {
        public IList<ItemAlerta> ListaEntrada { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void Processamento()
        {
            Visible = ListaEntrada != null && ListaEntrada.Count > 0;

            if (ListaEntrada != null && ListaEntrada.Count > 0)
            {
                HtmlGenericControl table = new HtmlGenericControl("table");
                table.Attributes.Add("width", "100%");
                HtmlGenericControl trImage = new HtmlGenericControl("tr");
                trImage.Attributes.Add("style", "vertical-align: middle;");
                HtmlGenericControl tdImage = new HtmlGenericControl("td");
                tdImage.Attributes.Add("rowspan", "" + (ListaEntrada.Count + (ListaEntrada.Count - 1)));
                tdImage.Attributes.Add("style", "width: 26px;");
                HtmlGenericControl image = new HtmlGenericControl("img");
                image.Attributes.Add("src", Request.ApplicationPath + "/Images/alerta.png");
                image.Attributes.Add("alt", "alerta");
                image.Attributes.Add("style", "width: 26px; height: 24px; margin: 5px;");
                tdImage.Controls.Add(image);
                trImage.Controls.Add(tdImage);
                table.Controls.Add(trImage);

                for (var i = 0; i < ListaEntrada.Count; i++ )
                {
                    HtmlGenericControl td = new HtmlGenericControl("td");

                    var item = ListaEntrada[i];
                    HtmlGenericControl control = null;
                    if (!string.IsNullOrEmpty(item.Link))
                    {
                        control = new HtmlGenericControl("a");
                        control.Attributes.Add("href", item.Link);
                        control.Attributes.Add("style", "font-size: 12px; color: blue; font-family: Arial;");
                    }
                    else
                    {
                        control = new HtmlGenericControl("p");
                        control.Attributes.Add("style", "font-size: 12px; color: black; font-family: Arial;");
                    }
                    control.InnerHtml = item.Descricao;
                    td.Controls.Add(control);
                    if (i == 0)
                    {
                        trImage.Controls.Add(td);
                    }
                    else
                    {
                        HtmlGenericControl tr = new HtmlGenericControl("tr");
                        tr.Controls.Add(td);

                        table.Controls.Add(tr);
                    }

                    if (i < ListaEntrada.Count - 1)
                    {
                        HtmlGenericControl tr = new HtmlGenericControl("tr");
                        HtmlGenericControl tdHr = new HtmlGenericControl("td");
                        HtmlGenericControl hr = new HtmlGenericControl("hr");
                        tdHr.Controls.Add(hr);

                        tr.Controls.Add(tdHr);
                        table.Controls.Add(tr);
                    }
                }

                roundPanel.Controls.Add(table);
            }
        }
    }

    public class ItemAlerta
    {
        public string Descricao { get; set; }
        public string Link { get; set; }

        public ItemAlerta(string descricao)
        {
            Descricao = descricao;
        }

        public ItemAlerta(string descricao, string link)
        {
            Descricao = descricao;
            Link = link;
        }
    }
}