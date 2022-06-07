namespace FEESC.Report.FAEMA
{
    partial class QuestQuestao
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
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblClassificacao = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTipo = new DevExpress.XtraReports.UI.XRLabel();
            this.lblQuestao = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.bindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.lblOpcao = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel3,
            this.lblOpcao,
            this.xrLabel1,
            this.xrLabel2,
            this.lblClassificacao,
            this.lblTipo,
            this.lblQuestao});
            this.Detail.HeightF = 59.375F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.Detail.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.Detail_BeforePrint);
            // 
            // xrLabel1
            // 
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(342.0833F, 21F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(80.20834F, 18F);
            this.xrLabel1.Text = "Classificação:";
            // 
            // xrLabel2
            // 
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(29.16667F, 21F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(37.49998F, 18F);
            this.xrLabel2.Text = "Tipo:";
            // 
            // lblClassificacao
            // 
            this.lblClassificacao.LocationFloat = new DevExpress.Utils.PointFloat(422.2916F, 21F);
            this.lblClassificacao.Name = "lblClassificacao";
            this.lblClassificacao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblClassificacao.SizeF = new System.Drawing.SizeF(207.2917F, 18F);
            this.lblClassificacao.Text = "lblTipo";
            // 
            // lblTipo
            // 
            this.lblTipo.LocationFloat = new DevExpress.Utils.PointFloat(66.66663F, 21F);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblTipo.SizeF = new System.Drawing.SizeF(168.75F, 18F);
            this.lblTipo.Text = "lblTipo";
            // 
            // lblQuestao
            // 
            this.lblQuestao.LocationFloat = new DevExpress.Utils.PointFloat(11F, 1.999998F);
            this.lblQuestao.Name = "lblQuestao";
            this.lblQuestao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblQuestao.SizeF = new System.Drawing.SizeF(618.5833F, 19F);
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
            this.BottomMargin.HeightF = 1F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // bindingSource
            // 
            this.bindingSource.DataSource = typeof(FEESC.Model.CDL.Visa.QuestaoCDL);
            // 
            // lblOpcao
            // 
            this.lblOpcao.LocationFloat = new DevExpress.Utils.PointFloat(72.87505F, 39F);
            this.lblOpcao.Multiline = true;
            this.lblOpcao.Name = "lblOpcao";
            this.lblOpcao.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblOpcao.SizeF = new System.Drawing.SizeF(556.7083F, 18F);
            this.lblOpcao.Text = "Tipo:";
            // 
            // xrLabel3
            // 
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(29.16667F, 39F);
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel3.SizeF = new System.Drawing.SizeF(42.7084F, 18F);
            this.xrLabel3.Text = "Oções:";
            // 
            // QuestQuestao
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.DataSource = this.bindingSource;
            this.Margins = new System.Drawing.Printing.Margins(100, 100, 0, 1);
            this.Version = "11.1";
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private System.Windows.Forms.BindingSource bindingSource;
        private DevExpress.XtraReports.UI.XRLabel lblQuestao;
        private DevExpress.XtraReports.UI.XRLabel lblTipo;
        private DevExpress.XtraReports.UI.XRLabel xrLabel2;
        private DevExpress.XtraReports.UI.XRLabel lblClassificacao;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
        private DevExpress.XtraReports.UI.XRLabel lblOpcao;
        private DevExpress.XtraReports.UI.XRLabel xrLabel3;
    }
}
