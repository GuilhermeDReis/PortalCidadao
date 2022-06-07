using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL;
using System.Data.OracleClient;
using FEESC.Model;
using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.BLL.Cartografia.Consultas.Estabelecer;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia;
using System.Text;
using FEESC.Report.Cartografia.Consultas.SubReports.ObservacaoGeral;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Seplan
{
    public partial class subAtividades : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subAtividades()
        {
            InitializeComponent();
        }

        public void CarregaDados()
        {
            bsAtividade.DataSource = SelecionarAtividadesSeplan();

            subCriterios questoes = new subCriterios();
            questoes.ConsultaViabilidade = _consultaViabilidade;
            questoes.Id_Atividade = Convert.ToInt32(this.GetCurrentColumnValue("id_atividade"));
            questoes.CarregaDados();
            srCriterios.ReportSource = questoes;
        }

        private IList<ResultadoAvaliacaoSeplan> SelecionarAtividadesSeplan()
        {
            string sql = @"SELECT DISTINCT             
                ATIV_SEPLAN.ID,
                CASE WHEN CON_SEPLAN.ADEQUACAO = '1' THEN 'Adequado' ELSE 'Inadequado' END Situacao,
                PORTE.DESCRICAO AS DESC_PORTE,
                PORTE.ID AS ID_PORTE,
                ATIV_SEPLAN.DSATIVIDADE AS  DESC_ATIVIDADE ,
                ATIV_SEPLAN.ID AS ID_ATIVIDADE,
                ATIV_SEPLAN.CDATIVIDADE AS CD_ATIVIDADE,
                CON_LOCALIZACAO.IC AS IC,
                OBSERVACAO.DESCRICAO AS OBSERVACAO_ATIVIDADE 
                FROM CA_CONSULTA CONSULTA 
                LEFT JOIN CA_CONSULTA_ATIV_SEPLAN CON_SEPLAN ON CONSULTA.ID = CON_SEPLAN.ID_CONSULTA 
                LEFT JOIN CA_ATIVIDADE_SEPLAN ATIV_SEPLAN ON CON_SEPLAN.ID_ATIVIDADE_SEPLAN = ATIV_SEPLAN.ID 
                LEFT JOIN CA_PORTE PORTE ON PORTE.ID = CON_SEPLAN.ID_PORTE
                LEFT JOIN CA_CONSULTA_CRITERIO_CONDICAO CON_CRICO ON CON_CRICO.ID_CONSULTA = CONSULTA.ID
                LEFT JOIN CA_CRITERIO_CONDICAO CRICO ON CON_CRICO.ID_CRITERIO_CONDICAO = CRICO.ID
                LEFT JOIN CA_CRITERIO CRITERIO ON CRICO.ID_CRITERIO = CRITERIO.ID
                LEFT JOIN CA_CONSULTA_LOCALIZACAO CON_LOCALIZACAO ON CON_LOCALIZACAO.ID = CONSULTA.ID_LOCALIZACAO
                LEFT JOIN CA_CONSULTA_ZONA CON_ZONA ON CON_ZONA.ID_CONSULTA_LOCALIZACAO = CONSULTA.ID_LOCALIZACAO    
                LEFT JOIN CA_ZONA ZONA ON ZONA.ID = CON_ZONA.ID_ZONA
                LEFT JOIN  CA_OBS_ZONEAMENTO OBS ON OBS.ID_ZONA = ZONA.ID
                LEFT JOIN CA_OBSERVACAO OBSERVACAO ON OBSERVACAO.ID = OBS.ID_OBSERVACAO                 
                LEFT JOIN CA_ATIVIDADE_OBSERVACAO ATIV_OBS ON ATIV_OBS.ID_OBSERVACAO = OBSERVACAO.ID
                WHERE PORTE.ID_SECRETARIA = 1   and CON_SEPLAN.ID_CONSULTA = " + _consultaViabilidade.Id;

            BancoDados bd = new BancoDados();
            bd.Consulta = sql;
            OracleDataReader consulta = bd.Reader;

            IList<ResultadoAvaliacaoSeplan> listaResultadoAvaliacao = new List<ResultadoAvaliacaoSeplan>();
            while (consulta.Read())
            {
                ResultadoAvaliacaoSeplan resultadoAvaliacao = new ResultadoAvaliacaoSeplan();
                resultadoAvaliacao.desc_atividade = consulta["desc_atividade"].ToString();
                resultadoAvaliacao.cd_atividade = consulta["cd_atividade"].ToString();
                resultadoAvaliacao.desc_porte = consulta["desc_porte"].ToString();
                resultadoAvaliacao.ObservacaoAtividade = consulta["observacao_atividade"].ToString();
                resultadoAvaliacao.id_atividade = Convert.ToInt32(consulta["id"].ToString());
                listaResultadoAvaliacao.Add(resultadoAvaliacao);


                string idPorte = consulta["ID_PORTE"].ToString();
                string idAtividade = consulta["ID_ATIVIDADE"].ToString();
                string ic = consulta["IC"].ToString();
                string adequacao = consulta["situacao"].ToString();

                if (adequacao == "Adequado")
                {
                    IList<CaDireitoAdquiridoCDL> listaDireitos = Singleton<CaConsultaDireitoAdquiridoBLL>.Instance.retornaDireitoAdquiridoConsulta(_consultaViabilidade.Id, CartografiaConstantes.ConsultaEstabelecer);
                    if (listaDireitos.Count > 0)
                    {
                        StringBuilder sb = new StringBuilder();
                        foreach (CaDireitoAdquiridoCDL d in listaDireitos)
                            sb.Append(d.DataDireito + ", ");
                        sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);

                        resultadoAvaliacao.situacao_zoneamento = "Adequado conforme direito adquirido em: " + sb.ToString();
                    }
                    else
                        resultadoAvaliacao.situacao_zoneamento = adequacao;
                }
                else
                    resultadoAvaliacao.situacao_zoneamento = adequacao;
            }
            bd.Close();

            return listaResultadoAvaliacao;
        }        

        private void srObservacao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ResultadoAvaliacaoSeplan r = (ResultadoAvaliacaoSeplan)this.GetCurrentRow();
            IList<CaObservacaoCDL> lista = Singleton<CaObservacaoBLL>.Instance.ObservacoesPorAtividadeSeplanEstabelecer(r.id_atividade);

            SubObservacaoGeral rel = new SubObservacaoGeral();
            rel.Observacoes = lista;
            rel.GeraRelatorio();
            srObservacao.ReportSource = rel;
        }
    }
}
