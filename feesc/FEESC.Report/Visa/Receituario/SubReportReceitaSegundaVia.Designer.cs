namespace FEESC.Report.Visa.Receituario
{
    partial class SubReportReceitaSegundaVia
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
            this.lbTipoReceita = new DevExpress.XtraReports.UI.XRLabel();
            this.lbNumeroInicial = new DevExpress.XtraReports.UI.XRLabel();
            this.lbNumeroFinal = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.bsRep = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bsRep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lbTipoReceita,
            this.lbNumeroInicial,
            this.lbNumeroFinal});
            this.Detail.HeightF = 18.04315F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // lbTipoReceita
            // 
            this.lbTipoReceita.Borders = DevExpress.XtraPrinting.BorderSide.Left;
            this.lbTipoReceita.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTipoReceita.LocationFloat = new DevExpress.Utils.PointFloat(0F, 9.536743E-06F);
            this.lbTipoReceita.Name = "lbTipoReceita";
            this.lbTipoReceita.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbTipoReceita.SizeF = new System.Drawing.SizeF(303.915F, 18F);
            this.lbTipoReceita.StylePriority.UseBorders = false;
            this.lbTipoReceita.StylePriority.UseFont = false;
            this.lbTipoReceita.StylePriority.UseTextAlignment = false;
            this.lbTipoReceita.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lbTipoReceita.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lbTipoReceita_BeforePrint);
            // 
            // lbNumeroInicial
            // 
            this.lbNumeroInicial.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lbNumeroInicial.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumeroInicial.LocationFloat = new DevExpress.Utils.PointFloat(303.915F, 0F);
            this.lbNumeroInicial.Name = "lbNumeroInicial";
            this.lbNumeroInicial.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbNumeroInicial.SizeF = new System.Drawing.SizeF(154.4408F, 18F);
            this.lbNumeroInicial.StylePriority.UseBorders = false;
            this.lbNumeroInicial.StylePriority.UseFont = false;
            this.lbNumeroInicial.StylePriority.UseTextAlignment = false;
            this.lbNumeroInicial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lbNumeroInicial.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lbNumeroInicial_BeforePrint);
            // 
            // lbNumeroFinal
            // 
            this.lbNumeroFinal.Borders = DevExpress.XtraPrinting.BorderSide.Right;
            this.lbNumeroFinal.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumeroFinal.LocationFloat = new DevExpress.Utils.PointFloat(458.3558F, 0F);
            this.lbNumeroFinal.Name = "lbNumeroFinal";
            this.lbNumeroFinal.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbNumeroFinal.SizeF = new System.Drawing.SizeF(168.6442F, 18F);
            this.lbNumeroFinal.StylePriority.UseBorders = false;
            this.lbNumeroFinal.StylePriority.UseFont = false;
            this.lbNumeroFinal.StylePriority.UseTextAlignment = false;
            this.lbNumeroFinal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lbNumeroFinal.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lbNumeroFinal_BeforePrint);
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
            // bsRep
            // 
            this.bsRep.DataSource = typeof(FEESC.Model.CDL.Visa.ReceitaLiberacaoTipoCDL);
            // 
            // SubReportReceitaSegundaVia
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.DataSource = this.bsRep;
            this.Margins = new System.Drawing.Printing.Margins(100, 100, 0, 0);
            this.PageHeight = 1169;
            this.PageWidth = 827;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "15.1";
            ((System.ComponentModel.ISupportInitialize)(this.bsRep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRLabel lbTipoReceita;
        private DevExpress.XtraReports.UI.XRLabel lbNumeroInicial;
        private DevExpress.XtraReports.UI.XRLabel lbNumeroFinal;
        private System.Windows.Forms.BindingSource bsRep;
    }
}
