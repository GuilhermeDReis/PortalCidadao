namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    partial class ConstruirFaemaIndustriaAdequacao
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
            this.txtPorte = new DevExpress.XtraReports.UI.XRLabel();
            this.lbSituacao = new DevExpress.XtraReports.UI.XRLabel();
            this.txtAdequacao = new DevExpress.XtraReports.UI.XRLabel();
            this.lbZoneamento = new DevExpress.XtraReports.UI.XRLabel();
            this.txtZoneamento = new DevExpress.XtraReports.UI.XRLabel();
            this.lbPorte = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.bsAdequacao = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bsAdequacao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.txtPorte,
            this.lbSituacao,
            this.txtAdequacao,
            this.lbZoneamento,
            this.txtZoneamento,
            this.lbPorte});
            this.Detail.HeightF = 33.45833F;
            this.Detail.MultiColumn.Mode = DevExpress.XtraReports.UI.MultiColumnMode.UseColumnCount;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.Detail.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.Detail_BeforePrint);
            // 
            // txtPorte
            // 
            this.txtPorte.CanShrink = true;
            this.txtPorte.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Adequacao.Porte.Descricao")});
            this.txtPorte.LocationFloat = new DevExpress.Utils.PointFloat(311.4583F, 0.4583359F);
            this.txtPorte.Name = "txtPorte";
            this.txtPorte.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.txtPorte.SizeF = new System.Drawing.SizeF(158.3333F, 23F);
            this.txtPorte.Text = "txtPorte";
            // 
            // lbSituacao
            // 
            this.lbSituacao.CanShrink = true;
            this.lbSituacao.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbSituacao.LocationFloat = new DevExpress.Utils.PointFloat(486.4583F, 0.4583359F);
            this.lbSituacao.Name = "lbSituacao";
            this.lbSituacao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbSituacao.SizeF = new System.Drawing.SizeF(65.625F, 23F);
            this.lbSituacao.StylePriority.UseFont = false;
            this.lbSituacao.Text = "Situação:";
            // 
            // txtAdequacao
            // 
            this.txtAdequacao.CanShrink = true;
            this.txtAdequacao.LocationFloat = new DevExpress.Utils.PointFloat(552.0833F, 0.4583359F);
            this.txtAdequacao.Name = "txtAdequacao";
            this.txtAdequacao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.txtAdequacao.SizeF = new System.Drawing.SizeF(84.79163F, 23F);
            this.txtAdequacao.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.txtAdequacao_BeforePrint);
            // 
            // lbZoneamento
            // 
            this.lbZoneamento.CanShrink = true;
            this.lbZoneamento.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbZoneamento.LocationFloat = new DevExpress.Utils.PointFloat(8.95834F, 0.4583359F);
            this.lbZoneamento.Name = "lbZoneamento";
            this.lbZoneamento.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbZoneamento.SizeF = new System.Drawing.SizeF(89.58334F, 23F);
            this.lbZoneamento.StylePriority.UseFont = false;
            this.lbZoneamento.Text = "Zoneamento:";
            // 
            // txtZoneamento
            // 
            this.txtZoneamento.CanShrink = true;
            this.txtZoneamento.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Adequacao.Zona.Dszona")});
            this.txtZoneamento.LocationFloat = new DevExpress.Utils.PointFloat(98.95834F, 0.4583359F);
            this.txtZoneamento.Name = "txtZoneamento";
            this.txtZoneamento.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.txtZoneamento.SizeF = new System.Drawing.SizeF(152.0833F, 23F);
            this.txtZoneamento.Text = "txtZoneamento";
            // 
            // lbPorte
            // 
            this.lbPorte.CanShrink = true;
            this.lbPorte.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbPorte.LocationFloat = new DevExpress.Utils.PointFloat(261.4583F, 0.4583359F);
            this.lbPorte.Name = "lbPorte";
            this.lbPorte.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbPorte.SizeF = new System.Drawing.SizeF(46.875F, 23F);
            this.lbPorte.StylePriority.UseFont = false;
            this.lbPorte.Text = "Porte:";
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
            // bsAdequacao
            // 
            this.bsAdequacao.DataSource = typeof(FEESC.Model.CDL.Cartografia.Consultas.CaConsultaFaemaAdequacaoCDL);
            // 
            // ConstruirFaemaIndustriaAdequacao
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.DataSource = this.bsAdequacao;
            this.Margins = new System.Drawing.Printing.Margins(99, 100, 0, 0);
            this.Version = "11.1";
            ((System.ComponentModel.ISupportInitialize)(this.bsAdequacao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private System.Windows.Forms.BindingSource bsAdequacao;
        private DevExpress.XtraReports.UI.XRLabel lbPorte;
        private DevExpress.XtraReports.UI.XRLabel txtZoneamento;
        private DevExpress.XtraReports.UI.XRLabel lbZoneamento;
        private DevExpress.XtraReports.UI.XRLabel txtAdequacao;
        private DevExpress.XtraReports.UI.XRLabel lbSituacao;
        private DevExpress.XtraReports.UI.XRLabel txtPorte;
    }
}
