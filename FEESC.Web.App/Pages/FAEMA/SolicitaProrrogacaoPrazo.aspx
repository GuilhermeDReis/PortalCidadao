<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="SolicitaProrrogacaoPrazo.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.SolicitaProrrogacaoPrazo" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <style type="text/css">
        .divEspacadoAbaixo {
            padding-bottom: 15px;
        }

        .divControl {
            padding-top: 15px;
        }

        .divConteudo2 {
            padding-left: 220px;
            font-size: 1.2em;
        }

        .semQuebra {
            float: left;
        }

        .corfundo {
            background: #E9EDF1;
            height: 103px;
        }

        .linhahorizontal {
            margin: 0;
            padding: 0;
            width: auto;
            height: 22px;
        }

            .linhahorizontal ul {
                list-style: none;
            }

            .linhahorizontal li {
                display: inline;
                float: left;
                padding: 0px;
                margin: 0;
                width: 133px;
                height: 21px;
            }

        .label {
            height: 22px;
        }

        .textbox {
            height: 22px;
        }

        .botao {
            margin-left: 2px;
        }

        .tabelaTopo {
            margin-top: 13px;
        }

        .botaoPesquisar {
            margin-top: 5px;
        }

        .auto-style11 {
            height: 28px;
            width: 127px;
        }

        .auto-style12 {
            width: 501px;
            height: 28px;
        }

        .auto-style13 {
            height: 27px;
            width: 127px;
        }

        .auto-style14 {
            width: 501px;
            height: 27px;
        }

        .alinhamento-topo {
            font: 12px Arial, Sans-serif;
            width: 200px;
            height: 150px;
            border: 1px solid #c30;
            background: #ffe;
            line-height: 150px;
        }

        .alinhamento-topo10px {
            margin-top: 10px;
        }

        .alinhamento-topo15px {
            margin-top: 15px;
        }

        .alinhamento-bottom10px {
            margin-bottom: 10px;
        }

        .fonte {
            font-size: 22px;
        }
    </style>

    <div class="divConteudo2">
        <asp:Label ID="lblErro" runat="server" Visible="False"></asp:Label>
        <asp:Panel ID="pnlProcesso" runat="server">
            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Prorrogação de Prazo:" Font-Bold="True" Theme="Office2010Blue">
            </dx:ASPxLabel>
            <asp:Panel ID="pnlConsultaSelecionada" CssClass="divControl" runat="server" Visible="True">
                <feesc:DetalhesProcesso ID="DetalhesProcesso1" runat="server" />
            </asp:Panel>
            <div style="margin-top: 5px;">
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Justificativa:" Theme="Office2010Blue">
                </dx:ASPxLabel>
                <dx:ASPxMemo ID="txtJustificativa" runat="server" Width="90%" Theme="Office2010Blue" Height="102px">
                </dx:ASPxMemo>
            </div>

            <br />
            <div>
                <table style="height: 72px;">
                    <tr>
                        <td class="auto-style13">
                            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Quantidade de dias:" Theme="Office2010Blue">
                            </dx:ASPxLabel>

                        </td>
                        <td class="auto-style14">
                            <dx:ASPxSpinEdit ID="txtNumeroDias" runat="server" Number="0" Theme="Office2010Blue" MaxValue="120" MinValue="1">
                            </dx:ASPxSpinEdit>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style11" valign="top">
                            <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Anexar Documento:" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td class="auto-style12">                           
                            <dx:ASPxUploadControl ID="UploadEnviarArquivo" runat="server" Theme="Office2010Blue"
                                Width="550px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" 
                                CancelButton-Text="Cancelar" ShowProgressPanel="True"
                                CssClass="alinhamento-bottom10px"
                                FileUploadMode="OnPageLoad" UploadMode="Standard"
                                OnFileUploadComplete="UploadEnviarArquivo_FileUploadComplete">
                                <ValidationSettings AllowedFileExtensions=".pdf" FileDoesNotExistErrorText="Arquivo não encontrado"
                                    GeneralErrorText="Erro ao enviar o arquivo" MaxFileSize="2097152" MaxFileSizeErrorText="Tamanho do arquivo excedeu o limite  {0} "
                                    NotAllowedFileExtensionErrorText="Extensão do arquivo inválida. Somente PDF.">
                                </ValidationSettings>
                                <BrowseButton Text="Procurar...">
                                </BrowseButton>
                                <CancelButton Text="Cancelar">
                                </CancelButton>            
                            </dx:ASPxUploadControl>
                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Italic="true" Text="Obs: Caso queira envie um arquivo com maiores detalhes. Somente arquivos PDF com tamanho máximo de 2MB" CssClass="alinhamento-topo10px" Theme="Office2010Blue"></dx:ASPxLabel>
                        </td>
                    </tr>
                </table>
            </div>
            <br />
            <dx:ASPxButton ID="btnEnviarProrrogacaoPrazo" runat="server" OnClick="btnEnviarProrrogacaoPrazo_Click" Text="Enviar Prorrogação de Prazo" Theme="Office2010Blue">
            </dx:ASPxButton>
            <dx:ASPxButton ID="btnVoltar" runat="server" OnClick="btnVoltar_Click" Text="Voltar" Theme="Office2010Blue">
            </dx:ASPxButton>
            <br />
        </asp:Panel>
    </div>
</asp:Content>
