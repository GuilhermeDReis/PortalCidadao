<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="RelConsultaImovel.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Imobiliario.ConsultaImovel.RelConsultaImovel" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
            Height="400px" Width="764px">
            <LocalReport ReportPath="Reports\Siatu\ConsultaImovel.rdlc">
                <DataSources>
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="ViImovelUnidadeCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource2" Name="ViLoteCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource3" Name="ViImovelCDL" />
                </DataSources>
            </LocalReport>
        </rsweb:ReportViewer>
        <asp:ObjectDataSource ID="ObjectDataSource3" runat="server" SelectMethod="Select"
            TypeName="FEESC.Model.BLL.Siatu.ViImovelBLL"></asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" SelectMethod="Select"
            TypeName="FEESC.Model.BLL.Siatu.ViLoteBLL"></asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="TODO: Add your select method name here"
            TypeName="FEESC.Model.BLL.Siatu.ViImovelUnidadeBLL"></asp:ObjectDataSource>
    </div>
</asp:Content>
