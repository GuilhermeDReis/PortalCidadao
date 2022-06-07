<%@ Page Language="C#"  Title="Impressão de boletos on-line II" AutoEventWireup="true" CodeBehind="wfAlvaraISS.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.Mobiliario.wfAlvaraISS" %>

<%@ Register assembly="DevExpress.XtraReports.v15.2.Web, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.XtraReports.Web" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <style type="text/css">


td.dxmtb.dxmMenu
{
    padding: 2px;
}

.dxmMenu,
.dxmVerticalMenu
{
	font: 9pt Tahoma;
	color: black;
	background-color: #F0F0F0;
	border: solid 1px #A8A8A8;
	padding: 2px 2px 2px 2px;
}

.dxmtb .dxmMenuItem,
.dxmtb .dxmMenuItemWithImage,
.dxmtb .dxmMenuItemWithPopOutImage,
.dxmtb .dxmMenuItemWithImageWithPopOutImage
{
    padding: 4px 5px 5px 5px;
}

.dxmMenuItem,
.dxmMenuItemWithImage
{
	padding: 4px 8px 5px;
}

.dxmMenuItem,
.dxmMenuItemWithImage,
.dxmMenuItemWithPopOutImage,
.dxmMenuItemWithImageWithPopOutImage,
.dxmVerticalMenuItem,
.dxmVerticalMenuItemWithImage,
.dxmVerticalMenuItemWithPopOutImage,
.dxmVerticalMenuItemWithImageWithPopOutImage, 
.dxmVerticalMenuRtlItem,
.dxmVerticalMenuRtlItemWithImage,
.dxmVerticalMenuRtlItemWithPopOutImage,
.dxmVerticalMenuRtlItemWithImageWithPopOutImage,
.dxmMenuLargeItem,
.dxmMenuLargeItemWithImage,
.dxmMenuLargeItemWithPopOutImage,
.dxmMenuLargeItemWithImageWithPopOutImage,
.dxmVerticalMenuLargeItem,
.dxmVerticalMenuLargeItemWithImage,
.dxmVerticalMenuLargeItemWithPopOutImage,
.dxmVerticalMenuLargeItemWithImageWithPopOutImage,
.dxmVerticalMenuLargeRtlItem,
.dxmVerticalMenuLargeRtlItemWithImage,
.dxmVerticalMenuLargeRtlItemWithPopOutImage,
.dxmVerticalMenuLargeRtlItemWithImageWithPopOutImage
{
	font: 9pt Tahoma;
	color: black;
	white-space: nowrap;
}
.dxmtb .dxmMenuItemSpacing,
.dxmtb .dxmMenuItemSeparatorSpacing
{
	width: 2px;
}

.dxmMenuItemSpacing,
.dxmMenuLargeItemSpacing,
.dxmMenuItemSeparatorSpacing,
.dxmMenuLargeItemSeparatorSpacing
{
	width: 2px;	
}
.dxmMenuFullHeightSeparator
{
	display: none;
}

.dxmMenuSeparator .dx,
.dxmMenuFullHeightSeparator,
.dxmMenuVerticalSeparator
{
	background-color: #A8A8A8;
	width: 1px;
}
.dxmMenuSeparator,
.dxmMenuFullHeightSeparator
{
	width: 1px;
}

.dxmMenuSeparator .dx,
.dxmMenuFullHeightSeparator .dx 
{
	font-size: 0;
	line-height: 0;
	overflow: hidden;
	width: 1px;
	height: 1px;
}
.dxeBase
{
    font-family: Tahoma;
    font-size: 9pt;
}

.dxeButtonEdit
{
    background-color: white;
    border: solid 1px #9F9F9F;
    width: 170px;
}
.dxeButtonEdit td.dxic
{
    padding: 0px 2px 0px 1px;
}
.dxeButtonEdit .dxeEditArea,
.dxeButtonEdit td.dxic
{
	width: 100%;
}
td.dxic
{
	font-size:0;
}
.dxeButtonEdit .dxeEditArea {
    background-color: white;
}

.dxeEditArea 
{
	font-family: Tahoma;
	font-size: 9pt;
	border: 1px solid #A0A0A0;
}
.dxeEditAreaSys
{
	width: 100%;
}

.dxeEditAreaSys, .dxeEditAreaNotStrechSys
{
	border: 0px!important;
	padding: 0px;
}
.dxeButtonEditButton,
.dxeSpinIncButton,
.dxeSpinDecButton,
.dxeSpinLargeIncButton,
.dxeSpinLargeDecButton
{
    padding: 0px 2px 0px 3px;
	
    background-repeat: repeat-x;
    background-position: top;    
    background-color: #e6e6e6;
}
.dxeButtonEditButton,
.dxeCalendarButton,
.dxeButtonEditButton td.dx,
.dxeCalendarButton td.dx,
.dxeSpinIncButton,
.dxeSpinDecButton,
.dxeSpinLargeIncButton,
.dxeSpinLargeDecButton,
.dxeSpinIncButton td.dx,
.dxeSpinDecButton td.dx,
.dxeSpinLargeIncButton td.dx,
.dxeSpinLargeDecButton td.dx
{	
    font-family: Tahoma;
    font-size: 11px;        
    font-weight: normal;
	text-align: center;
	white-space: nowrap;
} 
.dxeButtonEditButton,
.dxeCalendarButton,
.dxeSpinIncButton,
.dxeSpinDecButton,
.dxeSpinLargeIncButton,
.dxeSpinLargeDecButton
{	
	vertical-align: middle;
	border: solid 1px #7f7f7f;
	cursor: pointer;
} 

.dxeButtonEditButton table.dxbebt,
.dxeSpinIncButton table.dxbebt,
.dxeSpinDecButton table.dxbebt, 
.dxeSpinLargeIncButton table.dxbebt,
.dxeSpinLargeDecButton table.dxbebt
{
	width: 10px;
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
.dxeTextBox .dxeEditArea
{
    background-color: white;
}
    </style>
</head>
<body>
    <form id="form1" title="Impressão de boletos on-line II" runat="server">
    <hr />
    <div>    
        <br />    
    </div> 

       <div>
           <dx:ReportToolbar ID="ReportToolbar2" runat="server" ReportViewerID="rvCapaISS" 
               ShowDefaultButtons="False" Width="775px">
               <Items>
                   <dx:ReportToolbarButton ItemKind="Search" />
                   <dx:ReportToolbarSeparator />
                   <dx:ReportToolbarButton ItemKind="PrintReport" />
                   <dx:ReportToolbarButton ItemKind="PrintPage" />
                   <dx:ReportToolbarSeparator />
                   <dx:ReportToolbarButton Enabled="False" ItemKind="FirstPage" />
                   <dx:ReportToolbarButton Enabled="False" ItemKind="PreviousPage" />
                   <dx:ReportToolbarLabel ItemKind="PageLabel" />
                   <dx:ReportToolbarComboBox ItemKind="PageNumber" Width="65px">
                   </dx:ReportToolbarComboBox>
                   <dx:ReportToolbarLabel ItemKind="OfLabel" />
                   <dx:ReportToolbarTextBox IsReadOnly="True" ItemKind="PageCount" />
                   <dx:ReportToolbarButton ItemKind="NextPage" />
                   <dx:ReportToolbarButton ItemKind="LastPage" />
                   <dx:ReportToolbarSeparator />
                   <dx:ReportToolbarButton ItemKind="SaveToDisk" />
                   <dx:ReportToolbarButton ItemKind="SaveToWindow" />
                   <dx:ReportToolbarComboBox ItemKind="SaveFormat" Width="70px">
                       <Elements>
                           <dx:ListElement Value="pdf" />
                           <dx:ListElement Value="xls" />
                           <dx:ListElement Value="xlsx" />
                           <dx:ListElement Value="rtf" />
                           <dx:ListElement Value="mht" />
                           <dx:ListElement Value="html" />
                           <dx:ListElement Value="txt" />
                           <dx:ListElement Value="csv" />
                           <dx:ListElement Value="png" />
                       </Elements>
                   </dx:ReportToolbarComboBox>
               </Items>
               <Styles>
                   <LabelStyle>
                   <Margins MarginLeft="3px" MarginRight="3px" />
                   </LabelStyle>
               </Styles>
           </dx:ReportToolbar>
           <dx:ReportViewer ID="rvCapaISS" runat="server" 
               CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
               CssPostfix="Office2010Blue" 
               SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
               <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
               </LoadingPanelImage>
               <loadingpanelstyle forecolor="#1E395B" imagespacing="5px">
                   <paddings paddingbottom="10px" paddingleft="14px" paddingright="14px" 
                       paddingtop="10px" />
                   <border bordercolor="#859EBF" borderstyle="Solid" borderwidth="1px"></border>
                   
               </loadingpanelstyle>
                           
           </dx:ReportViewer>
       </div>     
    </form>  
        
</body>
</html>
