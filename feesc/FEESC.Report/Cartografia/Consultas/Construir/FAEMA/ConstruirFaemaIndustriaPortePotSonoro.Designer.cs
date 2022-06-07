namespace FEESC.Report.Cartografia.Consultas.Construir.FAEMA
{
    partial class ConstruirFaemaIndustriaPortePotSonoro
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
            this.lbSonAdequacao = new DevExpress.XtraReports.UI.XRLabel();
            this.txtSonPorte = new DevExpress.XtraReports.UI.XRLabel();
            this.lbSonPorte = new DevExpress.XtraReports.UI.XRLabel();
            this.txtSonSituacao = new DevExpress.XtraReports.UI.XRLabel();
            this.lbSonSituacao = new DevExpress.XtraReports.UI.XRLabel();
            this.txtSonPotencial = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.bsAdequacao = new System.Windows.Forms.BindingSource(this.components);
            this.pnPotSonoro = new DevExpress.XtraReports.UI.XRPanel();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            ((System.ComponentModel.ISupportInitialize)(this.bsAdequacao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.pnPotSonoro});
            this.Detail.HeightF = 30.20833F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // lbSonAdequacao
            // 
            this.lbSonAdequacao.CanShrink = true;
            this.lbSonAdequacao.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbSonAdequacao.LocationFloat = new DevExpress.Utils.PointFloat(151.0416F, 0F);
            this.lbSonAdequacao.Name = "lbSonAdequacao";
            this.lbSonAdequacao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbSonAdequacao.SizeF = new System.Drawing.SizeF(113.9583F, 23F);
            this.lbSonAdequacao.StylePriority.UseFont = false;
            this.lbSonAdequacao.Text = "Potencial sonoro:";
            // 
            // txtSonPorte
            // 
            this.txtSonPorte.CanShrink = true;
            this.txtSonPorte.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "AdequacaoPotSonoro.Porte.Descricao")});
            this.txtSonPorte.LocationFloat = new DevExpress.Utils.PointFloat(58.33327F, 0F);
            this.txtSonPorte.Name = "txtSonPorte";
            this.txtSonPorte.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.txtSonPorte.SizeF = new System.Drawing.SizeF(89.58331F, 23F);
            this.txtSonPorte.Text = "txtSonPorte";
            // 
            // lbSonPorte
            // 
            this.lbSonPorte.CanShrink = true;
            this.lbSonPorte.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbSonPorte.LocationFloat = new DevExpress.Utils.PointFloat(13.5416F, 0F);
            this.lbSonPorte.Name = "lbSonPorte";
            this.lbSonPorte.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbSonPorte.SizeF = new System.Drawing.SizeF(44.79166F, 23F);
            this.lbSonPorte.StylePriority.UseFont = false;
            this.lbSonPorte.Text = "Porte:";
            // 
            // txtSonSituacao
            // 
            this.txtSonSituacao.CanShrink = true;
            this.txtSonSituacao.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "AdequacaoPotSonoro.StringAdequado")});
            this.txtSonSituacao.LocationFloat = new DevExpress.Utils.PointFloat(553.5416F, 0F);
            this.txtSonSituacao.Name = "txtSonSituacao";
            this.txtSonSituacao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.txtSonSituacao.SizeF = new System.Drawing.SizeF(86.45834F, 23F);
            this.txtSonSituacao.Text = "txtSonSituacao";
            // 
            // lbSonSituacao
            // 
            this.lbSonSituacao.CanShrink = true;
            this.lbSonSituacao.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbSonSituacao.LocationFloat = new DevExpress.Utils.PointFloat(488.5416F, 0F);
            this.lbSonSituacao.Name = "lbSonSituacao";
            this.lbSonSituacao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbSonSituacao.SizeF = new System.Drawing.SizeF(64.58337F, 23F);
            this.lbSonSituacao.StylePriority.UseFont = false;
            this.lbSonSituacao.Text = "Situação:";
            // 
            // txtSonPotencial
            // 
            this.txtSonPotencial.CanShrink = true;
            this.txtSonPotencial.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "AdequacaoPotSonoro.StringPotencialSonoro")});
            this.txtSonPotencial.LocationFloat = new DevExpress.Utils.PointFloat(264.9999F, 0F);
            this.txtSonPotencial.Name = "txtSonPotencial";
            this.txtSonPotencial.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.txtSonPotencial.SizeF = new System.Drawing.SizeF(205.2081F, 23F);
            this.txtSonPotencial.Text = "txtSonPotencial";
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 6.25F;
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
            // pnPotSonoro
            // 
            this.pnPotSonoro.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.txtSonPotencial,
            this.lbSonSituacao,
            this.txtSonSituacao,
            this.lbSonPorte,
            this.txtSonPorte,
            this.lbSonAdequacao});
            this.pnPotSonoro.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.pnPotSonoro.Name = "pnPotSonoro";
            this.pnPotSonoro.SizeF = new System.Drawing.SizeF(650F, 29.58334F);
            this.pnPotSonoro.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.pnPotSonoro_BeforePrint);
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel1});
            this.PageHeader.HeightF = 23F;
            this.PageHeader.Name = "PageHeader";
            // 
            // xrLabel1
            // 
            this.xrLabel1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(171.875F, 23F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = "Avaliação Potencial Sonoro";
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // ConstruirFaemaIndustriaPortePotSonoro
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.PageHeader});
            this.DataSource = this.bsAdequacao;
            this.Margins = new System.Drawing.Printing.Margins(100, 100, 6, 0);
            this.Version = "11.1";
            ((System.ComponentModel.ISupportInitialize)(this.bsAdequacao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRLabel lbSonAdequacao;
        private DevExpress.XtraReports.UI.XRLabel txtSonPorte;
        private DevExpress.XtraReports.UI.XRLabel lbSonPorte;
        private DevExpress.XtraReports.UI.XRLabel txtSonSituacao;
        private DevExpress.XtraReports.UI.XRLabel lbSonSituacao;
        private DevExpress.XtraReports.UI.XRLabel txtSonPotencial;
        private System.Windows.Forms.BindingSource bsAdequacao;
        private DevExpress.XtraReports.UI.XRPanel pnPotSonoro;
        private DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
    }
}
