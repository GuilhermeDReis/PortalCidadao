<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcAlerta.ascx.cs" Inherits="FEESC.View.Generico.Display.UcAlerta" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<div style="border: solid 1px #888; width: 99%;">
    <dx:ASPxRoundPanel ID="roundPanel" runat="server" BackColor="#FADB05" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="-19px" HeaderText="Aviso" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" ShowHeader="False">
        <BottomRightCorner Height="1px" Url="~/Images/ASPxRoundPanel/198240668/BottomRightCorner.png"
            Width="1px">
        </BottomRightCorner>
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <NoHeaderTopRightCorner Height="1px" Url="~/Images/ASPxRoundPanel/198240668/NoHeaderTopRightCorner.png"
            Width="1px">
        </NoHeaderTopRightCorner>
        <HeaderRightEdge>
            <BackgroundImage HorizontalPosition="right" ImageUrl="~/Images/ASPxRoundPanel/198240668/HeaderRightEdge.png"
                Repeat="NoRepeat" VerticalPosition="bottom" />
        </HeaderRightEdge>
        <Border BorderColor="#8B8B8B" BorderStyle="Solid" BorderWidth="0px" />
        <HeaderLeftEdge>
            <BackgroundImage HorizontalPosition="left" ImageUrl="~/Images/ASPxRoundPanel/198240668/HeaderLeftEdge.png"
                Repeat="NoRepeat" VerticalPosition="bottom" />
        </HeaderLeftEdge>
        <HeaderStyle BackColor="#FADB05">
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
            <BorderLeft BorderStyle="None" />
            <BorderRight BorderStyle="None" />
            <BorderBottom BorderStyle="None" />
        </HeaderStyle>
        <TopRightCorner Height="1px" Url="~/Images/ASPxRoundPanel/198240668/TopRightCorner.png"
            Width="1px">
        </TopRightCorner>
        <HeaderContent>
            <BackgroundImage HorizontalPosition="left" ImageUrl="~/Images/ASPxRoundPanel/198240668/HeaderContent.png"
                Repeat="RepeatX" VerticalPosition="bottom" />
        </HeaderContent>
        <NoHeaderTopLeftCorner Height="1px" Url="~/Images/ASPxRoundPanel/198240668/NoHeaderTopLeftCorner.png"
            Width="1px">
        </NoHeaderTopLeftCorner>
        <PanelCollection>
            <dx:PanelContent runat="server">
            </dx:PanelContent>
        </PanelCollection>
        <TopLeftCorner Height="1px" Url="~/Images/ASPxRoundPanel/198240668/TopLeftCorner.png"
            Width="1px">
        </TopLeftCorner>
        <BottomLeftCorner Height="1px" Url="~/Images/ASPxRoundPanel/198240668/BottomLeftCorner.png"
            Width="1px">
        </BottomLeftCorner>
    </dx:ASPxRoundPanel>
</div>
