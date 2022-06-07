<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="FormularioPeticao.aspx.cs"
    Inherits="FEESC.Web.App.Pages.Visa.Relatorio.FormularioPeticao" Title="Untitled Page" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
            Height="1050px" Width="825px">
            <LocalReport EnableExternalImages="True" ReportPath="Reports\FormularioPeticao.rdlc">
                <DataSources>
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="ViPessoaTodasCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource2" Name="ResponsavelTecnicoCDL" />
                </DataSources>
            </LocalReport>
        </rsweb:ReportViewer>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="SelectAtivo"
            TypeName="FEESC.Model.BLL.Siatu.ViPessoaTodasBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="CpfCnpj" Type="String"></asp:Parameter>
            </SelectParameters>
        </asp:ObjectDataSource>
                <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" SelectMethod="Select"
            TypeName="FEESC.Model.BLL.Visa.ResponsavelTecnicoBLL">
        </asp:ObjectDataSource>
    </div>
</asp:Content>
