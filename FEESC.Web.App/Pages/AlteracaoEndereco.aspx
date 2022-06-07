<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AlteracaoEndereco.aspx.cs" Inherits="FEESC.Web.App.Pages.AlteracaoEndereco" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .semQuebraLinha
        {
            float: left;
        }
        .rbCidade
        {
            float: left;
            padding-right: 10px;
        }
        .secao
        {
            padding-top: 5px;
        }
        .secao2
        {
            padding-top: 25px;
        }
        .divCampo
        {
            padding-right: 10px;
        }
    </style>
    <div class="divConteudo">
        <div>
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" 
                Text="Alteração de endereço de correspondência" Font-Size="Large">
            </dx:ASPxLabel>
        </div>
        <div class="secao2">
            <dx:ASPxLabel ID="lblNomeUsuario" runat="server" Text="Fulano de Tal" Font-Size="Medium">
            </dx:ASPxLabel>
        </div>
        <div id="enderecoAtual" class="secao">
            <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Endereço atual:" Font-Size="Medium">
            </dx:ASPxLabel>
            <div>
                <div id="Div3" class="semQuebraLinha divCampo">
                    <dx:ASPxLabel ID="ASPxLabel16" runat="server" Text="Logradouro:">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lblAtual_Logradouro" runat="server" Text="ASPxLabel" 
                        Font-Bold="True">
                    </dx:ASPxLabel>
                </div>
                <div id="Div4" class="semQuebraLinha divCampo">
                    <dx:ASPxLabel ID="ASPxLabel18" runat="server" Text="Número:">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lblAtual_Numero" runat="server" Text="ASPxLabel" 
                        Font-Bold="True">
                    </dx:ASPxLabel>
                </div>
                <div class="divCampo">
                    <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="Bairro:">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lblAtual_Bairro" runat="server" Text="ASPxLabel" 
                        Font-Bold="True">
                    </dx:ASPxLabel>
                </div>
            </div>
            <div class="secao">
                <dx:ASPxLabel ID="ASPxLabel19" runat="server" Text="Complemento:">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxLabel ID="lblAtual_Complemento" runat="server" Text="ASPxLabel" 
                    Font-Bold="True">
                </dx:ASPxLabel>
            </div>
            <div class="secao">
                <dx:ASPxLabel ID="ASPxLabel20" runat="server" Text="CEP:">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxLabel ID="lblAtual_CEP" runat="server" Text="ASPxLabel" 
                    Font-Bold="True">
                </dx:ASPxLabel>
            </div>
            <div class="secao">
                <div class="semQuebraLinha divCampo">
                    <dx:ASPxLabel ID="ASPxLabel21" runat="server" Text="Cidade:">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lblAtual_Cidade" runat="server" Text="ASPxLabel" 
                        Font-Bold="True">
                    </dx:ASPxLabel>
                </div>
                <div class="divCampo">
                    <dx:ASPxLabel ID="ASPxLabel22" runat="server" Text="UF:">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lblAtual_Estado" runat="server" Text="ASPxLabel" 
                        Font-Bold="True">
                    </dx:ASPxLabel>
                </div>
            </div>
        </div>
        <div class="secao2">
            <div>
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Novo endereço:" Font-Size="Medium">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxRadioButton ID="rbBlumenau" CssClass="rbCidade" runat="server" Checked="True"
                    GroupName="cidade" Text="Blumenau" AutoPostBack="True" OnCheckedChanged="rbBlumenau_CheckedChanged">
                </dx:ASPxRadioButton>
                <dx:ASPxRadioButton ID="rbOutros" runat="server" GroupName="cidade" Text="Outra cidade"
                    AutoPostBack="True" OnCheckedChanged="rbOutros_CheckedChanged">
                </dx:ASPxRadioButton>
            </div>
        </div>
        <div class="secao">
            <asp:MultiView ID="mvCidade" runat="server" ActiveViewIndex="0">
                <asp:View ID="viewBlumenau" runat="server">
                    <div id="bairro" class="semQuebraLinha divCampo">
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Bairro:"></dx:ASPxLabel>
                        <br />
                        <dx:ASPxComboBox ID="comboBairro" runat="server" Native="True" 
                            ValueType="System.Int32" AutoPostBack="True" 
                            onselectedindexchanged="comboBairro_SelectedIndexChanged" TextField="Descricao" 
                            ValueField="Id"></dx:ASPxComboBox>
                    </div>
                    <div id="logradouro" class="semQuebraLinha divCampo">
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Logradouro:"></dx:ASPxLabel>
                        <br />
                        <dx:ASPxComboBox ID="comboLogradouro" runat="server" Native="True" 
                            TextField="Descricao" ValueField="Id" ValueType="System.Int32" 
                            Width="200px"></dx:ASPxComboBox>
                    </div>
                    <div class="divCampo">
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Número:"></dx:ASPxLabel>
                        <dx:ASPxTextBox ID="txtNumero" runat="server" Width="55px"></dx:ASPxTextBox>
                    </div>
                    <div class="secao">
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Complemento:"></dx:ASPxLabel>
                        <dx:ASPxTextBox ID="txtComplemento" runat="server" Width="170px"></dx:ASPxTextBox>
                    </div>
                    <div class="secao">
                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="CEP:"></dx:ASPxLabel>
                        <dx:ASPxTextBox ID="txtCEP" runat="server" Width="170px" MaxLength="9"><MaskSettings Mask="00000-000" /></dx:ASPxTextBox>
                    </div>
                </asp:View>
                <asp:View ID="viewOutra" runat="server">
                    <div>
                        <div id="Div2" class="semQuebraLinha divCampo">
                            <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Logradouro:"></dx:ASPxLabel>
                            <br />
                            <dx:ASPxTextBox ID="txtLogradouro" runat="server" Width="170px"></dx:ASPxTextBox>
                        </div>
                        <div id="Div1" class="semQuebraLinha divCampo">
                            <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Número:"></dx:ASPxLabel>
                            <dx:ASPxTextBox ID="txtOutra_numero" runat="server" Width="55px"></dx:ASPxTextBox>
                        </div>
                        <div class="divCampo">
                            <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Bairro:"></dx:ASPxLabel>
                            <br />
                            <dx:ASPxTextBox ID="txtBairro" runat="server" Width="170px"></dx:ASPxTextBox>
                        </div>
                    </div>
                    <div class="secao">
                        <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Complemento:"></dx:ASPxLabel>
                        <dx:ASPxTextBox ID="txtOutraComplemento" runat="server" Width="170px"></dx:ASPxTextBox>
                    </div>
                    <div class="secao">
                        <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="CEP:"></dx:ASPxLabel>
                        <dx:ASPxTextBox ID="txtOutra_CEP" runat="server" Width="170px" MaxLength="9"><MaskSettings Mask="00000-000" /></dx:ASPxTextBox>
                    </div>
                    <div class="secao">
                        <div class="semQuebraLinha divCampo">
                            <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Cidade:"></dx:ASPxLabel>
                            <br />
                            <dx:ASPxTextBox ID="txtOutra_Municipio" runat="server" Width="170px"></dx:ASPxTextBox>
                        </div>
                        <div class="divCampo">
                            <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="UF:"></dx:ASPxLabel>
                            <br />
                            <dx:ASPxTextBox ID="txtOutra_UF" runat="server" Width="170px"></dx:ASPxTextBox>
                        </div>
                    </div>
                </asp:View>
            </asp:MultiView>
            <div class="secao">
                <div id="Div5" class="semQuebraLinha divCampo">
                    <dx:ASPxLabel ID="ASPxLabel23" runat="server" Text="E-mail:">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxTextBox ID="txtEmail" runat="server" Width="170px">
                    </dx:ASPxTextBox>
                </div>
                <div id="Div6" class="semQuebraLinha divCampo">
                    <dx:ASPxLabel ID="ASPxLabel24" runat="server" Text="Telefone:">
                    </dx:ASPxLabel>
                    <dx:ASPxTextBox ID="txtTelefone" runat="server" Width="122px">
                    </dx:ASPxTextBox>
                </div>
            </div>
        </div>
        <br />
        <br />
        <div class="secao">
            <dx:ASPxButton ID="btAlterarEndereco" runat="server" Text="Alterar endereço" 
                onclick="btAlterarEndereco_Click">
            </dx:ASPxButton>
        </div>
    </div>
</asp:Content>
