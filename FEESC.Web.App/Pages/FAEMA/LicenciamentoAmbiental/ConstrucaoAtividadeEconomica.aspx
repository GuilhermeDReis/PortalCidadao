<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" AutoEventWireup="true" CodeBehind="ConstrucaoAtividadeEconomica.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.ConstrucaoAtividadeEconomica" %>
<%@ Register src="../../../UserControl/Faema/Selecao/LicenciamentoAmbiental/UcSolicitacaoNovaERegularizacao.ascx" tagname="UcSolicitacaoNovaERegularizacao" tagprefix="uc1" %>
<%@ Register src="../../../UserControl/Faema/Selecao/LicenciamentoAmbiental/UcNumeroConsulta.ascx" tagname="UcNumeroConsulta" tagprefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="contentLicenciamentoAmbiental" runat="server">
    <div>
        <asp:MultiView ID="MultiView1" runat="server">
            <asp:View ID="vQuestionamento" runat="server">
                
                <uc1:UcSolicitacaoNovaERegularizacao ID="UcSolicitacaoNovaERegularizacao1" runat="server" />
                
            </asp:View>
             <asp:View ID="vNumeroConsulta" runat="server">
                
                 <uc2:UcNumeroConsulta ID="UcNumeroConsulta1" runat="server" />
                
            </asp:View>
        </asp:MultiView>        
    </div>    
</asp:Content>