using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.CDL.Faema;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Faema
{
    public partial class subPorteSonoro : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subPorteSonoro()
        {         
            InitializeComponent();
        }
                
        public bool CarregouDados()
        {
            try
            {
                IList<FmGrupoPotencialSonoroCDL> listaPorteSonoro = new List<FmGrupoPotencialSonoroCDL>();                

                foreach (CaConsultaAtivFaemaCDL ativFaema in _consultaViabilidade.AtividadesFaema)
                    if (ativFaema.Consema == null && ativFaema.GruposPotenciaisSonoros.Count > 0)
                        foreach (CaConsultaFaemaPotSonoroCDL porteSonoro in ativFaema.GruposPotenciaisSonoros)
                        {
                            listaPorteSonoro.Add(porteSonoro.GrupoPotencialSonoro);
                            IList<FmEquipamentoPotSonoroCDL> listaEquip = Singleton<FmEquipamentoPotSonoroBLL>.Instance.RetornaEquipamentosConformeGrupo(porteSonoro.GrupoPotencialSonoro.Id);                                                        
                        }
                if (listaPorteSonoro.Count > 0)
                {
                    bsPorteSonoro.DataSource = listaPorteSonoro;
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
