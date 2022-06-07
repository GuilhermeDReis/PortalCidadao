namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Seplan
{
    partial class subSeplan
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
            this.xrLine1 = new DevExpress.XtraReports.UI.XRLine();
            this.srEstudos = new DevExpress.XtraReports.UI.XRSubreport();
            this.srObservacoesCnae = new DevExpress.XtraReports.UI.XRSubreport();
            this.srCnaeLayer = new DevExpress.XtraReports.UI.XRSubreport();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.srAtividades = new DevExpress.XtraReports.UI.XRSubreport();
            this.lblCdZONa = new DevExpress.XtraReports.UI.XRLabel();
            this.lblZona = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.xrLabel9 = new DevExpress.XtraReports.UI.XRLabel();
            this.bsAtividades = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bsAtividades)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLine1,
            this.srEstudos,
            this.srObservacoesCnae,
            this.srCnaeLayer,
            this.xrLabel3,
            this.xrLabel2,
            this.srAtividades,
            this.lblCdZONa,
            this.lblZona,
            this.xrLabel1});
            this.Detail.Dpi = 254F;
            this.Detail.HeightF = 488.1034F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrLine1
            // 
            this.xrLine1.Dpi = 254F;
            this.xrLine1.LineWidth = 3;
            this.xrLine1.LocationFloat = new DevExpress.Utils.PointFloat(0.1050485F, 43.52084F);
            this.xrLine1.Name = "xrLine1";
            this.xrLine1.SizeF = new System.Drawing.SizeF(1567.075F, 20.19083F);
            // 
            // srEstudos
            // 
            this.srEstudos.Dpi = 254F;
            this.srEstudos.LocationFloat = new DevExpress.Utils.PointFloat(0.1051292F, 429.6834F);
            this.srEstudos.Name = "srEstudos";
            this.srEstudos.SizeF = new System.Drawing.SizeF(1567.075F, 58.41998F);
            this.srEstudos.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.srEstudos_BeforePrint);
            // 
            // srObservacoesCnae
            // 
            this.srObservacoesCnae.Dpi = 254F;
            this.srObservacoesCnae.LocationFloat = new DevExpress.Utils.PointFloat(0.1051292F, 357.805F);
            this.srObservacoesCnae.Name = "srObservacoesCnae";
            this.srObservacoesCnae.SizeF = new System.Drawing.SizeF(1567.18F, 58.42004F);
            // 
            // srCnaeLayer
            // 
            this.srCnaeLayer.Dpi = 254F;
            this.srCnaeLayer.LocationFloat = new DevExpress.Utils.PointFloat(0F, 291.1975F);
            this.srCnaeLayer.Name = "srCnaeLayer";
            this.srCnaeLayer.SizeF = new System.Drawing.SizeF(1567.18F, 58.41998F);
            // 
            // xrLabel3
            // 
            this.xrLabel3.Dpi = 254F;
            this.xrLabel3.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(625.4173F, 89.93765F);
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254F);
            this.xrLabel3.SizeF = new System.Drawing.SizeF(254F, 58.42001F);
            this.xrLabel3.StylePriority.UseFont = false;
            this.xrLabel3.StylePriority.UseTextAlignment = false;
            this.xrLabel3.Text = "Código";
            this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // xrLabel2
            // 
            this.xrLabel2.Dpi = 254F;
            this.xrLabel2.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(60.85413F, 89.93749F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(254F, 58.42001F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.Text = "Zona";
            // 
            // srAtividades
            // 
            this.srAtividades.Dpi = 254F;
            this.srAtividades.LocationFloat = new DevExpress.Utils.PointFloat(0F, 224.7775F);
            this.srAtividades.Name = "srAtividades";
            this.srAtividades.SizeF = new System.Drawing.SizeF(1567.18F, 58.41998F);
            // 
            // lblCdZONa
            // 
            this.lblCdZONa.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "cd_zona")});
            this.lblCdZONa.Dpi = 254F;
            this.lblCdZONa.Font = new System.Drawing.Font("Times New Roman", 8F);
            this.lblCdZONa.LocationFloat = new DevExpress.Utils.PointFloat(625.4173F, 149.3575F);
            this.lblCdZONa.Name = "lblCdZONa";
            this.lblCdZONa.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254F);
            this.lblCdZONa.SizeF = new System.Drawing.SizeF(254F, 58.42F);
            this.lblCdZONa.StylePriority.UseFont = false;
            this.lblCdZONa.StylePriority.UseTextAlignment = false;
            this.lblCdZONa.Text = "lblCdZONa";
            this.lblCdZONa.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // lblZona
            // 
            this.lblZona.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "desc_zona")});
            this.lblZona.Dpi = 254F;
            this.lblZona.Font = new System.Drawing.Font("Times New Roman", 8F);
            this.lblZona.LocationFloat = new DevExpress.Utils.PointFloat(60.85413F, 149.3575F);
            this.lblZona.Name = "lblZona";
            this.lblZona.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254F);
            this.lblZona.SizeF = new System.Drawing.SizeF(563.5631F, 58.42001F);
            this.lblZona.StylePriority.UseFont = false;
            this.lblZona.Text = "lblZona";
            // 
            // xrLabel1
            // 
            this.xrLabel1.Dpi = 254F;
            this.xrLabel1.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(412.7499F, 43.52084F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.Text = "Zoneamento/Restrições";
            // 
            // TopMargin
            // 
            this.TopMargin.Dpi = 254F;
            this.TopMargin.HeightF = 0F;
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // BottomMargin
            // 
            this.BottomMargin.Dpi = 254F;
            this.BottomMargin.HeightF = 23.45835F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel9});
            this.PageHeader.Dpi = 254F;
            this.PageHeader.HeightF = 69F;
            this.PageHeader.Name = "PageHeader";
            // 
            // xrLabel9
            // 
            this.xrLabel9.BackColor = System.Drawing.Color.Gainsboro;
            this.xrLabel9.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrLabel9.Dpi = 254F;
            this.xrLabel9.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold);
            this.xrLabel9.LocationFloat = new DevExpress.Utils.PointFloat(0.1050485F, 0F);
            this.xrLabel9.Name = "xrLabel9";
            this.xrLabel9.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254F);
            this.xrLabel9.SizeF = new System.Drawing.SizeF(1567.075F, 58.42008F);
            this.xrLabel9.StylePriority.UseBackColor = false;
            this.xrLabel9.StylePriority.UseBorders = false;
            this.xrLabel9.StylePriority.UseFont = false;
            this.xrLabel9.StylePriority.UseTextAlignment = false;
            this.xrLabel9.Text = "SECRETARIA MUNICIPAL DO PLANEJAMENTO - SEPLAN";
            this.xrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // bsAtividades
            // 
            this.bsAtividades.DataSource = typeof(FEESC.Model.BLL.Cartografia.Consultas.ResultadoAvaliacaoSeplan);
            // 
            // subSeplan
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.PageHeader});
            this.DataSource = this.bsAtividades;
            this.Dpi = 254F;
            this.Margins = new System.Drawing.Printing.Margins(254, 170, 0, 23);
            this.PageHeight = 2969;
            this.PageWidth = 2101;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter;
            this.SnapGridSize = 31.75F;
            this.Version = "11.1";
            ((System.ComponentModel.ISupportInitialize)(this.bsAtividades)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
        private DevExpress.XtraReports.UI.XRLabel lblZona;
        private DevExpress.XtraReports.UI.XRLabel lblCdZONa;
        private System.Windows.Forms.BindingSource bsAtividades;
        private DevExpress.XtraReports.UI.XRSubreport srAtividades;
        private DevExpress.XtraReports.UI.XRLabel xrLabel2;
        private DevExpress.XtraReports.UI.XRLabel xrLabel3;
        private DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
        private DevExpress.XtraReports.UI.XRLabel xrLabel9;
        private DevExpress.XtraReports.UI.XRSubreport srCnaeLayer;
        private DevExpress.XtraReports.UI.XRSubreport srObservacoesCnae;
        private DevExpress.XtraReports.UI.XRSubreport srEstudos;
        private DevExpress.XtraReports.UI.XRLine xrLine1;
    }
}
