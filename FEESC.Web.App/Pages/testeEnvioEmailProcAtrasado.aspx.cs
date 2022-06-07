using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages
{
    public partial class testeEnvioEmailProcAtrasado : System.Web.UI.Page
    {
        static Encoding enc8 = Encoding.UTF8;

        protected void Page_Load(object sender, EventArgs e)
        {

            FEESC.Report.Visa.AlvaraSanitario.EmailFaltaEnvioArq Relatorio =
            new FEESC.Report.Visa.AlvaraSanitario.EmailFaltaEnvioArq();
            Relatorio.ProcessoCDL = Singleton<ProcessoBLL>.Instance.SelectByKey(6309);
            Relatorio.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToHtml(mem);
            byte[] rel = mem.ToArray();
            string[] destino = new string[1];
            //destino[0] = "diegoserpa@feesc.org.br";
            destino[0] = "lucas@feesc.org.br";
            var retorno = FEESC.Framework.BLL.EmailService.Enviar(new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
            {
                Assunto = "Teste de email",
                Mensagem = @"<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>
                            <!-- saved from url=(0014)about:internet -->
                            <html>
                            <head>
	                            <title>Document</title>
	                            <meta HTTP-EQUIV='Content-Type' CONTENT='text/html; charset=utf-8'/>

                            </head>
                            <body leftMargin=10 topMargin=10 rightMargin=10 bottomMargin=10 style='background-color:#FFFFFF'>
                            <table cellpadding='0' cellspacing='0' border='0' style='border-width:0px;empty-cells:show;width:732px;height:950px;'>
	                            <tr>
		                            <td style='width:0px;height:0px;'></td>
		                            <td style='height:0px;width:97px;'></td>
		                            <td style='height:0px;width:112px;'></td>
		                            <td style='height:0px;width:425px;'></td>
		                            <td style='height:0px;width:98px;'></td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:50px;'></td>
		                            <td class='cs6AE05F42' colspan='4' style='color:#000000;background-color:transparent;border-left-style: none;border-top-style: none;border-right-style: none;border-bottom-style: none;font-family:Arial; font-size:16px; font-weight:bold; font-style:normal; padding-left:2px;padding-right:2px;width:728px;height:50px;line-height:18px;text-align:left;vertical-align:top;'><nobr>O&nbsp;processo&nbsp;de&nbsp;{0}&nbsp;{1}&nbsp;-&nbsp;{2}&nbsp;est&#225;&nbsp;aguardando&nbsp;o&nbsp;envio&nbsp;da&nbsp;documenta&#231;&#227;o.</nobr><br/></td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:11px;'></td>
		                            <td></td>
		                            <td></td>
		                            <td></td>
		                            <td></td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:19px;'></td>
		                            <td class='cs101A94F7' colspan='4' style='color:#000000;background-color:transparent;border-left-style: none;border-top-style: none;border-right-style: none;border-bottom-style: none;font-family:Times New Roman; font-size:13px; font-weight:normal; font-style:normal; width:732px;height:19px;'><div style='overflow:hidden;width:732px;height:19px;'>
			                            <div>
				                            <p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='csA92F3FAF' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:italic;'>Este &eacute; um email autom&aacute;tico, por favor ​ n&atilde;o </span><span class='csB791126A' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:italic;text-decoration: underline;'>responda</span><span class='csA92F3FAF' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:italic;'>.</span></p></div>
		                            </div>
		                            </td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:10px;'></td>
		                            <td></td>
		                            <td></td>
		                            <td></td>
		                            <td></td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:113px;'></td>
		                            <td class='cs101A94F7' colspan='4' style='color:#000000;background-color:transparent;border-left-style: none;border-top-style: none;border-right-style: none;border-bottom-style: none;font-family:Times New Roman; font-size:13px; font-weight:normal; font-style:normal; width:732px;height:113px;'><div style='overflow:hidden;width:732px;height:113px;'>
			                            <div>
				                            <p class='csF0A1D376' style='text-align:justify;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;O processo abaixo foi aberto h&aacute; 10 dias e est&aacute; aguardando o envio da documenta&ccedil;&atilde;o necess&aacute;ria para que possa ser an&aacute;lisado.</span><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>​ Caso j&aacute; tenha enviado a documenta&ccedil;&atilde;o, certifiquese de que voc&ecirc; solicitou an&aacute;lise da documenta&ccedil;&atilde;o (ver passo 7 das orienta&ccedil;&otilde;es abaixo). </span></p><p class='csF0A1D376' style='text-align:justify;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csF0A1D376' style='text-align:justify;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>Abaixo est&atilde;o as informa&ccedil;&otilde;es sobre o processo, e os passos necess&aacute;rios para anexar a documenta&ccedil;&atilde;o ao processo e solicitar an&aacute;lise.</span></p></div>
		                            </div>
		                            </td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:36px;'></td>
		                            <td></td>
		                            <td></td>
		                            <td></td>
		                            <td></td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:27px;'></td>
		                            <td></td>
		                            <td class='cs2C1B9370' style='color:#000000;background-color:transparent;border-left:#000000 1px solid;border-top-style: none;border-right:#000000 1px solid;border-bottom:#000000 1px solid;font-family:Arial; font-size:13px; font-weight:normal; font-style:normal; padding-left:2px;padding-right:2px;color:#000000;background-color:transparent;border-left:#000000 1px solid;border-top:#000000 1px solid;border-right:#000000 1px solid;border-bottom:#000000 1px solid;font-family:Arial; font-size:13px; font-weight:normal; font-style:normal; padding-left:2px;padding-right:2px;width:106px;height:25px;line-height:15px;text-align:left;vertical-align:middle;'><nobr>N&#250;mero</nobr></td>
		                            <td class='cs32B595C8' style='color:#000000;background-color:transparent;border-left-style: none;border-top:#000000 1px solid;border-right:#000000 1px solid;border-bottom:#000000 1px solid;font-family:Arial; font-size:13px; font-weight:bold; font-style:normal; padding-left:2px;padding-right:2px;width:420px;height:25px;line-height:15px;text-align:left;vertical-align:middle;'><nobr>20356/2004</nobr></td>
		                            <td></td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:27px;'></td>
		                            <td></td>
		                            <td class='cs9D918817' style='color:#000000;background-color:transparent;border-left:#000000 1px solid;border-top-style: none;border-right:#000000 1px solid;border-bottom:#000000 1px solid;font-family:Arial; font-size:13px; font-weight:normal; font-style:normal; padding-left:2px;padding-right:2px;width:106px;height:26px;line-height:15px;text-align:left;vertical-align:middle;'><nobr>Requerente</nobr></td>
		                            <td class='csB2D01937' style='color:#000000;background-color:transparent;border-left-style: none;border-top-style: none;border-right:#000000 1px solid;border-bottom:#000000 1px solid;font-family:Arial; font-size:13px; font-weight:bold; font-style:normal; padding-left:2px;padding-right:2px;width:420px;height:26px;line-height:15px;text-align:left;vertical-align:middle;'><nobr>ELVIRA&nbsp;ZERMIANI</nobr></td>
		                            <td></td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:27px;'></td>
		                            <td></td>
		                            <td class='cs9D918817' style='color:#000000;background-color:transparent;border-left:#000000 1px solid;border-top-style: none;border-right:#000000 1px solid;border-bottom:#000000 1px solid;font-family:Arial; font-size:13px; font-weight:normal; font-style:normal; padding-left:2px;padding-right:2px;width:106px;height:26px;line-height:15px;text-align:left;vertical-align:middle;'><nobr>Assunto</nobr></td>
		                            <td class='csB2D01937' style='color:#000000;background-color:transparent;border-left-style: none;border-top-style: none;border-right:#000000 1px solid;border-bottom:#000000 1px solid;font-family:Arial; font-size:13px; font-weight:bold; font-style:normal; padding-left:2px;padding-right:2px;width:420px;height:26px;line-height:15px;text-align:left;vertical-align:middle;'><nobr>REVALIDA&#199;&#195;O</nobr></td>
		                            <td></td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:27px;'></td>
		                            <td></td>
		                            <td class='cs9D918817' style='color:#000000;background-color:transparent;border-left:#000000 1px solid;border-top-style: none;border-right:#000000 1px solid;border-bottom:#000000 1px solid;font-family:Arial; font-size:13px; font-weight:normal; font-style:normal; padding-left:2px;padding-right:2px;width:106px;height:26px;line-height:15px;text-align:left;vertical-align:middle;'><nobr>Data&nbsp;de&nbsp;abertura</nobr></td>
		                            <td class='csB2D01937' style='color:#000000;background-color:transparent;border-left-style: none;border-top-style: none;border-right:#000000 1px solid;border-bottom:#000000 1px solid;font-family:Arial; font-size:13px; font-weight:bold; font-style:normal; padding-left:2px;padding-right:2px;width:420px;height:26px;line-height:15px;text-align:left;vertical-align:middle;'><nobr>10/09/2004&nbsp;00:00:00</nobr></td>
		                            <td></td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:25px;'></td>
		                            <td></td>
		                            <td></td>
		                            <td></td>
		                            <td></td>
	                            </tr>
	                            <tr style='vertical-align:top;'>
		                            <td style='width:0px;height:578px;'></td>
		                            <td class='cs101A94F7' colspan='4' style='color:#000000;background-color:transparent;border-left-style: none;border-top-style: none;border-right-style: none;border-bottom-style: none;font-family:Times New Roman; font-size:13px; font-weight:normal; font-style:normal; width:732px;height:578px;'><div style='overflow:hidden;width:732px;height:578px;'>
			                            <div>
				                            <p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>Para dar continuidade ao processo &eacute; necess&aacute;rio que a documenta&ccedil;&atilde;o solicitada seja anexada ao processo e seja solicitada an&aacute;lise da documenta&ccedil;&atilde;o. </span><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>​Caso a documenta&ccedil;&atilde;o n&atilde;o seja anexada em at&eacute; 90 dias a partir da data da abertura do processo, este ser&aacute; cancelado​. </span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>Veja abaixo os passos para anexar a documenta&ccedil;&atilde;o necess&aacute;ria: &nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>	1. Acesse o portal do cidad&atilde;o em​ www.blumenau.sc.gov.br/cidadao​. &nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>	2. Informe o seu usu&aacute;rio e senha. </span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>	3. Clique no menu lateral ​ </span><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>alvar&aacute; sanit&aacute;rio​</span><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>. </span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>	4. Localize o seu processo na lista, e clique na seta localizada do lado esquerdo da lista para visualizar 	mais op&ccedil;&otilde;es para o processo. </span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>	5. Clique na op&ccedil;&atilde;o </span><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>enviar arquivos​</span><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>, voc&ecirc; ser&aacute; ent&atilde;o redirecionado para uma p&aacute;gina que mostra a 	documenta&ccedil;&atilde;o solicitada para o processo. </span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>	6. Ao lado do documento a ser enviado clique no ​ link​</span><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'> enviar arquivo</span><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>, localize o arquivo que deseja 	anexar ao processo e em seguida clique em ​</span><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>enviar​</span><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>. </span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>	7. Ap&oacute;s anexar toda a documenta&ccedil;&atilde;o, clique no bot&atilde;o​ </span><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>solicitar an&aacute;lise da documenta&ccedil;&atilde;o​ </span><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>localizado 	abaixo da lista de documentos. </span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>Feito isso, seu processo ser&aacute; analisado pela Vigil&acirc;ncia Sanit&aacute;ria. </span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>&nbsp;</span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='cs8ED7C51' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:normal;font-style:normal;'>Atenciosamente, </span></p><p class='csD15347B9' style='text-align:left;text-indent:0pt;margin:0pt 0pt 0pt 0pt;line-height:1.2'><span class='csB44755DE' style='color:#000000;background-color:transparent;font-family:Arial;font-size:15px;font-weight:bold;font-style:normal;'>Vigil&acirc;ncia Sanit&aacute;ria de Blumenau</span></p></div>
		                            </div>
		                            </td>
	                            </tr>
                            </table>
                            </body>
                            </html>",
                Remetente = "egoverno@blumenau.sc.gov.br",
                Destinatarios = destino,
                Anexos = null
            });

            Console.WriteLine(retorno.Token.Token);

            var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);

            Console.Write(retornoConsulta.Situacao);

        }
    }
}