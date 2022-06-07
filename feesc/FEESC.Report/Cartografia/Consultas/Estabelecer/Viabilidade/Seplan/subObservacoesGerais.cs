using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Cartografia.Relatorio;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Seplan
{
    public partial class subObservacoesGerais : DevExpress.XtraReports.UI.XtraReport
    {
        public subObservacoesGerais()
        {
            InitializeComponent();
        }

        public void CarregaDados()
        {
            try
            {
                bsRestricoes.DataSource = Singleton<CaRestricoesZoneamentoBLL>.Instance.retornaRetornaRestricoesSeplan();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
