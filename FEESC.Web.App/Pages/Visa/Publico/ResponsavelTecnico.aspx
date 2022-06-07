<%@ Page Language="C#" MasterPageFile="~/Page.Master" Theme="Padrao" AutoEventWireup="true"
    CodeBehind="ResponsavelTecnico.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.ResponsavelTecnico"
    Title="Baixa de responsável técnico" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div class="divConteudo">
        <asp:MultiView ID="MultiViewRespTecnico" runat="server" ActiveViewIndex="0">
            <asp:View ID="ViewLogin" runat="server">
                <div class="divLinhas">
                    <div class="divItemLinhaEsquerda" style="text-align: left;">
                        <asp:Label ID="lbLogin" EnableTheming="false" runat="server" Text="Informe seus dados para solicitação de baixa de responsável técnico. Para acessar como pessoa jurídica, informe sua inscrição de ERP. Para acessar como pessoa física, informe o seu CPF e o CNPJ."></asp:Label>
                    </div>
                </div>
                <div class="divLinhas">
                    <div class="divItemLinhaEsquerda">
                        <asp:Label ID="lbIncricaoERP" runat="server" Font-Bold="True" Text="Inscrição do ERP: "></asp:Label>
                    </div>
                    <div class="divItemLinhaEsquerda">
                        <ext:TextField ID="NumberFieldERP" runat="server">
                        </ext:TextField>
                        <br />
                        &nbsp;</div>
                </div>
                <div class="divLinhas">
                </div>
                <div class="divLinhas">
                    <div class="divItemLinhaEsquerda">
                        <asp:Label ID="lbCPF" runat="server" Font-Bold="True" Text="Informe CPF: "></asp:Label>
                    </div>
                    <div class="divItemLinhaEsquerda">
                        <ext:TextField ID="NumberFieldCPF" runat="server" MaxLength="11" MinLength="11" MinLengthText="Deve conter 11 dígitos">
                        </ext:TextField>
                        <asp:Button ID="BtValidaPf" runat="server" Text="Validar" OnClick="BtValidaPf_Click1" />
                        <br />
                        <br />
                        <asp:GridView ID="GridViewAlvarasPessoaFisica" runat="server" AutoGenerateColumns="False"
                            DataKeyNames="Id" OnRowDataBound="GridViewAlvarasPessoaFisica_RowDataBound">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="False" CommandName="Select"
                                            ImageUrl="~/Images/icoSelecionar.gif" Text="Selecionar" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Nome">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lbNome" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DataPeticao" HeaderText="Peti&#231;&#227;o" SortExpression="DataPeticao" />
                                <asp:BoundField DataField="DataEmissao" HeaderText="Emiss&#227;o" SortExpression="DataEmissao" />
                                <asp:BoundField DataField="DataValidade" Visible="false" HeaderText="Validade" SortExpression="DataValidade" />
                                <asp:TemplateField HeaderText="Logradouro">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lbLog" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="N&#250;mero">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lbNumero" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <asp:Label ID="Label2" runat="server" Text="Nenhum alvará localizado."></asp:Label>
                            </EmptyDataTemplate>
                            <SelectedRowStyle BackColor="#D4D0C8" />
                        </asp:GridView>
                    </div>
                </div>
                <div class="divLinhas">
                    <div class="divItemLinhaDireita">
                        <br />
                        <asp:Button ID="btnAnterior" runat="server" OnClick="btnAnterior_Click" Text="Anterior"
                            Visible="False" />
                        <asp:Button ID="btValidaDadosEntrada" runat="server" Text="Próximo" OnClick="btValidaDadosEntrada_Click" />
                        <br />
                    </div>
                </div>
            </asp:View>
            <asp:View ID="ViewResponsavelTecnico" runat="server" OnActivate="ViewResponsavelTecnico_Activate">
                <asp:GridView ID="GridViewTecnicos" runat="server" AutoGenerateColumns="False" DataKeyNames="Id"
                    OnSelectedIndexChanged="GridViewTecnicos_SelectedIndexChanged">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="False" CommandName="Select"
                                    ImageUrl="~/Images/icoSelecionar.gif" Text="Selecionar" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Pessoa" HeaderText="Nome" />
                        <asp:BoundField DataField="NroConselho" HeaderText="NroConselho" SortExpression="NroConselho" />
                    </Columns>
                    <SelectedRowStyle BackColor="#D4D0C8" />
                </asp:GridView>
                <br />
                <div class="divLinhas">
                    <div class="divItemLinhaEsquerda" style="text-align: left;">
                        <asp:Button ID="btRetornar" runat="server" Text="Retornar" OnClick="btRetornar_Click" />
                        <br />
                    </div>
                    <div class="divItemLinhaDireita" style="text-align: left;">
                        <dx:ASPxPanel ID="pnlSolicitacaoUsoSaldo" runat="server" Visible="false" Width="100%">
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <br />
                                    Existe um saldo oriundo de alvarás anteriores que pode ser utilizado para reduzir
                                    o valor da taxa do alvará atual. Ao solicitar utilização deste saldo, somente será
                                    emitida a taxa de expediente. A taxa do alvará será emitida após a análise da solicitação.
                                    <dx:ASPxCheckBox ID="chkSolicitarUsoSaldo" Text="Solicitar uso do saldo" runat="server">
                                    </dx:ASPxCheckBox>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxPanel>
                        <br />
                        <asp:Button ID="btBaixaAlvara" runat="server" OnClick="btBaixaAlvara_Click" Text="Baixa do responsável técnico"
                            Width="231px" Visible="False" />
                    </div>
                </div>
            </asp:View>
            <asp:View ID="ViewImpressao" runat="server">
                <div class="divLinhas">
                    <asp:Label ID="Label1" runat="server" Text="AVISO: para a impressão do boleto é necessário habilitar os popups do navegador."></asp:Label>
                </div>
                <div class="divLinhas">
                    <asp:Button ID="btBoleto" runat="server" OnClick="btBoleto_Click" Text="Impressao do boleto" />
                </div>
                <div class="divLinhas">
                    <asp:Button ID="btResumo" runat="server" OnClick="btResumo_Click" Text="Impressao do resumo do processo" />
                </div>
                <div class="divLinhas">
                    <div class="divItemLinhaDireita" style="width: 100%;">
                        <asp:Button ID="BtFinalizar" runat="server" Text="Finalizar" OnClick="BtFinalizar_Click" />
                    </div>
                </div>
            </asp:View>
        </asp:MultiView>
    </div>
</asp:Content>
