<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ShowGoogleMap.aspx.cs"
    Inherits="FEESC.Web.App.Pages.Siatu.Imobiliario.ConsultaImovel.ShowGoogleMap" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="GoogleMap" Namespace="Reimers.Map" TagPrefix="Reimers" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html>
<head runat="server">
    <title>Localização no Google Maps</title>
    <meta name="viewport" content="initial-scale=1.0, user-scalable=no" />
    <style type="text/css">
        html
        {
            height: 100%;
        }
        body
        {
            height: 100%;
            margin: 0;
            padding: 0;
        }
        #map-canvas
        {
            height: 100%;
        }
        #address
        {
            width: 599px;
        }
    </style>

    <script type="text/javascript" src="https://maps.googleapis.com/maps/api/js?key=AIzaSyDe6kINt4HYgEjkG_j2bETjKO_wqpbVsnE&sensor=true">
    </script>

    <script type="text/javascript">
        var geocoder;
        var map;
        function initialize() {
            geocoder = new google.maps.Geocoder();
            var latlng = new google.maps.LatLng(-26.907236321391405, -49.05594709930413);
            var mapOptions = {
                zoom: 18,
                center: latlng,
                mapTypeId: google.maps.MapTypeId.ROADMAP

                /*
                MapTypeId.ROADMAP: exibe a visualização de mapas rodoviários padrão
                MapTypeId.SATELLITE: exibe imagens de satélite do Google Earth
                MapTypeId.HYBRID: exibe uma mistura de visualizações normais e de satélite
                MapTypeId.TERRAIN: exibe um mapa físico com base nas informações do terreno.
                */

            }
            map = new google.maps.Map(document.getElementById("map_canvas"), mapOptions);
        }

        function codeAddress() {
            geocoder = new google.maps.Geocoder();
            var address = document.getElementById("address").value;
            geocoder.geocode({ 'address': address }, function(results, status) {
                if (status == google.maps.GeocoderStatus.OK) {
                    map.setCenter(results[0].geometry.location);
                    var marker = new google.maps.Marker({
                        map: map,
                        position: results[0].geometry.location
                    });
                } else {
                    alert("Geocode was not successful for the following reason: " + status);
                }
            });
        }
    </script>

</head>
<body onload="initialize()">
    <form id="form1" runat="server">
    <div id="map_canvas" style="width: 600px; height: 485px;">
    </div>
    <div>
        <input id="address" runat="server" readonly="readonly" style="font-weight: bold" />
    </div>
    </form>
</body>
</html>
