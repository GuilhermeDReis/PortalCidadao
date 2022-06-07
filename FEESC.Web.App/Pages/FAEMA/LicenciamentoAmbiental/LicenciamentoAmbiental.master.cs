using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;
using System.Web.UI.HtmlControls;
using FEESC.Componentes;

namespace FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental
{
    public partial class LicenciamentoAmbiental : System.Web.UI.MasterPage
    {

        public bool DisableButtonCancelarProcesso { get; set; }

        private EtapasLicenciamento PrimeiraEtapa
        {
            get { return (EtapasLicenciamento)Session["PrimeiraEtapaLicenciamento"]; }
            set { Session["PrimeiraEtapaLicenciamento"] = value; }
        }
        private EtapasLicenciamento UltimaEtapa
        {
            get { return (EtapasLicenciamento)Session["UltimaEtapaLicenciamento"]; }
            set { Session["UltimaEtapaLicenciamento"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            btnCancelarBottom.ClientVisible = !DisableButtonCancelarProcesso;
        }

        public void MostrarAviso(string msg)
        {
            FPopupAvisoCallback1.MostraAvisoPopupPostback(msg);
        }

        public void MostrarAvisoCallback(string msg, ASPxWebControl control)
        {
            FPopupAvisoCallback1.MostraAvisoPopupCallback(msg, control);
        }

        public void RetirarEtapasPosteriores(System.Web.UI.Page pagina)
        {
            EtapasLicenciamento etapaAux = UltimaEtapa;
            EtapasLicenciamento etapaAux2;
            while (etapaAux != null)
            {
                etapaAux2 = etapaAux;
                if (etapaAux2.PaginaEtapa.AppRelativeVirtualPath.Equals(pagina.AppRelativeVirtualPath))
                {
                    break;
                }
                etapaAux = etapaAux2.EtapaAnterior;
                RetirarEtapa(etapaAux2.PaginaEtapa);
            }
        }

        public EtapasLicenciamento NovaEtapa(string nomeEtapa, System.Web.UI.Page paginaEtapa)
        {
            return new EtapasLicenciamento
            {
                EtapaAnterior = null,
                NomeEtapa = nomeEtapa,
                PaginaEtapa = paginaEtapa,
                ProximaEtapa = null
            };
        }

        public bool ExisteEtapa(System.Web.UI.Page pagina)
        {
            EtapasLicenciamento etapaAux = PrimeiraEtapa;
            while (etapaAux != null)
            {
                if (etapaAux.PaginaEtapa.AppRelativeVirtualPath.Equals(pagina.AppRelativeVirtualPath))
                {
                    return true;
                }
                etapaAux = etapaAux.ProximaEtapa;
            }
            return false;
        }

        public string PathEtapaAnterior(System.Web.UI.Page pagina)
        {
            EtapasLicenciamento etapaAux = PrimeiraEtapa;
            while (etapaAux != null)
            {
                if (etapaAux.PaginaEtapa.AppRelativeVirtualPath.Equals(pagina.AppRelativeVirtualPath))
                {
                    break;
                }
                etapaAux = etapaAux.ProximaEtapa;
            }

            return etapaAux.EtapaAnterior.PaginaEtapa.AppRelativeVirtualPath;
        }

        public void InserirEtapa(EtapasLicenciamento etapa)
        {
            etapa.ProximaEtapa = null;
            etapa.EtapaAnterior = UltimaEtapa;
            if (PrimeiraEtapa == null)
            {
                PrimeiraEtapa = etapa;
            }
            else
            {
                UltimaEtapa.ProximaEtapa = etapa;
            }
            UltimaEtapa = etapa;
        }

        public void RetirarEtapa(System.Web.UI.Page pagina)
        {
            EtapasLicenciamento etapaAux = PrimeiraEtapa;
            while (etapaAux != null)
            {
                if (etapaAux.PaginaEtapa.AppRelativeVirtualPath.Equals(pagina.AppRelativeVirtualPath))
                {
                    break;
                }
                etapaAux = etapaAux.ProximaEtapa;
            }

            if (etapaAux != null)
            {
                if (etapaAux.PaginaEtapa.AppRelativeVirtualPath.Equals(PrimeiraEtapa.PaginaEtapa.AppRelativeVirtualPath))
                {
                    PrimeiraEtapa = PrimeiraEtapa.ProximaEtapa;
                    if (PrimeiraEtapa != null)
                    {
                        PrimeiraEtapa.EtapaAnterior = null;
                    }
                }
                else if (etapaAux.PaginaEtapa.AppRelativeVirtualPath.Equals(UltimaEtapa.PaginaEtapa.AppRelativeVirtualPath))
                {
                    UltimaEtapa = UltimaEtapa.EtapaAnterior;
                    UltimaEtapa.ProximaEtapa = null;
                }
                else
                {
                    etapaAux.EtapaAnterior.ProximaEtapa = etapaAux.ProximaEtapa;
                    etapaAux.ProximaEtapa.EtapaAnterior = etapaAux.EtapaAnterior;
                }
                etapaAux = null;
            }
        }

        public void ResetarEtapas()
        {
            EtapasLicenciamento etapaAux = PrimeiraEtapa;
            while (PrimeiraEtapa != null)
            {
                etapaAux = PrimeiraEtapa;
                PrimeiraEtapa = etapaAux.ProximaEtapa;
                etapaAux = null;
            }
            Session.Remove("UltimaEtapaLicenciamento");
            Session.Remove("PrimeiraEtapaLicenciamento");
        }

        public void AtualizarEtapas()
        {
            HtmlGenericControl divEtapas = new HtmlGenericControl("div");
            divEtapas.Style.Add("padding", "10px");
            divEtapas.ID = "divEtapas";
            EtapasLicenciamento etapaAux = PrimeiraEtapa;
            string etapasStr = "Etapas realizadas:<br />";
            while (etapaAux != null)
            {
                if (etapaAux != UltimaEtapa)
                {
                    int startIndex = etapaAux.PaginaEtapa.AppRelativeVirtualPath.LastIndexOf("/") + 1;
                    int count = etapaAux.PaginaEtapa.AppRelativeVirtualPath.Length - startIndex;
                    etapasStr += string.Format("<a href=\"{0}\">{1}</a>",
                                                etapaAux.PaginaEtapa.AppRelativeVirtualPath.Substring(startIndex, count),
                                                etapaAux.NomeEtapa);
                }
                else
                {
                    etapasStr += etapaAux.NomeEtapa;
                }

                if (etapaAux.ProximaEtapa != null)
                {
                    etapasStr += " > ";
                }
                etapaAux = etapaAux.ProximaEtapa;
            }
            divEtapas.InnerHtml = etapasStr;
            contentLicenciamentoAmbiental.Controls.AddAt(0, divEtapas);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            ResetarEtapas();
            Session.RemoveAll();
            Response.Redirect("Consulta.aspx");
        }

    }

    public class EtapasLicenciamento
    {
        public EtapasLicenciamento EtapaAnterior { get; set; }
        public string NomeEtapa { get; set; }
        public System.Web.UI.Page PaginaEtapa { get; set; }
        public EtapasLicenciamento ProximaEtapa { get; set; }
    }
}
