using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Imovel
{
    public partial class subImovel : DevExpress.XtraReports.UI.XtraReport
    {

        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        } 


        public subImovel()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            subMapa mapa = new subMapa();
            mapa.ConsultaViabilidade = _consultaViabilidade;
            mapa.CarregarDados();
            srMapa.ReportSource = mapa;

            subDadosImovel dadosImovel = new subDadosImovel();
            dadosImovel.ConsultaViabilidade = _consultaViabilidade;
            dadosImovel.CarregarDados();
            srDadosImovel.ReportSource = dadosImovel;

            lblTotalAreaUtilizada.Text = Convert.ToString(ConsultaViabilidade.Sefaz.AreaUtilizada);

            IList<CaZonaCDL> zona = _consultaViabilidade.Localizacao.Zonas;
            
            lblArea.Text = _consultaViabilidade.Localizacao.Zonas[0].TipoArea.Descricao;
        }

    }
}
