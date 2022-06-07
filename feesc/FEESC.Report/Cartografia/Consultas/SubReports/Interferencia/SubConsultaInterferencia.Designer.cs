namespace FEESC.Report.Cartografia.Consultas.SubReports.Interferencia
{
    partial class SubConsultaInterferencia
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
            this.xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLine1 = new DevExpress.XtraReports.UI.XRLine();
            this.lblDocumentosParecer = new DevExpress.XtraReports.UI.XRLabel();
            this.lbRotuloSituacao = new DevExpress.XtraReports.UI.XRLabel();
            this.lbRotuloParecer = new DevExpress.XtraReports.UI.XRLabel();
            this.lbParecer = new DevExpress.XtraReports.UI.XRLabel();
            this.lbObs = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.bsZonaInter = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bsZonaInter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.BorderColor = System.Drawing.Color.Aquamarine;
            this.Detail.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Double;
            this.Detail.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel5,
            this.xrLine1,
            this.lblDocumentosParecer,
            this.lbRotuloSituacao,
            this.lbRotuloParecer,
            this.lbParecer,
            this.lbObs,
            this.xrLabel4,
            this.xrLabel3,
            this.xrLabel1});
            this.Detail.HeightF = 190.0417F;
            this.Detail.KeepTogether = true;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.StylePriority.UseBorderColor = false;
            this.Detail.StylePriority.UseBorderDashStyle = false;
            this.Detail.StylePriority.UseBorders = false;
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.Detail.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.Detail_BeforePrint);
            // 
            // xrLabel5
            // 
            this.xrLabel5.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "SituacaoInterferencia.Descricao")});
            this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(487.5F, 10.00001F);
            this.xrLabel5.Name = "xrLabel5";
            this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel5.SizeF = new System.Drawing.SizeF(184.4999F, 23F);
            this.xrLabel5.Text = "xrLabel5";
            // 
            // xrLine1
            // 
            this.xrLine1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 178.5F);
            this.xrLine1.Name = "xrLine1";
            this.xrLine1.SizeF = new System.Drawing.SizeF(682F, 11.54166F);
            // 
            // lblDocumentosParecer
            // 
            this.lblDocumentosParecer.BorderColor = System.Drawing.Color.LightSalmon;
            this.lblDocumentosParecer.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDocumentosParecer.LocationFloat = new DevExpress.Utils.PointFloat(10.00001F, 155.5F);
            this.lblDocumentosParecer.Name = "lblDocumentosParecer";
            this.lblDocumentosParecer.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblDocumentosParecer.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.SuppressAndShrink;
            this.lblDocumentosParecer.SizeF = new System.Drawing.SizeF(662F, 23F);
            this.lblDocumentosParecer.StylePriority.UseBorderColor = false;
            this.lblDocumentosParecer.StylePriority.UseFont = false;
            this.lblDocumentosParecer.Text = "Documentos complementares ao parecer podem ser encontrados em \"Minhas consultas\"." +
                "";
            // 
            // lbRotuloSituacao
            // 
            this.lbRotuloSituacao.CanShrink = true;
            this.lbRotuloSituacao.LocationFloat = new DevExpress.Utils.PointFloat(427.0833F, 10.00001F);
            this.lbRotuloSituacao.Name = "lbRotuloSituacao";
            this.lbRotuloSituacao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbRotuloSituacao.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.SuppressAndShrink;
            this.lbRotuloSituacao.SizeF = new System.Drawing.SizeF(60.41667F, 22.99999F);
            this.lbRotuloSituacao.Text = "Situação:";
            // 
            // lbRotuloParecer
            // 
            this.lbRotuloParecer.CanShrink = true;
            this.lbRotuloParecer.LocationFloat = new DevExpress.Utils.PointFloat(0F, 109.5001F);
            this.lbRotuloParecer.Name = "lbRotuloParecer";
            this.lbRotuloParecer.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbRotuloParecer.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.SuppressAndShrink;
            this.lbRotuloParecer.SizeF = new System.Drawing.SizeF(100F, 23F);
            this.lbRotuloParecer.Text = "Parecer:";
            // 
            // lbParecer
            // 
            this.lbParecer.CanShrink = true;
            this.lbParecer.LocationFloat = new DevExpress.Utils.PointFloat(10.00001F, 132.5F);
            this.lbParecer.Multiline = true;
            this.lbParecer.Name = "lbParecer";
            this.lbParecer.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbParecer.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.SuppressAndShrink;
            this.lbParecer.SizeF = new System.Drawing.SizeF(662.0001F, 23F);
            this.lbParecer.StylePriority.UseTextAlignment = false;
            this.lbParecer.Text = "lbParecer";
            this.lbParecer.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopJustify;
            // 
            // lbObs
            // 
            this.lbObs.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lbObs.KeepTogether = true;
            this.lbObs.LocationFloat = new DevExpress.Utils.PointFloat(10.00001F, 76.45839F);
            this.lbObs.Multiline = true;
            this.lbObs.Name = "lbObs";
            this.lbObs.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbObs.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.SuppressAndShrink;
            this.lbObs.SizeF = new System.Drawing.SizeF(661.9999F, 25.83332F);
            this.lbObs.StylePriority.UseFont = false;
            this.lbObs.StylePriority.UseTextAlignment = false;
            this.lbObs.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopJustify;
            this.lbObs.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lbObs_BeforePrint);
            // 
            // xrLabel4
            // 
            this.xrLabel4.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Detalhes")});
            this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(60.41667F, 43.04164F);
            this.xrLabel4.Name = "xrLabel4";
            this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel4.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.Suppress;
            this.xrLabel4.SizeF = new System.Drawing.SizeF(611.5834F, 23F);
            this.xrLabel4.StylePriority.UseTextAlignment = false;
            this.xrLabel4.Text = "xrLabel4";
            this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopJustify;
            // 
            // xrLabel3
            // 
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(0F, 43.04166F);
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel3.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.Suppress;
            this.xrLabel3.SizeF = new System.Drawing.SizeF(60.41666F, 23F);
            this.xrLabel3.Text = "Detalhes:";
            // 
            // xrLabel1
            // 
            this.xrLabel1.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ZonaInterferencia.Descricao")});
            this.xrLabel1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 10.00001F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(416.6667F, 23F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.Text = "xrLabel1";
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 20F;
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 15.95818F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel2});
            this.PageHeader.HeightF = 23.33333F;
            this.PageHeader.Name = "PageHeader";
            // 
            // xrLabel2
            // 
            this.xrLabel2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0.3333251F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(682F, 23F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.Text = "Interferências do lote";
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // bsZonaInter
            // 
            this.bsZonaInter.DataSource = typeof(FEESC.Model.CDL.Cartografia.Consultas.CaConsultaInterferenciasCDL);
            // 
            // SubConsultaInterferencia
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.PageHeader});
            this.DataSource = this.bsZonaInter;
            this.Margins = new System.Drawing.Printing.Margins(77, 68, 20, 16);
            this.PageHeight = 1169;
            this.PageWidth = 827;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "11.1";
            this.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.ConstruirZonaInterferencia_BeforePrint);
            ((System.ComponentModel.ISupportInitialize)(this.bsZonaInter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private System.Windows.Forms.BindingSource bsZonaInter;
        private DevExpress.XtraReports.UI.XRLabel xrLabel3;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
        private DevExpress.XtraReports.UI.XRLabel xrLabel4;
        private DevExpress.XtraReports.UI.XRLabel lbObs;
        private DevExpress.XtraReports.UI.XRLabel lbParecer;
        private DevExpress.XtraReports.UI.XRLabel lbRotuloParecer;
        private DevExpress.XtraReports.UI.XRLabel lbRotuloSituacao;
        private DevExpress.XtraReports.UI.XRLabel lblDocumentosParecer;
        private DevExpress.XtraReports.UI.XRLine xrLine1;
        private DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
        private DevExpress.XtraReports.UI.XRLabel xrLabel2;
        private DevExpress.XtraReports.UI.XRLabel xrLabel5;
    }
}
