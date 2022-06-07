using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using DevExpress.XtraReports.Parameters;
using System.Globalization;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;

namespace FEESC.Report.FAEMA.Analise_Processo
{
    public partial class AnaliseProcesso : DevExpress.XtraReports.UI.XtraReport
    {
        private SisUsuarioCDL UsuarioLogado { get; set; }

        public AnaliseProcesso()
        {
            InitializeComponent();
        }

        private void AnaliseProcesso_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            FmAnaliseProcessoCDL analiseProc = Singleton<FmAnaliseProcessoBLL>.Instance.SelectByKey(int.Parse(Parameters["idFmAnalise"].Value.ToString()));

            UsuarioLogado = (SisUsuarioCDL)Parameters["UsuarioLogado"].Value;
            lblAnalise.Text = analiseProc.Descricao + " - " + analiseProc.ProcessoSetor.Setor.Descricao;
            lblData.Text = GetData(analiseProc);

            SisUsuarioCDL usuAnalise = analiseProc.Usuario;
            if (usuAnalise == null)
            {
                usuAnalise = UsuarioLogado;
            }

            lblNome.Text = usuAnalise.Nome.ToString();

            lblConselho.Visible =
                usuAnalise.IdConselhoTecnico.HasValue && !string.IsNullOrEmpty(usuAnalise.RegistroConselhoTecnico);
            lblConselho.Text = GetConselhoTecnico(usuAnalise);

            lblProfissao.Visible = !string.IsNullOrEmpty(usuAnalise.DescricaoFormacaoAcademica);
            lblProfissao.Text = GetProfissaoTecnico(usuAnalise);

            SubDadosPessoa subAP = new SubDadosPessoa();
            subAP.PreencheDados(analiseProc.GnProcesso);
            srDadosPessoa.ReportSource = subAP;

            if (!analiseProc.UltimaAnalise)
            {
                SubDocAnalisados subDA = new SubDocAnalisados();
                subDA.PreencheTableDocDAnalisados(analiseProc.Id);
                srDocAnalisados.ReportSource = subDA;

                SubSolicitCompl_ParAna subSC_PA = new SubSolicitCompl_ParAna();
                subSC_PA.PreencheTables(analiseProc.Id);
                srSolicitCompl_ParAnalise.ReportSource = subSC_PA;
            }
            else
            {
                srSolicitCompl_ParAnalise.ReportSource = null;
                srDocAnalisados.ReportSource = null;
            }

            if (!string.IsNullOrEmpty(analiseProc.Parecer) && !string.IsNullOrWhiteSpace(analiseProc.Parecer))
            {
                SubParecerAnalise subParecer = new SubParecerAnalise();
                subParecer.InserirParecer(analiseProc.Parecer);
                srParecerAnalise.ReportSource = subParecer;
            }
        }

        private string GetProfissaoTecnico(SisUsuarioCDL usuAnalise)
        {
            if (!string.IsNullOrEmpty(usuAnalise.DescricaoFormacaoAcademica))
            {
                return usuAnalise.DescricaoFormacaoAcademica;
            }
            return string.Empty;
        }

        private string GetData(FmAnaliseProcessoCDL analiseProcesso)
        {
            string dataAtual =
             string.Format("Blumenau, {0} de {1} de {2}.", Convert.ToDateTime(DateTime.Now).Day.ToString(), CultureInfo.CurrentCulture.DateTimeFormat.MonthNames[Convert.ToDateTime(DateTime.Now).Month - 1], Convert.ToDateTime(DateTime.Now).Year.ToString());
            if (analiseProcesso.DataConclusao != null)
            {
                //Se a análise tiver uma data de conclusão válida, adiciona a data de conclusão
                if (analiseProcesso.DataConclusao.Value.Year > 1)
                {
                    dataAtual = string.Format("Blumenau, {0} de {1} de {2}.", Convert.ToDateTime(analiseProcesso.DataConclusao).Day.ToString(), CultureInfo.CurrentCulture.DateTimeFormat.MonthNames[Convert.ToDateTime(analiseProcesso.DataConclusao).Month - 1], Convert.ToDateTime(analiseProcesso.DataConclusao).Year.ToString());
                }
            }
            return dataAtual;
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

    }
}
