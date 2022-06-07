using FEESC.Model.CDL.Cartografia.Consultas.Geral;
namespace FEESC.Report.Cartografia.Consultas.SubReports.Questoes
{
    partial class QuestoesPreliminares
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrLabel8 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel9 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrSubExigenciasVisa = new DevExpress.XtraReports.UI.XRSubreport();
            this.xrLabel7 = new DevExpress.XtraReports.UI.XRLabel();
            this.lbAtoVisaResposta = new DevExpress.XtraReports.UI.XRLabel();
            this.xrSubOrientacaoVisa = new DevExpress.XtraReports.UI.XRSubreport();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.bindingSourceQuestoes = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceQuestoes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel8,
            this.xrLabel9,
            this.xrSubExigenciasVisa,
            this.xrLabel7,
            this.lbAtoVisaResposta,
            this.xrSubOrientacaoVisa,
            this.xrLabel3,
            this.xrLabel1});
            this.Detail.HeightF = 174.7917F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrLabel8
            // 
            this.xrLabel8.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel8.LocationFloat = new DevExpress.Utils.PointFloat(33.33335F, 77.79166F);
            this.xrLabel8.Name = "xrLabel8";
            this.xrLabel8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel8.SizeF = new System.Drawing.SizeF(119.7917F, 17F);
            this.xrLabel8.StylePriority.UseFont = false;
            this.xrLabel8.Text = "ORIENTAÇÕES: ";
            this.xrLabel8.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel8_BeforePrint);
            // 
            // xrLabel9
            // 
            this.xrLabel9.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel9.LocationFloat = new DevExpress.Utils.PointFloat(33.33335F, 134.7917F);
            this.xrLabel9.Name = "xrLabel9";
            this.xrLabel9.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel9.SizeF = new System.Drawing.SizeF(100F, 17F);
            this.xrLabel9.StylePriority.UseFont = false;
            this.xrLabel9.Text = "EXIGÊNCIAS:";
            this.xrLabel9.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel9_BeforePrint);
            // 
            // xrSubExigenciasVisa
            // 
            this.xrSubExigenciasVisa.LocationFloat = new DevExpress.Utils.PointFloat(49.33335F, 151.7917F);
            this.xrSubExigenciasVisa.Name = "xrSubExigenciasVisa";
            this.xrSubExigenciasVisa.SizeF = new System.Drawing.SizeF(588.6666F, 22.99998F);
            this.xrSubExigenciasVisa.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrSubExigenciasVisa_BeforePrint);
            // 
            // xrLabel7
            // 
            this.xrLabel7.LocationFloat = new DevExpress.Utils.PointFloat(33.33335F, 44.79167F);
            this.xrLabel7.Name = "xrLabel7";
            this.xrLabel7.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel7.SizeF = new System.Drawing.SizeF(325.625F, 23F);
            this.xrLabel7.Text = "Conforme resposta fornecida, o seguinte Ato foi detectado:";
            this.xrLabel7.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel7_BeforePrint);
            // 
            // lbAtoVisaResposta
            // 
            this.lbAtoVisaResposta.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbAtoVisaResposta.LocationFloat = new DevExpress.Utils.PointFloat(358.9583F, 44.79167F);
            this.lbAtoVisaResposta.Name = "lbAtoVisaResposta";
            this.lbAtoVisaResposta.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbAtoVisaResposta.SizeF = new System.Drawing.SizeF(280.4166F, 23F);
            this.lbAtoVisaResposta.StylePriority.UseFont = false;
            this.lbAtoVisaResposta.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lbAtoVisaResposta_BeforePrint);
            // 
            // xrSubOrientacaoVisa
            // 
            this.xrSubOrientacaoVisa.LocationFloat = new DevExpress.Utils.PointFloat(49.33335F, 94.79166F);
            this.xrSubOrientacaoVisa.Name = "xrSubOrientacaoVisa";
            this.xrSubOrientacaoVisa.SizeF = new System.Drawing.SizeF(588.6666F, 23F);
            this.xrSubOrientacaoVisa.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrSubOrientacaoVisa_BeforePrint);
            // 
            // xrLabel3
            // 
            this.xrLabel3.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "QuestionarioResposta.DescricaoResposta")});
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(20.83333F, 17.00001F);
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel3.SizeF = new System.Drawing.SizeF(619.1667F, 23F);
            this.xrLabel3.Text = "xrLabel3";
            // 
            // xrLabel1
            // 
            this.xrLabel1.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "QuestionarioResposta.Questionario.Questao")});
            this.xrLabel1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(10.00001F, 0F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(630F, 17F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.Text = "xrLabel1";
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 0F;
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 0F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // bindingSourceQuestoes
            // 
            this.bindingSourceQuestoes.DataSource = typeof(FEESC.Model.CDL.Cartografia.Consultas.Geral.CaConsultaQuestionarioCDL);
            // 
            // QuestoesPreliminaresConstruir
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.DataSource = this.bindingSourceQuestoes;
            this.Margins = new System.Drawing.Printing.Margins(100, 100, 0, 0);
            this.Version = "11.1";
            this.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.QuestoesPreliminaresConstruir_BeforePrint);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceQuestoes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private System.Windows.Forms.BindingSource bindingSourceQuestoes;
        private DevExpress.XtraReports.UI.XRLabel xrLabel3;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
        private DevExpress.XtraReports.UI.XRLabel xrLabel8;
        private DevExpress.XtraReports.UI.XRLabel xrLabel9;
        private DevExpress.XtraReports.UI.XRSubreport xrSubExigenciasVisa;
        private DevExpress.XtraReports.UI.XRLabel xrLabel7;
        private DevExpress.XtraReports.UI.XRLabel lbAtoVisaResposta;
        private DevExpress.XtraReports.UI.XRSubreport xrSubOrientacaoVisa;
    }
}
