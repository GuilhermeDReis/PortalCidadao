<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="LicencaSelecao.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.LicencaTransporte.LicencaSelecao" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>





<%@ Register src="../../../../UserControl/Visa/Selecao/UcSelecaoAlvaraSanitario.ascx" tagname="UcSelecaoAlvaraSanitario" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
    <link rel="Stylesheet" type="text/css" href="../../../App_Themes/Padrao/css_reset.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        p
        {
            font-family: Arial;
            font-size: 12px;
        }
        #info-text
        {
            padding-top: 15px;
            padding-bottom: 15px;
        }
        .comandos li
        {
            float: left;
            padding-right: 10px;
            padding-top: 2px;
        }
        .comandos2 a
        {
            font-family: Arial;
            font-size: 12px;
            color: Navy;
        }
        .comandos2
        {
            padding-left: 10px;
        }
        .grid-texto
        {
            font-family: Arial;
            font-size: 12px;
        }
        .grid-titulo
        {
            font-family: Arial;
            font-size: 12px;
            font-weight: bold;
        }
        #lista-licencas a
        {
            font-weight: normal;
        }
    </style>
    <div style="padding-left: 220px; padding-right: 10px;">
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Size="Large" ForeColor="#0066FF"
            Text="Seleção de Licença de Transporte">
        </dx:ASPxLabel>
        <div id="info-text" class="grid-texto">
            Abaixo são listados suas licenças de transporte. Favor escolher um para definir como
            sua liçenca de transporte atual.
            <br />
            <br />
            Em caso de problemas com a licença de transporte, entre em contato com a Vigilância Sanitária através
            do telefone (47) 3381-6230.
        </div>
        <div id="lista-licencas">
            <dx:ASPxGridView ID="gvLicenca" runat="server" AutoGenerateColumns="False" EnableTheming="True" KeyFieldName="Id" Theme="Office2010Blue" Width="100%" OnCustomCallback="gvLicenca_CustomCallback" OnCustomUnboundColumnData="gvLicenca_CustomUnboundColumnData">
                <Columns>
                    <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="35px">
                    </dx:GridViewCommandColumn>
                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="StatusAlv" VisibleIndex="8" UnboundType="String">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Número da licença" FieldName="NumeroLicencaAno" VisibleIndex="1">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataDateColumn Caption="Data de Petição" FieldName="DataPeticao" UnboundType="DateTime" VisibleIndex="4">
                        <PropertiesDateEdit DisplayFormatString="">
                        </PropertiesDateEdit>
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataDateColumn Caption="Data de Validade" FieldName="DataValidade" VisibleIndex="6">
                        <PropertiesDateEdit DisplayFormatString="">
                        </PropertiesDateEdit>
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="9">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Placa" FieldName="Placa" VisibleIndex="7">
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
            <br />
            <dx:ASPxButton ID="btnSelecionar" runat="server" Text="Selecionar licença" 
                Width="173px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" onclick="btnSelecionar_Click" 
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
                ClientInstanceName="btnSelecionar">
                <ClientSideEvents Click="function(s, e) {
	loadingPanel.Show();
}" />
            </dx:ASPxButton>
            <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" 
                ClientInstanceName="loadingPanel" 
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                CssPostfix="Office2010Blue" ImageSpacing="5px" Modal="True">
                <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                </Image>
            </dx:ASPxLoadingPanel>
        </div>
    </div>
</asp:Content>

