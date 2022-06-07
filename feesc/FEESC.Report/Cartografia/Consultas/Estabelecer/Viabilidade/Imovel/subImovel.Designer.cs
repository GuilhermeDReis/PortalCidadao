namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Imovel
{
    partial class subImovel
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
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.srMapa = new DevExpress.XtraReports.UI.XRSubreport();
            this.srDadosImovel = new DevExpress.XtraReports.UI.XRSubreport();
            this.lblArea = new DevExpress.XtraReports.UI.XRLabel();
            this.aaaa = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTotalAreaUtilizada = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel8 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.xrLine1 = new DevExpress.XtraReports.UI.XRLine();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.srMapa,
            this.srDadosImovel,
            this.xrLine1,
            this.lblArea,
            this.aaaa,
            this.lblTotalAreaUtilizada,
            this.xrLabel8,
            this.xrLabel1});
            this.Detail.HeightF = 129.2498F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // srMapa
            // 
            this.srMapa.LocationFloat = new DevExpress.Utils.PointFloat(0F, 106.2498F);
            this.srMapa.Name = "srMapa";
            this.srMapa.SizeF = new System.Drawing.SizeF(617F, 23.00002F);
            this.srMapa.Visible = false;
            // 
            // srDadosImovel
            // 
            this.srDadosImovel.LocationFloat = new DevExpress.Utils.PointFloat(0F, 33.91662F);
            this.srDadosImovel.Name = "srDadosImovel";
            this.srDadosImovel.SizeF = new System.Drawing.SizeF(617F, 23F);
            // 
            // lblArea
            // 
            this.lblArea.Font = new System.Drawing.Font("Times New Roman", 8F);
            this.lblArea.LocationFloat = new DevExpress.Utils.PointFloat(64.58335F, 79.91666F);
            this.lblArea.Name = "lblArea";
            this.lblArea.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblArea.SizeF = new System.Drawing.SizeF(100F, 23F);
            this.lblArea.StylePriority.UseFont = false;
            this.lblArea.Text = "lblArea";
            // 
            // aaaa
            // 
            this.aaaa.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.aaaa.LocationFloat = new DevExpress.Utils.PointFloat(27.08333F, 79.91666F);
            this.aaaa.Name = "aaaa";
            this.aaaa.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.aaaa.SizeF = new System.Drawing.SizeF(37.5F, 23F);
            this.aaaa.StylePriority.UseFont = false;
            this.aaaa.Text = "Área: ";
            // 
            // lblTotalAreaUtilizada
            // 
            this.lblTotalAreaUtilizada.Font = new System.Drawing.Font("Times New Roman", 8F);
            this.lblTotalAreaUtilizada.LocationFloat = new DevExpress.Utils.PointFloat(246.875F, 56.91664F);
            this.lblTotalAreaUtilizada.Name = "lblTotalAreaUtilizada";
            this.lblTotalAreaUtilizada.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblTotalAreaUtilizada.SizeF = new System.Drawing.SizeF(125F, 23F);
            this.lblTotalAreaUtilizada.StylePriority.UseFont = false;
            this.lblTotalAreaUtilizada.Text = "lblTotalAreaUtilizada";
            // 
            // xrLabel8
            // 
            this.xrLabel8.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.xrLabel8.LocationFloat = new DevExpress.Utils.PointFloat(27.08333F, 56.91663F);
            this.xrLabel8.Name = "xrLabel8";
            this.xrLabel8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel8.SizeF = new System.Drawing.SizeF(219.7917F, 23.00002F);
            this.xrLabel8.StylePriority.UseFont = false;
            this.xrLabel8.Text = "Total de área utilizada para estabelecer (m²): ";
            // 
            // xrLabel1
            // 
            this.xrLabel1.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 5F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(196.875F, 17.91664F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.Text = "Dados do Imóvel";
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
            this.BottomMargin.HeightF = 12.41684F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrLine1
            // 
            this.xrLine1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 22.91664F);
            this.xrLine1.Name = "xrLine1";
            this.xrLine1.SizeF = new System.Drawing.SizeF(617F, 2F);
            // 
            // subImovel
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.Margins = new System.Drawing.Printing.Margins(100, 100, 0, 12);
            this.PageHeight = 1169;
            this.PageWidth = 827;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "11.1";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
        private DevExpress.XtraReports.UI.XRLabel lblTotalAreaUtilizada;
        private DevExpress.XtraReports.UI.XRLabel xrLabel8;
        private DevExpress.XtraReports.UI.XRLabel aaaa;
        private DevExpress.XtraReports.UI.XRLabel lblArea;
        private DevExpress.XtraReports.UI.XRSubreport srDadosImovel;
        private DevExpress.XtraReports.UI.XRSubreport srMapa;
        private DevExpress.XtraReports.UI.XRLine xrLine1;
    }
}
