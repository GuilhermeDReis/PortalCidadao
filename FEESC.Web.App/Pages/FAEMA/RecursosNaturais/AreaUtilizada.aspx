<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" AutoEventWireup="true" CodeBehind="AreaUtilizada.aspx.cs" Inherits="FEESC.Web.App.Pages.FAEMA.RecursosNaturais.AreaUtilizada" %>

<%@ MasterType VirtualPath="~/Pages/FAEMA/RecursosNaturais/RecursosNaturaisMaster.master" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../../../Javascript/JSUtils.js" type="text/javascript">
    </script>
    <script type="text/javascript">
        function mostrarDivIBAMA(mostrar) {
            if (mostrar) {
                document.getElementById('ctl00_ctl00_ContentBody_ContentPlaceHolder1_ASPxRoundPanel1_divNroIBAMA').style.display = 'block';
            } else {
                document.getElementById('ctl00_ctl00_ContentBody_ContentPlaceHolder1_ASPxRoundPanel1_divNroIBAMA').style.display = 'none';
            }
        }
    </script>
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Dados da área utilizada" Theme="Office2010Silver" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                 <div id="divHectares" runat="server">
                       <br />
                    <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Área Utilizada em (Hec):" Theme="Office2010Silver">
                    </dx:ASPxLabel>
                    <dx:ASPxTextBox ID="txtHectare" runat="server" ClientInstanceName="txtHectare" Theme="Office2010Silver" Width="80px" EnableClientSideAPI="True">
                        <MaskSettings Mask="&lt;0..999999999&gt;.&lt;00..99&gt;" />
                    </dx:ASPxTextBox>
                    </div>
                <div id="divQntdeArvores" runat="server">
                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Informe a quantidade de árvores:" Theme="Office2010Silver">
                    </dx:ASPxLabel>
                    <br />                  
                    <dx:ASPxSpinEdit ID="seQntdeArvores" runat="server" AllowNull="False" Number="0" NumberType="Integer" Theme="Office2010Silver" Width="70px" MaxValue="9999999">
                    </dx:ASPxSpinEdit>
                    <br />
                    <asp:Label ID="Label1" runat="server" Text="Informe a área em hectares:"></asp:Label>                   
                </div>              
                <div id="divAreaLote" runat="server">
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Área total do imóvel/lote (m²):" Theme="Office2010Silver">
                    </dx:ASPxLabel>
                    <dx:ASPxTextBox ID="txtAreaLote" runat="server" ClientInstanceName="txtAreaLote" Theme="Office2010Silver" Width="80px">
                        <MaskSettings Mask="&lt;0..999999999&gt;.&lt;00..99&gt;" />
                    </dx:ASPxTextBox>
                </div>
                <div id="divAreaUtilizada" runat="server">
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Área utilizada (m²):" Theme="Office2010Silver">
                    </dx:ASPxLabel>
                    <dx:ASPxTextBox ID="txtAreaUtilizada" runat="server" ClientInstanceName="txtAreaUtilizada" Theme="Office2010Silver" Width="80px">
                        <MaskSettings Mask="&lt;0..9999999&gt;.&lt;00..99&gt;" />
                    </dx:ASPxTextBox>
                </div>
                <div id="divReutilizacaoMadeira" runat="server">
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Haverá reutilização da madeira?" Theme="Office2010Silver">
                    </dx:ASPxLabel>
                    <br />
                    <div style="float: left; width: 60px;">
                        <dx:ASPxRadioButton ID="rbSim" runat="server" ClientInstanceName="rbSim" GroupName="rbReutilizacao" Text="Sim" Theme="Office2010Silver">
                            <ClientSideEvents CheckedChanged="function(s, e){
                                mostrarDivIBAMA(s.GetChecked());
                            }"
                                Init="function(s, e){
                                mostrarDivIBAMA(s.GetChecked());
                            }" />
                        </dx:ASPxRadioButton>
                    </div>
                    <div style="display: inline-block;">
                        <dx:ASPxRadioButton ID="rbNao" runat="server" ClientInstanceName="rbNao" GroupName="rbReutilizacao" Text="Não" Theme="Office2010Silver">
                            <ClientSideEvents Init="function(s, e){
                                mostrarDivIBAMA(!s.GetChecked());
                            }"
                                CheckedChanged="function(s, e){
                                mostrarDivIBAMA(!s.GetChecked());
                            }" />
                        </dx:ASPxRadioButton>
                    </div>
                </div>
                <div id="divPequenoProduto" runat="server">
                    <br />
                    <dx:ASPxCheckBox ID="chkPequenoProdutor" runat="server" ClientInstanceName="chkPequenoProdutor" Theme="Office2010Silver" Text="Pequeno produtor"></dx:ASPxCheckBox>
                </div>
                <div id="divNroIBAMA" runat="server">
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Número do Cadastro Técnico Federal - IBAMA:" Theme="Office2010Silver">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Para saber mais sobre o Cadastro Técnico Federal, visite o site do " Theme="Office2010Silver" Font-Italic="True" Font-Size="X-Small">
                    </dx:ASPxLabel>
                    <dx:ASPxHyperLink ID="lnkSiteIbama" runat="server" Text="IBAMA" Cursor="pointer" Theme="Office2010Silver" NavigateUrl="http://www.ibama.gov.br/" Target="_blank" Font-Italic="False" Font-Size="X-Small">
                    </dx:ASPxHyperLink>
                    <br />
                    <div style="padding-left: 5px;">
                        <dx:ASPxTextBox ID="txtNroIBAMA" runat="server" ClientInstanceName="txtNroIBAMA" Theme="Office2010Silver" Width="100px">
                            <ClientSideEvents KeyPress="function(s, e){
                                SomenteNumeros(e);
                            }" />
                        </dx:ASPxTextBox>
                    </div>
                </div>
                <br />
                <hr />
                <div>
                    <dx:ASPxButton ID="btnVoltar" runat="server" Text="Voltar" Theme="Office2010Silver" ClientInstanceName="btnVoltar" OnClick="btnVoltar_Click">
                        <ClientSideEvents Click="function(s, e){
                            lpPadrao.Show();
                            }" />
                    </dx:ASPxButton>
                    &emsp;&emsp;
                    <dx:ASPxButton ID="btnProximo" runat="server" Text="Próximo" Theme="Office2010Silver" ClientInstanceName="btnProximo" OnClick="btnProximo_Click">
                        <ClientSideEvents Click="function(s, e){
                             var area1 = parseFloat(txtHectare.GetText().replace(',','.'));
                            var area = parseFloat(txtAreaUtilizada.GetText().replace(',','.'));
                            if(area1 == 0){
                            if (area == 0){
                                e.processOnServer = false;
                                MostrarAvisoPopup('Informe a área utilizada!');
                            } }else {
                                e.processOnServer = true;
                                lpPadrao.Show();
                            }
                            }" />
                    </dx:ASPxButton>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>

</asp:Content>
