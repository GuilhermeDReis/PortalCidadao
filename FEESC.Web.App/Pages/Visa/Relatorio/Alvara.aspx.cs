using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.List;
using FEESC.Model.CDL.Siatu;


namespace FEESC.Web.App.Reports.Alvara
{
    public partial class Alvara : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CriaReportDatasource();            
        }
                     

        /// <summary>
        /// Retorna o alvará conforme ID passado como parâmetro GET da página
        /// </summary>
        /// <returns></returns>
        private AlvaraSanitarioCDL RetornaIdAlvara() {            
            int idAlvara = Convert.ToInt32(this.Page.Request.Params["ID"]);
            if (idAlvara != 0)
                return Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlvara);                                                 
            return null;
        }

        /// <summary>
        /// Cria o datasource para o relatório de alvará
        /// </summary>
        private void CriaReportDatasource() {
            List<AlvaraSanitarioCDL> listaAlvara = new List<AlvaraSanitarioCDL>();            
            listaAlvara.Add(RetornaIdAlvara());
            if (listaAlvara.Count > 0) {
                ReportDataSource ds = new ReportDataSource();
                ds.Value = listaAlvara;
                ds.Name = "AlvaraSanitarioCDL";
                ReportViewer1.LocalReport.DataSources.Clear();                
                CriaParametrosRelatorio(listaAlvara[0]);
                ReportViewer1.LocalReport.DataSources.Add(ds);
                ReportViewer1.DataBind();
                ReportViewer1.LocalReport.Refresh();
            }
        }
             
        /// <summary>
        /// Cria o parâmetro com a lista dos atos
        /// </summary>
        /// <param name="alvara"></param>
        private void CriaParametrosRelatorio(AlvaraSanitarioCDL alvara) {
            ReportParameter[] RptParameters = new ReportParameter[3];
            RptParameters[0] = new ReportParameter("Atos", CriaParametrosListaAtos(alvara));
            RptParameters[1] = new ReportParameter("Responsaveis", CriaParametrosListaResponsavel(alvara));
            RptParameters[2] = new ReportParameter("Socios", CriaParametrosListaSocios(alvara));
            ReportViewer1.LocalReport.SetParameters(RptParameters);
        }

        private string CriaParametrosListaSocios(AlvaraSanitarioCDL alvara) {
            String listaSocios = "";
            if (alvara != null){
                if (alvara.Pessoa != null) {
                    if (alvara.Pessoa.Socios != null) {
                        foreach (ViPessoaTodasCDL socio in alvara.Pessoa.Socios) {
                            listaSocios += socio.Nome + "; ";
                        }                        
                    }
                }                
            }
            return listaSocios;
        }

        /// <summary>
        /// Cria uma lista com os responsáveis a serem escritos no alvará
        /// </summary>
        /// <param name="alvara"></param>
        /// <returns></returns>
        private string CriaParametrosListaResponsavel(AlvaraSanitarioCDL alvara) {
            String listaResponsavel = "";
            if (alvara != null) {
                if (alvara.Tecnicos != null) {
                    foreach (ResponsavelTecnicoCDL tecnico in alvara.Tecnicos) {
                        listaResponsavel += tecnico.Pessoa.Nome + "; ";
                    }                    
                }
            }
            return listaResponsavel;
        }

        /// <summary>
        /// Cria uma lista com os atos a serem escritos no alvará
        /// </summary>
        /// <param name="alvara"></param>
        /// <returns></returns>
        private String CriaParametrosListaAtos(AlvaraSanitarioCDL alvara) {
            String listaAtos = "";
            if (alvara != null) {
                if (alvara.Atos != null) {
                    foreach (AtoCDL ato in alvara.Atos) {
                        listaAtos += ato.Descricao + "; ";
                    }                    
                }
            }
            return listaAtos;
        }

        
     }
}
