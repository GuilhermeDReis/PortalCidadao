<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Construir_SelecionarProprietarioImovel.ascx.cs"
    Inherits="FEESC.Web.App.WebUserControls.Construir_SelecionarProprietarioImovel" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<style type="text/css">
    .semQuebraLinha
    {
        float: left;
        margin-right: 5px;
    }
    .identado15px
    {
        padding-left: 15px;
    }
    .secao
    {
        padding-top: 18px;
    }
    .espacado5px
    {
        padding-top: 5px;
    }
    .pnl
    {
        border: solid 1px #cccccc;
        background-color: #ebebeb;
        padding: 5px 5px 5px 5px;
        margin-top: 5px;
        margin-right: 15px;
    }
</style>
<div>
    <dx:ASPxRadioButton ID="rbUsuarioLogado" runat="server" Checked="True" GroupName="proprietario"
        Text="Sou eu" AutoPostBack="True" OnCheckedChanged="rbUsuarioLogado_CheckedChanged">
    </dx:ASPxRadioButton>
    <dx:ASPxRadioButton ID="rbOutro" runat="server" GroupName="proprietario" OnCheckedChanged="rbOutro_CheckedChanged"
        Text="Outro" AutoPostBack="True">
    </dx:ASPxRadioButton>
    <asp:Panel ID="pnlProprietario" CssClass="identado15px" runat="server" Visible="False">
        <asp:MultiView ID="mv" runat="server" ActiveViewIndex="0">
            <asp:View ID="viewPesquisa" runat="server">
                <div class="pnl">
                    <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Favor informar o CPF/CNPJ do proprietário (somente números)">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxTextBox ID="txtCpfCnpj" CssClass="semQuebraLinha" runat="server" Width="170px">
                        <ValidationSettings ValidateOnLeave="False" Display="None">
                        </ValidationSettings>
                        <MaskSettings Mask="##############" />
                    </dx:ASPxTextBox>
                    <dx:ASPxButton ID="btConsultar" runat="server" Text="Consultar" OnClick="btConsultar_Click">
                    </dx:ASPxButton>
                    &nbsp;</div>
            </asp:View>
            <asp:View ID="viewEncontrado" runat="server">
                <div class="pnl">
                    <dx:ASPxLabel ID="lblPessoaEncontrada" runat="server" Text="ASPxLabel">
                    </dx:ASPxLabel>
                    <asp:LinkButton ID="linkVoltar" runat="server" OnClick="linkVoltar_Click">(Selecionar outro)</asp:LinkButton>
                </div>
            </asp:View>
            <asp:View ID="viewNaoEncontrado" runat="server">
                <div class="pnl">
                    <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="O CPF/CNPJ informado não foi encontrado na base de dados da Prefeitura Municipal de Blumenau. ">
                    </dx:ASPxLabel>
                    <dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" Text=" Clique aqui para efetuar o cadastro"
                        NavigateUrl="http://e-governo.blumenau.sc.gov.br/bas$/bas$_cadastrogeral_web.asp?cd_programa=11133&acesso_direto=Sim"
                        Font-Names="Arial" Target="_blank">
                    </dx:ASPxHyperLink>
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="ou">
                    </dx:ASPxLabel>
                    <asp:LinkButton ID="LinkButton1" runat="server" Font-Names="Arial" Font-Size="X-Small"
                        OnClick="LinkButton1_Click">clique aqui para efetuar outra pesquisa.</asp:LinkButton>
                </div>
            </asp:View>
        </asp:MultiView>
    </asp:Panel>
</div>
