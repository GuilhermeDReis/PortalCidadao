<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="IssOnline.aspx.cs" Inherits="FEESC.Web.App.Pages.IssOnline.IssOnline" %>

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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="renovar-titulo">
        <div class="renovar-titulo-borders"></div>
        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="ISS OnLine (Novo)" Theme="MetropolisBlue" AllowEllipsisInText="True" Font-Bold="True" Font-Size="Large" ForeColor="#0072C6"></dx:ASPxLabel>
        <div class="renovar-titulo-borders"></div>
    </div>

    <br />
    <br />
    <table style="background-color: #d3d3d3; width: 80%;">
        <tr>
            <td align="center">
                <h2>Preencha os dados abaixo</h2>
            </td>

        </tr>
    </table>


    <table>
        <tr>
            <td>
                <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Selecione o tipo de Imposto"></dx:ASPxLabel>
            </td>
            <td>
                <dx:ASPxRadioButtonList ID="rbImposto" Width="200px" runat="server" AutoPostBack="true" SelectedIndex="0" OnSelectedIndexChanged="rbImposto_SelectedIndexChanged" RepeatDirection="Horizontal">
                    <Items>
                        <dx:ListEditItem Selected="True" Text="Imposto próprio" Value="Imposto próprio" />
                        <dx:ListEditItem Text="Retenção" Value="Retenção" />
                    </Items>
                </dx:ASPxRadioButtonList>
            </td>
        </tr>


        <tr>
            <td>
                <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Informe seu CMC/CNPJ (sem pontos ou barras):"></dx:ASPxLabel>
            </td>
            <td>
                <dx:ASPxTextBox ID="textCnpj" runat="server" Width="200px"></dx:ASPxTextBox>
            </td>
            <td>
                <dx:ASPxButton ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" Style="height: 21px" Font-Bold="False">
                    <Image IconID="chart_previewchart_16x16office2013">
                    </Image>
                </dx:ASPxButton>
            </td>
        </tr>

    </table>

    <table style="background-color: #d3d3d3; width: 80%;">
        <tr>
            <td align="center">
                <h2>Dados do contribuinte</h2>
            </td>

        </tr>
    </table>


    <table>
        <tr>
            <td style="width: 260px">
                <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Nome contribuinte"></dx:ASPxLabel>
            </td>
            <td style="width: 300px" align="left">
                <dx:ASPxTextBox ID="textNomeContribuinte" ReadOnly="true" runat="server" Width="100%"></dx:ASPxTextBox>
            </td>
        </tr>

        <tr>
            <td>
                <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Endereço contribuinte"></dx:ASPxLabel>
            </td>
            <td style="width: 300px" align="left">
                <dx:ASPxTextBox ID="textEnderecoContribuinte" ReadOnly="true" runat="server" Width="100%"></dx:ASPxTextBox>
            </td>
        </tr>
    </table>
    <table>
        <tr>
            <td style="width: 260px">
                <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Mês competencia"></dx:ASPxLabel>

            </td>
            <td style="width: 200px" align="left">
                <dx:ASPxComboBox ID="cbMes" runat="server" SelectedIndex="0">
                    <Items>
                        <dx:ListEditItem Selected="True" Text="Janeiro" Value="1" />
                        <dx:ListEditItem Text="Fevereiro" Value="2" />
                        <dx:ListEditItem Text="Março" Value="3" />
                        <dx:ListEditItem Text="Abril" Value="4" />
                        <dx:ListEditItem Text="Maio" Value="5" />
                        <dx:ListEditItem Text="Junho" Value="6" />
                        <dx:ListEditItem Text="Julho" Value="7" />
                        <dx:ListEditItem Text="Agosto" Value="8" />
                        <dx:ListEditItem Text="Setembro" Value="9" />
                        <dx:ListEditItem Text="Outrubro" Value="10" />
                        <dx:ListEditItem Text="Novembro" Value="11" />
                        <dx:ListEditItem Text="Dezembro" Value="12" />
                    </Items>
                </dx:ASPxComboBox>
            </td>
            <td>
                <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Ano"></dx:ASPxLabel>
            </td>
            <td>
                <dx:ASPxComboBox ID="cbAno" runat="server" ValueType="System.String"></dx:ASPxComboBox>
            </td>
        </tr>
        <tr>
            <td>
                <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="Alíquota"></dx:ASPxLabel>
            </td>
            <td style="width: 200px" align="left">
                <dx:ASPxRadioButtonList ID="rbAliquota" runat="server" SelectedIndex="0" RepeatDirection="Horizontal">
                    <Items>
                        <dx:ListEditItem Selected="True" Text="5%" Value="5" />
                        <dx:ListEditItem Text="3%" Value="3" />
                        <dx:ListEditItem Text="2%" Value="2" />
                    </Items>
                </dx:ASPxRadioButtonList>
            </td>
        </tr>

        <tr>
            <td>
                <dx:ASPxLabel ID="ASPxLabel18" runat="server" Text="Total Receita (R$) Ex.: 2500,00" Font-Bold="True"></dx:ASPxLabel>
            </td>
            <td>
                <dx:ASPxTextBox ID="textValorImposto" runat="server" Width="170px"></dx:ASPxTextBox>
            </td>
        </tr>
    </table>


    <table style="background-color: #d3d3d3; width: 80%;">
        <tr>
            <td align="center">
                <h2>Informações do Prestador</h2>
            </td>
        </tr>
    </table>

    <table>
        <tr>
            <td width="260px">
                <dx:ASPxLabel ID="ASPxLabel19" runat="server" Text="CNPJ Prestador"></dx:ASPxLabel>
            </td>
            <td align="center">
                <dx:ASPxTextBox ID="textCnpjPrestado" ClientInstanceName="textCnpjPrestado" runat="server" Width="170px" Enabled="False"></dx:ASPxTextBox>
            </td>
        </tr>

        <tr>
            <td>
                <dx:ASPxLabel ID="ASPxLabel20" runat="server" Text="Imposto Retido (R$):"></dx:ASPxLabel>
            </td>
            <td align="center">
                <dx:ASPxTextBox ID="textValorImpostoPrestado" ClientInstanceName="textValorImpostoPrestado" runat="server" Width="170px" Enabled="False"></dx:ASPxTextBox>
            </td>
            <td>
                <dx:ASPxButton ID="btnAdicionar" Enabled="False" AutoPostBack="true" runat="server" Text="Adicionar" OnClick="btnAdicionar_Click">
                    <%--<ClientSideEvents Click="function(s, e) {    gridPrestadores.PerformCallback(textCnpjPrestado.GetText() + ';' + textValorImpostoPrestado.GetText());   }" />--%>
                </dx:ASPxButton>
            </td>
        </tr>
    </table>

    <dx:ASPxGridView ID="gridPrestadores" KeyFieldName="Cnpj" ClientInstanceName="gridPrestadores" runat="server" Width="80%" AutoGenerateColumns="False" OnRowDeleting="gridPrestadores_RowDeleting">
        <Settings ShowFooter="True" />
        <Columns>
            <dx:GridViewDataTextColumn Caption="CNPJ Prestador" FieldName="Cnpj" VisibleIndex="0">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Imposto Retido" FieldName="Valor" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewCommandColumn ButtonType="Link" ShowDeleteButton="True" VisibleIndex="2">
            </dx:GridViewCommandColumn>
        </Columns>
        <TotalSummary>
            <dx:ASPxSummaryItem DisplayFormat="Total imposto(R$): {0}" FieldName="Valor" SummaryType="Sum" />
        </TotalSummary>
    </dx:ASPxGridView>

    <dx:ASPxTextBox ID="textTotalPrestador" Visible="false" Enabled="false" runat="server" Width="170px"></dx:ASPxTextBox>


    <table style="background-color: #d3d3d3; width: 80%; align: center;">
        <tbody>
            <tr>
                <td style="width: 325px" align="right">
                    <dx:ASPxButton ID="btnVersaoPrestador" Enabled="false" runat="server" Text="Versão para impressao dos prestadores" OnClick="btnVersaoPrestador_Click"></dx:ASPxButton>
                </td>
                <td style="width: 325px" align="right">
                    <dx:ASPxButton ID="btnEmitirGuia" Enabled="false" runat="server" Text="Emitir guia" OnClick="btnEmitirGuia_Click" Font-Bold="True" Font-Size="10pt">
                        <Image IconID="actions_download_16x16office2013">
                        </Image>
                    </dx:ASPxButton>
                </td>
            </tr>
        </tbody>
    </table>


</asp:Content>
