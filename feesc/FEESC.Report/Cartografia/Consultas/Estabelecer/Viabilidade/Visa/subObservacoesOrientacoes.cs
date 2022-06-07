using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Visa
{
    public partial class subObservacoesOrientacoes : DevExpress.XtraReports.UI.XtraReport
    {
        private CaConsultaCDL _consultaViabilidade;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subObservacoesOrientacoes()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                IList<AtoCDL> listaAtos = new List<AtoCDL>();

                foreach (CaConsultaAtivVisaCDL atividade in _consultaViabilidade.AtividadesVisa)
                    listaAtos.Add(atividade.Ato);

                String Ids = Singleton<AtoBLL>.Instance.RetornaAtosSelecionadosSQL(listaAtos);

                IList<CaObservacaoCDL> listaOrientacoes = Singleton<AtoBLL>.Instance.RetornaOrientacoes(Ids,1);

                bsOrientacoes.DataSource = listaOrientacoes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
