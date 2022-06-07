<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Aviso.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.Aviso" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>





<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript">
        function VoltarClick() {
            cbpRelacaoDocumentacao.SetVisible(false);
            pnlFiltro.SetVisible(true);
        }

        function mostraDivEquivaleLILP(sim) {
            if (sim) {
                document.getElementById('equivaleLILP').style.display = 'block';
            } else {
                document.getElementById('equivaleLILP').style.display = 'none';
            }
        }
        function openRelatorio() {
            window.open("ViewArquivoPDF.aspx", "_blank");
        }
    </script>
    <div style="margin-left: 20%">
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Theme="Office2010Silver" Width="100%" HeaderText="Aviso">
             
            <PanelCollection>
<dx:PanelContent runat="server">
    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Sistema está indisponível por tempo indeterminado. Por favor dirija-se até a FAEMA.">
    </dx:ASPxLabel>
                <br />
    Telefone de Contato: (47) 3381-6200
                </dx:PanelContent>
</PanelCollection>
             
        </dx:ASPxRoundPanel>
    </div>
</asp:Content>