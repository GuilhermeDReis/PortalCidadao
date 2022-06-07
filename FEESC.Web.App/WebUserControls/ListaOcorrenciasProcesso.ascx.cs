using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using NHibernate.Criterion;
using NHibernate;
using FEESC.Framework;
using FEESC.Framework.CDL;
using FEESC.Model.BLL;

namespace FEESC.Web.App.WebUserControls
{
    public partial class ListaOcorrenciasProcesso : System.Web.UI.UserControl
    {
        private GnProcessoCDL _processo;

        public GnProcessoCDL Processo
        {
            set
            {
                _processo = value;
                GetAnalistaResponsavel();
                listaOcorrencias();
            }
            get { return _processo; }
        }

        private void GetAnalistaResponsavel()
        {
            GnProcessoSetorCDL ps = Singleton<GnProcessoSetorBLL>.Instance.GetAtualSetorResponsavelByGnProcesso(_processo.Id);
            if (ps != null)
            {
                GnResponsaveisProcessoCDL rp =
                    Singleton<GnResponsaveisProcessoBLL>.Instance.GetTecnicoSetor(_processo.Id.ToString(), ps.Id.ToString());
                if (rp != null)
                {
                    lblAnalistaResp.Text = "Atual analista responsável: " + rp.Usuario.Nome;
                }
                else
                {
                    lblAnalistaResp.Text = "Atual setor responsável: " + ps.Setor.Descricao;
                }
               // SisUsuarioCDL rpUsu = Singleton<GnResponsaveisProcessoBLL>.Instance.UsuarioResponsavelProcessoSecretaria(_processo.Id, (int)ps.Setor.IdSecretaria, 'T');
                //lblAnalistaResp.Text = "Analista responsável: " + rpUsu.Nome;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void listaOcorrencias()
        {
            IList<GnOcorrenciaProcessoCDL> list;
            string sqlQuery = @"SELECT OCORRENCIA.*
                                FROM GN_OCORRENCIA_PROCESSO OCORRENCIA 
                                WHERE ID_GN_PROCESSO = " + Processo.Id.ToString() +
                                " ORDER BY ID DESC, DATA_HORA_INICIO DESC";

            IQuery query = Singleton<GnOcorrenciaProcessoBLL>.Instance.CurrentSession.
                CreateSQLQuery(sqlQuery)
                    .AddEntity(typeof(GnOcorrenciaProcessoCDL));
            list = query.List<GnOcorrenciaProcessoCDL>();

            if (list != null)
            {
                gridOcorrencias.DataSource = list;
                gridOcorrencias.DataBind();
            }
        }
    }
}