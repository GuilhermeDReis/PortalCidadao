<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SelecionaConsema.ascx.cs"
    Inherits="FEESC.View.Faema.Selecao.LicenciamentoAmbiental.SelecionaConsema" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>




<script type="text/javascript">
    // <![CDATA[
    function AddConsemaSelecionado() {
        var add = true;
        if (lbConsemaSelecionados.GetItemCount() > 0) {
            for (var i = 0; i < lbConsemaSelecionados.GetItemCount() ; i++) {
                if (lbConsemaSelecionados.GetItem(i).value == cbConsema.GetValue()) {
                    add = false;
                    alert('CONSEMA já incluído');
                    break;
                }
            }
        }
        if (add) {
            MoveSelectedItems(cbConsema, lbConsemaSelecionados);
        }
        UpdateButtonState();
    }

    function MoveSelectedItems(cbConsema, lbConsemaSeleciondos) {
        lbConsemaSelecionados.BeginUpdate();
        lbConsemaSelecionados.AddItem(cbConsema.GetText(), cbConsema.GetValue());
        lbConsemaSelecionados.EndUpdate();
        UpdateButtonState();
    }
    function RemoveSelectedItems() {
        lbConsemaSelecionados.BeginUpdate();
        var items = lbConsemaSelecionados.GetSelectedItems();
        for (var i = items.length - 1; i >= 0; i = i - 1) {
            lbConsemaSelecionados.RemoveItem(items[i].index);
        }
        lbConsemaSelecionados.EndUpdate();
        UpdateButtonState();
    }

    function UpdateButtonState() {
        btnRemoveConsema.SetEnabled(lbConsemaSelecionados.GetItemCount() > 0);
    }

    function GetValuesSelecionados() {
        var arr = lbConsemaSelecionados.GetSelectedItems();
        var str = '';
        for (i = 0; i < arr.length; i++) {
            if (i == (arr.length - 1))
                str += arr[i].value;
            else
                str += arr[i].value + ',';
        }
        hfIdsCOSEMAS.Set('IdsConsemas', str.toString());
    }

    function ItemExistente(listBox, value) {
        var exists = false;
        for (var x = 0; x < listBox.options.length; x++) {
            if (listBox.options[x].value == value || listBox.options[x].text == value) {
                exists = true;
                break;
            }
        }
    }

    function btnAddConsema_Click(s, e) {
        var idConsemaSelecionado = cbConsema.GetSelectedItem().value;
        switch (idConsemaSelecionado) {
            case 299:
            case 313:
            case 314:
            case 315:
            case 673:
            case 316:
            case 668:
            case 670:
            case 671:
            case 672:
            case 674:
            case 680:
            case 681:
                ApresentarMensagemPopup('Para o consema selecionado, recomendamos use a opção "Não se aplica consema" abaixo.', 'Informação', 400, 'informação')
                break;
            default:
                break;
        }

        AddConsemaSelecionado();
        lbConsemaSelecionados.SelectAll();
        GetValuesSelecionados();
    }
    // ]]> 
</script>

<asp:Label ID="Label1" runat="server" Text="Seleção de CONSEMA"></asp:Label>
<br />
<br />
<asp:Label ID="Label2" runat="server" Text="Selecione"></asp:Label>
<dx:ASPxComboBox ID="CmbConsema" runat="server" Width="700px" DropDownWidth="700px"
    ValueField="Id" ValueType="System.Int32"
    IncrementalFilteringMode="Contains" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
    CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
    ClientInstanceName="cbConsema" Height="17px" CallbackPageSize="20"
    EnableCallbackMode="True" Spacing="0">
    <ButtonStyle Width="13px">
    </ButtonStyle>
    <LoadingPanelStyle ImageSpacing="5px">
    </LoadingPanelStyle>
    <LoadingPanelImage Url="~/App_Themes/Office2010Silver/Editors/Loading.gif">
    </LoadingPanelImage>
    <Columns>
        <dx:ListBoxColumn FieldName="Id" Width="25px" Visible="false" />
        <dx:ListBoxColumn FieldName="Codigo" Width="60px" Caption="Código" />
        <dx:ListBoxColumn FieldName="Descricao" Width="350%" Caption="Descrição" />
    </Columns>
</dx:ASPxComboBox>
<br />
<dx:ASPxButton ID="btnAddConsema" runat="server" AutoPostBack="False" Text="Adicionar"
    ToolTip="Adicionar o Consema Selecionado" ClientInstanceName="btnAddConsema"
    CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css" CssPostfix="Office2010Silver"
    SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css">
    <ClientSideEvents Click="btnAddConsema_Click" />
</dx:ASPxButton>
<br />
<dx:ASPxListBox ID="lbConsemaSelecionados" runat="server" Width="700px" ClientInstanceName="lbConsemaSelecionados"
    ValueField="Id" CssFilePath="~/App_Themes/Office2010Black/{0}/styles.css"
    CssPostfix="Office2010Black"
    SpriteCssFilePath="~/App_Themes/Office2010Black/{0}/sprite.css"
    SelectionMode="CheckColumn">
    <LoadingPanelImage Url="~/App_Themes/Office2010Black/Editors/Loading.gif">
    </LoadingPanelImage>
    <LoadingPanelStyle ImageSpacing="5px">
    </LoadingPanelStyle>
</dx:ASPxListBox>
<br />
<div style="float: left;">
    <dx:ASPxButton ID="btnRemoveConsema" runat="server" Text="Remover Selecionados" ClientInstanceName="btnRemoveConsema"
        AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
        CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
        Width="166px">
        <ClientSideEvents Click="function(s, e) {
                            RemoveSelectedItems();
                            }" />
    </dx:ASPxButton>
</div>
<div style="float: left; padding-left: 8px;">
    <dx:ASPxButton ID="ASPxButton1" runat="server" CssFilePath="~/App_Themes/Office2010Silver/{0}/styles.css"
        CssPostfix="Office2010Silver" SpriteCssFilePath="~/App_Themes/Office2010Silver/{0}/sprite.css"
        Text="Selecionar todos" Width="149px" AutoPostBack="False">
        <ClientSideEvents Click="function(s, e) {
                                lbConsemaSelecionados.SelectAll();
                                GetValuesSelecionados()
                            }" />
    </dx:ASPxButton>
</div>
<br />
<br />
<dx:ASPxHiddenField runat="server" ClientInstanceName="hfIdsCOSEMAS" ID="hfIdsCOSEMAS">
</dx:ASPxHiddenField>
