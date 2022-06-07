<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="Refis2013.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Mobiliario.Refis2013" %>

<%@ Register Assembly="DevExpress.Web.ASPxScheduler.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxScheduler.Controls" TagPrefix="dxwschsc" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../../UserControl/Siatu/Selecao/UcSelecaoTributo.ascx" TagName="UcSelecaoTributo"
    TagPrefix="uc1" %>
<%@ Register Src="../../../UserControl/Siatu/Selecao/UcSelecaoLancamentosDA.ascx"
    TagName="UcSelecaoLancamentosDA" TagPrefix="uc2" %>
<%@ Register Src="../../../UserControl/Siatu/Selecao/UcSelecaoParcela.ascx" TagName="UcSelecaoParcela"
    TagPrefix="uc3" %>

<%@ Register Src="../../../UserControl/Siatu/Selecao/UcSelecaoParcelamentosDA.ascx"
    TagName="UcSelecaoParcelamentosDA" TagPrefix="uc4" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript" language="javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function BeginRequestHandler(sender, args) {
            lp.Show();
        }
        function EndRequestHandler(sender, args) {
            lp.Hide();
        }
    </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:MultiView ID="MultiView1" runat="server">
                <asp:View ID="ViewRefisBloqueado" runat="server">
                    <center>
                        <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="Medium" Text="ACESSO NEGADO!"
                            ForeColor="Red"></asp:Label>
                    </center>
                </asp:View>
                <asp:View ID="ViewLancRefis" runat="server">
                    <div class="alinhamentoCentralizado">
                        <fieldset style="width: 99%">
                            <center>
                                <asp:Label ID="lbRefis" runat="server" Font-Bold="True" Font-Size="Medium" Text="Programa de Recuperação Fiscal - RENOVAR BLUMENAU"></asp:Label>
                            </center>
                        </fieldset>
                    </div>
                    <br>
                    <br>
                    <asp:Label ID="lbLanc" runat="server" Font-Bold="True" Text="Não existem lançamentos em dívida ativa."
                        Visible="False" Font-Size="Small"></asp:Label>
                    <div class="alinhamentoCentralizado">
                        <div>
                            <asp:Label ID="lbIncluirPrograma" runat="server" Font-Bold="True" Text="Parcelamentos em aberto que podem ser incluídos no Programa RENOVAR BLUMENAU"
                                Visible="false" Font-Size="Small"></asp:Label>
                            <uc4:UcSelecaoParcelamentosDA ID="UcSelecaoParcelamentosDA1" runat="server" Visible="False" />
                            <div style="float: right;">
                                <dx:ASPxButton ID="btnMigrar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Enabled="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Incluír no Programa" ToolTip="Incluír no Programa o parcelamento selecionado"
                                    Width="137px" OnClick="btnMigrar_Click">
                                </dx:ASPxButton>
                            </div>
                            <br>
                            <br>
                            <br>
                            <br>
                        </div>
                        <div style="clear: both">
                        </div>
                        <asp:Label ID="lbTributo" runat="server" Font-Bold="True" Text="Tributos incluídos no Programa RENOVAR BLUMENAU"
                            Visible="false" Font-Size="Small"></asp:Label>
                        <uc1:UcSelecaoTributo ID="UcSelecaoTributo1" runat="server" />
                        <br>
                        <uc2:UcSelecaoLancamentosDA ID="UcSelecaoLancamentosDA1" runat="server" Visible="False" />
                        <br>
                        <div style="clear: both" id="divParc" visible="false" runat="server">
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="Label3" runat="server" Font-Bold="True" Text="Subtotal"></asp:Label>
                                <dx:ASPxTextBox ID="txtSubtotal1" runat="server" Font-Size="9pt" ReadOnly="True"
                                    RightToLeft="True" Width="101px" BackColor="#EAEAEA">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="Label5" runat="server" Font-Bold="True" Text="Valor Pago"></asp:Label>
                                <dx:ASPxTextBox ID="txtValorPago1" runat="server" Font-Size="9pt" ReadOnly="True"
                                    RightToLeft="True" Width="101px" BackColor="#EAEAEA">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="Label6" runat="server" Font-Bold="True" Text="Red. Juros/Multa"></asp:Label>
                                <dx:ASPxTextBox ID="txtRedJurosMulta1" runat="server" Font-Size="10pt" ReadOnly="True"
                                    RightToLeft="True" Width="101px" BackColor="#EAEAEA">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="Label7" runat="server" Font-Bold="True" Text="Juros/Multa"></asp:Label>
                                <dx:ASPxTextBox ID="txtJurosMulta1" runat="server" Font-Size="10pt" ReadOnly="True"
                                    RightToLeft="True" Width="101px" BackColor="#EAEAEA">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="Label8" runat="server" Font-Bold="True" Text="Saldo Devedor"></asp:Label>
                                <dx:ASPxTextBox ID="txtSaldoDevedor1" runat="server" Font-Size="10pt" ReadOnly="True"
                                    RightToLeft="True" Width="101px" BackColor="#EAEAEA">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="Label10" runat="server" Font-Bold="True" Text="Qtd.Parcelas"></asp:Label>
                                <dx:ASPxTextBox ID="txtQtdParcelas1" runat="server" Font-Size="10pt" Width="71px"
                                    MaxLength="2" RightToLeft="True" ReadOnly="True" Text="1" BackColor="#EAEAEA">
                                </dx:ASPxTextBox>
                            </div>
                        </div>
                        <div style="clear: both">
                        </div>
                        <div style="clear: both">
                            <div style="float: left;">
                                <asp:Label ID="lbValorMinimo" runat="server" Font-Bold="True" ForeColor="Red" Text="*Valor mínimo da parcela de R$ 150,00 para parcelar."
                                    Visible="false"></asp:Label>
                            </div>
                        </div>
                        <br>
                        <br>
                        <div style="float: right; padding-right: 5px;">
                            <dx:ASPxButton ID="btnParcelar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Enabled="False" OnClick="btnParcelar_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Text="Simular" ToolTip="Simular Parcelamento Lançamentos Marcados" Width="137px">
                            </dx:ASPxButton>
                        </div>
                        <div style="float: right; padding-right: 5px;">
                            <dx:ASPxButton ID="btnDesmarcarTodos" runat="server" Visible="false" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" OnClick="btnDesmarcarTodos_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Text="Desmarcar Todos" ToolTip="Desmarcar Todas as Páginas" Width="137px">
                            </dx:ASPxButton>
                        </div>
                        <div style="float: right; padding-right: 5px;">
                            <dx:ASPxButton ID="btnMarcarTodos" runat="server" Visible="false" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" OnClick="btnMarcarTodos_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Text="Marcar Todos" ToolTip="Marcar Todas as Páginas" Width="112px">
                            </dx:ASPxButton>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="ViewParcRefis" runat="server">
                    <div class="alinhamentoCentralizado">
                        <fieldset style="width: 99%">
                            <center>
                                <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Medium" Text="Programa de Recuperação Fiscal - RENOVAR BLUMENAU"></asp:Label>
                            </center>
                        </fieldset>
                    </div>
                    <br>
                    <br>
                    <asp:Label ID="lbParcelamento" runat="server" Font-Bold="True" Font-Size="Medium"
                        Text="Parcelamento da Dívida" Font-Overline="False" Font-Underline="True"></asp:Label>
                    <div class="alinhamentoCentralizado">
                        <br>
                        <br>
                        <div style="clear: both">
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="Label4" runat="server" Font-Bold="True" Text="Subtotal"></asp:Label>
                                <dx:ASPxTextBox ID="txtSubTotal" runat="server" Font-Size="9pt" ReadOnly="True" RightToLeft="True"
                                    Width="101px" BackColor="#EAEAEA" Enabled="False">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="lbValorPago" runat="server" Font-Bold="True" Text="Valor Pago"></asp:Label>
                                <dx:ASPxTextBox ID="txtValorPago" runat="server" Font-Size="9pt" ReadOnly="True"
                                    RightToLeft="True" Width="101px" BackColor="#EAEAEA" Enabled="False">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="lbRedJurosMulta" runat="server" Font-Bold="True" Text="Red. Juros/Multa"></asp:Label>
                                <dx:ASPxTextBox ID="txtRedJurosMulta" runat="server" Font-Size="10pt" ReadOnly="True"
                                    RightToLeft="True" Width="101px" BackColor="#EAEAEA" Enabled="False">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="lbJurosMulta" runat="server" Font-Bold="True" Text="Juros/Multa"></asp:Label>
                                <dx:ASPxTextBox ID="txtJurosMulta" runat="server" Font-Size="10pt" ReadOnly="True"
                                    RightToLeft="True" Width="101px" BackColor="#EAEAEA" Enabled="False">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="lbHonorarios" runat="server" Font-Bold="True" Text="Honorários"></asp:Label>
                                <dx:ASPxTextBox ID="txtHonorarios" runat="server" Font-Size="10pt" ReadOnly="True"
                                    RightToLeft="True" Width="101px" BackColor="#EAEAEA" Enabled="False">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="lbSaldoDevedor" runat="server" Font-Bold="True" Text="Saldo Devedor"></asp:Label>
                                <dx:ASPxTextBox ID="txtSaldoDevedor" runat="server" Font-Size="10pt" ReadOnly="True"
                                    RightToLeft="True" Width="101px" BackColor="#EAEAEA" Enabled="False">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="lbVenc1Parcela" runat="server" Font-Bold="True" Text="Venc. 1a Parcela"></asp:Label>
                                <dx:ASPxTextBox ID="txtVenc1Parcela" runat="server" Font-Size="10pt" Width="95px"
                                    RightToLeft="False" MaxLength="10" ToolTip="Data de Venc. 1ª Parcela.  ex: dd/mm/aaaa"
                                    AutoPostBack="True" OnTextChanged="txtVenc1Parcela_TextChanged" Enabled="False"
                                    ReadOnly="True">
                                    <ValidationSettings Display="None" ErrorDisplayMode="None">
                                    </ValidationSettings>
                                    <MaskSettings Mask="dd/MM/yyyy" />
                                </dx:ASPxTextBox>
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtVenc1Parcela"
                                    Display="Dynamic" ErrorMessage="Data Inválida" Operator="GreaterThan" Type="Date"
                                    ValueToCompare="01/01/1900"></asp:CompareValidator>
                            </div>
                            <div style="float: left; padding-right: 1px">
                                <asp:Label ID="lbQtdParcelas" runat="server" Font-Bold="True" Text="Qtd.Parcelas"
                                    ForeColor="Blue"></asp:Label>
                                <dx:ASPxTextBox ID="txtQtdParcelas" runat="server" Font-Size="11pt" Width="71px"
                                    ToolTip="Informe a quantidade de parcelas até 96x" MaxLength="2" RightToLeft="True"
                                    AutoPostBack="True" OnTextChanged="txtQtdParcelas_TextChanged" Font-Bold="True"
                                    ForeColor="Blue" BackColor="#FFFFCC">
                                </dx:ASPxTextBox>
                            </div>
                            <div style="clear: both">
                                <div style="float: left; padding-right: 1px">
                                    <br>
                                    <asp:Label ID="lbAbatimento" runat="server" Font-Bold="True" Text="Abatimento"></asp:Label>
                                    <dx:ASPxTextBox ID="txtAbatimento" runat="server" Font-Size="10pt" ReadOnly="false"
                                        RightToLeft="True" Width="101px" AutoPostBack="True" OnTextChanged="txtAbatimento_TextChanged">
                                    </dx:ASPxTextBox>
                                </div>
                                <div style="float: left; padding-right: 1px">
                                    <asp:Label ID="Label9" runat="server" Font-Bold="True" Text="Data Parcelamento"></asp:Label>
                                    <dx:ASPxTextBox ID="txtDataParcelamento" runat="server" Font-Size="10pt" Width="95px"
                                        RightToLeft="False" MaxLength="10" AutoPostBack="True" Enabled="True" 
                                        ReadOnly="False" ontextchanged="txtDataParcelamento_TextChanged">
                                        <ValidationSettings Display="None" ErrorDisplayMode="None">
                                        </ValidationSettings>
                                        <MaskSettings Mask="dd/MM/yyyy" />
                                    </dx:ASPxTextBox>
                                    <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtVenc1Parcela"
                                        Display="Dynamic" ErrorMessage="Data Inválida" Operator="GreaterThan" Type="Date"
                                        ValueToCompare="01/01/1900"></asp:CompareValidator>
                                </div>
                                <div style="float: left; padding-right: 3px">
                                    <br>
                                    <br>
                                    <dx:ASPxButton ID="btnAtualizaParcela" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" OnClick="btnAtualizaParcela_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        Text="Atualizar">
                                    </dx:ASPxButton>
                                </div>
                            </div>
                        </div>
                        <div style="clear: both">
                        </div>
                        <br>
                        <br>
                        <uc3:UcSelecaoParcela ID="UcSelecaoParcela1" runat="server" />
                        <div style="float: right; padding-right: 3px">
                            <asp:Label ID="lbTotalParcelamento" runat="server" Font-Bold="True" ForeColor="Red"
                                Font-Size="12" Text=""></asp:Label>
                        </div>
                        <div style="float: left; padding-right: 3px">
                            <asp:Label ID="lbValorMinimoParcela" runat="server" Font-Bold="True" ForeColor="Red"
                                Text="*Valor mínimo da parcela de R$ 150,00 para parcelar."></asp:Label>
                        </div>
                        <div style="clear: both">
                        </div>
                        <br>
                        <br>
                        <div class="alinhamentoCentralizado">
                            <div style="float: right; padding-right: 5px;">
                                <dx:ASPxButton ID="btnEfetuarParcelamento" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Enabled="False" OnClick="btnEfetuarParcelamento_Click"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Text="Parcelar"
                                    ToolTip="Efetuar Parcelamento" Width="137px">
                                </dx:ASPxButton>
                            </div>
                            <div style="float: left;">
                                <dx:ASPxButton ID="btnVoltar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" OnClick="btnVoltar_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Selecionar outros Lançamentos" ToolTip="Selecionar Outros Lançamentos"
                                    Width="137px">
                                </dx:ASPxButton>
                            </div>
                            <div style="float: right;">
                                <dx:ASPxButton ID="btnSimulacao" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Simulação" Width="137px" OnClick="btnSimulacao_Click">
                                </dx:ASPxButton>
                            </div>
                        </div>
                    </div>
                </asp:View>
            </asp:MultiView>
            <dx:ASPxPopupControl ID="PopupControl" runat="server" ClientInstanceName="PopupControl"
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                Height="90px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Width="400px" HeaderText="Mensagem" Modal="True" ModalBackgroundStyle-BackColor="Silver"
                PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" AllowDragging="True"
                PopupAnimationType="None" CloseAction="CloseButton" EnableViewState="False" LoadingPanelText="Aguarde&amp;hellip;"
                ShowCloseButton="False">
                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                </LoadingPanelImage>
                <ContentCollection>
                    <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                        <br />
                        <div style="text-align: center">
                            <dx:ASPxLabel ID="lbMensagem" runat="server" Height="44px" Width="400px">
                            </dx:ASPxLabel>
                            <br />
                            <div>
                                <div style="float: right">
                                    <dx:ASPxButton ID="btnao" runat="server" OnClick="btnao_Click" Text="Não" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    </dx:ASPxButton>
                                </div>
                                <div style="float: right">
                                    <dx:ASPxButton ID="btSim" runat="server" Text="Sim" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        OnClick="btSim_Click">
                                    </dx:ASPxButton>
                                </div>
                            </div>
                        </div>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <ModalBackgroundStyle BackColor="Silver">
                </ModalBackgroundStyle>
                <LoadingPanelStyle ImageSpacing="5px">
                </LoadingPanelStyle>
            </dx:ASPxPopupControl>
            <dx:ASPxLoadingPanel ID="lp" runat="server" Text="Aguarde..." ClientInstanceName="lp"
                Modal="True" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue">
                <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                </Image>
            </dx:ASPxLoadingPanel>
            <dx:ASPxPopupControl ID="PopupControl2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Height="82px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Width="200px" HeaderText="Mensagem" Modal="True" ModalBackgroundStyle-BackColor="Silver"
                PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" AllowDragging="True"
                PopupAnimationType="None" CloseAction="CloseButton" EnableViewState="False" LoadingPanelText="Aguarde&amp;hellip;"
                ShowCloseButton="False">
                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                </LoadingPanelImage>
                <ContentCollection>
                    <dx:PopupControlContentControl ID="PopupControlContentControl2" runat="server">
                        <br />
                        <div style="text-align: center">
                            <dx:ASPxLabel ID="lbErroData" runat="server" Height="44px" Width="419px">
                            </dx:ASPxLabel>
                            <br />
                            <div>
                                <div style="float: right">
                                    <dx:ASPxButton ID="btnOK" runat="server" Text="OK" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        OnClick="btnOK_Click">
                                    </dx:ASPxButton>
                                </div>
                            </div>
                        </div>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <ModalBackgroundStyle BackColor="Silver">
                </ModalBackgroundStyle>
                <LoadingPanelStyle ImageSpacing="5px">
                </LoadingPanelStyle>
            </dx:ASPxPopupControl>
            <dx:ASPxPopupControl ID="PopupControlSucesso" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Height="82px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Width="200px" HeaderText="Mensagem" Modal="True" ModalBackgroundStyle-BackColor="Silver"
                PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" AllowDragging="True"
                PopupAnimationType="None" CloseAction="CloseButton" EnableViewState="False" LoadingPanelText="Aguarde&amp;hellip;"
                ShowCloseButton="False">
                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                </LoadingPanelImage>
                <ContentCollection>
                    <dx:PopupControlContentControl ID="PopupControlContentControl4" runat="server">
                        <br />
                        <div style="text-align: center">
                            <dx:ASPxLabel ID="lbSucesso" runat="server" Height="44px" Width="419px">
                            </dx:ASPxLabel>
                            <br />
                            <div>
                                <div style="float: right">
                                    <dx:ASPxButton ID="btnOkSucesso" runat="server" Text="OK" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        OnClick="btnOkSucesso_Click">
                                    </dx:ASPxButton>
                                </div>
                            </div>
                        </div>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <ModalBackgroundStyle BackColor="Silver">
                </ModalBackgroundStyle>
                <LoadingPanelStyle ImageSpacing="5px">
                </LoadingPanelStyle>
            </dx:ASPxPopupControl>
            <dx:ASPxPopupControl ID="PopupControlParcelar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" Height="90px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                Width="400px" HeaderText="Mensagem" Modal="True" ModalBackgroundStyle-BackColor="Silver"
                PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" AllowDragging="True"
                PopupAnimationType="None" CloseAction="CloseButton" EnableViewState="False" LoadingPanelText="Aguarde&amp;hellip;"
                ShowCloseButton="False">
                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                </LoadingPanelImage>
                <ContentCollection>
                    <dx:PopupControlContentControl ID="PopupControlContentControl3" runat="server">
                        <br />
                        <div style="text-align: center">
                            <dx:ASPxLabel ID="lbMsgParcelar" runat="server" Height="44px" Width="400px">
                            </dx:ASPxLabel>
                            <br />
                            <div>
                                <div style="float: right">
                                    <dx:ASPxButton ID="btnNaoParcelar" runat="server" Text="Não" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        OnClick="btnNaoParcelar_Click">
                                    </dx:ASPxButton>
                                </div>
                                <div style="float: right">
                                    <dx:ASPxButton ID="btnParcelamento" runat="server" Text="Sim" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                        OnClick="btnParcelamento_Click">
                                    </dx:ASPxButton>
                                </div>
                            </div>
                        </div>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <ModalBackgroundStyle BackColor="Silver">
                </ModalBackgroundStyle>
                <LoadingPanelStyle ImageSpacing="5px">
                </LoadingPanelStyle>
            </dx:ASPxPopupControl>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
