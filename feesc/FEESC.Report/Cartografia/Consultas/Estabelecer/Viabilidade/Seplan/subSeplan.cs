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
using FEESC.Model.BLL.Cartografia.Relatorio;
using FEESC.Framework;
using FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz;
using FEESC.Report.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas.Estabelecer;


namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Seplan
{
    public partial class subSeplan : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subSeplan()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                bsAtividades.DataSource = SelecionarAtividadesSeplan();

                subAtividades atividades = new subAtividades();
                atividades.ConsultaViabilidade = _consultaViabilidade;
                atividades.CarregaDados();
                srAtividades.ReportSource = atividades;

                subCnaesLayers cnaeLayers = new subCnaesLayers();
                cnaeLayers.ConsultaViabilidade = _consultaViabilidade;
                cnaeLayers.CarregarDados();
                srCnaeLayer.ReportSource = cnaeLayers;
                
                subObservacoesCnaeSeplan obsCnae = new subObservacoesCnaeSeplan();
                obsCnae.ConsultaViabilidade = _consultaViabilidade;
                if (obsCnae.CarregarDados())
                    srObservacoesCnae.ReportSource = obsCnae;
                else
                    obsCnae.Visible = false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private IList<ResultadoAvaliacaoSeplan> SelecionarAtividadesSeplan()
        {
            IList<CaZonaCDL> zonasParaAvaliacao = CaZonaBLL.TrataRegraZoneamento(_consultaViabilidade.Localizacao.Zonas);
            IList<ResultadoAvaliacaoSeplan> listaResultadoAvaliacao = new List<ResultadoAvaliacaoSeplan>();

            foreach (CaZonaCDL zona in zonasParaAvaliacao)
            {
                ResultadoAvaliacaoSeplan resultadoAvaliacao = new ResultadoAvaliacaoSeplan();
                resultadoAvaliacao.cd_zona = zona.Cdzona;
                resultadoAvaliacao.desc_zona = zona.Dszona;
                listaResultadoAvaliacao.Add(resultadoAvaliacao);
            }

            return listaResultadoAvaliacao;

            /*
            string sql = @"SELECT DISTINCT             
                ZONA.CDZONA AS CD_ZONA,
                ZONA.DSZONA AS DESC_ZONA,
                OBSERVACAO.DESCRICAO AS OBSERVACAO_ZONEAMENTO         
                FROM CA_CONSULTA CONSULTA 
                INNER JOIN CA_CONSULTA_ATIV_SEPLAN CON_SEPLAN ON CONSULTA.ID = CON_SEPLAN.ID_CONSULTA 
                INNER JOIN CA_ATIVIDADE_SEPLAN ATIV_SEPLAN ON CON_SEPLAN.ID_ATIVIDADE_SEPLAN = ATIV_SEPLAN.ID 
                INNER JOIN CA_PORTE PORTE ON PORTE.ID = CON_SEPLAN.ID_PORTE
                INNER JOIN CA_CONSULTA_CRITERIO_CONDICAO CON_CRICO ON CON_CRICO.ID_CONSULTA = CONSULTA.ID
                INNER JOIN CA_CRITERIO_CONDICAO CRICO ON CON_CRICO.ID_CRITERIO_CONDICAO = CRICO.ID
                INNER JOIN CA_CRITERIO CRITERIO ON CRICO.ID_CRITERIO = CRITERIO.ID
                INNER JOIN CA_CONSULTA_LOCALIZACAO CON_LOCALIZACAO ON CON_LOCALIZACAO.ID = CONSULTA.ID_LOCALIZACAO
                INNER JOIN CA_CONSULTA_ZONA CON_ZONA ON CON_ZONA.ID_CONSULTA_LOCALIZACAO = CONSULTA.ID_LOCALIZACAO    
                INNER JOIN CA_ZONA ZONA ON ZONA.ID = CON_ZONA.ID_ZONA
                LEFT JOIN  CA_OBS_ZONEAMENTO OBS ON OBS.ID_ZONA = ZONA.ID
                LEFT JOIN CA_OBSERVACAO OBSERVACAO ON OBSERVACAO.ID = OBS.ID_OBSERVACAO                 
                WHERE PORTE.ID_SECRETARIA = 1 AND CON_SEPLAN.ID_CONSULTA = " + _consultaViabilidade.Id +
                " ORDER BY ZONA.CDZONA ";

            BancoDados bd = new BancoDados();
            bd.Consulta = sql;
            OracleDataReader consulta = bd.Reader;

            IList<ResultadoAvaliacaoSeplan> listaResultadoAvaliacao = new List<ResultadoAvaliacaoSeplan>();
            while (consulta.Read())
            {
                ResultadoAvaliacaoSeplan resultadoAvaliacao = new ResultadoAvaliacaoSeplan();
                resultadoAvaliacao.cd_zona = consulta["cd_zona"].ToString();

                

                resultadoAvaliacao.desc_zona = consulta["desc_zona"].ToString();
                
                listaResultadoAvaliacao.Add(resultadoAvaliacao);
            }
            bd.Close();

            return listaResultadoAvaliacao;*/
        }

        private void srEstudos_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            subEstudos report = new subEstudos();
            report.ListaEstudos = Singleton<CaConsultaEstudoBLL>.Instance.retornaEstudosDaConsulta(_consultaViabilidade.Id);
            if (report.ListaEstudos.Count > 0)
            {
                srEstudos.ReportSource = report;
                report.geraRelatorio();
                e.Cancel = false;
            }
            else
                e.Cancel = true;
        }
        
    }
}
