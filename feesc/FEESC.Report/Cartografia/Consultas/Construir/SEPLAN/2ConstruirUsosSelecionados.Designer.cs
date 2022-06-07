using FEESC.Model.CDL.Cartografia.Consultas.Geral;
namespace FEESC.Report.Cartografia.Consultas.Construir.SEPLAN
{
    partial class ConstruirUsosSelecionados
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
            this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrSubZoneamento = new DevExpress.XtraReports.UI.XRSubreport();
            this.lbIC = new DevExpress.XtraReports.UI.XRLabel();
            this.lbLogradouro = new DevExpress.XtraReports.UI.XRLabel();
            this.lbBairro = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel6 = new DevExpress.XtraReports.UI.XRLabel();
            this.bsLote = new System.Windows.Forms.BindingSource(this.components);
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            ((System.ComponentModel.ISupportInitialize)(this.bsLote)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel5,
            this.xrLabel4,
            this.xrSubZoneamento,
            this.lbIC,
            this.lbLogradouro,
            this.lbBairro,
            this.xrLabel6});
            this.Detail.HeightF = 69.54166F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrLabel5
            // 
            this.xrLabel5.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(436.4583F, 13.12501F);
            this.xrLabel5.Name = "xrLabel5";
            this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel5.SizeF = new System.Drawing.SizeF(102.6248F, 23F);
            this.xrLabel5.StylePriority.UseFont = false;
            this.xrLabel5.Text = "Inscrição Cadastral:";
            // 
            // xrLabel4
            // 
            this.xrLabel4.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(162.0834F, 13.12501F);
            this.xrLabel4.Name = "xrLabel4";
            this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel4.SizeF = new System.Drawing.SizeF(67.7084F, 23F);
            this.xrLabel4.StylePriority.UseFont = false;
            this.xrLabel4.Text = "Logradouro:";
            // 
            // xrSubZoneamento
            // 
            this.xrSubZoneamento.LocationFloat = new DevExpress.Utils.PointFloat(0F, 46.54166F);
            this.xrSubZoneamento.Name = "xrSubZoneamento";
            this.xrSubZoneamento.SizeF = new System.Drawing.SizeF(682F, 23F);
            // 
            // lbIC
            // 
            this.lbIC.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "InscricaoCadastral")});
            this.lbIC.Font = new System.Drawing.Font("Times New Roman", 8F);
            this.lbIC.LocationFloat = new DevExpress.Utils.PointFloat(539.0832F, 13.12501F);
            this.lbIC.Name = "lbIC";
            this.lbIC.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbIC.SizeF = new System.Drawing.SizeF(141.8752F, 23F);
            this.lbIC.StylePriority.UseFont = false;
            this.lbIC.Text = "lbIC";
            // 
            // lbLogradouro
            // 
            this.lbLogradouro.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "LogradouroImovel")});
            this.lbLogradouro.Font = new System.Drawing.Font("Times New Roman", 8F);
            this.lbLogradouro.LocationFloat = new DevExpress.Utils.PointFloat(229.7918F, 13.12501F);
            this.lbLogradouro.Name = "lbLogradouro";
            this.lbLogradouro.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbLogradouro.SizeF = new System.Drawing.SizeF(194.7917F, 23F);
            this.lbLogradouro.StylePriority.UseFont = false;
            this.lbLogradouro.Text = "lbLogradouro";
            // 
            // lbBairro
            // 
            this.lbBairro.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "BairroImovel")});
            this.lbBairro.Font = new System.Drawing.Font("Times New Roman", 8F);
            this.lbBairro.LocationFloat = new DevExpress.Utils.PointFloat(45.8333F, 13.12501F);
            this.lbBairro.Name = "lbBairro";
            this.lbBairro.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lbBairro.SizeF = new System.Drawing.SizeF(106.25F, 23F);
            this.lbBairro.StylePriority.UseFont = false;
            this.lbBairro.Text = "lbBairro";
            // 
            // xrLabel6
            // 
            this.xrLabel6.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Bold);
            this.xrLabel6.LocationFloat = new DevExpress.Utils.PointFloat(5.208333F, 13.12501F);
            this.xrLabel6.Name = "xrLabel6";
            this.xrLabel6.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel6.SizeF = new System.Drawing.SizeF(40.62497F, 23F);
            this.xrLabel6.StylePriority.UseFont = false;
            this.xrLabel6.Text = "Bairro:";
            // 
            // bsLote
            // 
            this.bsLote.DataSource = typeof(CaConsultaLoteCDL);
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
            // ConstruirUsosSelecionados
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.DataSource = this.bsLote;
            this.Margins = new System.Drawing.Printing.Margins(77, 68, 0, 0);
            this.PageHeight = 1169;
            this.PageWidth = 827;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "11.1";
            ((System.ComponentModel.ISupportInitialize)(this.bsLote)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private System.Windows.Forms.BindingSource bsLote;
        public DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.XRLabel xrLabel5;
        private DevExpress.XtraReports.UI.XRLabel xrLabel4;
        private DevExpress.XtraReports.UI.XRSubreport xrSubZoneamento;
        private DevExpress.XtraReports.UI.XRLabel lbIC;
        private DevExpress.XtraReports.UI.XRLabel lbLogradouro;
        private DevExpress.XtraReports.UI.XRLabel lbBairro;
        private DevExpress.XtraReports.UI.XRLabel xrLabel6;
    }
}
