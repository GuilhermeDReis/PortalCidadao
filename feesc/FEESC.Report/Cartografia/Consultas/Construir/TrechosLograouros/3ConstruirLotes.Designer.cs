using FEESC.Model.CDL.Cartografia.Consultas.Geral;
namespace FEESC.Report.Cartografia.Consultas.Construir.TrechosLograouros
{
    partial class ConstruirLotes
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
            this.lblCroqui = new DevExpress.XtraReports.UI.XRLabel();
            this.xrSubGabarito = new DevExpress.XtraReports.UI.XRSubreport();
            this.lblLogradouro = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.bsLote = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bsLote)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lblCroqui,
            this.xrSubGabarito,
            this.lblLogradouro,
            this.xrLabel2});
            this.Detail.HeightF = 94.54171F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.Detail.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.Detail_BeforePrint);
            // 
            // lblCroqui
            // 
            this.lblCroqui.LocationFloat = new DevExpress.Utils.PointFloat(0F, 56.00001F);
            this.lblCroqui.Name = "lblCroqui";
            this.lblCroqui.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblCroqui.ProcessNullValues = DevExpress.XtraReports.UI.ValueSuppressType.SuppressAndShrink;
            this.lblCroqui.SizeF = new System.Drawing.SizeF(682F, 33.33332F);
            this.lblCroqui.Text = "O gabarito de rua para este lote é de acordo com croqui enviado pelo Departamento" +
                " de Planejamento Viário. Veja o croqui em \"Minhas Consultas\".";
            this.lblCroqui.Visible = false;
            // 
            // xrSubGabarito
            // 
            this.xrSubGabarito.LocationFloat = new DevExpress.Utils.PointFloat(0F, 33.00001F);
            this.xrSubGabarito.Name = "xrSubGabarito";
            this.xrSubGabarito.SizeF = new System.Drawing.SizeF(682F, 23F);
            this.xrSubGabarito.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrSubGabarito_BeforePrint);
            // 
            // lblLogradouro
            // 
            this.lblLogradouro.LocationFloat = new DevExpress.Utils.PointFloat(50.62502F, 10.00001F);
            this.lblLogradouro.Name = "lblLogradouro";
            this.lblLogradouro.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblLogradouro.SizeF = new System.Drawing.SizeF(621.375F, 23F);
            this.lblLogradouro.Text = "lblLogradouro";
            // 
            // xrLabel2
            // 
            this.xrLabel2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(10.00001F, 10.00001F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(40.625F, 23F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.Text = "Rua:";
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
            this.BottomMargin.HeightF = 30.62496F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // bsLote
            // 
            this.bsLote.DataSource = typeof(CaConsultaLoteCDL);
            // 
            // ConstruirLotes
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.DataSource = this.bsLote;
            this.Margins = new System.Drawing.Printing.Margins(77, 68, 0, 31);
            this.PageHeight = 1169;
            this.PageWidth = 827;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "11.1";
            ((System.ComponentModel.ISupportInitialize)(this.bsLote)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private System.Windows.Forms.BindingSource bsLote;
        private DevExpress.XtraReports.UI.XRLabel xrLabel2;
        private DevExpress.XtraReports.UI.XRLabel lblLogradouro;
        private DevExpress.XtraReports.UI.XRSubreport xrSubGabarito;
        private DevExpress.XtraReports.UI.XRLabel lblCroqui;
    }
}
