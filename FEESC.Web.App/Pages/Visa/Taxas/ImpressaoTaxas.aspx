<%@ Page Language="C#" MasterPageFile="~/Page.Master" Title="Portal Cidadão - Impressão de documentos de arrecadação"
    AutoEventWireup="true" CodeBehind="ImpressaoTaxas.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Taxas.ImpressaoTaxas"
    EnableEventValidation="true" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ MasterType VirtualPath="~/Page.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div style="margin-left: 5px; overflow: auto; max-width: 79%; float: left">
        <%--<asp:GridView ID="GridViewLancamento" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="Id" AllowPaging="True" DataSourceID="dsLancamentos"
                    Width="554px" SelectedRowStyle-BackColor="#d4d0c8" BorderWidth="1px" 
                    onrowdatabound="GridViewLancamento_RowDataBound">
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" ButtonType="Image" CancelText="Cancelar"
                            DeleteText="Excluir" EditText="Editar" InsertText="Inserir" NewText="Novo" SelectImageUrl="~/Images/icoSelecionar.gif"
                            SelectText="Selecionar" UpdateText="Atualizar" />
                        <asp:BoundField DataField="Id" HeaderText="Id" SortExpression="Id" Visible="False" />
                        <asp:BoundField DataField="Exercicio" HeaderText="Exercicio" SortExpression="Exercicio" />
                        <asp:BoundField DataField="ValorLancamento" HeaderText="Valor Lancamento" SortExpression="ValorLancamento"
                            DataFormatString="{0:C2}" />
                        <asp:BoundField DataField="ValorAtualizado" HeaderText="Valor Atualizado" SortExpression="ValorAtualizado"
                            DataFormatString="{0:C2}" />
                        <asp:BoundField DataField="DataEmissao" DataFormatString="{0:d}" HeaderText="Vencimento"
                            SortExpression="DataEmissao" />
                        <asp:BoundField DataField="Tributo" HeaderText="Tributo" SortExpression="Tributo" />
                        <asp:BoundField DataField="LancSituacao" HeaderText="Situa&#231;&#227;o" SortExpression="LancamentoSituacao" />
                        <asp:BoundField DataField="Processo" HeaderText="Processo" />
                        <asp:TemplateField HeaderText="Origem">
                            <ItemTemplate>
                                <asp:Label ID="lblOrigem" runat="server" Text="Label"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <asp:Label ID="Label1" runat="server" Text="Não possui lancamentos para o tributo Vigilância Sanitária"
                            Width="387px"></asp:Label>
                    </EmptyDataTemplate>
                    <SelectedRowStyle BackColor="#D4D0C8" />
                </asp:GridView>--%>
        <dx:ASPxGridView ID="grvLancamento" DataSourceID="dsLancamentos" runat="server" AutoGenerateColumns="False" EnableTheming="True" Theme="MetropolisBlue"
            KeyFieldName="Id" Width="100%">
            <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
            <Columns>
                <dx:GridViewDataTextColumn Caption="Exercício" FieldName="Exercicio" VisibleIndex="0" Width="35px"></dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Vlr. lanc." FieldName="ValorLancamento" VisibleIndex="1" Width="45px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Vlr. atual" FieldName="ValorAtualizado" VisibleIndex="2" Width="45px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Dt. emissão" FieldName="DataEmissao" VisibleIndex="3" Width="60px">
                    <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy">
                    </PropertiesTextEdit>
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Tributo" FieldName="Tributo.Descricao" VisibleIndex="4" Width="50px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Situação" FieldName="LancSituacao" ShowInCustomizationForm="True" VisibleIndex="5" Width="50px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo" VisibleIndex="6" Width="50px">
                </dx:GridViewDataTextColumn>
                <%--<dx:GridViewDataTextColumn Caption="Origem" FieldName="OrigemLancamento.Descricao" VisibleIndex="7" Width="65px">
                </dx:GridViewDataTextColumn>--%>
                <dx:GridViewDataButtonEditColumn Caption=" " FieldName="Id" VisibleIndex="7" Width="16px">
                    <DataItemTemplate>
                        <dx:ASPxButton ID="btnImprimirLancamento" runat="server" AutoPostBack="false" OnClick="btnImprimirLancamento_Click" OnInit="btnImprimirLancamento_Init" RenderMode="Link" Theme="MetropolisBlue" UseSubmitBehavior="false">
                            <Image IconID="print_print_16x16gray">
                            </Image>
                        </dx:ASPxButton>
                    </DataItemTemplate>
                </dx:GridViewDataButtonEditColumn>
            </Columns>
        </dx:ASPxGridView>
        <asp:ObjectDataSource ID="dsLancamentos" runat="server" SelectMethod="GetLancamentoPessoaVisa"
            TypeName="FEESC.Model.BLL.Siatu.LancamentoBLL" OnSelecting="dsLancamentos_Selecting">
            <SelectParameters>
                <asp:Parameter Name="idPessoa" Type="Int32" />
            </SelectParameters>
        </asp:ObjectDataSource>
    </div>
</asp:Content>
