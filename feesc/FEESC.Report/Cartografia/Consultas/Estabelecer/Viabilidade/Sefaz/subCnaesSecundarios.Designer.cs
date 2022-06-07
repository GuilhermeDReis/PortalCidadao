namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz
{
    partial class subCnaesSecundarios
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
            this.txtAtividadeMei = new DevExpress.XtraReports.UI.XRLabel();
            this.lbAtividadeMei = new DevExpress.XtraReports.UI.XRLabel();
            this.lblObservacao = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel13 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblDescricao = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel12 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel11 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblCodigo = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLine1 = new DevExpress.XtraReports.UI.XRLine();
            this.xrLabel10 = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.bsCnaeSecundarios = new System.Windows.Forms.BindingSource(this.components);
            this.txtSomenteEscritorio = new DevExpress.XtraReports.UI.XRLabel();
            ((System.ComponentModel.ISupportInitialize)(this.bsCnaeSecundarios)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.txtSomenteEscritorio,
            this.txtAtividadeMei,
            this.lbAtividadeMei,
            this.lblObservacao,
            this.xrLabel13,
            this.lblDescricao,
            this.xrLabel12,
            this.xrLabel11,
            this.lblCodigo});
            this.Detail.HeightF = 101.7916F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // txtAtividadeMei
            // 
            this.txtAtividadeMei.LocationFloat = new DevExpress.Utils.PointFloat(114.5834F, 75.41666F);
            this.txtAtividadeMei.Name = "txtAtividadeMei";
            this.txtAtividadeMei.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.txtAtividadeMei.SizeF = new System.Drawing.SizeF(512.4166F, 22.99999F);
            this.txtAtividadeMei.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.txtAtividadeMei_BeforePrint);
            // 
            // lbAtividadeMei
            // 
            this.lbAtividadeMei.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.lbAtividadeMei.LocationFloat = new DevExpress.Utils.PointFloat(28.125F, 75.41666F);
            this.lbAtividadeMei.Name = "lbAtividadeMei";
            this.lbAtividadeMei.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbAtividadeMei.SizeF = new System.Drawing.SizeF(86.45835F, 22.99999F);
            this.lbAtividadeMei.StylePriority.UseFont = false;
            this.lbAtividadeMei.Text = "Atividade Mei:";
            this.lbAtividadeMei.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lbAtividadeMei_BeforePrint);
            // 
            // lblObservacao
            // 
            this.lblObservacao.Font = new System.Drawing.Font("Times New Roman", 8F);
            this.lblObservacao.LocationFloat = new DevExpress.Utils.PointFloat(102.0833F, 52.41667F);
            this.lblObservacao.Name = "lblObservacao";
            this.lblObservacao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblObservacao.SizeF = new System.Drawing.SizeF(524.9167F, 22.99999F);
            this.lblObservacao.StylePriority.UseFont = false;
            // 
            // xrLabel13
            // 
            this.xrLabel13.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.xrLabel13.LocationFloat = new DevExpress.Utils.PointFloat(298.9583F, 0F);
            this.xrLabel13.Name = "xrLabel13";
            this.xrLabel13.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel13.SizeF = new System.Drawing.SizeF(57.29166F, 23F);
            this.xrLabel13.StylePriority.UseFont = false;
            this.xrLabel13.Text = "Descrição:";
            // 
            // lblDescricao
            // 
            this.lblDescricao.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "CnaeDesc")});
            this.lblDescricao.Font = new System.Drawing.Font("Times New Roman", 8F);
            this.lblDescricao.LocationFloat = new DevExpress.Utils.PointFloat(356.25F, 0F);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblDescricao.SizeF = new System.Drawing.SizeF(270.75F, 23F);
            this.lblDescricao.StylePriority.UseFont = false;
            this.lblDescricao.Text = "lblDescricao";
            // 
            // xrLabel12
            // 
            this.xrLabel12.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.xrLabel12.LocationFloat = new DevExpress.Utils.PointFloat(28.125F, 52.41666F);
            this.xrLabel12.Name = "xrLabel12";
            this.xrLabel12.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel12.SizeF = new System.Drawing.SizeF(73.95834F, 23F);
            this.xrLabel12.StylePriority.UseFont = false;
            this.xrLabel12.Text = "Observação:";
            // 
            // xrLabel11
            // 
            this.xrLabel11.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.xrLabel11.LocationFloat = new DevExpress.Utils.PointFloat(28.125F, 0F);
            this.xrLabel11.Name = "xrLabel11";
            this.xrLabel11.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel11.SizeF = new System.Drawing.SizeF(73.95834F, 23F);
            this.xrLabel11.StylePriority.UseFont = false;
            this.xrLabel11.Text = "Código:";
            // 
            // lblCodigo
            // 
            this.lblCodigo.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "CnaeCodigo")});
            this.lblCodigo.Font = new System.Drawing.Font("Times New Roman", 9.75F);
            this.lblCodigo.LocationFloat = new DevExpress.Utils.PointFloat(103.125F, 0F);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblCodigo.SizeF = new System.Drawing.SizeF(153.125F, 23F);
            this.lblCodigo.StylePriority.UseFont = false;
            this.lblCodigo.Text = "lblCodigo";
            // 
            // xrLine1
            // 
            this.xrLine1.LocationFloat = new DevExpress.Utils.PointFloat(28.12498F, 18.04167F);
            this.xrLine1.Name = "xrLine1";
            this.xrLine1.SizeF = new System.Drawing.SizeF(598.875F, 13.62499F);
            // 
            // xrLabel10
            // 
            this.xrLabel10.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.xrLabel10.LocationFloat = new DevExpress.Utils.PointFloat(28.125F, 0F);
            this.xrLabel10.Name = "xrLabel10";
            this.xrLabel10.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel10.SizeF = new System.Drawing.SizeF(260.4167F, 18.04167F);
            this.xrLabel10.StylePriority.UseFont = false;
            this.xrLabel10.Text = "Atividades Secundárias";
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
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel10,
            this.xrLine1});
            this.PageHeader.HeightF = 31.66666F;
            this.PageHeader.Name = "PageHeader";
            // 
            // bsCnaeSecundarios
            // 
            this.bsCnaeSecundarios.DataSource = typeof(FEESC.Model.CDL.Cartografia.Secretaria.CaSefazCnaeSelecionadoCDL);
            // 
            // txtSomenteEscritorio
            // 
            this.txtSomenteEscritorio.LocationFloat = new DevExpress.Utils.PointFloat(28.12498F, 22.99999F);
            this.txtSomenteEscritorio.Name = "txtSomenteEscritorio";
            this.txtSomenteEscritorio.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96F);
            this.txtSomenteEscritorio.SizeF = new System.Drawing.SizeF(598.875F, 23F);
            this.txtSomenteEscritorio.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.txtSomenteEscritorio_BeforePrint);
            // 
            // subCnaesSecundarios
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.PageHeader});
            this.DataSource = this.bsCnaeSecundarios;
            this.Margins = new System.Drawing.Printing.Margins(100, 100, 0, 0);
            this.PageHeight = 1169;
            this.PageWidth = 827;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "11.1";
            ((System.ComponentModel.ISupportInitialize)(this.bsCnaeSecundarios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRLabel lblObservacao;
        private DevExpress.XtraReports.UI.XRLabel xrLabel13;
        private DevExpress.XtraReports.UI.XRLabel lblDescricao;
        private DevExpress.XtraReports.UI.XRLabel xrLabel12;
        private DevExpress.XtraReports.UI.XRLabel xrLabel10;
        private DevExpress.XtraReports.UI.XRLabel xrLabel11;
        private DevExpress.XtraReports.UI.XRLabel lblCodigo;
        private System.Windows.Forms.BindingSource bsCnaeSecundarios;
        private DevExpress.XtraReports.UI.XRLine xrLine1;
        private DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
        private DevExpress.XtraReports.UI.XRLabel txtAtividadeMei;
        private DevExpress.XtraReports.UI.XRLabel lbAtividadeMei;
        private DevExpress.XtraReports.UI.XRLabel txtSomenteEscritorio;
    }
}
