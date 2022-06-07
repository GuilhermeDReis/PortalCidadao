using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;

using System.Collections.Generic;
using System.Text;

namespace FEESC.Report.FAEMA
{
    public partial class QuestQuestao : DevExpress.XtraReports.UI.XtraReport
    {
        public QuestQuestao()
        {
            InitializeComponent();
        }
        public int num = 1;
        private IList<QuestaoCDL> lista;

        public IList<QuestaoCDL> Lista
        {
            get { return lista; }
            set { lista = value; }
        }

        public void GeraRelatorio()
        {
            bindingSource.DataSource = Lista;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            QuestaoCDL f = (QuestaoCDL)this.GetCurrentRow();
            lblQuestao.Text = String.Format("{0} - {1}", num, f.Texto);
            lblTipo.Text = f.DescTipo;    
            lblClassificacao.Text= f.QuestaoClassificacao.Descricao;
            StringBuilder str = new StringBuilder();
            int i = 1;
            foreach (QuestaoOpcaoCDL o in f.Opcao)
            {
                str.AppendLine(String.Format("{0} - {1}", i, o.Descricao));               
                i++;
            }
            lblOpcao.Text = str.ToString() ;
            num++;
        }
    }
}
