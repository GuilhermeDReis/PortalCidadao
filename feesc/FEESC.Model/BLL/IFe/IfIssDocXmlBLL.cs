using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.BLL.IFe;
using FEESC.Model.CDL.IFe;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using System.IO;
using System.Xml.Serialization;
using System.Xml;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Visa;
using NHibernate;
using NHibernate.Criterion;
using System.Collections;
using NHibernate.Mapping;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Model.BLL
{
    public class IfIssDocXmlBLL
    {
        public IfIssDocXmlCDL XmlQuitaGuia()
        {
            IList<IfIssDocCDL> listaQuitaGuia = Singleton<IfIssDocBLL>.Instance.RetornaGuiasNaoEnviadas();
            IfIssDocXmlCDL ObjXmlQuitaGuia = new IfIssDocXmlCDL();
            List<Guia> listaGuiaXml = new List<Guia>();
            DateTime DataTemp;

            ObjXmlQuitaGuia.xmlns = new XmlSerializerNamespaces();
            ObjXmlQuitaGuia.Xmlns = "http://nfse.blumenau.sc.gov.br";
            ObjXmlQuitaGuia.Cabecalho = new Cabecalho();
            ObjXmlQuitaGuia.Cabecalho.Versao = "1";
            ObjXmlQuitaGuia.Cabecalho.Xmlns = string.Empty;

            foreach (IfIssDocCDL ObjXml in listaQuitaGuia)
            {
                Guia cGuia = new Guia();
                cGuia.Xmlns = string.Empty;
                cGuia.NumeroGuia = ObjXml.NumeroControle;                
                DataTemp = Convert.ToDateTime(ObjXml.DataPagamento);//Para DataPagamento continuar Nullable.
                cGuia.DataPagamento = DataTemp.ToString("dd-MM-yyyy");

                if (ObjXml.DataPagamento != null)
                {
                    cGuia.DataPagamento = Convert.ToDateTime(ObjXml.DataPagamento).ToString("yyyy-MM-dd");
                }
                else
                {
                    cGuia.DataPagamento = string.Empty;
                }

            double u = Singleton<UfirBLL>.Instance.GetUfirExercicio(ObjXml.DataEmissao.Year); 
                cGuia.ValorPago =   Math.Round(u * ObjXml.ValorPago,2);
                listaGuiaXml.Add(cGuia);
            }

            ObjXmlQuitaGuia.Guia = listaGuiaXml;


            //USAR AS LINHAS ABAIXO QUANDO A DATA DE PAGAMENTO FOR INFERIOR A DATA DE EMISSÃO
            //ObjXmlQuitaGuia.BaixaManual = new BaixaManual();
            //ObjXmlQuitaGuia.BaixaManual.Xmlns = string.Empty;
            //ObjXmlQuitaGuia.BaixaManual.Baixa_Manual="1";
            return ObjXmlQuitaGuia;
        }
    }
}

