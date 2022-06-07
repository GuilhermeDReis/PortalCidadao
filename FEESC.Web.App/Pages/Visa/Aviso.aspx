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
    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Sistema está indisponível temporariamente.">
    </dx:ASPxLabel>
                <br />
    Qualquer dúvida entrar em contato com a Vigilância Sanitária pelo telefone: (47) <span style="color: rgb(34, 34, 34); font-family: arial, sans-serif; font-size: 13px; font-style: normal; font-variant-ligatures: normal; font-variant-caps: normal; font-weight: normal; letter-spacing: normal; orphans: 2; text-align: left; text-indent: 0px; text-transform: none; white-space: normal; widows: 2; word-spacing: 0px; -webkit-text-stroke-width: 0px; background-color: rgb(255, 255, 255); text-decoration-style: initial; text-decoration-color: initial; display: inline !important; float: none;">3381-6230.</span>
                </dx:PanelContent>
</PanelCollection>
             
        </dx:ASPxRoundPanel>
    </div>
</asp:Content>