<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSelecaoPessoa.ascx.cs"
    Inherits="FEESC.View.Siatu.Pesquisa.UcSelecaoPessoa" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:MultiView ID="mvPessoa" runat="server" ActiveViewIndex="0">
    <asp:View ID="viewPesquisa" runat="server">
        <div style="float:left; padding-right: 3px;">
            <dx:ASPxTextBox ID="txtCPFCNPJ" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Width="170px">
            </dx:ASPxTextBox>
        </div>
        <dx:ASPxButton ID="btPesquisar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Text="Pesquisar" onclick="btPesquisar_Click">
        </dx:ASPxButton>
    </asp:View>
    <asp:View ID="viewPessoa" runat="server">
        <dx:ASPxLabel ID="lbNomePessoa" runat="server" Font-Bold="True" Text="ASPxLabel">
        </dx:ASPxLabel>
        (<asp:LinkButton ID="linkSelecionarOutra" runat="server" 
            onclick="linkSelecionarOutra_Click">selecionar outra pessoa</asp:LinkButton>
        )
    </asp:View>
</asp:MultiView>
