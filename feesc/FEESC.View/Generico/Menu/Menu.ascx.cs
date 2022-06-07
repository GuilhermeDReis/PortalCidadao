using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.PadroesProjeto.Interfaces.Geral;
using System.Web.UI.HtmlControls;
using System.Text;

namespace FEESC.View.Generico.Menu
{
    public partial class Menu : System.Web.UI.UserControl
    {
        public IList<IMenuItem> ListaEntrada { get; set; }
        private const string JsInflateMenu = "$(function() {$(\"#menu-jquery\").menu();});";
        private const string JsCreateSearchMenu = "$.widget(\"custom.catcomplete\", $.ui.autocomplete, { _renderMenu: function(ul, items) { var that = this, currentCategory = \"\"; $.each(items, function(index, item) { if (item.category != currentCategory) { ul.append(\"<li class='ui-autocomplete-category'>\" + item.category + \"</li>\"); currentCategory = item.category; } that._renderItemData(ul, item); }); } });";
        public string CorFundoMenu { get; set; }
        public string CorFundoSubMenus { get; set; }
        public string CorFonteMenu { get; set; }
        public string CorFonteSubMenus { get; set; }

        public Menu()
        {
            CorFundoMenu = "transparent";
            CorFundoSubMenus = "#eee";
            CorFonteMenu = "White";
            CorFonteSubMenus = "#333";
        }

        protected void Page_Load(object sender, EventArgs e)
        { }

        public void Processamento()
        {
            if (ListaEntrada == null || ListaEntrada.Count == 0)
                return;

            AddJqueryJsCss();

            StringBuilder jsAutoComplete = new StringBuilder("$(function() { var dataAutoComplete = [\r\n");
            StringBuilder jsAutoCompleteArray = new StringBuilder();

            HtmlGenericControl ulMenu = new HtmlGenericControl("ul");
            ulMenu.Attributes.Add("id", "menu-jquery");

            foreach (IMenuItem menuItem in ListaEntrada)
            {
                CriarItem(ulMenu, menuItem, jsAutoCompleteArray);
            }

            jsAutoComplete.Append(jsAutoCompleteArray);
            jsAutoComplete.Append("];\r\n $(\"#menu-search\").catcomplete({delay: 0, source: dataAutoComplete, minLength: 2, select: function( event, ui ) { if (ui.item.link) eval(ui.item.link); } }); }); ");

            HtmlGenericControl js = new HtmlGenericControl("script");
            js.Attributes["type"] = "text/javascript";
            js.InnerHtml = jsAutoComplete.ToString();
            Page.Header.Controls.Add(js);


            ulMenu.Controls.AddAt(0, new HtmlGenericControl("br"));
            ulMenu.Controls.AddAt(1, GetMenuItemAcessarOcorrencia());

            Controls.Add(ulMenu);
        }

        private HtmlGenericControl GetMenuItemAcessarOcorrencia()
        {
            HtmlGenericControl control = new HtmlGenericControl("li");
            control.InnerHtml = string.Format("<a href=\"{0}\" target=\"_blank\"><span class=\"ui-icon\" style=\"background-image: url({1}); background-size: 16px 16px;\"></span>{2}</a>", "http://feesc-bnu.ddns.net/ocorrencias", "App_Themes/Padrao/Imagens/page.gif", "Sistema de Ocorrências da FEESC");
            return control;
        }

        /// <summary>
        /// Cria cada item do AutoComplete e do menu, usando o jQuery Menu
        /// </summary>
        /// <param name="controlPai"></param>
        /// <param name="estrutura"></param>
        /// <param name="jsAutoC"></param>
        private void CriarItem(HtmlGenericControl controlPai, IMenuItem estrutura, StringBuilder jsAutoC)
        {
            HtmlGenericControl control = new HtmlGenericControl("li");
            control.InnerHtml = string.Format("<a href=\"{0}\"><span class=\"ui-icon\" style=\"background-image: url({1}); background-size: 16px 16px;\"></span>{2}</a>", estrutura.getURL(), estrutura.getUrlImagem(), estrutura.getTitulo());
            controlPai.Controls.Add(control);

            if (estrutura.getFilhos() != null && estrutura.getFilhos().Count > 0)
            {
                HtmlGenericControl ul = new HtmlGenericControl("ul");
                control.Controls.Add(ul);
                control = ul;
            }
            if (!estrutura.ehGrupo())
            {
                StringBuilder categoria = new StringBuilder();
                if (jsAutoC.Length > 0)
                    jsAutoC.Append(",");

                MontarCategoriaEstrutura(estrutura, categoria);

                jsAutoC.Append(string.Format("{{ label: \"{0}\", category: \"{1}\", link: \"{2}\" }} \r\n", estrutura.getTitulo(), categoria.ToString(), estrutura.getURL()));
            }

            foreach (IMenuItem e in estrutura.getFilhos())
                CriarItem(control, e, jsAutoC);
        }

        /// <summary>
        /// Monta as categorias pra apresentar no AutoComplete
        /// </summary>
        /// <param name="estrutura"></param>
        /// <param name="categoria"></param>
        private void MontarCategoriaEstrutura(IMenuItem estrutura, StringBuilder categoria)
        {
            if (estrutura != null && estrutura.getPai() != null)
            {
                MontarCategoriaEstrutura(estrutura.getPai(), categoria);

                if (categoria.Length > 0)
                    categoria.Append(" | ");
                categoria.Append(estrutura.getPai().getTitulo());
            }
        }

        /// <summary>
        /// Adiciona as bibliotecas necessárias
        /// </summary>
        private void AddJqueryJsCss()
        {
            HtmlLink styleJQuery = new HtmlLink();
            styleJQuery.Attributes["type"] = "text/css";
            styleJQuery.Attributes["rel"] = "stylesheet";
            styleJQuery.Attributes["href"] = "http://code.jquery.com/ui/1.10.3/themes/ui-lightness/jquery-ui.css";
            Page.Header.Controls.Add(styleJQuery);

            HtmlGenericControl style = new HtmlGenericControl("style");
            style.Attributes["type"] = "text/css";
            style.InnerText = ".ui-menu { background-image: none; background-color: " + CorFundoSubMenus + "; border: solid 0px transparent; } #menu-jquery  { background-color: " + CorFundoMenu + "; } .ui-menu-item A { color: " + CorFonteMenu + "; } #menu-jquery li .ui-menu-item A  { color: " + CorFonteSubMenus + "; } .ui-autocomplete { background-color: #eee; color: #333; border: 1px solid #dddddd; } .ui-autocomplete .ui-menu-item A { color: #333; } .ui-autocomplete-category { font-weight: bold; padding: .2em .4em; margin: .8em 0 .2em; line-height: 1.5; font-size: 12px; }";
            Page.Header.Controls.Add(style);

            HtmlGenericControl jsJquery191 = new HtmlGenericControl("script");
            jsJquery191.Attributes["type"] = "text/javascript";
            jsJquery191.Attributes["src"] = "http://code.jquery.com/jquery-1.9.1.js";
            Page.Header.Controls.Add(jsJquery191);

            HtmlGenericControl jsJquery1103 = new HtmlGenericControl("script");
            jsJquery1103.Attributes["type"] = "text/javascript";
            jsJquery1103.Attributes["src"] = "http://code.jquery.com/ui/1.10.3/jquery-ui.js";
            Page.Header.Controls.Add(jsJquery1103);

            HtmlGenericControl js = new HtmlGenericControl("script");
            js.Attributes["type"] = "text/javascript";
            js.InnerHtml = JsInflateMenu + JsCreateSearchMenu;
            Page.Header.Controls.Add(js);
        }
    }
}
