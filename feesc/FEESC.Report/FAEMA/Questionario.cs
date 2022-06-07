using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;

namespace FEESC.Report.FAEMA
{
    public partial class Questionario : DevExpress.XtraReports.UI.XtraReport
    {
        public Questionario()
        {
            InitializeComponent();
        }
        private IList<QuestionarioCDL> _quest;
        
        public IList<QuestionarioCDL> Quest
        {
            get { return _quest; }
            set { _quest = value; }
        }
        private IList<QuestaoCDL> _questoes;
        public IList<QuestaoCDL> Questoes
        {
            get { return _questoes; }
            set { _questoes = value; }
        }

        public void GeraRelatoio() {
         bindingSource.DataSource = Quest;
        }

        private void subReporQuestoes_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            QuestQuestao qq = new QuestQuestao();
            qq.Lista = Questoes;
            qq.GeraRelatorio();
            subReporQuestoes.ReportSource = qq;
        }

        private void xrLabel1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            QuestionarioCDL l = (QuestionarioCDL)this.GetCurrentRow();
            Questoes = l.Questao;//  Singleton<QuestionarioQuestaoBLL>.Instance.GetQuestaoQuestionario(l.Id);
        }

     
    }
}
