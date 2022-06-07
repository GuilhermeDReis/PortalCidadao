<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Alvara.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Mobiliario.WebForm1" %>

<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
        <div>
            <dx:ASPxHyperLink ID="ASPxHCapaISS" runat="server" 
                NavigateUrl="~/Pages/Siatu/Mobiliario/wfAlvaraISS.aspx" 
                Text="Capa Alvará ISS" Font-Bold="True" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<dx:ASPxHyperLink ID="ASPxHCapaIptu" runat="server" Font-Bold="True" 
                NavigateUrl="~/Pages/Siatu/Mobiliario/wfIptu.aspx" Text=" Capa IPTU" />
            <br />
    </div>
        <div>
        
    </div>
    </form>
</body>
</html>
