using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Sim;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.SIM
{
    public partial class subObsExigenciasSIM : DevExpress.XtraReports.UI.XtraReport
    {
        private CaConsultaCDL _consultaViabilidade;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subObsExigenciasSIM()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                IList<CaObservacaoCDL> observacao = new List<CaObservacaoCDL>();

                foreach (CaConsultaAtivSimCDL atividade in _consultaViabilidade.AtividadesSim)
                {
                    IList<CaObservacaoCDL> obs = Singleton<SnAtoBLL>.Instance.RetornaExigencias(atividade.SnAto.Id);

                    foreach (CaObservacaoCDL x in obs)
                    {
                        observacao.Add(x);
                    }
                }
                
                bindingSource1.DataSource = observacao;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
