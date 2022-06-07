<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/LicenciamentoAmbiental/LicenciamentoAmbiental.master" AutoEventWireup="true" CodeBehind="AutorizacaoAmbiental.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.AuA.AutorizacaoAmbiental" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="contentLicenciamentoAmbiental" runat="server">
    <dx:ASPxRoundPanel ID="rpRequerente" runat="server" Width="100%" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="-19px" Height="195px" HeaderText="Identificação do Requerente e do Imóvel"
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <ContentPaddings PaddingLeft="9px" PaddingTop="10px" PaddingRight="11px" PaddingBottom="10px">
        </ContentPaddings>
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
            <Paddings PaddingLeft="9px" PaddingTop="3px" PaddingRight="11px" PaddingBottom="6px">
            </Paddings>
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <feesc:DetalhesProcesso ID="DetalhesProcesso1" runat="server" />
                <br />
                <feesc:ListaDocumentosRequeridos ID="ListaDocumentosRequeridos1" runat="server" />
                <br />
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Detalhes do processo:" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue">
                </dx:ASPxLabel>
                <dx:ASPxMemo ID="memoDescricao" runat="server" Height="160px" Width="400px" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                </dx:ASPxMemo>
                <dx:ASPxLabel ID="lblFinalidade" runat="server" Text="Finalidades:" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue">
                </dx:ASPxLabel>
                <feesc:SelecionarFinalidades ID="SelecionarFinalidades" runat="server" />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <div style="padding-top: 10px; padding-left: 8px;">
        <div style="float: left; padding-right: 8px;">
            <dx:ASPxButton ID="btCancelar" runat="server" Text="Cancelar" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" onclick="btCancelar_Click" 
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            </dx:ASPxButton>                
        </div>
        <div style="float: left">
            <dx:ASPxButton ID="btAbrirProcesso" runat="server" Text="Abrir processo" Width="105px"
                OnClick="abrirProcesso" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" 
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            </dx:ASPxButton>
        </div>
    </div>
    <script type="text/javascript" language="javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function BeginRequestHandler(sender, args) {
            lp.Show();
        }
        function EndRequestHandler(sender, args) {
            lp.Hide();
        }
    </script>        
</asp:Content>