using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL;
using System.Data.OracleClient;
using FEESC.Model.BLL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Seplan
{
    public partial class subCriterios : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }
        int id_atividade;

        public int Id_Atividade
        {
            get { return id_atividade; }
            set { id_atividade = value; }
        }


        public subCriterios()
        {
            InitializeComponent();
        }

        public void CarregaDados()
        {
            try
            {
                bsQuestoes.DataSource = SelecionarAtividadesSeplan();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private IList<ResultadoAvaliacaoSeplan> SelecionarAtividadesSeplan()
        {
            string sql = @"SELECT DISTINCT  
                ATIV_SEPLAN.ID,                           
                CON_SEPLAN.VALOR_INFORMADO ,
                CRITERIO.DESCRICAO AS DESC_CRITERIO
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
                WHERE criterio.ID_SECRETARIA = 1   and CON_SEPLAN.ID_CONSULTA = " + _consultaViabilidade.Id +
                " and ATIV_SEPLAN.ID = " + id_atividade;
            
            BancoDados bd = new BancoDados();
            bd.Consulta = sql;
            OracleDataReader consulta = bd.Reader;
            
            //Verifica se existem registros
            if (!consulta.HasRows) return null;

            IList<ResultadoAvaliacaoSeplan> listaResultadoAvaliacao = new List<ResultadoAvaliacaoSeplan>();
            
            while (consulta.Read())
            {                
                ResultadoAvaliacaoSeplan resultadoAvaliacao = new ResultadoAvaliacaoSeplan();                
                resultadoAvaliacao.valor_informado = Convert.ToDouble(consulta["valor_informado"].ToString());
                resultadoAvaliacao.desc_criterio = consulta["desc_criterio"].ToString();                
                listaResultadoAvaliacao.Add(resultadoAvaliacao);
            }
            bd.Close();

            return listaResultadoAvaliacao;
        }
    }
}
