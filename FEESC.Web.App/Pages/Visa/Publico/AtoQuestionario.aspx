<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AtoQuestionario.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Publico.AtoQuestionario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="ATOS Vigilância Sanitária"
        Font-Size="X-Large"></asp:Label>
    <br />
    <br />
    <div class="alinhamentoCentralizado">
        <table style="width: 100%;">
            <tr>
                <td style="width: 92px">
        <asp:Label ID="lb1" runat="server" Font-Bold="True" Font-Size="Medium" Text="Localizar:"></asp:Label>
                </td>
                <td style="width: 72px">
        <aquarium:DataViewLookup ID="DataViewLookupAtos" runat="server" AutoPostBack="True"
            DataController="ATO" DataTextField="DESCRICAO" DataValueField="ID" OnSelectedValueChanged="DataViewLookupAtos_SelectedValueChanged">
        </aquarium:DataViewLookup>
                </td>
                <td>
        <asp:Label ID="lbDescricao" runat="server" Font-Bold="True" ForeColor="Blue" 
                        BorderWidth="1px" Font-Size="Small"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
        <br />
        <ajax:TabContainer ID="TabContainerQuestionarios" runat="server" ActiveTabIndex="0"
            Width="99%" AutoPostBack="true" Visible="false">
            <ajax:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel2">
                <HeaderTemplate>
                    Questionários
                </HeaderTemplate>
                <ContentTemplate>
                    <div id="div1" runat="server">
                        <aquarium:DataViewExtender ID="DataViewQuestionario" runat="server" Controller="QUESTIONARIOS_ATO"
                            TargetControlID="div1" AllowCreateLookupItems="False" Enabled="True" TabIndex="0" />
                    </div>
                </ContentTemplate>
            </ajax:TabPanel>
        </ajax:TabContainer>
        <ajax:TabContainer ID="TabContainerQuestoes" runat="server" ActiveTabIndex="0" Width="99%"
            AutoPostBack="true" Visible="false">
            <ajax:TabPanel ID="TabPanel3" runat="server" HeaderText="TabPanel3">
                <HeaderTemplate>
                    Questões
                </HeaderTemplate>
                <ContentTemplate>
                    <div id="div4" runat="server" />
                    <aquarium:DataViewExtender ID="DataViewQuestoes" runat="server" Controller="QUESTIONARIO_QUESTAO"
                        FilterFields="ID_QUESTIONARIO" FilterSource="DataViewQuestionario" TargetControlID="div4" View="grid"
                        AllowCreateLookupItems="False" Enabled="True" TabIndex="0" />
                </ContentTemplate>
            </ajax:TabPanel>
        </ajax:TabContainer>
    </div>
</asp:Content>
