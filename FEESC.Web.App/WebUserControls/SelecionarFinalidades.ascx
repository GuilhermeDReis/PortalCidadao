<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SelecionarFinalidades.ascx.cs"
    Inherits="FEESC.Web.App.WebUserControls.SelecionarFinalidades" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <dx:ASPxComboBox ID="combo" runat="server" EnableIncrementalFiltering="True" IncrementalFilteringMode="StartsWith"
            OnButtonClick="combo_ButtonClick" TextField="Descricao" ValueField="ID"
            AutoPostBack="True" Width="265px" 
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
            CssPostfix="Office2010Blue" Spacing="0" 
            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
            </LoadingPanelImage>
            <Columns>
                <dx:ListBoxColumn Caption="Descrição" FieldName="Descricao" />
            </Columns>
            <Buttons>
                <dx:EditButton Text="Adicionar">
                </dx:EditButton>
            </Buttons>
        </dx:ASPxComboBox>
        <br />
        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Bold="False" 
            Text="Finalidades selecionadas:" 
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
            CssPostfix="Office2010Blue">
        </dx:ASPxLabel>
        <br />
        <asp:Panel ID="Panel1" style="padding-left:15px;" runat="server">
            <asp:GridView ID="gridFinalidades" CssClass="identado15px" runat="server" AutoGenerateColumns="False"
                CellPadding="4" CellSpacing="4" EmptyDataText="Não foi selecionada nenhuma finalidade."
                ForeColor="#333333" GridLines="None" OnRowCommand="gridFinalidades_RowCommand"
                ShowHeader="False" DataKeyNames="Id">
                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                <Columns>
                    <asp:BoundField DataField="Descricao" HeaderText="Finalidade" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="linkRemover" runat="server" CommandArgument='<%# Bind("Id") %>'
                                CommandName="Remover">Remover</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <EditRowStyle BackColor="#999999" />
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            </asp:GridView>
        </asp:Panel>
    </ContentTemplate>
</asp:UpdatePanel>
