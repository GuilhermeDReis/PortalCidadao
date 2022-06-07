<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UploadArquivosProcesso.ascx.cs"
    Inherits="FEESC.Web.App.WebUserControls.UploadArquivosProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>







<dx:ASPxCallbackPanel ID="callbackGridDocs" runat="server" Width="550px" ShowLoadingPanel="True"
    ShowLoadingPanelImage="True" ClientInstanceName="cbGridDocs" LoadingPanelText="Enviando..&hellip;">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <asp:GridView ID="gridDocumentos" runat="server" AutoGenerateColumns="False" CellPadding="4"
                EmptyDataText="Não há necessidade de envio de nenhum arquivo" ForeColor="#333333"
                GridLines="None" OnRowDataBound="gridDocumentos_RowDataBound" Width="650px">
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                <Columns>
                    <asp:TemplateField HeaderText="Documento">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Descricao") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblDocumento2" runat="server" Text='<%# Bind("Documento.Descricao") %>'
                                Visible="false"></asp:Label>
                            <dx:ASPxLabel ID="lblDocumento" runat="server" ForeColor="Black" Text='<%# Bind("Documento.Descricao") %>'>
                            </dx:ASPxLabel>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Recebimento" Visible="False">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblDataUpload2" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:HiddenField ID="hfIdDocumento" runat="server" Value='<%# Bind("Id") %>' />
                            <dx:ASPxUploadControl ID="uploadControl" runat="server" BrowseButton-Text="Procurar"
                                EnableDefaultAppearance="False" EnableTheming="False" Height="5px" ShowProgressPanel="true"
                                Width="260px" ShowUploadButton="true" UploadButton-Text="Enviar documento" OnFileUploadComplete="uploadControl_FileUploadComplete"
                                FileUploadMode="OnPageLoad" AddUploadButtonsSpacing="0px" AddUploadButtonsHorizontalPosition="Center">
                                <ClientSideEvents FileUploadComplete="function(s, e){                                      
                                         cbGridDocs.PerformCallback();                                      
                                }" />                                
                                <ValidationSettings AllowedFileExtensions=".pdf" FileDoesNotExistErrorText="Arquivo não encontrado"
                                    GeneralErrorText="Erro ao enviar o arquivo" MaxFileSize="2097152" MaxFileSizeErrorText="Tamanho do arquivo excedeu o limite  {0} "
                                    NotAllowedFileExtensionErrorText="Extensão do arquivo inválida. Somente PDF.">
                                </ValidationSettings>
                                <UploadButton Text="Enviar documento">
                                </UploadButton>
                                <TextBoxStyle BackColor="#CCCCCC" ForeColor="#66CCFF">
                                    <Border BorderStyle="Double" />
                                </TextBoxStyle>
                                <BrowseButton Text="Procurar">
                                </BrowseButton>
                            </dx:ASPxUploadControl>
                            <dx:ASPxLabel ID="lblDataUpload" runat="server" Text="ASPxLabel">
                            </dx:ASPxLabel>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Deferido">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblDeferido" runat="server" ForeColor="Black"></asp:Label>
                            <div>
                                <asp:Label ID="lblParecer" runat="server"></asp:Label>
                            </div>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <EditRowStyle BackColor="#999999" />
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
            </asp:GridView>
            <br />
            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="n/a = não analisado" 
                Font-Size="Smaller">            
            </dx:ASPxLabel>            
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxCallbackPanel>
<br />
<asp:LinkButton ID="lnkDocsAdicionais" runat="server" OnClick="lnkDocsAdicionais_Click"
    Style="cursor: pointer;">Clique aqui para enviar documentos adicionais</asp:LinkButton>
<br />
<br />
<dx:ASPxPanel ID="pnlDocsAdicionais" runat="server" Width="200px" EnableClientSideAPI="True"
    ClientInstanceName="pnlDocsAdicionais" Visible="False">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Documentos adicionais:">
            </dx:ASPxLabel>
            <dx:ASPxUploadControl ID="uploadAdicionais" runat="server" AddUploadButtonsHorizontalPosition="Center"
                UploadMode="Advanced" AddUploadButtonsSpacing="2px" FileUploadMode="OnPageLoad"
                ShowAddRemoveButtons="True" ShowProgressPanel="True" ShowUploadButton="True"
                Width="418px" OnFileUploadComplete="uploadAdicionais_FileUploadComplete">
                <ValidationSettings GeneralErrorText="Falha ao enviar documento" MaxFileSize="2097152"
                    MaxFileSizeErrorText="Tamanho máximo de arquivo excedido, permitido até 2MB"
                    NotAllowedFileExtensionErrorText="Extensão do arquivo inválida. Somente PDF."
                    AllowedFileExtensions=".pdf">
                </ValidationSettings>
                <ClientSideEvents FileUploadComplete="function(s, e){
	            pnlDocsAdicionais.SetVisible(false);
                cbGridDocs.PerformCallback();        
        }" />
                <AddButton Text="Adicionar documento">
                </AddButton>
                <BrowseButton Text="Procurar">
                </BrowseButton>
                <RemoveButton Text="Remover documento">
                </RemoveButton>
                <UploadButton Text="Enviar documentos">
                </UploadButton>
            </dx:ASPxUploadControl>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxPanel>
