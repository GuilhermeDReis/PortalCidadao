<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" AutoEventWireup="true" CodeBehind="InformacoesAdicionais.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.RecursosNaturais.InformacoesAdicionais" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Informações adicionais para o processo" Theme="Office2010Silver" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <div id="divInfoFinalidadeOutros" runat="server">
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Informe um descrição para a finalidade 'Outros' (min.: 10 caracteres):" Theme="Office2010Silver">
                    </dx:ASPxLabel>
                    <dx:ASPxMemo ID="memoinfoFinalidadeOutros" runat="server" ClientInstanceName="memoInfoAdicional" Height="71px" MaxLength="999" Theme="Office2010Silver" Width="100%">
                    </dx:ASPxMemo>
                    <br />
                </div>
                <div id="divInfoAdicional">
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Informe detalhes adicionais para o processo (opcional):" Theme="Office2010Silver">
                    </dx:ASPxLabel>
                    <dx:ASPxMemo ID="memoInfoAdicional" runat="server" ClientInstanceName="memoInfoAdicional" Height="71px" MaxLength="999" Theme="Office2010Silver" Width="100%">
                    </dx:ASPxMemo>
                </div>
                <br />
                <br />
                <div>
                    <dx:ASPxButton ID="btnVoltar" runat="server" ClientInstanceName="btnVoltar" Text="Voltar" Theme="Office2010Silver" OnClick="btnVoltar_Click">
                    <ClientSideEvents Click="function(s, e) {
	lpPadrao.Show();
}" />
                    </dx:ASPxButton>
                    &emsp;&emsp;
                    <dx:ASPxButton ID="btnProximo" runat="server" ClientInstanceName="btnProximo" Text="Próximo" Theme="Office2010Silver" OnClick="btnProximo_Click">
                    <ClientSideEvents Click="function(s, e) {
	lpPadrao.Show();
}" />
                    </dx:ASPxButton>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>

</asp:Content>
