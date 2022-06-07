<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PracaEmpreendedorDocumentos.aspx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorDocumentos" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Page.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <style type="text/css">
        .dxrpControl_MetropolisBlue {
            border-style: none;
        }

        .auto-style1 {
            height: 54px;
        }
    </style>
    <script type="text/javascript">
        var fila = new Array();
        function AdicionarFilaUpload(control) {
            if (control.GetText() != '') {
                fila[fila.length] = control;
            }
        }

        function FazerUploadArquivo() {
            if (fila.length > 0) {
                var control = fila[0];
                control.Upload();
                fila.splice(0, 1);
            } else {
                loadingEnviandoArquivos.Hide();
                btSolicitarAnalise.SetEnabled(true);
                window.location.href = window.location.href;
            }
        }

        function EnvioCompleto(id, control) {
            control.SetVisible(false);
            var texto = eval('textboxObservacao_' + id + '.GetText()');
            eval('textboxObservacao_' + id + '.SetVisible(false)');
            if (texto != null && texto != '')
                callbackAtualizarObservacao.PerformCallback('textboxObservacao_' + id + '|' + texto);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="padding-left: 200px; padding-right: 15px;">
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="800px" Theme="MetropolisBlue" HeaderText="Praça do Empreendedor - Envio de Documentos">
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <dx:ASPxRoundPanel ID="ASPxRoundPanel2" HeaderText="Estágio do processo" runat="server" Width="100%" Theme="MetropolisBlue">
                        <HeaderStyle Font-Size="Large" />
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <dx:ASPxTrackBar ID="ASPxTrackBar1" runat="server" Position="0" PositionStart="0" Step="1" Theme="Moderno" EnableTheming="True" LargeTickEndValue="3" MaxValue="3" PositionEnd="1" Width="100%" AllowMouseWheel="False" DragHandleToolTip="Estágio" LargeTickInterval="1" ReadOnly="True" ScaleLabelHighlightMode="HandlePosition" ScalePosition="RightOrBottom" ShowChangeButtons="False" SmallTickFrequency="2">
                                    <Items>
                                        <dx:TrackBarItem Text="Aguardando envio <br>de documentos" ToolTip="Aguardando envio de documentos" Value="0" />
                                        <dx:TrackBarItem Text="Aguardando análise <br>de documentos" ToolTip="Aguardando análise de documentos" Value="1" />
                                        <dx:TrackBarItem Text="Aguardando retificação <br>de documentos" ToolTip="Aguardando retificação de documentos" Value="2" />
                                        <dx:TrackBarItem Text="Processo concluído" ToolTip="Processo concluído" Value="3" />
                                    </Items>
                                </dx:ASPxTrackBar>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxRoundPanel>
                    <br />
                    <dx:ASPxRoundPanel ClientVisible="false" ID="rpParecer" HeaderText="Parecer" runat="server" Width="100%" Theme="MetropolisBlue" BackColor="#FDD156" ShowHeader="False">
                        <HeaderStyle Font-Size="Large" BackColor="#F5D36E" ForeColor="Black" />
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <table style="width: 100%">
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="&lt;b&gt;Atenção!&lt;/b&gt; Um ou mais documentos enviados juntos a este BICIM foram indeferidos ou é necessário o envio de mais documentos. &lt;br/&gt; Veja abaixo o parecer dados pela Praça do Empreendedor:" EncodeHtml="False">
                                            </dx:ASPxLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <br />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="labelParecer" runat="server" Text="">
                                            </dx:ASPxLabel>
                                        </td>
                                    </tr>
                                </table>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxRoundPanel>
                    <dx:ASPxRoundPanel ID="ASPxRoundPanel3" HeaderText="Documentos" Theme="MetropolisBlue" runat="server" Width="100%">
                        <HeaderStyle Font-Size="Large" />
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxButton ID="btDownloadRelatorio" AutoPostBack="false" runat="server" Text="Imprima aqui o BICIM" RenderMode="Link" Font-Size="Small"></dx:ASPxButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <dx:ASPxButton ID="btDownloadRelConsulta" runat="server" Text="Imprima aqui o relatório da consulta" AutoPostBack="false" Font-Size="Small" RenderMode="Link"></dx:ASPxButton>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                <br />
                                <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%">
                                    <PanelCollection>
                                        <dx:PanelContent runat="server">
                                        </dx:PanelContent>
                                    </PanelCollection>
                                </dx:ASPxPanel>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxRoundPanel>
                    <table style="width: 100%;">
                        <tr>
                            <td align="right">
                                <dx:ASPxButton Style="margin-right: 10px;" ID="btSolicitarAnalise" Width="219px" ClientInstanceName="btSolicitarAnalise" Theme="MetropolisBlue" runat="server" Text="Enviar documentos para análise" Height="30px" OnClick="btSolicitarAnalise_Click">
                                    <ClientSideEvents Click="//Este evento é criado dinamicamente no método CriarFormularioEnvio(BcBoletimInformacaoCDL boletim)" />
                                    <Image IconID="actions_apply_16x16">
                                    </Image>
                                </dx:ASPxButton>
                                <dx:ASPxCallback ID="callbackAtualizarObservacao" ClientInstanceName="callbackAtualizarObservacao" OnCallback="callbackAtualizarObservacao_Callback" runat="server"></dx:ASPxCallback>
                            </td>
                        </tr>
                    </table>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <dx:ASPxLoadingPanel ID="loadingEnviandoArquivos" runat="server" ClientInstanceName="loadingEnviandoArquivos" HorizontalAlign="Center" Modal="True" Text="Realizando envio dos arquivos..." Theme="MetropolisBlue" VerticalAlign="Middle"></dx:ASPxLoadingPanel>
    </div>
    <dx:ASPxCallback ID="callbackExcluirDoc" ClientInstanceName="callbackExcluirDoc" runat="server" OnCallback="callbackExcluirDoc_Callback">
        <ClientSideEvents BeginCallback="function(s, e) {
                                             loadPanelExcArquivo.Show();
                                         }"
            EndCallback="function(s, e) {
                                           window.location.href=window.location.href;
                                       }" />
    </dx:ASPxCallback>
    <dx:ASPxLoadingPanel ID="loadPanelExcArquivo" Theme="MetropolisBlue" ClientInstanceName="loadPanelExcArquivo" Modal="true" Text="Excluindo arquivo..." runat="server"></dx:ASPxLoadingPanel>
</asp:Content>

