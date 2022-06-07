using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Secretaria;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;

namespace FEESC.Report.Cartografia.Consultas
{
    public partial class subObservacoesCnaeSeplan : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subObservacoesCnaeSeplan()
        {
            InitializeComponent();
        }

        public bool CarregarDados()
        {
            try
            {
                IList<CaCnaeObservacaoCDL> listaCnaesObservacao = Singleton<CaCnaeObservacaoBLL>.Instance.RetornaListaObservacoesPorSecretaria(1, _consultaViabilidade.Sefaz.CnaeSelecionados);

                if (listaCnaesObservacao == null)
                    return false;
                else if (listaCnaesObservacao.Count <= 0)
                    return false;

                bsObservacoesCnae.DataSource = listaCnaesObservacao;

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
