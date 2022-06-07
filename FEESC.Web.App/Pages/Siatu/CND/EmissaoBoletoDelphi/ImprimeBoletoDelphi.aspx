<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ImprimeBoletoDelphi.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.EmissaoBoletoDelphi.ImprimeBoletoDelphi" %>

<%@ Register assembly="DevExpress.XtraReports.v15.2.Web, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.XtraReports.Web" tagprefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">


.dxmLite,
.dxmLite .dxm-item a.dx 
{
	color: Black;
}
.dxmLite .dxm-main.dxmtb 
{
	padding: 2px;
}
.dxmLite .dxm-main
{
	border: 1px solid #A8A8A8;
	background-color: #F0F0F0;
	padding: 2px;
	-webkit-box-sizing: border-box;
	-moz-box-sizing: border-box;
	box-sizing: border-box;
}

.dxm-ltr .dxm-main,
.dxm-ltr .dxm-horizontal ul.dx 
{
	float: left;
}
.dxmDesignMode > tbody > tr > td,
.dxm-item,
.dxm-spacing
{
    padding: 0;
}
.dxmDesignMode > tbody > tr > td > table
{
    width: 100%;
}
.dxm-ltr .dxm-horizontal .dxm-item,
.dxm-ltr .dxm-horizontal .dxm-spacing,
.dxm-ltr .dxm-horizontal .dxm-separator,
.dxm-ltr .dxm-content
{
	float: left;
}
.dxmLite .dxm-item,
.dxmLite .dxm-popOut 
{
	border-color: transparent;
	border-style: solid;
}

.dxmLite .dxm-item 
{
	border-width: 1px;
}

.dxmLite .dxm-item 
{
	cursor: default;
    text-align: left;
}
.dxmLite .dxm-horizontal.dxmtb .dxm-image-l .dxm-content,
.dxmLite .dxm-horizontal.dxmtb .dxm-image-r .dxm-content,
.dxmLite .dxm-horizontal.dxmtb .dxm-image-l .dxm-subMenu .dxm-content,
.dxmLite .dxm-horizontal.dxmtb .dxm-image-r .dxm-subMenu .dxm-content,
.dxmLite .dxm-horizontal.dxmtb .dxm-image-t .dxm-content,
.dxmLite .dxm-horizontal.dxmtb .dxm-image-b .dxm-content,
.dxmLite .dxm-horizontal.dxmtb .dxm-image-t .dxm-subMenu .dxm-content,
.dxmLite .dxm-horizontal.dxmtb .dxm-image-b .dxm-subMenu .dxm-content
{
	padding: 4px;
}
.dxmLite .dxm-horizontal .dxm-image-l .dxm-content,
.dxmLite .dxm-horizontal .dxm-image-r .dxm-content 
{
	padding: 3px 7px 4px;
}

.dxmLite .dxm-content
{
    display: block;
	white-space: nowrap;
}

.dxm-content
{
	line-height: 100%;
}
.dxm-content
{
    font: 11px Verdana,Geneva,sans-serif;
    float: none !important;
}
.dxm-image,
.dxm-pImage 
{
	border-width: 0px;
}
.dx-vam, .dx-valm { vertical-align: middle; }
.dx-vam, .dx-vat, .dx-vab { display: inline-block!important; }

.dxmLite .dxmtb.dxm-horizontal .dxm-spacing 
{
	width: 4px;
    min-width: 4px;
	height: 23px;
}
.dxmLite .dxm-horizontal .dxm-spacing 
{
	width: 2px;
    min-width: 2px;
	height: 1px;
}
.dxm-popOut,
.dxm-spacing,
.dxm-separator,
.dxm-separator b 
{
	font-size: 0px;
	line-height: 0px;
	display: block;
}

.dxmLite .dxmtb.dxm-horizontal .dxm-separator 
{
	*height: 17px;
}
.dxmLite .dxm-horizontal .dxm-separator 
{
	padding: 6px 2px;
}
.dxmLite .dxm-horizontal .dxm-separator b 
{
	height: 100%;
    *height: 13px;
	width: 1px;
    -moz-box-sizing: border-box;
    box-sizing: border-box;
}
.dxmLite .dxm-separator b 
{
	background-color: #A8A8A8;
}
.dxmLite .dxm-horizontal.dxmtb .dxtb-labelMenuItem 
{
	padding-top: 6px;
}
.dxmLite .dxm-horizontal.dxmtb .dxtb-comboBoxMenuItem 
{
	padding-top: 1px;
}

.dx-clear
{
	display: block;
	clear: both;
	height: 0;
	width: 0;
	font-size: 0;
	line-height: 0;
	overflow: hidden;
	visibility: hidden;
}

    </style>
</head>
<body>
<form id="form1" title="Impressão de boletos" runat="server">
    <hr style="height: 3px" />
    <div style="height: 23px">    
        <br />    
    </div> 

       <div>
           <dx:ReportToolbar ID="ReportToolbar1" runat='server' ShowDefaultButtons='False' 
               ReportViewerID="rvBoleto" Width="772px">
               <Items>
                   <dx:ReportToolbarButton ItemKind='PrintReport' />
                   <dx:ReportToolbarButton ItemKind='PrintPage' />
                   <dx:ReportToolbarSeparator />
                   <dx:ReportToolbarButton Enabled='False' ItemKind='FirstPage' />
                   <dx:ReportToolbarButton Enabled='False' ItemKind='PreviousPage' />
                   <dx:ReportToolbarLabel ItemKind='PageLabel' Text="Página" />
                   <dx:ReportToolbarComboBox ItemKind='PageNumber' Width='65px'>
                   </dx:ReportToolbarComboBox>
                   <dx:ReportToolbarLabel ItemKind='OfLabel' Text="de" />
                   <dx:ReportToolbarTextBox IsReadOnly='True' ItemKind='PageCount' />
                   <dx:ReportToolbarButton ItemKind='NextPage' />
                   <dx:ReportToolbarButton ItemKind='LastPage' />
                   <dx:ReportToolbarSeparator />
                   <dx:ReportToolbarButton ItemKind='SaveToDisk' />
                   <dx:ReportToolbarComboBox ItemKind='SaveFormat' Width='70px'>
                       <Elements>
                           <dx:ListElement Value='pdf' />                   
                           <dx:ListElement Value='html' />
                           <dx:ListElement Value='png' />
                       </Elements>
                   </dx:ReportToolbarComboBox>
               </Items>
               <Styles>
                   <LabelStyle>
                       <Margins MarginLeft='3px' MarginRight='3px' />
                   </LabelStyle>
               </Styles>
           </dx:ReportToolbar>
           <dx:ReportViewer ID="rvBoleto" runat="server">
           </dx:ReportViewer>
           
       </div>     
    </form>  
</body>
</html>
