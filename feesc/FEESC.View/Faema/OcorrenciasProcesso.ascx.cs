using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Faema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.View.Faema
{
    public partial class OcorrenciasProcesso : System.Web.UI.UserControl
    {
        public GnProcessoCDL Processo { get; set; }
        public int IdGnProcesso { get; set; }
        public ASPxGridView GridViewOcorrencias { get { return __gdvOcorrencias; } }
        public ASPxPopupControl PopupDetalhesOcorrencia { get { return __ppcDetalhesOcorrencia; } }
        public bool MostrarTitulo { get; set; }
        public string Titulo { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            __gdvOcorrencias.Settings.ShowTitlePanel = MostrarTitulo;
            __gdvOcorrencias.SettingsText.Title = Titulo;
        }

        protected void __odsOcorrenciasProcesso_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["processo"] = Processo ?? Singleton<GnProcessoBLL>.Instance.SelectByKey(IdGnProcesso);
        }

        public void CarregarOcorrencias()
        {
            __gdvOcorrencias.DataBind();
        }

        protected void __ppcDetalhesOcorrencia_WindowCallback(object source, PopupWindowCallbackArgs e)
        {
            __ppcDetalhesOcorrencia.Text = string.Empty;
            if (string.IsNullOrEmpty(e.Parameter))
            {
                return;
            }
            __ppcDetalhesOcorrencia.EncodeHtml = false;
            __ppcDetalhesOcorrencia.Text = Convert.ToString(__gdvOcorrencias.GetRowValues(int.Parse(e.Parameter), "Observacao"));
        }

        protected void __gdvOcorrencias_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("USUARIO"))
            {
                GnOcorrenciaProcessoCDL ocorrencia = (GnOcorrenciaProcessoCDL)__gdvOcorrencias.GetRow(e.ListSourceRowIndex);

                //Se houver sis usuario então coloca o nome, se não se houver pessoa então coloca o nome, se não, 
                //coloca null por que dai foi gerado pelo sistema
                e.Value = ocorrencia.Usuario != null ? ocorrencia.Usuario.Nome :
                    ocorrencia.UsuarioPortal != null ? ocorrencia.UsuarioPortal.Nome : null;
            }
        }

        protected void lnkVerDetalhes_Init(object sender, EventArgs e)
        {
            ASPxHyperLink lnk = sender as ASPxHyperLink;
            GridViewDataItemTemplateContainer cont = lnk.NamingContainer as GridViewDataItemTemplateContainer;

            lnk.ClientSideEvents.Click =
                string.Format(@"function(s, e) {{
                                __ppcDetalhesOcorrencia.PerformCallback({0}); 
                                __ppcDetalhesOcorrencia.ShowAtElement(s.GetMainElement()); 
                              }}", cont.VisibleIndex);
        }
    }
}