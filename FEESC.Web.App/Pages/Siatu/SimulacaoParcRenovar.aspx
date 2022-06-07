<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SimulacaoParcRenovar.aspx.cs" Inherits="FEESC.Web.App.Pages.Siatu.SimulacaoParcRenovar" %>

<%@ Register assembly="DevExpress.XtraReports.v15.2.Web, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.XtraReports.Web" tagprefix="dx" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
<form id="form1" title="Simulação Parcelamento" runat="server">
    <hr />
    <div>    
        <br />    
    </div> 

       <div>
           <dx:ReportToolbar ID="ReportToolbar1" runat='server' ShowDefaultButtons='False' 
               ReportViewerID="rvSimulacao" Width="772px">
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
                           <dx:ListElement Value='xls' />
                           <dx:ListElement Value='xlsx' />
                           <dx:ListElement Value='rtf' />
                           <dx:ListElement Value='mht' />
                           <dx:ListElement Value='html' />
                           <dx:ListElement Value='txt' />
                           <dx:ListElement Value='csv' />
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
           <dx:ReportViewer ID="rvSimulacao" runat="server">
           </dx:ReportViewer>
           
       </div>     
    </form>  
</body>
</html>
