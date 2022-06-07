<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="InfDeclaracaoDIF.ascx.cs" Inherits="FEESC.Web.App.WebUserControls.InfDeclaracaoDIF" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<style type="text/css">

    *{margin: 0;
	padding: 0;
}
 .dxeBase_Office2010Blue
{
    font-family: Verdana;
    font-size: 8pt;
}


select
{
	background: #FFFFFF;
	border: 1px solid #999999;
	padding: 2px 2px 2px 2px;
}
.dxeTextBox,
.dxeMemo
{
    background-color: white;
    border: solid 1px #9f9f9f;
}
.dxeTextBoxSys, .dxeMemoSys
{
    border-collapse:separate!important;
}

.dxeTextBox td.dxic
{
	padding: 1px 2px;
	width: 100%;
}
td.dxic
{
	font-size:0;
}
td.dxic
{
	font-size:0;
}
.dxeTextBox .dxeEditArea
{
    background-color: white;
}

.dxeEditArea 
{
	font-family: Tahoma;
	font-size: 9pt;
	border: 1px solid #A0A0A0;
}


.dxeEditAreaSys, .dxeEditAreaNotStrechSys
{
	border: 0px!important;
	padding: 0px;
}
    .style2
    {
        width: 194px;
        height: 25px;
    }
    .style3
    {
        height: 25px;
    }
    .style4
    {
        height: 25px;
        width: 130px;
    }
    .style6
    {
        height: 28px;
        width: 130px;
    }
    .style8
    {
        width: 167px;
        height: 25px;
    }
    .style9
    {
        width: 194px;
    }
</style>
        <table>
            <tr>
                 <td class="style4">
                     <dx:ASPxLabel ID="ASPxLabel1" runat="server" 
                         CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                         CssPostfix="Office2010Blue" Font-Bold="True" Text="Mês Competência" 
                         Width="120px">
                     </dx:ASPxLabel>
                 <td class="style3">
                     <asp:TextBox 
                       ID="tbAnoCompetencia" runat="server" Width="90px" MaxLength="4" 
                         Height="20px" Font-Size="10pt"></asp:TextBox>
                 </td>
                 <td class="style8">
                     <dx:ASPxLabel ID="ASPxLabel3" runat="server" 
                         CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                         CssPostfix="Office2010Blue" Font-Bold="True" RightToLeft="True" 
                         Text="Ano Competência" Width="160px">
                     </dx:ASPxLabel>
                 </td>
                 <td class="style2">
                     <asp:DropDownList 
                         ID="ddlMesCompetencia" runat="server" Height="22px" Width="121px">
                         <asp:ListItem Value="01">Janeiro</asp:ListItem>
                         <asp:ListItem Value="02">Fevereiro</asp:ListItem>
                         <asp:ListItem Value="03">Março</asp:ListItem>
                         <asp:ListItem Value="04">Abril</asp:ListItem>
                         <asp:ListItem Value="05">Maio</asp:ListItem>
                         <asp:ListItem Value="06">Junho</asp:ListItem>
                         <asp:ListItem Value="07">Julho</asp:ListItem>
                         <asp:ListItem Value="08">Agosto</asp:ListItem>
                         <asp:ListItem Value="09">Setembro</asp:ListItem>
                         <asp:ListItem Value="10">Outubro</asp:ListItem>
                         <asp:ListItem Value="11">Novembro</asp:ListItem>
                         <asp:ListItem Value="12">Dezembro</asp:ListItem>
                     </asp:DropDownList>
                 </td>
             </tr>
            <tr>
                <td class="style6">
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" 
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue" Font-Bold="True" Text="Tipo Declaração" 
                        Width="120px">
                    </dx:ASPxLabel>
                </td>
                <td>
                 
                 <asp:DropDownList 
                         ID="ddlTipoDeclaracao" runat="server" Height="22px" 
                         Width="94px">
                         <asp:ListItem Value="1">Normal</asp:ListItem>
                         <asp:ListItem Value="2">Retificada</asp:ListItem>
                 </asp:DropDownList>
                    </td>
                 <td class="style12">
                     <dx:ASPxLabel ID="ASPxLabel4" runat="server" 
                         CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                         CssPostfix="Office2010Blue" Font-Bold="True" RightToLeft="True" 
                         Text="Nº Declaração Anterior" Width="160px">
                     </dx:ASPxLabel>
                 </td>
                <td class="style9"> 
                  <b><span style="font-size: 12">  
                     <asp:TextBox 
                       ID="tbNumDeclAnterior" runat="server" Width="179px" MaxLength="25" 
                        Height="20px" Font-Size="10pt"></asp:TextBox>
                    </span></b>
                </td>
            </tr>
            </table>
        
    
    