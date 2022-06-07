<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ConfirmaAlvaraSanit.aspx.cs" Inherits="FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario.ConfirmacaoAlvara.ConfirmaAlvaraSanit" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">

    <div style="margin-left: 210px;">
        <table style="width: 263px; height: 5px;">
            <tr>
                <td>
                    <asp:Label ID="numeroValida" runat="server" Text="Número da Validação" Width="165px"></asp:Label><br />
                    <asp:TextBox ID="tbNumeroValida" runat="server" MaxLength="50" Width="134px"></asp:TextBox>
                    <table style="width: 394px;">
                        <tr>
                            <td style="width: 70px; height: 45px; border-color: White">
                                <asp:Label ID="Label1" runat="server" Text="Digite código ao lado" Width="141px"></asp:Label><br />
                                <asp:TextBox ID="tbCaptcha" runat="server" MaxLength="6" Width="134px"></asp:TextBox>
                            </td>
                            <td style="width: 119px; height: 45px; border-color: White">
                                <asp:Image ID="Image1" runat="server" ImageUrl="~/Pages/CaptchaJpegImage.aspx" />
                            </td>
                        </tr>
                    </table>

                    <dx:ASPxButton ID="btBusca" runat="server" Text="Buscar" OnClick="btBusca_Click">
                    </dx:ASPxButton>
                    <br />
                    <br />
                    <asp:Label ID="lbNome" runat="server"></asp:Label><br />
                    <asp:Label ID="lbEndereco" runat="server"></asp:Label><br />
                    <asp:Label ID="lbSituacaoAlvara" runat="server"></asp:Label><br />
                    <asp:Label ID="lbDataEmissao" runat="server"></asp:Label><br />
                    <%--<asp:Label ID="lbEmitidoPor" runat="server" Width="62%"></asp:Label>--%><br />
                    <asp:Label ID="lbAtividades" runat="server"></asp:Label><br />

                    <asp:Label ID="lbMensagem" runat="server" ForeColor="Red" Text="   " Width="100%" Height="110px" Style="margin-bottom: 0px"></asp:Label><br />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
