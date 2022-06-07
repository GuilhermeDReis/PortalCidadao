<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="DeclaracaoQuitacaoITBI.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Relatorios.DeclaracaoQuitacaoITBI" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
      <style>
        .link {
            color: #333333;
            border: 1px solid #c0c0c0;
            background-color: white;
            padding: 5px 20px;
            margin-top: 1px;
            text-decoration: none;
        }

            .link:hover {
                border: 1px solid #0072C6;
                background-color: #0072C6;
            }

        .row {
            width: 100%;
        }

        .block {
            display: inline-block;
        }

        .title {
            font-size: 130%;
            font-weight: bold;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">




 <div class="divConteudo">
        <div class="row">
            <div class="block">
                <asp:Label ID="lbTitulo" CssClass="title" Text="Declaração de Quitação ITBI" runat="server" />
            </div>
        </div>

        <dx:ASPxCallbackPanel ID="cbkEmissaoCND" ClientInstanceName="cbkEmissaoCND" OnCallback="cbkEmissaoCND_Callback" runat="server">
            <ClientSideEvents EndCallback="function(s, e){ if(s.cp_cndGeradaComSucesso){ window.location.replace(s.cp_urlRedirect); } }" />
            <PanelCollection>
                <dx:PanelContent>
                    <dx:ASPxTextBox ID="txtITBI" Caption="Número da guia ITBI (DAM)" CaptionSettings-Position="Top" Theme="MetropolisBlue" Width="170px" runat="server">
                        <MaskSettings Mask="999999" PromptChar=" " />

<CaptionSettings Position="Top"></CaptionSettings>

                        <ValidationSettings Display="Dynamic">
                        </ValidationSettings>
                    </dx:ASPxTextBox>
                    <div style="width: 250px; margin-top: 10px;">
                        <p style="font-family: 'Segoe UI', Helvetica, 'Droid Sans', Tahoma, Geneva, sans-serif; font-size: 12px; color: rgb(99, 42, 57);">
                            Captcha:
                        </p>
                        <asp:Image ID="ImageCaptcha" runat="server" ImageUrl="~/Pages/CaptchaJpegImage.aspx" Width="250px" />
                        <dx:ASPxTextBox ID="tbCaptcha" MaxLength="6" Width="250px" Theme="MetropolisBlue" Height="29px"
                            NullText="Digite o código da imagem acima" runat="server" />
                    </div>
                    <div style="margin-top: 10px; margin-left: 50px;">
                        <dx:ASPxButton ID="btPesquisar" Text="Emitir Certidão" Theme="MetropolisBlue"
                            Width="150px" AutoPostBack="false" EnableTheming="True" runat="server" OnClick="btPesquisar_Click">
                            <%--<ClientSideEvents Click="function(s, e){ cbkEmissaoCND.PerformCallback(); }" />--%>
                        </dx:ASPxButton>
                    </div>
                    <asp:Label ID="lbMensagem" runat="server" ForeColor="Red" Width="100%" Height="110px"></asp:Label>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxCallbackPanel>
    </div>


</asp:Content>
