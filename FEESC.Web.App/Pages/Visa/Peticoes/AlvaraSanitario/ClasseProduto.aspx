<%@ Page Title="" Language="C#" MasterPageFile="AlvaraSanitario.Master" AutoEventWireup="true"
    CodeBehind="ClasseProduto.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.ClasseProduto" %>

<%@ MasterType VirtualPath="~/Pages/Visa/Peticoes/AlvaraSanitario/AlvaraSanitario.master" %>
<%@ Register Src="../../../../UserControl/Visa/Selecao/UcSelecaoClasseProduto.ascx"
    TagName="UcSelecaoClasseProduto" TagPrefix="uc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">

    <script type="text/javascript">
        window.onload = SetMaxLength;

        function SetMaxLength() {
            if (!memo)
                return;

            memo.maxLength = 300;
            memo.maxLengthTimerToken = window.setInterval(function() {
                var text = memo.GetText();
                if (text && text.length > memo.maxLength)
                    memo.SetText(text.substr(0, memo.maxLength));
            }, 10);
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Classes de Produto" Font-Size="Large"
        ForeColor="#0066FF">
    </dx:ASPxLabel>
    <br />
    <br />
    <div id="info-text" class="grid-texto">
        Escolha as classes do produto referente ao seu alvará.
        <br />
        <br />
        Em caso de problemas com o alvará, entre em contato com a Vigilância Sanitária através
        do telefone (47) 3381-6230.
    </div>
    <br />
    <uc1:UcSelecaoClasseProduto ID="UcSelecaoClasseProduto1" runat="server" />
    <br />
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="-19px" HeaderText="Outras classes" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Bold="True" Text="Caso a sua classe de produto não esteja cadastrada acima, informe manualmente na caixa abaixo:">
                </dx:ASPxLabel>
                <dx:ASPxMemo ID="ASPxMemo1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Height="71px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Width="100%" ClientInstanceName="memo">
                </dx:ASPxMemo>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <dx:ASPxButton ID="btProximo" runat="server" Text="Próximo" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" OnClick="btProximo_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
    </dx:ASPxButton>
</asp:Content>
