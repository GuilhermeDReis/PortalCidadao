namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    partial class ConstruirQuestoesConsemaQuestao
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
            this.lblResposta = new DevExpress.XtraReports.UI.XRLabel();
            this.lblDetalhamento = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.bindingSourceQuestao = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceQuestao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lblResposta,
            this.lblDetalhamento});
            this.Detail.HeightF = 43.99999F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.Detail.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.Detail_BeforePrint);
            // 
            // lblResposta
            // 
            this.lblResposta.LocationFloat = new DevExpress.Utils.PointFloat(10.00001F, 17F);
            this.lblResposta.Name = "lblResposta";
            this.lblResposta.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblResposta.SizeF = new System.Drawing.SizeF(629.9999F, 23F);
            this.lblResposta.Text = "lblResposta";
            // 
            // lblDetalhamento
            // 
            this.lblDetalhamento.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDetalhamento.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.lblDetalhamento.Name = "lblDetalhamento";
            this.lblDetalhamento.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblDetalhamento.SizeF = new System.Drawing.SizeF(640F, 17F);
            this.lblDetalhamento.StylePriority.UseFont = false;
            this.lblDetalhamento.Text = "lblDetalhamento";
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
            // bindingSourceQuestao
            // 
            this.bindingSourceQuestao.DataSource = typeof(FEESC.Model.CDL.Cartografia.Consultas.CaCampoCDL);
            // 
            // ConstruirQuestoesConsemaQuestao
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.DataSource = this.bindingSourceQuestao;
            this.Margins = new System.Drawing.Printing.Margins(100, 100, 0, 0);
            this.Version = "11.1";
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceQuestao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private System.Windows.Forms.BindingSource bindingSourceQuestao;
        private DevExpress.XtraReports.UI.XRLabel lblDetalhamento;
        private DevExpress.XtraReports.UI.XRLabel lblResposta;
    }
}
