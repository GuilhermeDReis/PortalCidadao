using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Imovel
{
    public partial class subDadosImovel : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        } 

        public subDadosImovel()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            IList<CaConsultaImovelUnidadeCDL> listaUnidade = _consultaViabilidade.Localizacao.ImoveisUnidade;

            bsImovel.DataSource = listaUnidade;

        }

        private void lbNumeroImovel_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                CaConsultaImovelUnidadeCDL obj = (CaConsultaImovelUnidadeCDL)this.GetCurrentRow();
                int idEndereco = obj.ImovelUnidade.Imovel.IdEnderecoFisico;
                ViEnderecoCDL end = Singleton<ViEnderecoBLL>.Instance.SelectByKey(idEndereco);
                lbNumeroImovel.Text = end.Numero;
                txtBairro.Text = end.Bairro;
                txtLogradouro.Text = end.ObjLogradouro.Descricao;
            }
            catch { }
        }
    }
}
