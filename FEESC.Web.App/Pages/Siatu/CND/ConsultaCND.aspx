<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ConsultaCND.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.CND.ConsultaCND" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" 
    namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>   
    
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Consulta de Certidão</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <rsweb:reportviewer id="ReportViewerCND" runat="server" font-names="Verdana" font-size="8pt"
            height="1000px" showfindcontrols="False" showpagenavigationcontrols="False" showrefreshbutton="False"
            showzoomcontrol="False" width="800px">
<LocalReport ReportPath="Reports\Siatu\RelCND.rdlc"><DataSources>
<rsweb:ReportDataSource Name="WebCNDCDL" DataSourceId="ObjectDataSource1"></rsweb:ReportDataSource>
</DataSources>
</LocalReport>
</rsweb:reportviewer>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="Clone"
            TypeName="FEESC.Model.CDL.Siatu.WebCNDCDL"></asp:ObjectDataSource>
    
    </div>
    </form>
</body>
</html>
