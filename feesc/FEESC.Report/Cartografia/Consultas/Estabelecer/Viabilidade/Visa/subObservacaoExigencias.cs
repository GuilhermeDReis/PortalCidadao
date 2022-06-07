using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Visa
{
    public partial class subObservacaoExigencias : DevExpress.XtraReports.UI.XtraReport
    {
        private CaConsultaCDL _consultaViabilidade;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subObservacaoExigencias()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                IList<AtoCDL> listaAtos = new List<AtoCDL>();

                foreach (CaConsultaAtivVisaCDL atividade in _consultaViabilidade.AtividadesVisa)
                {
                    if (atividade.Ato != null)
                    {
                        listaAtos.Add(atividade.Ato);
                        String Ids = Singleton<AtoBLL>.Instance.RetornaAtosSelecionadosSQL(listaAtos);
                        IList<CaObservacaoCDL> listaExigencias = Singleton<AtoBLL>.Instance.RetornaExigencias(Ids, 1);
                        bsExigencias.DataSource = listaExigencias;
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
