using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;

namespace FEESC.Report.FAEMA.Licencas
{
    public partial class srAssinaturas : DevExpress.XtraReports.UI.XtraReport
    {
        public srAssinaturas()
        {
            InitializeComponent();
        }

        public void PreencherDadosAssinaturas(int idGnProcesso)
        {
            SisUsuarioCDL tecnico = GetTecnicoProcesso(idGnProcesso);
            SisUsuarioCDL coordenador = GetCoordenadorProcesso(idGnProcesso);
            lblResponsavelSetor.Text = coordenador.Nome;
            lblTecnico.Text = tecnico.Nome.ToString();

            lblRegistroResponsavel.Visible =
                            coordenador.IdConselhoTecnico.HasValue && !string.IsNullOrEmpty(coordenador.RegistroConselhoTecnico);
            lblRegistroResponsavel.Text = GetConselhoTecnico(coordenador);

            lblRegistro.Visible =
                tecnico.IdConselhoTecnico.HasValue && !string.IsNullOrEmpty(tecnico.RegistroConselhoTecnico);
            lblRegistro.Text = GetConselhoTecnico(tecnico);

            lblProfissaoResponsavel.Visible = !string.IsNullOrEmpty(coordenador.DescricaoFormacaoAcademica);
            lblProfissaoResponsavel.Text = GetProfissaoTecnico(coordenador);

            lblProfissao.Visible = !string.IsNullOrEmpty(tecnico.DescricaoFormacaoAcademica);
            lblProfissao.Text = GetProfissaoTecnico(tecnico);
        }

        private string GetProfissaoTecnico(SisUsuarioCDL usuAnalise)
        {
            if (!string.IsNullOrEmpty(usuAnalise.DescricaoFormacaoAcademica))
            {
                return usuAnalise.DescricaoFormacaoAcademica;
            }
            return string.Empty;
        }
        private string GetConselhoTecnico(SisUsuarioCDL usuAnalise)
        {
            if (usuAnalise.IdConselhoTecnico.HasValue && !string.IsNullOrEmpty(usuAnalise.RegistroConselhoTecnico))
            {
                ConselhoTecnicoCDL conselhoTecnico = Singleton<ConselhoTecnicoBLL>.Instance.SelectByKey(usuAnalise.IdConselhoTecnico.Value);
                return conselhoTecnico.Sigla + " - " + usuAnalise.RegistroConselhoTecnico;
            }
            return string.Empty;
        }
        private SisUsuarioCDL GetTecnicoProcesso(int idGnProcesso)
        {
            GnProcessoSetorCDL procSetorPrincipal =
                Singleton<GnProcessoSetorBLL>.Instance.SetorPrincipalByGnProcesso(idGnProcesso.ToString());
            GnResponsaveisProcessoCDL responsavelProcesso =
                Singleton<GnResponsaveisProcessoBLL>.Instance.GetAtualResponsavelProcesso(idGnProcesso, procSetorPrincipal.Id);
            return responsavelProcesso.Usuario;
        }

        private SisUsuarioCDL GetCoordenadorProcesso(int idGnProcesso)
        {
            GnProcessoSetorCDL procSetorPrincipal =
                Singleton<GnProcessoSetorBLL>.Instance.SetorPrincipalByGnProcesso(idGnProcesso.ToString());
            return procSetorPrincipal.Setor.Responsavel;
        }
    }
}
