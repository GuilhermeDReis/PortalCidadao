<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="EmissaoDeTaxaBicim.aspx.cs" Inherits="FEESC.Web.App.Pages.PracaEmpreendedor.EmissaoDeTaxaBicim" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">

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

    <div class="renovar-titulo">
        <div class="renovar-titulo-borders"></div>

        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Emitir Taxa Bicim" Theme="MetropolisBlue" AllowEllipsisInText="True" Font-Bold="True" Font-Size="XX-Large" ForeColor="#0072C6"></dx:ASPxLabel>
        <div class="renovar-titulo-borders"></div>
        <div class="conteudo">
            <div class="centralizar">


                <div class="alinhar">
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Style="line-height: 25px;" Theme="MetropolisBlue" Text="Digite o CMC: "></dx:ASPxLabel>
                    &nbsp; &nbsp; 
                    <dx:ASPxTextBox ID="txtCmc" runat="server" Width="170px"></dx:ASPxTextBox>
                    <dx:ASPxButton ID="btnPesquisar" runat="server" Text="Pesquisar" Theme="MetropolisBlue" OnClick="btnPesquisar_Click"></dx:ASPxButton>
                </div>



                <dx:ASPxGridView ID="gridLancamentos" Width="100%" runat="server" AutoGenerateColumns="False" KeyFieldName="Id_Lancamento" ClientVisible="False" ClientInstanceName="gridLancamentos" Theme="MetropolisBlue">

                    <ClientSideEvents SelectionChanged="function(s, e) {
                                                    s.GetSelectedFieldValues('Id_Lancamento',
                                                    function(valores) {
                                                    var total = '';
                                                    valores.forEach(function(v) { total += v + ';'; });
                                                    __hfLancamentos.Set('dados', total);
                                                              }
); 
}" />

                    <Settings ShowTitlePanel="True" />
                    <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
                    <SettingsText Title="Lançamentos" />

                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Id_Lancamento" VisibleIndex="1" Visible="false">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Numero_Consulta" Caption="Consulta" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="CMC" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Exercicio" ShowInCustomizationForm="False" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Valor" VisibleIndex="6">
                            <PropertiesTextEdit DisplayFormatString="C">
                            </PropertiesTextEdit>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewCommandColumn VisibleIndex="0" ShowSelectCheckbox="True">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn FieldName="Status" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Styles>
                        <Header HorizontalAlign="Center" Wrap="True">
                        </Header>
                        <AlternatingRow BackColor="#CAE4FF">
                        </AlternatingRow>
                        <TitlePanel Font-Bold="True" ForeColor="#0072C6">
                        </TitlePanel>
                    </Styles>
                </dx:ASPxGridView>


                <br />

                <dx:ASPxButton ID="btnEmitirBoleto" runat="server" Text="Emitir Boleto" ClientVisible="false" AutoPostBack="true"
                    Font-Bold="True"  Height="30px"
                    Theme="MetropolisBlue" OnClick="btnEmitirBoleto_Click">
                    <Image IconID="content_barcode_16x16office2013"></Image>
                </dx:ASPxButton>
                <dx:ASPxHiddenField ID="hfLancamentos" runat="server" ClientInstanceName="__hfLancamentos"></dx:ASPxHiddenField>

            </div>
        </div>
    </div>

</asp:Content>
