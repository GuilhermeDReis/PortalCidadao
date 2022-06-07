using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.ClasseBase;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Faema;

namespace FEESC.Report.Cartografia.Consultas.SubReports.FAEMA
{
    public partial class SubFaemaQuestionarioLicenca : DevExpress.XtraReports.UI.XtraReport
    {
        private ConsultaCDL _consulta;
        public ConsultaCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        private FmConsemaCDL _consema;
        public FmConsemaCDL Consema
        {
            get { return _consema; }
            set { _consema = value; }
        }

        
        public SubFaemaQuestionarioLicenca()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            List<int> lista = new List<int>();
            lista.Add(_consema.Id);
            IList<CaCampoCDL> campos = Singleton<CaCampoBLL>.Instance.RetornaCamposFaemaLicenciamentoPorConsema(lista);
            bsCampo.DataSource = campos;
        }

        private void lblDetalhamento_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaCampoCDL campo = (CaCampoCDL)this.GetCurrentRow();
            lblDetalhamento.Text = campo.Detalhamento;
        }

        private void lblResposta_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaCampoCDL campo = (CaCampoCDL)this.GetCurrentRow();
            CaConsultaCampoCDL campoConsulta = Singleton<CaConsultaCampoBLL>.Instance.retornaCampoConsultaSecretaria(_consulta.Id, 5, campo.Id);
            if (campo != null)
            {
                lblResposta.Text = campoConsulta.Valor;
            }
            else
                lblResposta.Text = "Sem resposta";
        }
    }
}
