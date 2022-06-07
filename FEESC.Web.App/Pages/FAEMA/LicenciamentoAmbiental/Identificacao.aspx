<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master"
    AutoEventWireup="true" CodeBehind="Identificacao.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental.Identificacao" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../../UserControl/Siatu/Pesquisa/UcPesquisaPessoaFAEMA.ascx"
    TagName="UcPesquisaPessoaFAEMA" TagPrefix="uc1" %>
<%@ Register Src="../../../UserControl/Siatu/Pesquisa/UcPesquisaImovelSIATU.ascx"
    TagName="UcPesquisaImovelSIATU" TagPrefix="uc2" %>

<asp:Content ContentPlaceHolderID="contentLicenciamentoAmbiental" ID="contentLicenciamento"
    runat="server">
    <div style="float: left; width:100%;">
        <asp:MultiView ID="mvPesquisa" runat="server" ActiveViewIndex="0">
            <asp:View ID="viewPesquisaPessoa" runat="server">
                <dx:aspxlabel id="labelRemetente" runat="server" text="Selecione o requerente." font-size="Medium" />
                <br />
                <br />
                <br />
                <uc1:UcPesquisaPessoaFAEMA ID="UcPesquisaPessoaFAEMA1" runat="server" />
            </asp:View>
            
            <asp:View ID="viewPesquisaPessoa2" runat="server">
                <dx:aspxlabel id="labelSolicitante" runat="server" text="Selecione o solicitante."
                    cssfilepath="~/App_Themes/Office2010Blue/{0}/styles.css" csspostfix="Office2010Blue"
                    font-size="Medium" />
                <br />
                <br />
                <br />
                <uc1:UcPesquisaPessoaFAEMA ID="UcPesquisaPessoaFAEMA2" runat="server" />
            </asp:View>
            
            <asp:View ID="viewPesquisaImovel0" runat="server">
                <uc2:UcPesquisaImovelSIATU ID="UcPesquisaImovelSIATU2" runat="server" />
            </asp:View>

        </asp:MultiView>
        <br /><br />
        <div style="padding-left:8 px;">
            <div style="float:left; height: 20px;">
                <dx:ASPxButton ID="btVoltar" runat="server" Text="Voltar" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
                    Enabled="False" onclick="btVoltar_Click1">
                </dx:ASPxButton>
            </div>
            <div style="float:left; padding-left:8px;">
                <dx:ASPxButton ID="btProximo" runat="server" Text="Próximo" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
                    onclick="btProximo_Click1">
                </dx:ASPxButton>
            </div>
        </div>
            
    </div>
</asp:Content>
