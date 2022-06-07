using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Faema
{
    public partial class subCondicionantesAmbientais : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subCondicionantesAmbientais()
        {
            InitializeComponent();
        }

        public bool CarregarRelatorio()
        {
            try
            {
                IList<CaConsultaAtivFaemaCDL> listaConsema = new List<CaConsultaAtivFaemaCDL>();

                foreach (CaConsultaAtivFaemaCDL item in _consultaViabilidade.AtividadesFaema)
                    if (item.Consema != null)                    
                        listaConsema.Add(item);
                
                IList<CaObservacaoCDL> conds = Singleton<CaObservacaoBLL>.Instance.RetornaListaCondicionantesAmbientais(listaConsema);

                if (conds.Count <= 0)
                    return false;

                bsCondicionantesAmbientais.DataSource = conds;
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


    }
}
