<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" AutoEventWireup="true" CodeBehind="SelecaoTipoProcesso.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.RecursosNaturais.SelecaoTipoProcesso" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Seleção do tipo de processo" Theme="Office2010Silver" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Selecione o processo que deseja abrir:" Theme="Office2010Silver">
                </dx:ASPxLabel>
                <dx:ASPxRadioButtonList ID="rblstTipoProcesso" runat="server" ClientInstanceName="rblstTipoProcesso" EnableTheming="True" TextField="DescricaoAssunto" Theme="Office2010Silver" ValueField="Id" ValueType="System.Int32" DataSourceID="odsTiposProcessos" OnDataBound="rblstTipoProcesso_DataBound">
                </dx:ASPxRadioButtonList>
                <asp:ObjectDataSource ID="odsTiposProcessos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Fluxo.SwFiscTipoProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="GetProcessosRecursosNaturais" TypeName="FEESC.Model.BLL.Fluxo.SwFiscTipoProcessoBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                <br />
                <hr />
                <div>
                    <dx:ASPxButton ID="btnProximo" runat="server" ClientInstanceName="btnProximo" Text="Próximo" Theme="Office2010Silver" OnClick="btnProximo_Click">
                        <ClientSideEvents Click="function(s, e){
                                if (rblstTipoProcesso.GetSelectedIndex() &lt; 0){
                                    MostrarAvisoPopup('Selecione um processo para prosseguir com a abertura!');
                                    e.processOnServer = false;
                                } else {
						            e.processOnServer = true;
                            	    lpPadrao.Show();
								}
                            }" />
                    </dx:ASPxButton>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Doc Area Verde" Visible="False" />
                    &nbsp;&nbsp;
                    <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Doc Compensação de area ambiental" EnableViewState="False" Visible="False" />
                    &nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button5" runat="server" OnClick="Button5_Click" Text="Doc &quot;Recuperção de area degradada&quot;" Visible="False" />
                    &nbsp;&nbsp;
                    <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Doc Corte &quot;Vegetação Árvores de Risco&quot;" Visible="False" />
                    &nbsp;&nbsp;
                    <asp:Button ID="Button4" runat="server" OnClick="Button4_Click" Text="Doc Corte &quot;Árvores Isoladas&quot;" Visible="False" />
                    &nbsp;&nbsp;
                    <asp:Button ID="Button6" runat="server" OnClick="Button6_Click" Text="Doc Supressão de vegetação em area urbana" Visible="False" />
                    <br />
                    <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button7" runat="server" OnClick="Button7_Click" Text="Doc para a Exploração de Palmito" Visible="False" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button8" runat="server" OnClick="Button8_Click1" Text="CorteVegetacao" Visible="False" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button9" runat="server" OnClick="Button9_Click" Text="Atualizacao De Recursos Hidricos" Visible="False" />
                    &nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button10" runat="server" OnClick="Button10_Click" Text="Doc RegulariozacaoAPP" Visible="False" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <br />
                    <br />
                    &nbsp;<asp:Button ID="Button11" runat="server" OnClick="Button11_Click" Text="Doc ReposicaoFlorestal" Visible="False" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button12" runat="server" OnClick="Button12_Click" Text="Doc Terra Planagem" Visible="False" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button13" runat="server" OnClick="Button13_Click" Text="Certidoes Diversas" Visible="False" />
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
</asp:Content>
