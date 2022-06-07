using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL;

namespace FEESC.Report.Visa.Receituario
{
    public partial class LiberacaoReceituarioRedePublica : DevExpress.XtraReports.UI.XtraReport
    {

        private int _idReceitaLiberacao;

        public int IdReceitaLiberacao
        {
            get { return _idReceitaLiberacao; }
            set { _idReceitaLiberacao = value; }
        }

        public LiberacaoReceituarioRedePublica()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsReceituario.DataSource = Singleton<ReceitaLiberacaoBLL>.Instance.SelectByKey(IdReceitaLiberacao);
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ReceitaLiberacaoCDL receita = (ReceitaLiberacaoCDL)bsReceituario[CurrentRowIndex];
            lblNumeroRecibo.Text =
                String.Format(
                    lblNumeroRecibo.Text,
                    receita.Id,
                    receita.DataHoraLiberacao.Year
                );

            //lblNumeroRecibo2Via.Text = lblNumeroRecibo.Text;

            lblTextoAutorizacao.Text =
                string.Format(
                    lblTextoAutorizacao.Text,
                    receita.PfPjSiatu.Nome,
                    receita.PfPjSiatu.CpfCnpj,
                    !string.IsNullOrEmpty(receita.PfPjSiatu.EnderecoFisico) ? receita.PfPjSiatu.EnderecoFisico : receita.PfPjSiatu.EnderecoCorrespondencia
                );

            //lblTextoAutorizacao2Via.Text = lblTextoAutorizacao.Text;

            lblData.Text =
                string.Format(
                    lblData.Text,
                    DateTime.Now.Day,
                    string.Format("{0:MMMM}", DateTime.Now),
                    DateTime.Now.Year
                );

            //lblData2Via.Text = lblData.Text;

            lblInformacaoEmissao.Text =
                string.Format(
                    lblInformacaoEmissao.Text,
                    receita.Usuario.Nome,
                    string.Format("{0:dd/MM/yyyy HH:mm}", DateTime.Now)
                );

            bool proprio = (receita.PfPjSiatu.Id == receita.MedicoDentista.PfPjSiatu.Id);
            chkProprio.Checked = proprio;
            chkTerceiro.Checked = !proprio;
        }

        private void xrSubItens_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ReceitaLiberacaoCDL receita = (ReceitaLiberacaoCDL)bsReceituario[CurrentRowIndex];

            LiberacaoReceituarioRedePublicaItens rel = new LiberacaoReceituarioRedePublicaItens();
            rel.ListaReceitaLiberacaoTipo = Singleton<ReceitaLiberacaoBLL>.Instance.retornaTiposReceitaLiberacao(receita.Id);

            xrSubItens.ReportSource = rel;
            //xrSubItens2Via.ReportSource = rel;

            rel.GerarRelatorio();
        }

    }
}
