using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL.Siatu;
using System.Net;
using System.Windows.Forms;

namespace FEESC.Web.App.Pages.Siatu.Imobiliario.ConsultaImovel
{
    public partial class ShowGoogleMap : System.Web.UI.Page
    {

        private ViImovelCDL SessionImovel
        {
            get { return Session["OBJ_IMOVEL"] == null ? null : (ViImovelCDL)Session["OBJ_IMOVEL"]; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            GeraMapaGoogle();
        }

        private void GeraMapaGoogle()
        {
            string street = SessionImovel.LogradouroImovel + " " + SessionImovel.NumeroImovel+ ","+SessionImovel.BairroImovel+","+SessionImovel.CepImovel;
            //  Reimers.Map.Geocoding.Address addr = new Reimers.Map.Geocoding.Address(street, "", SessionImovel.CidadeImovel, "", SessionImovel.UfImovel, "Brasil");
            address.Value =street+"," + SessionImovel.CidadeImovel + "," + SessionImovel.UfImovel + "," + "Brasil";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "click", "codeAddress();", true);

            // chave de API do Google Maps PMB, conta pmbtecnologia@gmail.com, URL http://www.blumenau.sc.gov.br/
            /* usuario:pmbtecnologia@gmail.com
             * senha:pmbsistemas
             * ou
             * usuario:tecnologiapmb@gmail.com
             * senha:pmbsistemas*/

            //  GMap.GoogleKey = ConfigurationManager.AppSettings["ABQIAAAAxVhais_UzHrERz0ulgaVfBSZXDMqM0OGJvEZK7VDj2hJIHX7qxRHeniTwwB4M5e_6h_LTWL4Vgfa0w"];

            /*   GMap.Width = new Unit(100, UnitType.Percentage);
               GMap.Height = new Unit(500, UnitType.Pixel);

               string street = SessionImovel.LogradouroImovel + " " + SessionImovel.NumeroImovel;
               Reimers.Map.Geocoding.Address addr = new Reimers.Map.Geocoding.Address(street, "", SessionImovel.CidadeImovel, "", SessionImovel.UfImovel, "Brasil");
               Reimers.Map.Geocoding.GoogleResult result = Reimers.Map.Geocoding.GoogleGeocoder.Geocode(addr, GMap.GoogleKey);
               if (result.Status == Reimers.Map.Geocoding.GeocodeStatus.G_GEO_SUCCESS) {
                   double lat = result.Locations[0].Point.Latitude;
                   double lon = result.Locations[0].Point.Longitude;
                   GMap.Center = new Reimers.Map.GoogleLatLng(lat, lon);
                   GMap.Zoom = 16;

                   GMap.MapControls.Add(new Reimers.Map.Controls.GoogleLargeMapControl("lmc"));
                   GMap.MapControls.Add(new Reimers.Map.Controls.GoogleNormalMapTypeControl("nmtc"));
                   GMap.MapControls.Add(new Reimers.Map.Controls.GoogleOverviewMapControl("omc"));
                   GMap.MapControls.Add(new Reimers.Map.Controls.GoogleSmallZoomControl("scc"));

                   GoogleMarker gm = new GoogleMarker("", lat, lon, new GoogleMarkerOptions(false));
                   GMap.Overlays.Add(gm);
               }*/
        }
    }
}
