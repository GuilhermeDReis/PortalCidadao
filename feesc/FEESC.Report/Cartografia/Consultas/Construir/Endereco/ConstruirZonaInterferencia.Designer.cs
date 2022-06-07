namespace FEESC.Report.Cartografia.Consultas.Construir.Endereco
{
    partial class ConstruirZonaInterferencia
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
            this.lbSituacao = new DevExpress.XtraReports.UI.XRLabel();
            this.lbRotuloSituacao = new DevExpress.XtraReports.UI.XRLabel();
            this.lbRotuloParecer = new DevExpress.XtraReports.UI.XRLabel();
            this.lbParecer = new DevExpress.XtraReports.UI.XRLabel();
            this.lbObs = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.bsZonaInter = new System.Windows.Forms.BindingSource(this.components);
            this.lblDocumentosParecer = new DevExpress.XtraReports.UI.XRLabel();
            ((System.ComponentModel.ISupportInitialize)(this.bsZonaInter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lblDocumentosParecer,
            this.lbSituacao,
            this.lbRotuloSituacao,
            this.lbRotuloParecer,
            this.lbParecer,
            this.lbObs,
            this.xrLabel4,
            this.xrLabel3,
            this.xrLabel1});
            this.Detail.HeightF = 217.0417F;
            this.Detail.KeepTogether = true;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.Detail.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.Detail_BeforePrint);
            // 
            // lbSituacao
            // 
            this.lbSituacao.CanShrink = true;
            this.lbSituacao.LocationFloat = new DevExpress.Utils.PointFloat(10.00001F, 124.7916F);
            this.lbSituacao.Name = "lbSituacao";
            this.lbSituacao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbSituacao.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.SuppressAndShrink;
            this.lbSituacao.SizeF = new System.Drawing.SizeF(100F, 23F);
            // 
            // lbRotuloSituacao
            // 
            this.lbRotuloSituacao.CanShrink = true;
            this.lbRotuloSituacao.LocationFloat = new DevExpress.Utils.PointFloat(0F, 101.7916F);
            this.lbRotuloSituacao.Name = "lbRotuloSituacao";
            this.lbRotuloSituacao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbRotuloSituacao.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.SuppressAndShrink;
            this.lbRotuloSituacao.SizeF = new System.Drawing.SizeF(60.41667F, 22.99999F);
            this.lbRotuloSituacao.Text = "Situação:";
            // 
            // lbRotuloParecer
            // 
            this.lbRotuloParecer.CanShrink = true;
            this.lbRotuloParecer.LocationFloat = new DevExpress.Utils.PointFloat(0F, 148.0417F);
            this.lbRotuloParecer.Name = "lbRotuloParecer";
            this.lbRotuloParecer.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbRotuloParecer.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.SuppressAndShrink;
            this.lbRotuloParecer.SizeF = new System.Drawing.SizeF(100F, 23F);
            this.lbRotuloParecer.Text = "Parecer:";
            // 
            // lbParecer
            // 
            this.lbParecer.CanShrink = true;
            this.lbParecer.LocationFloat = new DevExpress.Utils.PointFloat(10.00001F, 171.0417F);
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
            this.lbObs.LocationFloat = new DevExpress.Utils.PointFloat(249.0835F, 10.00001F);
            this.lbObs.Multiline = true;
            this.lbObs.Name = "lbObs";
            this.lbObs.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbObs.SizeF = new System.Drawing.SizeF(422.9166F, 80F);
            this.lbObs.StylePriority.UseFont = false;
            this.lbObs.StylePriority.UseTextAlignment = false;
            this.lbObs.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopJustify;
            this.lbObs.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lbObs_BeforePrint);
            // 
            // xrLabel4
            // 
            this.xrLabel4.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Detalhes")});
            this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(10.00001F, 66.04166F);
            this.xrLabel4.Name = "xrLabel4";
            this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel4.SizeF = new System.Drawing.SizeF(230.625F, 23.00001F);
            this.xrLabel4.StylePriority.UseTextAlignment = false;
            this.xrLabel4.Text = "xrLabel4";
            this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopJustify;
            // 
            // xrLabel3
            // 
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(0F, 43.04166F);
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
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
            this.xrLabel1.SizeF = new System.Drawing.SizeF(240.625F, 23F);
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
            // bsZonaInter
            // 
            this.bsZonaInter.DataSource = typeof(FEESC.Model.CDL.Cartografia.Consultas.CaConsultaInterferenciasCDL);
            // 
            // lblDocumentosParecer
            // 
            this.lblDocumentosParecer.BorderColor = System.Drawing.Color.LightSalmon;
            this.lblDocumentosParecer.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDocumentosParecer.LocationFloat = new DevExpress.Utils.PointFloat(10.00001F, 194.0417F);
            this.lblDocumentosParecer.Name = "lblDocumentosParecer";
            this.lblDocumentosParecer.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96F);
            this.lblDocumentosParecer.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.SuppressAndShrink;
            this.lblDocumentosParecer.SizeF = new System.Drawing.SizeF(662F, 23F);
            this.lblDocumentosParecer.StylePriority.UseBorderColor = false;
            this.lblDocumentosParecer.StylePriority.UseFont = false;
            this.lblDocumentosParecer.Text = "Documentos complementares ao parecer podem ser encontrados em \"Minhas consultas\"." +
                "";
            // 
            // ConstruirZonaInterferencia
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.DataSource = this.bsZonaInter;
            this.Margins = new System.Drawing.Printing.Margins(77, 68, 0, 0);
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
        private DevExpress.XtraReports.UI.XRLabel lbSituacao;
        private DevExpress.XtraReports.UI.XRLabel lbRotuloSituacao;
        private DevExpress.XtraReports.UI.XRLabel lblDocumentosParecer;
    }
}
