<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PopupEnvioArquivos.ascx.cs" Inherits="FEESC.View.Generico.Imagem.PopupEnvioArquivos" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>


<dx:ASPxPopupControl ID="PopupControl" runat="server" AllowDragging="True" 
    ClientInstanceName="PopupControl" 
    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
    CssPostfix="Office2010Blue" EnableHotTrack="False" 
    HeaderText="Envio de arquivos" Modal="True" PopupHorizontalAlign="WindowCenter" 
    PopupVerticalAlign="WindowCenter" 
    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
    Width="400px">
    <loadingpanelimage url="~/App_Themes/Office2010Blue/Web/Loading.gif">
    </loadingpanelimage>
    <ContentCollection>
<dx:PopupControlContentControl runat="server">
    <dx:ASPxUploadControl ID="UploadControl" runat="server" 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" 
        OnFilesUploadComplete="UploadControl_FilesUploadComplete" 
        ClientInstanceName="upload" Width="100%">
        <ValidationSettings NotAllowedFileExtensionErrorText="A extensão de arquivo selecionado não é permitida!">
        </ValidationSettings>
        <AddButton Text="">
        </AddButton>
        <BrowseButton Text="Procurar...">
        </BrowseButton>
        <RemoveButton Text="Remover">
        </RemoveButton>
        <UploadButton Text="Enviar">
        </UploadButton>
        <CancelButton Text="Cancelar">
        </CancelButton>
    </dx:ASPxUploadControl>
    <br />
    <dx:ASPxButton ID="ASPxButton1" runat="server" 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" 
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Text="Enviar">
        <ClientSideEvents Click="function(s, e) {
	ldPanel.Show();
}" />
    </dx:ASPxButton>
        <dx:ASPxLoadingPanel ID="ldPanel" runat="server" ClientInstanceName="ldPanel" Modal="True" Theme="Office2010Blue">
    </dx:ASPxLoadingPanel>
        </dx:PopupControlContentControl>
</ContentCollection>
    <loadingpanelstyle imagespacing="5px">
    </loadingpanelstyle>
</dx:ASPxPopupControl>
