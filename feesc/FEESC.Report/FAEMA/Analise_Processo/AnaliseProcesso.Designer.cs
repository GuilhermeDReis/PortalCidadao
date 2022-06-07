namespace FEESC.Report.FAEMA.Analise_Processo
{
    partial class AnaliseProcesso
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaliseProcesso));
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.srParecerAnalise = new DevExpress.XtraReports.UI.XRSubreport();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblData = new DevExpress.XtraReports.UI.XRLabel();
            this.lblAnalise = new DevExpress.XtraReports.UI.XRLabel();
            this.lblConselho = new DevExpress.XtraReports.UI.XRLabel();
            this.lblNome = new DevExpress.XtraReports.UI.XRLabel();
            this.lblProfissao = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.srSolicitCompl_ParAnalise = new DevExpress.XtraReports.UI.XRSubreport();
            this.srDocAnalisados = new DevExpress.XtraReports.UI.XRSubreport();
            this.srDadosPessoa = new DevExpress.XtraReports.UI.XRSubreport();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.PageFooter = new DevExpress.XtraReports.UI.PageFooterBand();
            this.xrPageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.xrPictureBox1 = new DevExpress.XtraReports.UI.XRPictureBox();
            this.xrControlStyle1 = new DevExpress.XtraReports.UI.XRControlStyle();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.srParecerAnalise,
            this.xrLabel1,
            this.lblData,
            this.lblAnalise,
            this.lblConselho,
            this.lblNome,
            this.lblProfissao,
            this.xrLabel2,
            this.srSolicitCompl_ParAnalise,
            this.srDocAnalisados,
            this.srDadosPessoa});
            this.Detail.HeightF = 329.9167F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // srParecerAnalise
            // 
            this.srParecerAnalise.CanShrink = true;
            this.srParecerAnalise.LocationFloat = new DevExpress.Utils.PointFloat(0F, 154.0416F);
            this.srParecerAnalise.Name = "srParecerAnalise";
            this.srParecerAnalise.SizeF = new System.Drawing.SizeF(715.9999F, 23.00002F);
            // 
            // xrLabel1
            // 
            this.xrLabel1.Font = new System.Drawing.Font("Bookman Old Style", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(10.52084F, 12.99998F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(151.9375F, 22.99998F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.Text = "PARECER - FAEMA:";
            // 
            // lblData
            // 
            this.lblData.Font = new System.Drawing.Font("Bookman Old Style", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblData.LocationFloat = new DevExpress.Utils.PointFloat(404.7501F, 35.99997F);
            this.lblData.Name = "lblData";
            this.lblData.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblData.SizeF = new System.Drawing.SizeF(311.2499F, 22.99998F);
            this.lblData.StyleName = "xrControlStyle1";
            this.lblData.StylePriority.UseFont = false;
            this.lblData.Text = "Blumenau, xx de xxxxx de xxxx.";
            // 
            // lblAnalise
            // 
            this.lblAnalise.Font = new System.Drawing.Font("Bookman Old Style", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnalise.LocationFloat = new DevExpress.Utils.PointFloat(162.4583F, 12.99999F);
            this.lblAnalise.Name = "lblAnalise";
            this.lblAnalise.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblAnalise.SizeF = new System.Drawing.SizeF(553.5416F, 22.99998F);
            this.lblAnalise.StylePriority.UseFont = false;
            this.lblAnalise.Text = "lblAnalise";
            // 
            // lblConselho
            // 
            this.lblConselho.Font = new System.Drawing.Font("Bookman Old Style", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConselho.LocationFloat = new DevExpress.Utils.PointFloat(189.8889F, 262.5278F);
            this.lblConselho.Name = "lblConselho";
            this.lblConselho.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblConselho.SizeF = new System.Drawing.SizeF(348.9584F, 23.00002F);
            this.lblConselho.StylePriority.UseFont = false;
            this.lblConselho.StylePriority.UseTextAlignment = false;
            this.lblConselho.Text = "conselho";
            this.lblConselho.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // lblNome
            // 
            this.lblNome.Font = new System.Drawing.Font("Bookman Old Style", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.LocationFloat = new DevExpress.Utils.PointFloat(189.889F, 220.8611F);
            this.lblNome.Name = "lblNome";
            this.lblNome.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblNome.SizeF = new System.Drawing.SizeF(348.9584F, 20.83334F);
            this.lblNome.StylePriority.UseFont = false;
            this.lblNome.StylePriority.UseTextAlignment = false;
            this.lblNome.Text = "nome";
            this.lblNome.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // lblProfissao
            // 
            this.lblProfissao.Font = new System.Drawing.Font("Bookman Old Style", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfissao.LocationFloat = new DevExpress.Utils.PointFloat(189.889F, 241.6944F);
            this.lblProfissao.Name = "lblProfissao";
            this.lblProfissao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblProfissao.SizeF = new System.Drawing.SizeF(348.9585F, 20.83333F);
            this.lblProfissao.StylePriority.UseFont = false;
            this.lblProfissao.StylePriority.UseTextAlignment = false;
            this.lblProfissao.Text = "profissao";
            this.lblProfissao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel2
            // 
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(189.8889F, 205.2361F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(348.9584F, 15.625F);
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.Text = "____________________________________________";
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // srSolicitCompl_ParAnalise
            // 
            this.srSolicitCompl_ParAnalise.LocationFloat = new DevExpress.Utils.PointFloat(0F, 125.0416F);
            this.srSolicitCompl_ParAnalise.Name = "srSolicitCompl_ParAnalise";
            this.srSolicitCompl_ParAnalise.SizeF = new System.Drawing.SizeF(716F, 23.00002F);
            // 
            // srDocAnalisados
            // 
            this.srDocAnalisados.CanShrink = true;
            this.srDocAnalisados.LocationFloat = new DevExpress.Utils.PointFloat(0F, 98.04166F);
            this.srDocAnalisados.Name = "srDocAnalisados";
            this.srDocAnalisados.SizeF = new System.Drawing.SizeF(715.9999F, 23F);
            // 
            // srDadosPessoa
            // 
            this.srDadosPessoa.LocationFloat = new DevExpress.Utils.PointFloat(0F, 69.99998F);
            this.srDadosPessoa.Name = "srDadosPessoa";
            this.srDadosPessoa.SizeF = new System.Drawing.SizeF(715.9999F, 24.04166F);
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
            // PageFooter
            // 
            this.PageFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPageInfo1});
            this.PageFooter.HeightF = 53.125F;
            this.PageFooter.Name = "PageFooter";
            // 
            // xrPageInfo1
            // 
            this.xrPageInfo1.LocationFloat = new DevExpress.Utils.PointFloat(576.8748F, 9.999974F);
            this.xrPageInfo1.Name = "xrPageInfo1";
            this.xrPageInfo1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrPageInfo1.SizeF = new System.Drawing.SizeF(22.91669F, 12.58332F);
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPictureBox1});
            this.PageHeader.HeightF = 112.3333F;
            this.PageHeader.Name = "PageHeader";
            // 
            // xrPictureBox1
            // 
            this.xrPictureBox1.AnchorVertical = DevExpress.XtraReports.UI.VerticalAnchorStyles.Top;
            this.xrPictureBox1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrPictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("xrPictureBox1.Image")));
            this.xrPictureBox1.LocationFloat = new DevExpress.Utils.PointFloat(12.5F, 11F);
            this.xrPictureBox1.Name = "xrPictureBox1";
            this.xrPictureBox1.SizeF = new System.Drawing.SizeF(703.4999F, 91.66666F);
            this.xrPictureBox1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            this.xrPictureBox1.StylePriority.UseBorders = false;
            // 
            // xrControlStyle1
            // 
            this.xrControlStyle1.Name = "xrControlStyle1";
            this.xrControlStyle1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.xrControlStyle1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // AnaliseProcesso
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.PageFooter,
            this.PageHeader});
            this.Margins = new System.Drawing.Printing.Margins(60, 64, 0, 0);
            this.StyleSheet.AddRange(new DevExpress.XtraReports.UI.XRControlStyle[] {
            this.xrControlStyle1});
            this.Version = "15.1";
            this.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.AnaliseProcesso_BeforePrint);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRSubreport srDadosPessoa;
        private DevExpress.XtraReports.UI.XRSubreport srDocAnalisados;
        private DevExpress.XtraReports.UI.XRSubreport srSolicitCompl_ParAnalise;
        private DevExpress.XtraReports.UI.PageFooterBand PageFooter;
        private DevExpress.XtraReports.UI.XRLabel lblProfissao;
        private DevExpress.XtraReports.UI.XRLabel xrLabel2;
        private DevExpress.XtraReports.UI.XRLabel lblConselho;
        private DevExpress.XtraReports.UI.XRLabel lblNome;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo1;
        private DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
        private DevExpress.XtraReports.UI.XRPictureBox xrPictureBox1;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
        private DevExpress.XtraReports.UI.XRLabel lblData;
        private DevExpress.XtraReports.UI.XRLabel lblAnalise;
        private DevExpress.XtraReports.UI.XRSubreport srParecerAnalise;
        private DevExpress.XtraReports.UI.XRControlStyle xrControlStyle1;
    }
}
