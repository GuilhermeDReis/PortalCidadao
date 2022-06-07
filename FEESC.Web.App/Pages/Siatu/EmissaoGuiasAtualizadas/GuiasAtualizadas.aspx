<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="GuiasAtualizadas.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.EmissaoGuiasAtualizadas.GuiasAtualizadas" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <style type="text/css">
        .renovar-titulo {
            text-align: center;
            width: 80%;
            margin-left: 20%;
        }

        .renovar-titulo-borders {
            border-radius: 100% 100%;
            background-color: silver;
            height: 2px;
            transform: scaleX(0.7);
        }

        .conteudo {
            height: 100%;
            text-align: left;
            padding: 10px;
            padding-top: 30px;
        }

        .alinhar {
            display: inline-flex;
            padding-right: 15px;
        }

        .centralizar {
            text-align: center;
        }

        .alturaColunaGridLancamentos {
            height: 45px;
        }
    </style>
    <script src="../../../Javascript/JSUtils.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="renovar-titulo">
        <div class="renovar-titulo-borders"></div>
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Guias atualizadas" Theme="MetropolisBlue" AllowEllipsisInText="True" Font-Bold="True" Font-Size="Large" ForeColor="#0072C6"></dx:ASPxLabel>
        <div class="renovar-titulo-borders"></div>
        <div class="conteudo">
            <dx:ASPxPanel runat="server" ClientInstanceName="_pnlIdentificaContribuinte" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxRoundPanel ID="rndpnlTributo" runat="server" Width="100%" Theme="MetropolisBlue" HeaderText="Selecione uma opção" ClientInstanceName="__rndpnlTributo" ContentPaddings-Padding="10" ClientVisible="true" OnContentCallback="rndpnlTributo_ContentCallback" style="color: #FF0000; font-size: medium;">
                            <ContentPaddings Padding="10px"></ContentPaddings>
                            <HeaderImage IconID="actions_costanalysis_32x32devav">
                            </HeaderImage>
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <dx:ASPxComboBox runat="server" AllowNull="True" ValueType="System.Int32" NullText="Selecione..." CallbackPageSize="27" EnableCallbackMode="True" AutoResizeWithContainer="True" Width="40%" Height="33px" ClientInstanceName="_cbxTributos" Theme="MetropolisBlue" EnableTheming="True" Font-Size="Medium" ToolTip="Selecione" ID="cbxTributos" OnCallback="cbxTributos_Callback">
                                        <ClientSideEvents SelectedIndexChanged="function(s, e){
                                                __cbpGuias.PerformCallback();             
                                            }"></ClientSideEvents>

                                        <ClearButton DisplayMode="OnHover"></ClearButton>
                                    </dx:ASPxComboBox>

                                    <br />

                                    <asp:Label ID="Label1" runat="server" Text="Favor aguardar 30 minutos após a emissão para que o sistema possa registrar o boleto"></asp:Label>
                                    <br />
                                    <br />
                                    <dx:ASPxCallbackPanel ID="cbpGuias" runat="server" Width="100%" Theme="MetropolisBlue" ClientInstanceName="__cbpGuias" OnCallback="cbxTributos_Callback">
                                        <PanelCollection>
                                            <dx:PanelContent runat="server">
                                                <div class="divConteudo2">
                                                    <iframe id="iFrameGuias" runat="server" height="860px" name="I1" style="border:none" width="99%"></iframe>
                                                </div>
                                            </dx:PanelContent>
                                        </PanelCollection>
                                    </dx:ASPxCallbackPanel>


                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxRoundPanel>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
        </div>
    </div>
</asp:Content>
