using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Framework;
using NHibernate;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.ERP;
using FEESC.Model.CDL;
using FEESC.Framework.List;
using NHibernate.Criterion;
using System.Data;
using FEESC.Framework.DAL;
using FEESC.Model.BLL.Visa;
using System.Drawing;
using System.Collections;
using System.Reflection;

namespace FEESC.Model.BLL.Siatu
{

    public class LancamentoBLL : GenericBLL<LancamentoCDL>
    {
        //public IList<Notification> Notifications { get; set; }

        public RetornoUsuario RetornoUsuario { get; set; }

        public bool VerificaSeTemLancamentoEmAbertoPorIdProcesso(int idProcesso)
        {
            var sql = @"select count(*)
                          from siatublu.lancamento
                         where id_processo = " + idProcesso + @"
                           and id_lancamento_situacao_motivo = 1
                           and id_lancamento_situacao = 1";

            var result = Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql));

            return result > 0;
        }

        public int? RetornaCMCSeExistir(string cmc)
        {
            var sql = @"select p.cmc from siatublu.pessoa p where p.cmc = " + Convert.ToInt32(cmc);
            var result = ExecutaSqlQueryUniqueResult(sql);

            if (result != null)
            {
                return Convert.ToInt32(result);
            }

            return null;
        }


        public bool CancelaLancamentoBICIM(DateTime pDataOcorrencia, DateTime? pDataInicio, DateTime? PDataFim,
string pObservacao,
int pIdLancamento,
int pIdLancSituacao,
int pIdLancSituacaoMotivo,
int pIdProcesso,
int pidUsuario,
ITransaction transc)
        {



            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.CancelaLancamentoSIATU";
            command.CommandType = CommandType.StoredProcedure;



            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "pDataOcorrencia";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataOcorrencia;
            command.Parameters.Add(param);



            param = command.CreateParameter();
            param.ParameterName = "pDataInicio";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            if (pDataInicio != null)
                param.Value = pDataInicio;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);



            param = command.CreateParameter();
            param.ParameterName = "PDataFim";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            if (PDataFim != null)
                param.Value = PDataFim;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);



            param = command.CreateParameter();
            param.ParameterName = "pObservacao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = pObservacao;
            command.Parameters.Add(param);



            param = command.CreateParameter();
            param.ParameterName = "pIdLancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancamento;
            command.Parameters.Add(param);



            param = command.CreateParameter();
            param.ParameterName = "pIdLancSituacao";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancSituacao;
            command.Parameters.Add(param);



            param = command.CreateParameter();
            param.ParameterName = "pIdLancSituacaoMotivo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancSituacaoMotivo;
            command.Parameters.Add(param);



            param = command.CreateParameter();
            param.ParameterName = "pIdProcesso";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = null;
            command.Parameters.Add(param);



            param = command.CreateParameter();
            param.ParameterName = "pidUsuario";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pidUsuario;
            command.Parameters.Add(param);



            IDbDataParameter paramErro = command.CreateParameter();
            paramErro.ParameterName = "pError";
            paramErro.DbType = DbType.String;
            paramErro.Size = 1000;
            paramErro.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramErro);



            command.ExecuteNonQuery();



            if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                throw new Exception(paramErro.Value.ToString());
            return true;
        }




        public double GetValorJuroAtualizadoUfir(DateTime pDataJurosAte, DateTime pDataJurosApartir, double pValor)
        {
            string sql = string.Concat(" SELECT ROUND(siatublu.pk_juros_e_multa.getJuros('", pDataJurosAte.ToString("dd/MM/yyyy"), "', '", pDataJurosApartir.ToString("dd/MM/yyyy"), "', ", pValor.ToString().Replace(',', '.'), "),6)JUROS FROM DUAL");
            return Convert.ToDouble(CurrentSession.CreateSQLQuery(sql).UniqueResult());
        }



        public IList<Hashtable> RetornaLancamentoBicimPessoa(string cmc)
        {
            var sql = @"
                   select l.id_lancamento, fcc.numero_consulta, fbi.cmc as CMC,
                       case 
                          when fbi.tipo_servico = 1 then 'Inclus?o'
                          when fbi.tipo_servico = 2 then 'Altera??o'
                          when fbi.tipo_servico = 3 then 'Exclus?o'
                          when fbi.tipo_servico = 4 then 'ALTERAC?O DE ENDERECO E ALTERAC?O DE ATIVIDADE'
                          when fbi.tipo_servico = 5 then 'ALTERAC?O DE RAZ?O SOCIAL e ALTERAC?O DE SOCIOS'
                          when fbi.tipo_servico = 6 then 'REATIVA??O'
                          when fbi.tipo_servico = 7 then 'BAIXA NORMAL'
                          when fbi.tipo_servico = 8 then 'BAIXA RETROATIVA'
                          when fbi.tipo_servico = 9 then 'METRAGEM'
                        end AS Status,
         l.exercicio as Exercicio, l.valor_lancamento as Valor
 from siatublu.lancamento l 
      inner join feesc.bc_boletim_informacao fbi
              on l.id_pessoa = fbi.id_pessoa_cadastro 
      inner join feesc.bc_boletim_lancamento_taxa fbt
              on l.id_lancamento = fbt.id_lancamento and fbi.id = fbt.id_boletim_informacao
      left join  feesc.ca_consulta fcc 
              on fcc.id_lancamento = l.id_lancamento
where l.id_tributo in (3,4,21) 
 and l.id_lancamento_situacao = 1  and fbi.tipo_servico <> 7  and fbi.cmc =  " + cmc + @"";

            return ExecutaSqlQueryAsHashtable(sql);
        }





        public bool VerificaSeTemAlgumaMultaEmAbertoDaVisaPorIdPessoa(int idPessoa)
        {
            var sql = @"select count(*) quantidade_multas
                          from (select distinct la.id_lancamento
                                  from siatublu.lancamento la
                                 where la.id_pessoa = " + idPessoa + @"
                                   and (la.id_tributo = 247 or la.id_tributo = 248)
                                   and (la.id_lancamento_situacao = 1 and
                                       la.id_lancamento_situacao_motivo = 1))";

            var result = Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql));

            return result > 0;
        }

        public IList<LancamentoCDL> VerificaParcelamento(int idLancamento)
        {
            var sql = @"
                        SELECT L.*
                            FROM siatublu.vi_LANCAMENTO L
                            INNER JOIN siatublu.ISS_PARC_LANC IPL1
                            ON IPL1.ID_LANCAMENTO = L.ID_LANCAMENTO
                            INNER JOIN siatublu.ISS_PARCELAMENTO IP1
                            ON IP1.ID_ISS_PARCELAMENTO = IPL1.ID_ISS_PARCELAMENTO
                            WHERE IPL1.ID_ISS_PARCELAMENTO IN
                                (select IP.ID_ISS_PARCELAMENTO
                                    from siatublu.ISS_parcelamento Ip
                                    inner join siatublu.Iss_Parc_Lanc Ipl
                                    on Ipl.id_ISS_parcelamento = Ip.id_ISS_parcelamento
                                    where IP.ID_ISS_PARC_SITUACAO = 1
                                    AND IPL.ID_LANCAMENTO = {0} )";

            var list = ExecutaSqlQuery(String.Format(sql, idLancamento));
            return list;
        }

        public RetornoUsuario VerificaSeTemAlgumLancamentoPendentePorIdPessoa(int idPessoa)
        {
            //Notifications = new List<Notification>();
            RetornoUsuario = new RetornoUsuario();

            var sql = @"SELECT t.id_pessoa_pj_contrib,
                               t.id_lancamento,
                               t.id_tributo,
                               t.id_lancamento_situacao_motivo,
                               t.id_lancamento_situacao,
                               t.data_emissao,
                               t.id_origem_lancamento,
                               t.exercicio
                          FROM (SELECT l.*,
                                       l.id_pessoa id_pessoa_pj_contrib,
                                       TO_NUMBER(NULL) AS numero_cadastro
                                  FROM siatublu.lancamento l
                                 WHERE l.id_pessoa = {0}
                               ) t,
                               siatublu.tributo trib,
                               siatublu.lancamento_situacao s,
                               siatublu.lancamento_situacao_motivo m
                         WHERE t.id_lancamento_situacao = s.id_lancamento_situacao
                           AND t.id_lancamento_situacao_motivo = m.id_lancamento_situacao_motivo(+)
                           AND t.id_tributo = trib.id_tributo
                           --AND t.id_tributo in (3, 4, 21)
                           AND t.id_lancamento_situacao = 1";

            var sqlstring = String.Format(sql, idPessoa);
            var list = ExecutaSqlQueryAsHashtable(String.Format(sql, idPessoa));

            if (list != null && list.Count > 0)
            {
                VerificaDebitos(String.Format(sql, idPessoa), RetornoUsuario);
            }

            return RetornoUsuario;//new RetornoUsuario(Notifications.Count() > 0, Notifications);
        }

        //Verifica Debitos
        private void VerificaDebitos(string sql, RetornoUsuario retornoUsuario)
        {
            #region indices que vem do banco
            //item as object[])[0] >> idPessoa
            //item as object[])[1] >> idLancamento
            //item as object[])[2] >> idTributo
            //item as object[])[3] >> situacaoMotivo
            //item as object[])[4] >> situacao
            //item as object[])[5] >> dataEmissao
            //item as object[])[6] >> idOrigemLancamento
            //item as object[])[7] >> exercicio   
            #endregion

            var idsLancamentos = string.Empty;
            IList<ParcelaCDL> listaParcelasVencidasNaoPagas = new List<ParcelaCDL>();

            IQuery query = this.CurrentSession.CreateSQLQuery(sql);

            foreach (var item in query.List())
            {
                // adiciona notifications caso tenha algum lançamento em aberto e vencido
                VerificaParcelamentosVencidosNaoPagos(retornoUsuario, Convert.ToInt32((item as object[])[3]), Convert.ToInt32((item as object[])[1]));

                VerificaDebitoTaxasDiversas(retornoUsuario, Convert.ToInt32((item as object[])[2]), Convert.ToInt32((item as object[])[4]), Convert.ToInt32((item as object[])[3]));

                VerificaDebitoAlvara(retornoUsuario, Convert.ToInt32((item as object[])[2]), Convert.ToInt32((item as object[])[4]), Convert.ToInt32((item as object[])[3]));

                VerificaDebitoAlvaraVigilanciaSanitaria(retornoUsuario, Convert.ToInt32((item as object[])[2]), Convert.ToInt32((item as object[])[4]));

                VerificaDebitoAlvaraAnoCorrente(retornoUsuario, Convert.ToInt32((item as object[])[2]),
                    Convert.ToInt32((item as object[])[4]),
                    Convert.ToInt32((item as object[])[6]),
                    Convert.ToInt32((item as object[])[7]),
                    Convert.ToDateTime((item as object[])[5]));
            }
        }

        private void VerificaDebitoTaxasDiversas(RetornoUsuario retornoUsuario, int tributo, int idSituacao, int idSituacaoMotivo)
        {
            if (tributo == 21 && // tributo
                   idSituacao == 1 && // lancamento_situação  
                   idSituacaoMotivo == 1)
            {
                retornoUsuario.AdicionaNotificacoes(Notification.Debito_TaxasDiversas);
            }
        }


        private void VerificaParcelamentosVencidosNaoPagos(RetornoUsuario retornoUsuario, int idSituacaoMotivo, int idLancamento)
        {
            if (idSituacaoMotivo == 8)
            {
                var listaParcelasVencidasNaoPagas = Singleton<ParcelaBLL>.Instance.GetParcelasVencidasNaoPagasByLancamento(idLancamento);

                if (listaParcelasVencidasNaoPagas.Count > 0)
                {
                    retornoUsuario.AdicionaNotificacoes(Notification.Parcelamento_Vencido_nao_pago);
                    //Adiciona notificação para retornar mensagem ao usuario.
                    //Notifications.Add(Notification.Parcelamento_Vencido_nao_pago);
                }
            }
        }

        private void VerificaDebitoAlvaraVigilanciaSanitaria(RetornoUsuario retornoUsuario, int tributo, int idSituacao)
        {
            if (tributo == 89 && idSituacao == 1)
            {
                retornoUsuario.AdicionaNotificacoes(Notification.Debito_AlvaraVigilanciaSanitaria);
            }

        }

        private void VerificaDebitoAlvara(RetornoUsuario retornoUsuario, int tributo, int idSituacao, int idSituacaoMotivo)
        {
            //###### VERIFICA DEBITOS ALVARA ANOS PASSADOS
            // objeto [2] representado na query do parametro é igual ao tributo alvará = 4.
            // objeto [2] representado na query do parametro é igual situação_motivo = 1.
            // objeto [2] representado na query do parametro é igual situação = 1.
            // Convert.ToInt32((item as object[])[3]) == 1 &&// emitido cda()
            if (tributo == 4 && idSituacao == 1)
            {
                switch (idSituacaoMotivo)
                {
                    case 1:
                        retornoUsuario.AdicionaNotificacoes(Notification.Debito_Alvara_vencido);
                        return;

                    case 3:
                        retornoUsuario.AdicionaNotificacoes(Notification.Debito_Ajuizado);
                        return;

                    case 6:
                        retornoUsuario.AdicionaNotificacoes(Notification.Debito_Emitido_CDA);
                        return;

                    case 321:
                    case 381:
                    case 382:
                    case 383:
                        retornoUsuario.AdicionaNotificacoes(Notification.Debito_Alvara_Enviado_Protesto);
                        return;

                    case 322:
                    case 341:
                    case 342:
                    case 361:
                        retornoUsuario.AdicionaNotificacoes(Notification.Debito_Protestado);
                        return;

                    default:
                        break;
                }
            }

        }

        private void VerificaDebitoAlvaraAnoCorrente(RetornoUsuario retornoUsuario, int tributo, int idLancamentoSituacao, int idOrigemLancamento, int exercicio, DateTime dataLancamento)
        {
            var dataCorte = new DateTime(DateTime.Now.Year, 05, 30);
            var dataHoje = DateTime.Now;

            if (tributo == 3 && // tributo
                idLancamentoSituacao == 1 && // lancamento_situação  
                idOrigemLancamento == 1 &&  //origem lancamento
                exercicio == DateTime.Now.Year &&   //PEGAR EXERCICIO 
                (dataLancamento > dataCorte ||
                 dataHoje > dataCorte))
            {
                retornoUsuario.AdicionaNotificacoes(Notification.Debito_Alvara_vencido);
            }
        }

        public LancamentoCDL RetornaUltimoLancamentoEmitidoPorIdTributoIdPessoaIdOrigemLanc(int idTributo, int idPessoa, int idOrigemLancamento)
        {
            var sql = @"select *
                          from (select *
                                  from siatublu.vi_lancamento
                                 where id_tributo = {0}
                                   and id_pessoa = {1}
                                   and id_origem_lancamento = {2}
                                 order by 1 desc)
                         where rownum = 1";

            var list = ExecutaSqlQuery(String.Format(sql, idTributo, idPessoa, idOrigemLancamento));

            if (list != null && list.Count > 0)
                return list[0];
            else
                return null;
        }

        public LancamentoCDL RetornaLancamentoPorIdMulta(int idMulta)
        {
            var sql = @"select * from siatublu.vi_lancamento where id_multa = " + idMulta;

            IList<LancamentoCDL> list = ExecutaSqlQuery(sql);

            if (list != null && list.Count > 0)
                return list[0];
            else
                return null;
        }

        //Método que pode ser alterado para aceitar parâmetros
        public string GetQueryMultasParcelamentoFAEMA()
        {
            return @"select unique PESS.CPF_CNPJ, L.ID_LANCAMENTO, L.DATA_EMISSAO, M.NUMERO_MULTA, 
                           P.ID_PARCELA, P.DATA_VENCIMENTO, SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA,MP.DATA_GERACAO) VALOR_PARCELA,
                           to_date('01/'||to_char(P.DATA_VENCIMENTO, 'MM')||'/1') Mes, to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                            T.DESCRICAO TRIBUTO, P.DATA_VENCIMENTO DATA_VENC
                         from siatublu.LANCAMENTO L
                            INNER JOIN siatublu.MULTA M ON M.ID_MULTA = L.ID_MULTA
                            INNER JOIN siatublu.MULTA_PARC_LANC MPL ON MPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                            INNER JOIN siatublu.MULTA_PARCELAMENTO MP ON 
                            MP.ID_MULTA_PARCELAMENTO = MPL.ID_MULTA_PARCELAMENTO
                            INNER JOIN siatublu.PARCELA P ON P.ID_MULTA_PARCELAMENTO = MP.ID_MULTA_PARCELAMENTO
                            INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA=M.ID_PESSOA
                            INNER JOIN SIATUBLU.TRIBUTO T ON T.ID_TRIBUTO = L.ID_TRIBUTO
                     WHERE L.ID_TRIBUTO in (168,169,172)
                     AND L.ID_LANCAMENTO_SITUACAO_MOTIVO=8
                     AND MP.ID_MULTA_PARC_SITUACAO=1
                     AND P.DATA_PAGAMENTO is null
                     
                     UNION ALL
                     
                     select unique PESS.CPF_CNPJ, L.ID_LANCAMENTO, L.DATA_EMISSAO, 0 NUMERO_MULTA, 
                           P.ID_PARCELA, P.DATA_VENCIMENTO,SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA,DP.DATA_GERACAO) VALOR_PARCELA,
                           to_date('01/'||to_char(P.DATA_VENCIMENTO, 'MM')||'/1') Mes, to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                            T.DESCRICAO TRIBUTO, P.DATA_VENCIMENTO DATA_VENC
                         from siatublu.LANCAMENTO L
                              INNER JOIN siatublu.Da_Parc_Lanc dpl ON dpl.id_lancamento = L.ID_LANCAMENTO
                              INNER JOIN siatublu.Da_Parcelamento dp on dp.id_da_parcelamento = dpl.id_da_parcelamento
                            INNER JOIN siatublu.PARCELA P ON P.ID_DA_PARCELAMENTO = dp.id_da_parcelamento
                            INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA= L.ID_PESSOA
                            INNER JOIN SIATUBLU.TRIBUTO T ON T.ID_TRIBUTO = L.ID_TRIBUTO
                     WHERE L.ID_TRIBUTO in (168,169,172)
                     AND L.ID_LANCAMENTO_SITUACAO_MOTIVO=8
                     AND DP.ID_DA_PARC_SITUACAO=1
                     AND P.DATA_PAGAMENTO is null
                     
                     ORDER BY DATA_VENC";
        }

        public IList<LancamentoCDL> RetornaLancamentosPorProcesso(int idProcesso)
        {
            string sql = "select * from siatublu.vi_lancamento where id_processo = " + idProcesso + "order by exercicio";

            return ExecutaSqlQuery(sql);
        }

        public string GetLancamentosByFiltro(int? exercicio, int? idSituacao, int? idMotivo, int? idTributo, DateTime? dataDe, DateTime? dataAte)
        {

            string sql = @"WITH LANCAMENTOS_FAEMA AS
                            (SELECT L.ID_LANCAMENTO ID,
                                     L.ID_TRIBUTO,
                                     L.DATA_ACEITE,
                                     L.EXERCICIO,
                                     L.VALOR_LANCADO,
                                     L.VALOR_ATUALIZADO,
                                     L.VALOR_SALDO,
                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                     L.ID_LANCAMENTO_SITUACAO,
                                     (L.SITUACAO_LANCAMENTO ||'/'||
                                      L.SITUACAO_MOTIVO) LANC_SITUACAO,
                                     L.ID_PESSOA
                                FROM SIATUBLU.VI_LANCAMENTO L
                                LEFT JOIN FEESC.GN_LANCAMENTO_PROCESSO GL
                                  ON GL.ID_LANCAMENTO = L.ID_LANCAMENTO
                                LEFT JOIN FEESC.GN_PROCESSO G
                                  ON G.ID = GL.ID_GN_PROCESSO
                                LEFT JOIN FEESC.SW_FISC_TIPO_PROCESSO TP
                                  ON TP.ID = G.ID_TIPO_PROCESSO
                                LEFT JOIN FEESC.SW_VIEW_ASSUNTO_ERP ERP
                                  ON ERP.CODIGO_ASSUNTO = TP.ID_ASSUNTO_ERP
                                 AND ERP.CODIGO_GRUPO = TP.ID_GRUPO_PROT_ERP
                                LEFT JOIN SIATUBLU.PROCESSO P
                                  ON P.ID_PROCESSO = G.ID_PROCESSO                            
  
                               WHERE L.ID_TRIBUTO IN (168, 169, 172, 367)
  
                              UNION ALL
  
                              SELECT L.ID_LANCAMENTO ID,
                                     L.ID_TRIBUTO,
                                     L.DATA_ACEITE,
                                     L.EXERCICIO,
                                     L.VALOR_LANCADO,
                                     L.VALOR_ATUALIZADO,
                                     L.VALOR_SALDO,
                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                     L.ID_LANCAMENTO_SITUACAO,
                                     (L.SITUACAO_LANCAMENTO ||'/'||
                                     L.SITUACAO_MOTIVO) LANC_SITUACAO,
                                     L.ID_PESSOA
                                FROM SIATUBLU.VI_LANCAMENTO L
                                LEFT JOIN SIATUBLU.FAEMA_TAXA FT
                                  ON FT.ID_FAEMA_TAXA = L.ID_FAEMA_TAXA
                                LEFT JOIN SIATUBLU.PROCESSO P
                                  ON P.ID_PROCESSO = FT.ID_PROCESSO
  
                                LEFT JOIN SIATUBLU.TAXA T
                                  ON T.ID_TAXA = L.ID_TAXA
                                LEFT JOIN SIATUBLU.PROCESSO P1
                                  ON P1.ID_PROCESSO = T.ID_PROCESSO
                               WHERE L.ID_TRIBUTO IN (168, 169, 172, 367))
 
                             SELECT UNIQUE LF.*, PESS.CPF_CNPJ,
                                          CASE
                                             WHEN LF.ID_TRIBUTO in(169,367) THEN
                                              siatublu.PK_JUROS_E_MULTA.getJuros(SYSDATE,
                                                                        LF.DATA_ACEITE,
                                                                        LF.VALOR_ATUALIZADO)
                                             ELSE
                                              0
                                          END JUROS
                              FROM LANCAMENTOS_FAEMA LF 
                              INNER JOIN SIATUBLU.PESSOA PESS ON PESS.ID_PESSOA = LF.ID_PESSOA ";
            if (idTributo.HasValue)
            {
                sql += " WHERE LF.ID_TRIBUTO = " + idTributo.Value;
            }
            else
            {
                sql += " WHERE LF.ID_TRIBUTO IN (168,169,172, 367) ";
            }
            if (idSituacao.HasValue)
            {
                sql += " AND LF.ID_LANCAMENTO_SITUACAO = " + idSituacao.Value;
            }
            if (idMotivo.HasValue)
            {
                sql += " AND LF.ID_LANCAMENTO_SITUACAO_MOTIVO = " + idMotivo.Value;
            }
            if (exercicio.HasValue)
            {
                sql += " AND LF.EXERCICIO = " + exercicio.Value;
            }
            if (dataDe.HasValue && dataAte.HasValue)
            {
                sql += string.Format(" AND trunc(LF.DATA_ACEITE) between '{0}' and '{1}'", dataDe.Value.ToShortDateString(), dataAte.Value.ToShortDateString());
            }
            else if (dataDe.HasValue)
            {
                sql += string.Format(" AND trunc(LF.DATA_ACEITE) between '{0}' and trunc(sysdate)", dataDe.Value.ToShortDateString());
            }
            else if (dataAte.HasValue)
            {
                sql += string.Format(" AND trunc(LF.DATA_ACEITE) between '01/01/1920' and {0}", dataAte.Value.ToShortDateString());
            }
            return sql;
        }

        public IList<LancamentoCDL> GetLancamentosByProcessoSiatu(int idProcessoSiatu)
        {
            string sql = @"select * from siatublu.vi_lancamento where id_processo =" + idProcessoSiatu;
            IQuery query = this.CurrentSession.
                 CreateSQLQuery(sql.ToString()).
                 AddEntity(typeof(LancamentoCDL));
            return query.List<LancamentoCDL>();
        }

        public LancamentoCDL GetLancamentoIdLancamento(int idLancamento)
        {
            string sql = @"SELECT L.*                         
                           FROM SIATUBLU.VI_LANCAMENTO L                             
                           WHERE L.ID_LANCAMENTO=" + idLancamento.ToString();
            IQuery query = this.CurrentSession.
                 CreateSQLQuery(sql.ToString()).
                 AddEntity(typeof(LancamentoCDL));
            return query.UniqueResult<LancamentoCDL>();
        }

        public bool RetornaProcessosProconComMulta(string numeroMulta, string cpfcnpj,
             out double pSaldoAtualizado, out double pJuros, out double pMulta, out double pDesconto, out int pIdLancamento)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(@" SELECT TT.ID_LANCAMENTO,
                                   TT.ID_PROCESSO,
                                   TT.ID_MULTA,
                                   TT.VALOR_LANCADO,
                                   TT.DATA_LANCAMENTO,
                                   CASE
                                     WHEN TT.APLICA_DESCONTO = '1' THEN
                                      TT.DESCONTO
                                     ELSE
                                      0
                                   END DESCONTO,                                          
                                   TT.SALDO_ATUALIZADO,
                                   CASE
                                     WHEN TT.APLICA_DESCONTO = '1' THEN
                                      TT.DESCONTO
                                     ELSE
                                      0
                                   END DESCONTO,
                                   TT.SALDO_ATUALIZADO,
                                   CASE
                                     WHEN TT.ID_LANCAMENTO_SITUACAO <> 1 THEN
                                      0
                                     ELSE
                                      TT.JUROS
                                   END JUROS,
                                   0 MULTA,
                                   TT.PROCESSO,
                                   TT.NOME_ASSUNTO,
                                   TT.NOME,
                                   TT.SINTESE,
                                   TT.DATA_PGTO,
                                   TT.MOTIVO_SITUACAO,
                                   TT.ID_LANCAMENTO_SITUACAO,
                                   TT.VLR_PAGO,
                                   TT.CHAVE_UNICA 
                                  
                              FROM (SELECT T.ID_LANCAMENTO,
                                           T.ID_PROCESSO,
                                           T.ID_MULTA,
                                           T.VALOR_LANCADO,
                                           T.SALDO_ATUALIZADO,                                         
                                           T.DATA_LANCAMENTO,
                                           T.APLICA_DESCONTO,
                                           CASE
                                             WHEN TRUNC(data_aceite + 30) >= trunc(sysdate) THEN
                                              T.SALDO_ATUALIZADO * 0.2
                                             ELSE
                                              0
                                           END DESCONTO,
                                           CASE
                                             WHEN TRUNC(data_aceite + 30) >= trunc(sysdate) THEN
                                              0
                                             ELSE
                                              T.JUROS
                                           END JUROS,
                                           0 MULTA,
                                           T.PROCESSO,
                                           T.NOME_ASSUNTO,
                                           T.NOME,
                                           T.SINTESE,
                                           T.DATA_PGTO,
                                           T.CHAVE_UNICA,
                                           T.MOTIVO_SITUACAO,
                                           T.ID_LANCAMENTO_SITUACAO,
                                           T.VLR_PAGO                                            
                                      FROM  (
                                                SELECT unique LANC.ID_LANCAMENTO, 
                                                LANC.ID_PROCESSO, 
                                                LANC.ID_MULTA, 
                                                nvl(M.APLICA_DESCONTO, 1) APLICA_DESCONTO,
                                                CASE WHEN LANC.ID_PROCESSO is not null THEN
                                                     (PROC.NUMERO||'/'||PROC.EXERCICIO)
                                                ELSE 'Nº da multa: '||M.NUMERO_MULTA
                                                END PROCESSO,
                                                V.NOME_ASSUNTO,
                                                siatublu.formatacpf_cnpj(PESS.CPF_CNPJ)||' - '||PESS.NOME NOME,
                                                TRUNC(LANC.DATA_EMISSAO) DATA_LANCAMENTO,
                                                m.data_aceite,
                                                CAST(siatublu.PK_SIATU.TO_REAL(siatublu.LANC.VALOR_LANCAMENTO, LANC.DATA_EMISSAO) as NUMBER(8,2))VALOR_LANCADO,
                                                CAST(siatublu.PK_SIATU.TO_REAL(siatublu.PK_LANC_SALDO.fc_SaldoTotal(LANC.ID_LANCAMENTO),SYSDATE) as NUMBER(8,2)) SALDO_ATUALIZADO,
                                                CAST(siatublu.PK_SIATU.TO_REAL(siatublu.pk_juros_e_multa.getJuros(sysdate,TRUNC(m.data_aceite+30),siatublu.LANC.VALOR_LANCAMENTO))as NUMBER(8,2)) JUROS,
                                                0 MULTA,
                                               LS.DESCRICAO || '/'||LSM.DESCRICAO MOTIVO_SITUACAO, LANC.ID_LANCAMENTO_SITUACAO,     
                                                V.CHAVE_UNICA,           
                                                V.SINTESE,
                                                (SELECT SUM(A.VLR_AUTENTICADO)
                                                  FROM siatublu.GUIA_LANCAMENTO GL
                                                 INNER JOIN siatublu.DOC_ARRECADACAO DA
                                                    ON DA.ID_GUIA = GL.ID_GUIA
                                                 INNER JOIN siatublu.ARRECADACAO A
                                                    ON A.NUMERO_CONTROLE = DA.NUMERO_CONTROLE
                                                 WHERE GL.ID_LANCAMENTO = LANC.ID_LANCAMENTO) VLR_PAGO,
                                               (SELECT MAX(A.DATA_PAGAMENTO)
                                                  FROM siatublu.GUIA_LANCAMENTO GL
                                                 INNER JOIN siatublu.DOC_ARRECADACAO DA
                                                    ON DA.ID_GUIA = GL.ID_GUIA
                                                 INNER JOIN siatublu.ARRECADACAO A
                                                    ON A.NUMERO_CONTROLE = DA.NUMERO_CONTROLE
                                                 WHERE GL.ID_LANCAMENTO = LANC.ID_LANCAMENTO) DATA_PGTO
                                          FROM siatublu.LANCAMENTO LANC
                                          LEFT JOIN siatublu.PROCESSO PROC
                                            ON PROC.ID_PROCESSO = LANC.ID_PROCESSO
                                          LEFT JOIN ERP.ERP$_PROTOCOLO_CONSULTA_V V
                                            on PROC.CHAVE_ERP_PROTOCOLO = V.chave_unica
                                         INNER JOIN siatublu.LANCAMENTO_SITUACAO LS
                                            ON LS.ID_LANCAMENTO_SITUACAO = LANC.ID_LANCAMENTO_SITUACAO
                                         INNER JOIN siatublu.LANCAMENTO_SITUACAO_MOTIVO LSM
                                            ON LSM.ID_LANCAMENTO_SITUACAO_MOTIVO =
                                               LANC.ID_LANCAMENTO_SITUACAO_MOTIVO
                                         INNER JOIN siatublu.PESSOA PESS
                                            ON PESS.ID_PESSOA = LANC.ID_PESSOA
                                         INNER JOIN siatublu.MULTA M
                                            ON M.ID_MULTA = LANC.ID_MULTA
                                         WHERE LANC.ID_TRIBUTO = 170 AND 
                                               LANC.ID_LANCAMENTO_SITUACAO_MOTIVO = 1 ");

            if (string.IsNullOrWhiteSpace(cpfcnpj))
            {
                throw new ArgumentNullException("O parâmetro 'cpfcnpj' não pode ser nulo!");
            }
            if (string.IsNullOrEmpty(numeroMulta))
            {
                throw new ArgumentNullException("O parâmetro 'numeroMulta' não pode ser nulo!");
            }

            sql.AppendLine(" AND PESS.CPF_CNPJ = '" + cpfcnpj.Trim() + "'");
            sql.AppendLine(" AND M.NUMERO_MULTA = " + numeroMulta.Trim());
            sql.AppendLine(" ORDER BY LANC.ID_LANCAMENTO DESC) T) TT");

            var list = ExecutaSqlQueryAsHashtable(sql.ToString());
            if (list != null && list.Count > 0)
            {
                pSaldoAtualizado = Convert.ToDouble(list[0]["SALDO_ATUALIZADO"].ToString());
                pJuros = Convert.ToDouble(list[0]["JUROS"].ToString());
                pMulta = Convert.ToDouble(list[0]["MULTA"].ToString());
                pDesconto = Convert.ToDouble(list[0]["DESCONTO"].ToString());
                pIdLancamento = Convert.ToInt32(list[0]["ID_LANCAMENTO"].ToString());
                return true;
            }
            else
            {
                pSaldoAtualizado = 0;
                pJuros = 0;
                pMulta = 0;
                pDesconto = 0;
                pIdLancamento = 0;
                return false;
            }
        }

        public LancamentoCDL GetLancamentoProcon(string numeroMulta, string cpfcnpj)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(@"SELECT LANC.*
                             FROM siatublu.VI_LANCAMENTO LANC
                             LEFT JOIN siatublu.PROCESSO PROC ON PROC.ID_PROCESSO=LANC.ID_PROCESSO
                             LEFT JOIN ERP.ERP$_PROTOCOLO_CONSULTA_V V on PROC.CHAVE_ERP_PROTOCOLO = V.chave_unica
                             INNER JOIN siatublu.LANCAMENTO_SITUACAO LS ON LS.ID_LANCAMENTO_SITUACAO = LANC.ID_LANCAMENTO_SITUACAO
                             INNER JOIN siatublu.LANCAMENTO_SITUACAO_MOTIVO LSM ON LSM.ID_LANCAMENTO_SITUACAO_MOTIVO = 
                                LANC.ID_LANCAMENTO_SITUACAO_MOTIVO
                             INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA = LANC.ID_PESSOA
                             INNER JOIN SIATUBLU.MULTA M ON M.ID_MULTA = LANC.ID_MULTA
                             WHERE LANC.ID_TRIBUTO = 170 
                             AND LANC.ID_LANCAMENTO_SITUACAO_MOTIVO = 1 ");

            if (string.IsNullOrWhiteSpace(cpfcnpj))
            {
                throw new ArgumentNullException("O parâmetro 'cpfcnpj' não pode ser nulo!");
            }
            if (string.IsNullOrEmpty(numeroMulta))
            {
                throw new ArgumentNullException("O parâmetro 'numeroMulta' não pode ser nulo!");
            }
            sql.AppendLine(" AND PESS.CPF_CNPJ = '" + cpfcnpj + "'");
            sql.AppendLine(" AND M.NUMERO_MULTA = " + numeroMulta);
            sql.AppendLine(" ORDER BY LANC.ID_LANCAMENTO DESC");

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista != null && lista.Count > 0)
            {
                return lista[0];
            }
            return null;
        }

        public IList<LancamentoCDL> GetLancamentoIdImovelLista(int idImovel)
        {
            string sql = @"select * from SIATUBLU.VI_LANCAMENTO l 
                              where l.ID_ITBI =" + idImovel.ToString();
            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;
        }

        public int RetornaQtdParPorLancamento(int idLancamento)
        {
            string sql = " SELECT COUNT(p.id_parcela) AS QTDPARCELAS " +
                         "   FROM siatublu.LANCAMENTO       L, " +
                         "        siatublu.CARNE_LANCAMENTO CL, " +
                         "        siatublu.CARNE            C, " +
                         "        siatublu.PARCELA          P " +
                         "  WHERE L.ID_LANCAMENTO = CL.ID_LANCAMENTO " +
                         "    AND CL.ID_CARNE = C.ID_CARNE " +
                         "    AND C.ID_CARNE = P.ID_CARNE " +
                         "    AND L.ID_LANCAMENTO = " + idLancamento;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("QTDPARCELAS", NHibernateUtil.Int32);

            return (int)query.UniqueResult();
        }


        public int RetornaExeParcela(int idLancamento)
        {
            string sql = @" SELECT MAX(EXTRACT(YEAR FROM p.data_vencimento)) as exercicio
                            FROM siatublu.LANCAMENTO       L,
                                 siatublu.CARNE_LANCAMENTO CL,
                                 siatublu.CARNE            C,
                                 siatublu.PARCELA          P
                           WHERE L.ID_LANCAMENTO = CL.ID_LANCAMENTO
                             AND CL.ID_CARNE = C.ID_CARNE
                             AND C.ID_CARNE = P.ID_CARNE
                             AND L.ID_LANCAMENTO = " + idLancamento;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("exercicio", NHibernateUtil.Int32);

            return (int)query.UniqueResult();
        }

        public String RetornaDataVenPrimeiraParcela(int idLancamento)
        {
            string sql = @" SELECT to_char(p.data_vencimento) as DATAVENCIMENTO 
                          FROM siatublu.LANCAMENTO       L, 
                               siatublu.CARNE_LANCAMENTO CL, 
                               siatublu.CARNE            C, 
                               siatublu.PARCELA          P 
                          WHERE L.ID_LANCAMENTO = CL.ID_LANCAMENTO 
                           AND CL.ID_CARNE = C.ID_CARNE 
                           AND C.ID_CARNE = P.ID_CARNE 
                           AND L.ID_LANCAMENTO = " + idLancamento +
                           " and p.nro_parcela = 1 ";

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("DATAVENCIMENTO", NHibernateUtil.String);

            return (String)query.UniqueResult();
        }

        public LancamentoCDL GetLancamentoITBI(int idItbi)
        {
            string sql = @"SELECT L.*                         
                           FROM SIATUBLU.VI_LANCAMENTO L
                             INNER JOIN SIATUBLU.ITBI I ON I.ID_ITBI = L.ID_ITBI AND L.ID_LANCAMENTO_SITUACAO = 1
                           WHERE L.ID_ITBI=" + idItbi.ToString() +
                          " and l.ID_LANCAMENTO_SITUACAO = 1";
            IQuery query = this.CurrentSession.
                 CreateSQLQuery(sql.ToString()).
                 AddEntity(typeof(LancamentoCDL));
            return query.UniqueResult<LancamentoCDL>();
        }
        public IList<LancamentoCDL> RetornaLancamentosProcon(int idPessoa)
        {
            string sql = @"SELECT L.*
                           FROM SIATUBLU.VI_LANCAMENTO L
                           WHERE L.ID_TRIBUTO = 170
                               AND L.ID_PESSOA = " + idPessoa.ToString() +
                           @" AND L.ID_LANCAMENTO_SITUACAO = 1";

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public IList<LancamentoCDL> RetornaLancProcessoISS(int pCmc)
        {
            string sql = @"  SELECT L.*
                              FROM SIATUBLU.VI_LANCAMENTO L
                             WHERE L.ID_TRIBUTO IN (4)
                               AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                               AND L.ID_PESSOA = (select pess.id_pessoa
                                                    from siatublu.pessoa pess
                                                   where pess.cmc = " + pCmc.ToString() + ")";


            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        /// <summary>
        /// Retona os lanlamentos da pessoa e de todos os processos em que ela tem permissão
        /// </summary>
        /// <param name="idPessoa"> Pessoa Logada</param>
        /// <returns></returns>
        public IList<LancamentoCDL> RetornaLancProcessoFAEMA(int idPessoa)
        {
            string sql = @"SELECT L.*
                           FROM SIATUBLU.VI_LANCAMENTO L
                           WHERE L.ID_TRIBUTO IN (172, 170, 386)
                               AND L.ID_PESSOA = " + idPessoa.ToString() +
                           @" AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                            UNION ALL
                            SELECT L.*
                              FROM SIATUBLU.VI_LANCAMENTO L
                             INNER JOIN FEESC.GN_LANCAMENTO_PROCESSO GLP
                                ON GLP.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN FEESC.GN_PERMISSAO_VISUALIZACAO_PROC GPV
                                ON GPV.ID_GN_PROCESSO = GLP.ID_GN_PROCESSO
                               AND GPV.ID_PESSOA = " + idPessoa.ToString() +
                            @" WHERE L.ID_TRIBUTO IN (172, 170, 386)
                               AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1";

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public LancamentoCDL RetornaLancamentoPorProcesso(int idProcesso)
        {
            string sql = "select * from siatublu.vi_lancamento where id_processo = " + idProcesso;

            return ExecutaSqlQueryUniqueResultEntity(sql);
        }

        public IList<LancamentoCDL> GetLancamentosMultaFAEMAMultaDA(int idPessoa)
        {
            string sql = String.Format(@"SELECT L.* 
                                         FROM SIATUBLU.VI_LANCAMENTO L 
                                         WHERE L.ID_TRIBUTO IN (168,169) 
                                         AND L.ID_LANCAMENTO_SITUACAO = 1
                                         AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                                         AND L.ID_PESSOA= " + idPessoa.ToString());

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public IList<LancamentoCDL> GetLancamentosISSPessoaExercicio(int idPessoa, int exercicio)
        {
            //if (DateTime.Now.Date.Month <= 04)
            //{
            //verifica de pessoa esta em DA
            string sqlDa = String.Format(@"select l.*
                                                   from siatublu.vi_lancamento l
                                                   WHERE L.ID_TRIBUTO in (3,4)                                           
                                                         AND L.ID_LANCAMENTO_SITUACAO = 1
                                                         AND L.ID_PESSOA = " + idPessoa.ToString() +
                                                 @" AND L.EXERCICIO = " + exercicio.ToString() + @"
                                                        AND NVL(L.ID_ORIGEM_LANCAMENTO,1) = 1
                                                   UNION 
                                                   select l.*
                                                   from siatublu.vi_lancamento l
                                                   WHERE L.ID_TRIBUTO in (3,4)                                       
                                                         AND L.ID_LANCAMENTO_SITUACAO = 2
                                                         AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 2
                                                         AND L.ID_PESSOA =  " + idPessoa.ToString() +
                                                 @" AND L.EXERCICIO = " + exercicio.ToString() + @"
                                                        AND NVL(L.ID_ORIGEM_LANCAMENTO,1) = 1
                                                         ORDER BY 3 DESC ");

            IQuery query = this.CurrentSession.CreateSQLQuery(sqlDa.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();

            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public IList<LancamentoCDL> GetLancamentosISSDAPessoa(int idPessoa)
        {
            //if (DateTime.Now.Date.Month <= 04)
            //{
            //verifica de pessoa esta em DA
            if (GetLancamentosISSDAExercicioAnterior(idPessoa) != null)
            {
                string sqlDa = String.Format(@"select l.*
                                                   from siatublu.vi_lancamento l
                                                   WHERE L.ID_TRIBUTO = 4                                           
                                                         AND L.ID_LANCAMENTO_SITUACAO = 1
                                                         AND L.ID_PESSOA = " + idPessoa.ToString() +
                                                     @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 1)
                                                   UNION 
                                                   select l.*
                                                   from siatublu.vi_lancamento l
                                                   WHERE L.ID_TRIBUTO = 4                                           
                                                         AND L.ID_LANCAMENTO_SITUACAO = 2
                                                         AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 2
                                                         AND L.ID_PESSOA =  " + idPessoa.ToString() +
                                                     @"  AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 1)
                                                         ORDER BY 3 DESC ");

                IQuery query = this.CurrentSession.CreateSQLQuery(sqlDa.ToString()).AddEntity(typeof(LancamentoCDL));

                IList<LancamentoCDL> lista = query.List<LancamentoCDL>();

                if (lista.Count > 0)
                    return lista;
                else return null;
            }
            else return null;
            //}
            //else return null;

        }
        public DateTime GetPeriodoAlvaraRenovacao()
        {
            string sql = String.Format(@"select
                                        WELE.DT_FIM
                                        from FEESC.SW_RENOVA_ALVARA_PERIODO WELE
                                        order by WELE.EXERCICIO DESC");

            IList<DateTime> lista = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql).List<DateTime>();

            return lista[0];
        }
        public IList<LancamentoCDL> GetLancamentosISSPessoa(int idPessoa)
        {
            IList<LancamentoCDL> lista = new List<LancamentoCDL>();
            /*CARREGA SEMPRE OS LANÇAMENTOS DO EXERCICIO EM ABERTO */
            string sql = String.Format(@"select l.*
                                         from siatublu.vi_lancamento l
                                         WHERE L.ID_TRIBUTO = 3
                                           AND L.ID_ORIGEM_LANCAMENTO = 1
                                           AND L.ID_LANCAMENTO_SITUACAO = 1                                           
                                           AND L.ID_PESSOA = " + idPessoa.ToString() +
                                           @" 
                                           AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 3)
                                         UNION 
                                         select l.*
                                          from siatublu.vi_lancamento l
                                         WHERE L.ID_TRIBUTO = 3
                                           AND L.ID_ORIGEM_LANCAMENTO = 1
                                           AND L.ID_LANCAMENTO_SITUACAO = 2
                                           AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 2
                                           AND L.ID_PESSOA =  " + idPessoa.ToString() +
                                           @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 3)
                                            ORDER BY 3 DESC ");

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));
            IList<LancamentoCDL> lista1 = query.List<LancamentoCDL>();
            if (lista1.Count > 0)
                return lista1;
            else
                return null;

            //lista.Add(lista1[0]);
            //verifica se no exercicio anterior esta em DA e pago
            /*IList<LancamentoCDL> listaAux = GetLancamentosISSDAPessoa(idPessoa);
            if (listaAux != null)
                lista.Add(listaAux[0]);
            else if (lista1.Count > 1)
                lista.Add(lista1[1]);*/

            //if (lista.Count > 0)
            //    return lista;
            //else return null;

        }

        public IList<LancamentoCDL> GetLancamentosISSDAExercicioAnterior(int idPessoa)
        {
            string sql = String.Format(@"select l.*
                                         from siatublu.vi_lancamento l
                                         WHERE L.ID_TRIBUTO = 3
                                           AND L.ID_ORIGEM_LANCAMENTO = 1
                                           AND L.ID_LANCAMENTO_SITUACAO = 2
                                           AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 11
                                           AND L.ID_PESSOA = " + idPessoa.ToString() +
                                           @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 1)
                                         ORDER BY 3 DESC");


            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;
        }

        public void CancelaLancamentoSIATU(int idProcesso,
                                   DateTime dataParecer,
                                   string Observacao,
                                   int situacaoMotivLanc,
                                   ITransaction trans)
        {
            var lancamentos = RetornaLancamentosPorProcesso(idProcesso);
            foreach (var lanc in lancamentos)
            {
                CancelaLancamentoSIATU(DateTime.Now,
                    null, null,
                    Observacao,
                    lanc.Id,
                    2, situacaoMotivLanc,//INATIVO/ISENÇÃO VISA
                    idProcesso,
                    int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                    trans);
            }
        }

        public void CancelaLancamentoSIATU(int idProcesso,
                           DateTime dataParecer,
                           string Observacao,
                           int situacaoMotivLanc,
                           int? idUsuarioLogado,
                           ITransaction trans)
        {
            var lancamentos = RetornaLancamentosPorProcesso(idProcesso);
            foreach (var lanc in lancamentos)
            {
                CancelaLancamentoSIATU(DateTime.Now,
                    null, null,
                    Observacao,
                    lanc.Id,
                    2, situacaoMotivLanc,//INATIVO/ISENÇÃO VISA
                    idProcesso,
                    idUsuarioLogado,
                    trans);
            }
        }

        public void CancelaLancamentoMeiSIATU(int idProcesso,
                          DateTime dataParecer,
                          string Observacao,
                          int situacaoMotivLanc,
                          int? idUsuarioLogado,
                          ITransaction trans)
        {
            var lancamentos = RetornaLancamentosPorProcesso(idProcesso);
            foreach (var lanc in lancamentos.Where(x => x.Exercicio >= 2016))
            {
                CancelaLancamentoSIATU(DateTime.Now,
                    null, null,
                    Observacao,
                    lanc.Id,
                    2, situacaoMotivLanc,//INATIVO/ISENÇÃO VISA
                    idProcesso,
                    idUsuarioLogado,
                    trans);
            }
        }

        public void CancelaLancamentoSIATU(int idAlvaraSanitario,
                                           int idLicencaTransporte,
                                           int idAutorizacaoVacinacao,
                                           DateTime dataParecer,
                                           string Observacao)
        {
            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
            ITransaction transc = CurrentSession.BeginTransaction();
            try
            {
                if (idAlvaraSanitario > 0)
                {
                    AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlvaraSanitario);
                    IList<AlvaraSanitarioLancamentoCDL> lancAlvara = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosAlvara(alvara);
                    if (lancAlvara.Count > 0)
                    {
                        Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                        foreach (AlvaraSanitarioLancamentoCDL lanc in lancAlvara)
                        {
                            CancelaLancamentoSIATU(DateTime.Now,
                                null, null,
                                Observacao,
                                lanc.Lancamento.Id,
                                2, 161,//INATIVO/ISENÇÃO VISA
                                alvara.Processo.Id,
                                int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                                transc);
                        }
                    }
                }
                else
                    if (idLicencaTransporte > 0)
                    {
                        LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLicencaTransporte);
                        IList<AlvaraSanitarioLancamentoCDL> lancLicenca = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosLicenca(licenca);
                        if (lancLicenca.Count > 0)
                        {
                            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                            foreach (AlvaraSanitarioLancamentoCDL lanc in lancLicenca)
                            {
                                CancelaLancamentoSIATU(DateTime.Now,
                                null, null,
                                Observacao,
                                lanc.Lancamento.Id,
                                2, 161,//INATIVO/ISENÇÃO VISA
                                licenca.Processo.Id,
                                int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                                transc);
                            }
                        }
                    }
                    else
                        if (idAutorizacaoVacinacao > 0)
                        {
                            VsAutorizacaoVacinacaoCDL autorizacao = Singleton<VsAutorizacaoVacinacaoBLL>.Instance.SelectByKey(idAutorizacaoVacinacao);
                            LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.RetornaLancamentoPorProcesso(autorizacao.Processo.Id);
                            if (lanc != null)
                            {
                                Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                                CancelaLancamentoSIATU(DateTime.Now,
                                null, null,
                                Observacao,
                                lanc.Id,
                                2, 161,//INATIVO/ISENÇÃO VISA
                                autorizacao.Processo.Id,
                                int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                                transc);
                            }
                        }
                        else
                            throw new Exception("Nenhum Alvará ou Licença de transporete selecionada.");
                transc.Commit();
            }
            catch (Exception e)
            {
                transc.Rollback();
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public bool CancelaLancamentoSIATU(DateTime pDataOcorrencia,
                                           DateTime? pDataInicio,
                                           DateTime? PDataFim,
                                           string pObservacao,
                                           int pIdLancamento,
                                           int pIdLancSituacao,
                                           int pIdLancSituacaoMotivo,
                                           int pIdProcesso,
                                           int? pidUsuario,
                                           ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.CancelaLancamentoSIATU";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "pDataOcorrencia";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataOcorrencia;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pDataInicio";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            if (pDataInicio != null)
                param.Value = pDataInicio;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataFim";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            if (PDataFim != null)
                param.Value = PDataFim;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pObservacao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = pObservacao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancSituacao";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancSituacao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancSituacaoMotivo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancSituacaoMotivo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdProcesso";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdProcesso;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pidUsuario";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (pidUsuario.HasValue)
                param.Value = pidUsuario;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            IDbDataParameter paramErro = command.CreateParameter();
            paramErro.ParameterName = "pError";
            paramErro.DbType = DbType.String;
            paramErro.Size = 1000;
            paramErro.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramErro);

            command.ExecuteNonQuery();

            if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                throw new Exception(paramErro.Value.ToString());
            return true;
        }

        public void GeraLancamentoAlvara(int exercicio, DateTime dataVencimento, DateTime dataLancamento, int idPessoa, ITransaction trans)
        {
            var command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();

            if (trans != null)
                trans.Enlist(command);

            command.CommandText = "SIATUBLU.PK_ISS_TLL.LANCAMENTO_MOBILIARIO_PORTAL";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "PDATAVENCPRIM";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dataVencimento.ToString("dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDATALANCAMENTO";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dataLancamento.ToString("dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PEXERCICIO";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIDPESSOA";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }

        public int GeraLancamentoSiatu(DateTime dataEmissao, int exercicio, double valorLancamento,
                 int idPessoa, int idProcesso, int idTributo, ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.gera_lancamento_visa";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_data_emissao";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = dataEmissao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_exercicio";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor_lancamento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valorLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_pessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_processo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (idProcesso > 0)
            {
                param.Value = idProcesso;
            }
            else
            {
                param.Value = DBNull.Value;
            }
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_tributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTributo;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "r_id_lancamento";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            param = command.CreateParameter();
            param.ParameterName = "v_id_multa";
            param.DbType = DbType.Int32;
            param.Value = DBNull.Value;
            param.Direction = ParameterDirection.Input;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }

        /// <summary>
        /// Override do método de geração de lançamento, adicionado o parâmetro idMulta
        /// Autor: Diego Paulin
        /// </summary>
        /// <param name="dataEmissao"></param>
        /// <param name="exercicio"></param>
        /// <param name="valorLancamento"></param>
        /// <param name="idPessoa"></param>
        /// <param name="idProcesso"></param>
        /// <param name="idTributo"></param>
        /// <param name="idMulta"></param>
        /// <param name="transc"></param>
        /// <returns></returns>
        public int GeraLancamentoSiatu(DateTime dataEmissao, int exercicio, double valorLancamento,
                 int idPessoa, int idProcesso, int idTributo, int idMulta, ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.gera_lancamento_visa";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_data_emissao";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = dataEmissao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_exercicio";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor_lancamento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valorLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_pessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_processo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idProcesso;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_tributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTributo;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "r_id_lancamento";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            param = command.CreateParameter();
            param.ParameterName = "v_id_multa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idMulta;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }
        /// <summary>
        /// Override do método de geração de lançamento, adicionado o parâmetro idTribTxDiversa
        /// Autor: Diego Paulin
        /// </summary>
        /// <param name="dataEmissao"></param>
        /// <param name="exercicio"></param>
        /// <param name="valorLancamento"></param>
        /// <param name="idPessoa"></param>
        /// <param name="idProcesso"></param>
        /// <param name="idTributo"></param>
        /// <param name="idMulta"></param>
        /// <param name="idTribTxDiversa"></param>
        /// <param name="transc"></param>
        /// <returns></returns>
        public int GeraLancamentoSiatu(DateTime dataEmissao, int exercicio, double valorLancamento,
                 int idPessoa, int idProcesso, int idTributo, int idMulta, int idTribTxDiversa, ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.gera_lancamento";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_data_emissao";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = dataEmissao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_exercicio";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor_lancamento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valorLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_pessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_processo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idProcesso;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_tributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTributo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_trib_tx_diversa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTribTxDiversa;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "r_id_lancamento";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            param = command.CreateParameter();
            param.ParameterName = "v_id_multa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (idMulta == 0)
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }

        public void GeraLancamentoComponenteVisa(int lancamento, double valor, double percentual,
                    string descricao, int idReceita, ITransaction transc)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();

            if (transc != null)
                transc.Enlist(command);

            command.CommandText = "pk_feesc.gera_lancto_componente_visa";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_id_lancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = lancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valor;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_percentual";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = percentual;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_descricao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            if (descricao.Length > 100)
                descricao = descricao.Substring(0, 99);
            param.Value = descricao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_receita_conta";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idReceita;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }


        public IList<LancamentoCDL> GetLancamentoImovel(int idImovel)
        {

            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());
            LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO

            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Imovel", imovel));
            criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
            criteria.AddOrder(Order.Desc("DataEmissao"));
            IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;

        }

        public LancamentoCDL GetLancamentoPorImovel(int idImovel)
        {

            string sql = @"select i.id_itbi
                              from siatublu.lancamento l, siatublu.itbi i
                             where l.id_itbi = i.id_itbi
                               and l.id_lancamento = " + idImovel;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(LancamentoCDL));

            LancamentoCDL lista = query.UniqueResult<LancamentoCDL>();

            return lista;

        }

        public IList<LancamentoCDL> GetLancamentoPessoaVisa(int idPessoa)
        {
            ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
            LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO
            //TRIBUTO VIGILANCIA SANITARIA
            TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(89);
            TributoCDL tributo1 = Singleton<TributoBLL>.Instance.SelectByKey(21);
            TributoCDL tributo2 = Singleton<TributoBLL>.Instance.SelectByKey(247);
            //TributoCDL tributo3 = Singleton<TributoBLL>.Instance.SelectByKey(172);
            List<TributoCDL> trib = new List<TributoCDL>();
            trib.Add(tributo);
            trib.Add(tributo1);
            trib.Add(tributo2);
            //trib.Add(tributo3);
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Pessoa", pessoa));
            criteria.Add(Expression.In("Tributo", trib));
            criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
            criteria.AddOrder(Order.Desc("Id"));

            IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;

        }

        public IList<LancamentoCDL> GetLancamentoPessoaFaema(int idPessoa)
        {
            ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
            LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO
            //TRIBUTO FAEMA
            TributoCDL tributo1 = Singleton<TributoBLL>.Instance.SelectByKey(21);
            TributoCDL tributo3 = Singleton<TributoBLL>.Instance.SelectByKey(172);
            List<TributoCDL> trib = new List<TributoCDL>();
            trib.Add(tributo3);
            trib.Add(tributo1);
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Pessoa", pessoa));
            criteria.Add(Expression.In("Tributo", trib));
            criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
            criteria.AddOrder(Order.Desc("Id"));

            IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;

        }


        public IList<LancamentoCDL> GetLancamentoPessoa(int idPessoa, int idTributo)
        {
            try
            {
                ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
                LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO            
                TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(idTributo);
                ICriteria criteria = this.CreateCriteria();
                criteria.Add(Expression.Eq("Pessoa", pessoa));
                criteria.Add(Expression.Eq("Tributo", tributo));
                criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
                criteria.AddOrder(Order.Desc("Id"));
                Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
                if (list.Count > 0)
                    return list;
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }

        }


        public int GeraCarneLancamentoProdam(int idLancamento,
                                             DateTime dataVecimento,
                                             DateTime dataEmissao,
                                             String Observacao,
                                             double valor)
        {

            {

                ITransaction transacao = this.CurrentSession.BeginTransaction();
                try
                {
                    //Geração carne do lançamento

                    Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(idLancamento.ToString(),
                               dataVecimento.Date, dataEmissao, Observacao, 0, 100, Convert.ToDouble(valor), 0, 0, 0, 0,
                               Convert.ToDouble(valor), 0, idLancamento, transacao);

                    transacao.Commit();
                    return 1; //OK
                }
                catch (Exception ex)
                {
                    transacao.Rollback();
                    return 0; //Erro
                    throw new Exception(ex.Message, ex.InnerException);
                }
            }
        }


        public int GeraGuiaDoLancamento(int idLancamento,
                                          DateTime dataVecimento,
                                          DateTime dataEmissao,
                                          String Observacao,
                                          double valor)
        {

            {

                ITransaction transacao = this.CurrentSession.BeginTransaction();
                try
                {
                    //Geração 
                    Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaAndGuiaLancamento(idLancamento.ToString(),
                              dataVecimento.Date, dataEmissao, Observacao, 0, 100, Convert.ToDouble(valor), 0, 0, 0, 0,
                              Convert.ToDouble(valor), 0, idLancamento, transacao);

                    transacao.Commit();
                    return 1; //OK
                }
                catch (Exception ex)
                {
                    transacao.Rollback();
                    return 0; //Erro
                    throw new Exception(ex.Message, ex.InnerException);
                }
            }
        }



        //Busca lancamento a partir do concurso público

        public LancamentoCDL RetornaLancamentoPorConPub(int idConcursoPublico)
        {
            string sql = @" SELECT lanc.* " +
                          "  FROM siatublu.VI_LANCAMENTO lanc " +
                          " WHERE lanc.ID_CONCURSO_PUBLICO = " + idConcursoPublico;
            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(LancamentoCDL));
            return query.UniqueResult<LancamentoCDL>();
        }


        public void GeraParclancRefis(int fidLancamento,
                               int fidTributo,
                               int fidDaParcelamento,
                               double fvjuros,
                               double fvmulta,
                               double fvalorSimples,
                               double fvtotal,
                               double fAbatimento,
                            ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_GeraParclancRefis";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "fidLancamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidLancamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidTributo;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidDaParcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidDaParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvjuros";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvjuros;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvmulta";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvmulta;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvalorSimples";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvalorSimples;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvtotal";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvtotal;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fAbatimento";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fAbatimento;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }


        public int GeraRefisParcelamento(int fqtdParcela,
                            double fvalorTotal,
                            DateTime fdataVenc,
                            DateTime fdataparcelamento,
                            int fidPessoa,
                            int fidTributo,
                            int fidUsuario,
                            string fNomeUsuario,
                            double fdescontoJuros,
                            double fdescontoMulta,
                            double fVlrAbatimento,
                            int idCobranca,
                            ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_GeraParcelamentoRefis";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "fqtdParcela";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fqtdParcela;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvalorTotal";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvalorTotal;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdataVenc";
                param.DbType = DbType.DateTime;
                param.Direction = ParameterDirection.Input;
                param.Value = fdataVenc;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdataParcelamento";
                param.DbType = DbType.DateTime;
                param.Direction = ParameterDirection.Input;
                param.Value = fdataparcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidPessoa";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidPessoa;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidTributo;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidUsuario";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                if (fidUsuario == 0)
                    param.Value = DBNull.Value;
                else
                    param.Value = fidUsuario;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdescontoJuros";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fdescontoJuros;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdescontoMulta";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fdescontoMulta;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fAbatimento";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fVlrAbatimento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fNomeUsuario";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (fNomeUsuario == null)
                    param.Value = DBNull.Value;
                else
                    param.Value = fNomeUsuario;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidCobranca";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idCobranca;
                command.Parameters.Add(param);

                IDbDataParameter paramRet = command.CreateParameter();
                paramRet.ParameterName = "fidDaParcelamento";
                paramRet.DbType = DbType.Int32;
                paramRet.Direction = ParameterDirection.Output;
                command.Parameters.Add(paramRet);

                command.ExecuteNonQuery();

                return int.Parse(paramRet.Value.ToString());
            }
            catch (Exception e)
            {
                return 0;
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public void AtualizaPercentualParcRefis(int idDaParcelamento, int idTributo, ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_AtualizaPercentualParcRefis";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "idDaParcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idDaParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "idTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idTributo;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public void AtualizaParcelaComSelic(int idDaParcelamento, int idTributo)
        {
            ITransaction transc = this.CurrentSession.BeginTransaction();
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_atualiza_parcela_com_selic";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pIdDaParcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idDaParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pIdTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idTributo;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();
                transc.Commit();
            }
            catch (Exception ex)
            {
                transc.Rollback();
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public void ClassContabilProgem(int idLancamento, int IdReceitaConta, double pValor, ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_class_contabil.pr_ControleClassContabilProgem";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pidlancamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idLancamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pidReceitaConta";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = IdReceitaConta;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pValor";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = pValor;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public int LiberaCampoAbatimento(int idUsuario)
        {
            IQuery query = ConnectionFactory.Instance().Session.GetCurrentSession().
           CreateSQLQuery("SELECT siatublu.pk_lanc_saldo.LiberaAbatimentoRenovar(?) as ok from dual")
          .AddScalar("ok", NHibernateUtil.Int32)
          .SetInt32(0, idUsuario);
            object res = query.UniqueResult();
            if (res != null)
            {
                return (int)res;
            }
            else
            {
                return 0;
            }
        }

        public string SqlRetornaCadastrosDividasDA(int idTributo, int idPessoa)
        {
            var sql = @"
                select distinct 
                       i.numero_cadastro,
                       i.id_imovel 
                  from siatublu.lancamento l,
                       siatublu.lancamento_situacao ls,
                       siatublu.lancamento_situacao_motivo lsm,
                       siatublu.PESSOA P,
                       siatublu.imovel i,
                       siatublu.pessoa pi,
                       siatublu.multa m,
                       siatublu.LANC_CONTRIBUICAO_MELHORIA lcm,
                       table(siatublu.pk_lanc_saldo.fc_retorna_valores_da(l.id_lancamento,
                                                                           l.id_tributo,
                                                                           trunc(sysdate))) t
                 where l.id_lancamento_situacao = ls.id_lancamento_situacao
                   and l.id_lancamento_situacao_motivo = lsm.id_lancamento_situacao_motivo
                   and l.id_tributo = " + idTributo + @"
                   and l.id_pessoa = p.id_pessoa(+)
                   and l.id_imovel = i.id_imovel(+)
                   and i.id_pessoa_propriet_direito = pi.id_pessoa(+)
                   and p.id_pessoa = m.id_multa(+)
                   and LCM.ID_LANC_CONTRIBUICAO_MELHORIA(+) = L.ID_LANC_CONTRIBUICAO_MELHORIA
                   and ((p.id_pessoa = " + idPessoa + @") or (pi.id_pessoa = " + idPessoa + @"))
                   and l.ID_LANCAMENTO_SITUACAO = 1
                   and l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                   and (((l.ID_LANCAMENTO_SITUACAO = 1) AND
                       (l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1)) or
                       (l.id_lancamento in
                       (select distinct l.id_lancamento
                            from siatublu.lancamento l, siatublu.da_parc_lanc dl, siatublu.da_parcelamento p
                           where l.id_lancamento = dl.id_lancamento
                             and dl.id_da_parcelamento = p.id_da_parcelamento
                             and (p.id_tipo_parcelamento = 1)
                             and p.data_geracao < TO_DATE('28/03/2002', 'DD/MM/YYYY'))))
                   AND (NOT EXISTS
                        (SELECT 0
                           FROM siatublu.DA_PARCELAMENTO P, siatublu.DA_PARC_LANC DP
                          WHERE P.ID_DA_PARCELAMENTO = DP.ID_DA_PARCELAMENTO
                            AND L.ID_LANCAMENTO = DP.ID_LANCAMENTO
                            AND P.ID_DA_PARC_SITUACAO != 4
                            AND P.ID_TIPO_PARCELAMENTO NOT IN (3, 5)
                            AND p.DATA_GERACAO > TO_DATE('28/03/2002', 'DD/MM/YYYY')))";
            return sql;
        }


        public string SqlRetornaLancamentosCadastroDividasDA(int idTributo, int idPessoa, int idImovel)
        {
            var sql = @"
                    select i.numero_cadastro,
                           (m.numero_multa || '/' || m.exercicio) nro_multa,
                           (LCM.NUMERO_EDITAL || '/' || LCM.EXERCICIO_EDITAL) nro_edital,
                           t.notificacao,
                           l.id_lancamento,
                           l.exercicio,
                           t.principal,
                           t.principal_atualizado,
                           t.juros,
                           t.multa,
                           t.correcao,
                           t.desconto,
                           t.total,
                           t.subtotal,
                           t.data_emissao,
                           ls.descricao situacao,
                           lsm.descricao motivo,
                           i.id_imovel
                      from siatublu.lancamento l,
                           siatublu.lancamento_situacao ls,
                           siatublu.lancamento_situacao_motivo lsm,
                           siatublu.PESSOA P,
                           siatublu.imovel i,
                           siatublu.pessoa pi,
                           siatublu.multa m,
                           siatublu.LANC_CONTRIBUICAO_MELHORIA lcm,
                           table(siatublu.pk_lanc_saldo.fc_retorna_valores_da(l.id_lancamento,
                                                                               l.id_tributo,
                                                                               trunc(sysdate))) t
                     where l.id_lancamento_situacao = ls.id_lancamento_situacao
                       and l.id_lancamento_situacao_motivo = lsm.id_lancamento_situacao_motivo
                       and l.id_tributo = " + idTributo + @"
                       and l.id_pessoa = p.id_pessoa(+)
                       and l.id_imovel = i.id_imovel(+)
                       and i.id_pessoa_propriet_direito = pi.id_pessoa(+)
                       and p.id_pessoa = m.id_multa(+)
                       and LCM.ID_LANC_CONTRIBUICAO_MELHORIA(+) = L.ID_LANC_CONTRIBUICAO_MELHORIA
                       and ((p.id_pessoa = " + idPessoa + @") or (pi.id_pessoa = " + idPessoa + @"))
                       and l.ID_LANCAMENTO_SITUACAO = 1
                       and l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                       and (((l.ID_LANCAMENTO_SITUACAO = 1) AND
                           (l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1)) or
                           (l.id_lancamento in
                           (select distinct l.id_lancamento
                                from siatublu.lancamento l, siatublu.da_parc_lanc dl, siatublu.da_parcelamento p
                               where l.id_lancamento = dl.id_lancamento
                                 and dl.id_da_parcelamento = p.id_da_parcelamento
                                 and (p.id_tipo_parcelamento = 1)
                                 and p.data_geracao < TO_DATE('28/03/2002', 'DD/MM/YYYY'))))
                       AND (NOT EXISTS
                            (SELECT 0
                               FROM siatublu.DA_PARCELAMENTO P, siatublu.DA_PARC_LANC DP
                              WHERE P.ID_DA_PARCELAMENTO = DP.ID_DA_PARCELAMENTO
                                AND L.ID_LANCAMENTO = DP.ID_LANCAMENTO
                                AND P.ID_DA_PARC_SITUACAO != 4
                                AND P.ID_TIPO_PARCELAMENTO NOT IN (3, 5)
                                AND p.DATA_GERACAO > TO_DATE('28/03/2002', 'DD/MM/YYYY')))";
            if (idImovel > 0)
            {
                sql += " and i.id_imovel = " + idImovel;
            }
            sql += " order by l.exercicio";
            return sql;
        }

        public string SqlRetornaParcelamentoDividasDA(int idTributo, int idPessoa)
        {
            var sql = @"select * from siatublu.VI_PARC_DA_ABERTO_PESSOA v
                      where v.id_tipo_parcelamento <> 5 and v.id_pessoa = " + idPessoa + @"
                       and v.id_tributo = " + idTributo;
            return sql;
        }

        public string SqlRetornaParcelamentoDividasIssHomologado(int idTributo, int idPessoa)
        {
            var sql = @"select * from siatublu.VI_PARC_ISS_HOMOLOG_ABERTO v
                      where v.id_tipo_parcelamento <> 5 and v.id_pessoa = " + idPessoa + @"
                       and v.id_tributo = " + idTributo;
            return sql;
        }

        public LancamentoCDL RetornaLancamentosPorItbi(int idItbi)
        {
            string sql = @"select l.* from siatublu.itbi i, siatublu.vi_lancamento l
                           where i.id_itbi = l.id_itbi
                           and l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1 
                           and  i.id_itbi =  " + idItbi;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(LancamentoCDL));

            return query.UniqueResult<LancamentoCDL>();
        }

        public SituacaoMotivoLancamento GetSituacaoMotivoLancamentoByGnProcesso(int idGnProcesso)
        {
            string sql = @"select unique (case when 
                            l.id_lancamento_situacao = 1 
                            and l.id_lancamento_situacao_motivo = 1 then
                                0
                            when 
                            l.id_lancamento_situacao = 2 
                            and l.id_lancamento_situacao_motivo = 2 then
                                1
                             when
                             l.id_lancamento_situacao = 2 
                             and l.id_lancamento_situacao_motivo = 4 then
                                2
                            end) situacao_pagamento
                                from gn_processo gp
                                inner join siatublu.lancamento l 
                                on l.id_processo = gp.id_processo
                                where gp.id = " + idGnProcesso;
            IQuery consulta = CurrentSession.CreateSQLQuery(sql);
            object situacao = consulta.UniqueResult();
            if (situacao == null)
            {
                return SituacaoMotivoLancamento.NaoEncontrado;
            }
            return (SituacaoMotivoLancamento)int.Parse(situacao.ToString());
        }

        public bool ExisteLancamentoSituacaoMotivoPorProcesso(int idGnProcesso, int idSituacao, int idMotivo)
        {
            string sql = string.Format(@"select count(glp.id) From gn_lancamento_processo glp
                                inner join siatublu.lancamento l
                                on l.id_lancamento = glp.id_lancamento
                                where glp.id_gn_processo = {0}
                                and l.id_lancamento_situacao = {1}
                                and l.id_lancamento_situacao_motivo = {2}", idGnProcesso, idSituacao, idMotivo);
            return Convert.ToInt32(CurrentSession.CreateSQLQuery(sql).UniqueResult()) > 0;
        }

        public bool ExisteCDAEmitidaLancamento(int idLancamento, int idDaParcelamento)
        {
            return Convert.ToInt32(ExecutaSqlQueryUniqueResult(string.Format(@"SELECT count(DPL.ID_LANCAMENTO)
                                                      FROM DA_PARC_LANC DPL
                                                      INNER JOIN LANC_DA_CDA LC ON LC.ID_LANC_DA = DPL.ID_LANCAMENTO
                                                      INNER JOIN DA_CDA D ON D.ID_DA_CDA = LC.ID_DA_CDA
                                                      WHERE D.ID_DA_CDA_SITUACAO = 1
                                                      AND DPL.ID_DA_PARCELAMENTO = {0}
                                                      AND DPL.ID_LANCAMENTO = {1}", idDaParcelamento, idLancamento))) > 0;
        }

        public bool ExisteExecucaoFiscalLancamento(int idLancamento, int idDaParcelamento)
        {
            return Convert.ToInt32(ExecutaSqlQueryUniqueResult(string.Format(@"SELECT count(DPL.ID_LANCAMENTO)
                                                      FROM siatublu.DA_PARC_LANC DPL
                                                      INNER JOIN siatublu.LANC_DA_CDA LC ON LC.ID_LANC_DA = DPL.ID_LANCAMENTO
                                                      INNER JOIN siatublu.DA_CDA D ON D.ID_DA_CDA = LC.ID_DA_CDA
                                                      INNER JOIN siatublu.EXECUCAO_CDA EC ON EC.ID_DA_CDA = D.ID_DA_CDA
                                                      INNER JOIN siatublu.EXECUCAO_FISCAL E ON E.ID_EXECUCAO_FISCAL = EC.ID_EXECUCAO_FISCAL
                                                      WHERE D.ID_DA_CDA_SITUACAO = 1
                                                      AND DPL.ID_DA_PARCELAMENTO = {0}
                                                      AND DPL.ID_LANCAMENTO = {1}", idDaParcelamento, idLancamento))) > 0;

        }

        /// <summary>
        /// Retona o primeiro lancamento para identificar o tributo e a pessoa.
        /// </summary>
        /// <param name="pidIMultaParcelamento"></param>
        /// <returns></returns>
        public LancamentoCDL GetLancamentoMultaParcelamento(int pidIMultaParcelamento)
        {
            LancamentoCDL lancamento = null;
            string sql = string.Format(@"select unique l.*
                                           from siatublu.vi_lancamento l
                                          inner join siatublu.MULTA_PARC_LANC mpl
                                             on mpl.ID_LANCAMENTO = l.ID_LANCAMENTO
                                          inner join siatublu.parcela p
                                             on p.ID_MULTA_PARCELAMENTO = mpl.ID_MULTA_PARCELAMENTO
                                          where mpl.id_multa_parcelamento = {0}", pidIMultaParcelamento);
            try
            {
                lancamento = ExecutaSqlQuery(sql)[0];
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
            return lancamento;
        }

        public IList<Hashtable> RetornarLancamentosIPTU2017(int? cmc = null, int? numeroCadastro = null, string cpfCnpj = null, int? idPessoa = null)
        {

            if (string.IsNullOrWhiteSpace(cpfCnpj) && !idPessoa.HasValue && !cmc.HasValue && !numeroCadastro.HasValue)
            {
                return new List<Hashtable>();
            }

            string where = string.Empty;
            string sqlConcat = @",PESS.CPF_CNPJ CPF_CNPJ, PESS.NOME NOME_PESSOA, PESS1.NOME NOME_PESSOA_PROP_IMOVEL, PESS1.CPF_CNPJ CPF_CNPJ_PROP_IMOVEL";
            if (idPessoa.HasValue)
            {
                where = string.Format(" PESS.ID_PESSOA = {0} or PESS1.ID_PESSOA = {0} ", idPessoa.Value);
            }
            else if (cmc.HasValue)
            {
                where = string.Format(" pess.CMC = {0} or pess1.cmc = {0} ", cmc.Value);
            }
            else if (numeroCadastro.HasValue)
            {
                where = string.Format(" i.NUMERO_CADASTRO = {0} ", numeroCadastro.Value);
                sqlConcat = @",NULL CPF_CNPJ, NULL NOME_PESSOA, NULL NOME_PESSOA_PROP_IMOVEL, NULL CPF_CNPJ_PROP_IMOVEL";
            }
            else
            {
                long cpfCnpjLong;
                if (cpfCnpj != null)
                    cpfCnpj = cpfCnpj.Replace("/", "").Replace(".", "").Replace("-", "");
                if (long.TryParse(cpfCnpj, out cpfCnpjLong))
                {
                    where = string.Format(" PESS1.CPF_CNPJ = '{0}' or PESS.CPF_CNPJ = '{0}'", cpfCnpj);
                }
                else
                {
                    return new List<Hashtable>();
                }
            }

            string sqlReturn = (string.Format(@"WITH T AS
                                             (select L.ID_LANCAMENTO,
                                                     L.ID_TRIBUTO,
                                                     T.DESCRICAO TRIBUTO,
                                                     CASE
                                                       WHEN L.ID_TRIBUTO IN (2, 4) THEN
                                                        TO_DATE('01/01/' || L.EXERCICIO)
                                                       ELSE
                                                        L.DATA_ACEITE
                                                     END DATA_ACEITE,
                                                     SIATUBLU.PK_SIATU.TO_REAL(SIATUBLU.PK_LANC_SALDO.fc_SaldoTotal(L.ID_LANCAMENTO)) SALDO,
                                                     L.ID_PESSOA,
                                                     L.ID_IMOVEL,
                                                     L.EXERCICIO,
                                                     CASE
                                                       WHEN FH.NUMERO_ORIGINAL IS NOT NULL THEN
                                                        FH.NUMERO_ORIGINAL
                                                       ELSE
                                                        FH.NUMERO_NOTIFICACAO || TO_CHAR(FH.DATA_ACEITE, 'yy')
                                                     END NOTIFICACAO,
                                                     L.ID_MULTA,
                                                     L.ID_ITBI,
                                                     L2.ID_LANC_CONTRIBUICAO_MELHORIA,
                                                     L2.ID_FISCALIZ_AUTO_INFRACAO,
                                                     L.ID_LANCAMENTO_SITUACAO,
                                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                                     (SELECT COUNT(LD.ID_LANC_DA) COUNT
                                                        FROM SIATUBLU.LANC_DA_CDA LD
                                                       INNER JOIN SIATUBLU.DA_CDA D
                                                          ON D.ID_DA_CDA = LD.ID_DA_CDA
                                                       INNER JOIN SIATUBLU.LANCAMENTO L1
                                                          ON L1.ID_LANCAMENTO = LD.ID_LANC_DA
                                                       WHERE D.ID_DA_CDA_SITUACAO = 1
                                                         AND L1.ID_LANCAMENTO_SITUACAO_MOTIVO = 3
                                                         AND L1.ID_LANCAMENTO = l.id_lancamento
                                                       GROUP BY L.ID_LANCAMENTO, D.NUMERO, L.ID_TRIBUTO
                                                      HAVING COUNT(LD.ID_LANC_DA) > 1) LANC_AJUIZADO_E_PROTESTADO,
                                                     (case
                                                       when NVL((SELECT TIPO
                                                                  FROM SIATUBLU.RENOVAR_LOG_HONOADV REN
                                                                 WHERE REN.ID_LANCAMENTO = L.ID_LANCAMENTO
                                                                   and REN.ID_RENOVAR_LOG_HONOADV =
                                                                       (select max(ID_RENOVAR_LOG_HONOADV)
                                                                          from SIATUBLU.RENOVAR_LOG_HONOADV RL
                                                                         where RL.id_lancamento = REN.ID_LANCAMENTO)),
                                                                0) = 0 then
                                                        'Sim'
                                                       else
                                                        'Não'
                                                     end) AS TIPO2
  
                                                FROM SIATUBLU.LANCAMENTO L
                                               INNER JOIN SIATUBLU.TRIBUTO T
                                                  ON T.ID_TRIBUTO = L.ID_TRIBUTO
                                                LEFT JOIN SIATUBLU.FICHA_HOMOLOGADO FH
                                                  ON FH.ID_FICHA_HOMOLOGADO = L.ID_FICHA_HOMOLOGADO
                                                LEFT JOIN SIATUBLU.LANC_DA LD
                                                  ON LD.ID_LANC_DA = L.ID_LANCAMENTO
                                                LEFT JOIN SIATUBLU.LANCAMENTO L2
                                                  ON L2.ID_LANCAMENTO = LD.ID_LANCAMENTO_ORIGEM
                                               WHERE L.ID_LANCAMENTO_SITUACAO = 1
                                                 AND T.ID_TRIBUTO IN (1))

                                            SELECT UNIQUE T.ID_LANCAMENTO,
                                                   T.DATA_ACEITE,
                                                   (CASE
                                                     WHEN LANC_AJUIZADO_E_PROTESTADO IS NULL THEN
                                                      0
                                                     ELSE
                                                      1
                                                   END) LANC_AJUIZADO_E_PROTESTADO,
                                                   T.EXERCICIO,
                                                   T.TRIBUTO,
                                                   T.ID_TRIBUTO,
                                                   LS.DESCRICAO SITUACAO,
                                                   LSM.DESCRICAO MOTIVO,
                                                   LS.ID_LANCAMENTO_SITUACAO ID_SITUACAO,
                                                   LSM.ID_LANCAMENTO_SITUACAO_MOTIVO ID_MOTIVO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      (V.PRINCIPAL + V.CORRECAO) -
                                                      (ROUND((V.PRINCIPAL /
                                                             (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) * 1) *
                                                             V.VALOR_PAGO,
                                                             2) + ROUND((V.CORRECAO / (V.PRINCIPAL + V.CORRECAO +
                                                                         V.MULTA_INFRACAO + V.JUROS) * 1) * V.VALOR_PAGO,
                                                                         2))
                                                     ELSE
                                                      T.SALDO
                                                   END SALDO,
                                                   V.PRINCIPAL_ATUALIZADO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      ROUND(V.JUROS - (V.JUROS / (V.PRINCIPAL + V.CORRECAO +
                                                            V.MULTA_INFRACAO + V.JUROS) * V.VALOR_PAGO),
                                                            2)
                                                     ELSE
                                                      V.JUROS
                                                   END JUROS,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      ROUND(V.MULTA_INFRACAO -
                                                            (V.MULTA_INFRACAO /
                                                            (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) *
                                                            V.VALOR_PAGO),
                                                            2)
                                                     ELSE
                                                      V.MULTA
                                                   END VLR_MULTA,
                                                   V.DESCONTO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      ((V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) -
                                                      V.VALOR_PAGO)
                                                     ELSE
                                                      V.SUBTOTAL
                                                   END TOTAL,
                                                   T.ID_PESSOA,
                                                   T.ID_IMOVEL,
                                                   T.ID_MULTA,
                                                   T.ID_ITBI,
                                                   T.NOTIFICACAO,
                                                   (M.NUMERO_MULTA || '/' || m.exercicio) MULTA,
                                                   (LCM.NUMERO_EDITAL || '/' || LCM.Exercicio_Edital) EDITAL,
                                                   (FAI.NUMERO || '/' || FAI.exercicio) AUTO_INFRACAO,
                                                   I.NUMERO_CADASTRO,
                                                   PESS.CMC,
                                                   (case
                                                     when LSM.DESCRICAO = 'AJUIZADO' then
                                                      TIPO2
                                                     else
                                                      'Não'
                                                   end) as COBRARHONOR
       
                                                  ,
                                                   NULL CPF_CNPJ,
                                                   NULL NOME_PESSOA,
                                                   NULL NOME_PESSOA_PROP_IMOVEL,
                                                   NULL CPF_CNPJ_PROP_IMOVEL
                                              FROM T
                                              LEFT JOIN SIATUBLU.IMOVEL I
                                                ON I.ID_IMOVEL = T.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.IMOVEL_PROPRIETARIO IP
                                                ON IP.ID_IMOVEL = I.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.PESSOA PESS
                                                ON PESS.ID_PESSOA = T.ID_PESSOA
                                              LEFT JOIN SIATUBLU.PESSOA PESS1
                                                ON PESS1.ID_PESSOA = IP.ID_PESSOA
                                              LEFT JOIN SIATUBLU.MULTA M
                                                ON M.ID_MULTA = T.ID_MULTA
                                              LEFT JOIN SIATUBLU.LANC_CONTRIBUICAO_MELHORIA LCM
                                                ON LCM.ID_LANC_CONTRIBUICAO_MELHORIA = T.ID_LANC_CONTRIBUICAO_MELHORIA
                                             LEFT JOIN SIATUBLU.FISCALIZ_AUTO_INFRACAO FAI
                                                ON FAI.ID_FISCALIZ_AUTO_INFRACAO = T.ID_FISCALIZ_AUTO_INFRACAO
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO LS
                                                ON LS.ID_LANCAMENTO_SITUACAO = T.ID_LANCAMENTO_SITUACAO
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO_MOTIVO LSM
                                                ON LSM.ID_LANCAMENTO_SITUACAO_MOTIVO = T.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                             TABLE(SIATUBLU.PK_LANC_SALDO.fc_retorna_valores_da(T.ID_LANCAMENTO,
                                                                                                      T.ID_TRIBUTO,
                                                                                                      SYSDATE)) V
                        WHERE {0} AND T.ID_TRIBUTO IN (1) AND T.EXERCICIO = " + DateTime.Now.Year + " ORDER BY T.ID_IMOVEL, T.TRIBUTO", where, sqlConcat));

            return ExecutaSqlQueryAsHashtable(sqlReturn);
        }

        public IList<Hashtable> RetornarLancamentosDAPorLancamento(int idLancamento, string dataAtualizacao = null)
        {

            if (dataAtualizacao == null)
                dataAtualizacao = DateTime.Today.ToString("dd/MM/yyyy");

            string sqlReturn = @"WITH T AS
                                             (select L.ID_LANCAMENTO,
                                                     L.ID_TRIBUTO,
                                                     T.DESCRICAO TRIBUTO,
                                                     CASE
                                                       WHEN L.ID_TRIBUTO IN (2, 4) THEN
                                                        TO_DATE('01/01/' || L.EXERCICIO)
                                                       ELSE
                                                        L.DATA_ACEITE
                                                     END DATA_ACEITE,
                                                     SIATUBLU.PK_SIATU.TO_REAL(SIATUBLU.PK_LANC_SALDO.fc_SaldoTotal(L.ID_LANCAMENTO)) SALDO,
                                                     L.ID_PESSOA,
                                                     L.ID_IMOVEL,
                                                     L.EXERCICIO,
                                                     CASE
                                                       WHEN FH.NUMERO_ORIGINAL IS NOT NULL THEN
                                                        FH.NUMERO_ORIGINAL
                                                       ELSE
                                                        FH.NUMERO_NOTIFICACAO || TO_CHAR(FH.DATA_ACEITE, 'yy')
                                                     END NOTIFICACAO,
                                                     L.ID_MULTA,
                                                     L.ID_ITBI,
                                                     L2.ID_LANC_CONTRIBUICAO_MELHORIA,
                                                     L2.ID_FISCALIZ_AUTO_INFRACAO,
                                                     L.ID_LANCAMENTO_SITUACAO,
                                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                                     (SELECT COUNT(LD.ID_LANC_DA) COUNT
                                                        FROM SIATUBLU.LANC_DA_CDA LD
                                                       INNER JOIN SIATUBLU.DA_CDA D
                                                          ON D.ID_DA_CDA = LD.ID_DA_CDA
                                                       INNER JOIN SIATUBLU.LANCAMENTO L1
                                                          ON L1.ID_LANCAMENTO = LD.ID_LANC_DA
                                                       WHERE D.ID_DA_CDA_SITUACAO = 1
                                                         AND L1.ID_LANCAMENTO_SITUACAO_MOTIVO = 3
                                                         AND L1.ID_LANCAMENTO = l.id_lancamento
                                                       GROUP BY L.ID_LANCAMENTO, D.NUMERO, L.ID_TRIBUTO
                                                      HAVING COUNT(LD.ID_LANC_DA) > 1) LANC_AJUIZADO_E_PROTESTADO,
                                                     (case
                                                       when NVL((SELECT TIPO
                                                                  FROM SIATUBLU.RENOVAR_LOG_HONOADV REN
                                                                 WHERE REN.ID_LANCAMENTO = L.ID_LANCAMENTO
                                                                   and REN.ID_RENOVAR_LOG_HONOADV =
                                                                       (select max(ID_RENOVAR_LOG_HONOADV)
                                                                          from SIATUBLU.RENOVAR_LOG_HONOADV RL
                                                                         where RL.id_lancamento = REN.ID_LANCAMENTO)),
                                                                0) = 0 then
                                                        'Sim'
                                                       else
                                                        'Não'
                                                     end) AS TIPO2
  
                                                FROM SIATUBLU.LANCAMENTO L
                                               INNER JOIN SIATUBLU.TRIBUTO T
                                                  ON T.ID_TRIBUTO = L.ID_TRIBUTO
                                                LEFT JOIN SIATUBLU.FICHA_HOMOLOGADO FH
                                                  ON FH.ID_FICHA_HOMOLOGADO = L.ID_FICHA_HOMOLOGADO
                                                LEFT JOIN SIATUBLU.LANC_DA LD
                                                  ON LD.ID_LANC_DA = L.ID_LANCAMENTO
                                                LEFT JOIN SIATUBLU.LANCAMENTO L2
                                                  ON L2.ID_LANCAMENTO = LD.ID_LANCAMENTO_ORIGEM
                                               WHERE L.ID_LANCAMENTO_SITUACAO = 1
                                                AND T.EH_DIVIDA_ATIVA='S' and t.id_tributo not in (169,171,248,367))

                                            SELECT UNIQUE T.ID_LANCAMENTO,
                                                   T.DATA_ACEITE,
                                                   (CASE
                                                     WHEN LANC_AJUIZADO_E_PROTESTADO IS NULL THEN
                                                      0
                                                     ELSE
                                                      1
                                                   END) LANC_AJUIZADO_E_PROTESTADO,
                                                   T.EXERCICIO,
                                                   T.TRIBUTO,
                                                   T.ID_TRIBUTO,
                                                   LS.DESCRICAO SITUACAO,
                                                   LSM.DESCRICAO MOTIVO,
                                                   LS.ID_LANCAMENTO_SITUACAO ID_SITUACAO,
                                                   LSM.ID_LANCAMENTO_SITUACAO_MOTIVO ID_MOTIVO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                     /* (V.PRINCIPAL + V.CORRECAO) -
                                                      (ROUND((V.PRINCIPAL /
                                                             (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) * 1) *
                                                             V.VALOR_PAGO,
                                                             2) + ROUND((V.CORRECAO / (V.PRINCIPAL + V.CORRECAO +
                                                                         V.MULTA_INFRACAO + V.JUROS) * 1) * V.VALOR_PAGO,
                                                                         2))*/
T.SALDO
                                                     ELSE
                                                      T.SALDO
                                                   END SALDO,
                                                   V.PRINCIPAL_ATUALIZADO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      /*ROUND(V.JUROS - (V.JUROS / (V.PRINCIPAL + V.CORRECAO +
                                                            V.MULTA_INFRACAO + V.JUROS) * V.VALOR_PAGO),
                                                            2)*/ 
V.JUROS
                                                     ELSE
                                                      V.JUROS
                                                   END JUROS,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                     /* ROUND(V.MULTA_INFRACAO -
                                                            (V.MULTA_INFRACAO /
                                                            (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) *
                                                            V.VALOR_PAGO),
                                                            2)*/
V.MULTA_INFRACAO+V.MULTA
                                                     ELSE
                                                      V.MULTA
                                                   END VLR_MULTA,
                                                   V.DESCONTO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      ((V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) -
                                                      V.VALOR_PAGO)
                                                     ELSE
                                                      V.SUBTOTAL
                                                   END TOTAL,
                                                   T.ID_PESSOA,
                                                   T.ID_IMOVEL,
                                                   T.ID_MULTA,
                                                   T.ID_ITBI,
                                                   T.NOTIFICACAO,
                                                   (M.NUMERO_MULTA || '/' || m.exercicio) MULTA,
                                                   (LCM.NUMERO_EDITAL || '/' || LCM.Exercicio_Edital) EDITAL,
                                                   (FAI.NUMERO || '/' || FAI.exercicio) AUTO_INFRACAO,
                                                   I.NUMERO_CADASTRO,
                                                   PESS.CMC,
                                                   (case
                                                     when LSM.DESCRICAO = 'AJUIZADO' then
                                                      TIPO2
                                                     else
                                                      'Não'
                                                   end) as COBRARHONOR
       
                                                  ,
                                                   NULL CPF_CNPJ,
                                                   NULL NOME_PESSOA,
                                                   NULL NOME_PESSOA_PROP_IMOVEL,
                                                   NULL CPF_CNPJ_PROP_IMOVEL
                                              FROM T
                                              LEFT JOIN SIATUBLU.IMOVEL I
                                                ON I.ID_IMOVEL = T.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.IMOVEL_PROPRIETARIO IP
                                                ON IP.ID_IMOVEL = I.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.PESSOA PESS
                                                ON PESS.ID_PESSOA = T.ID_PESSOA
                                              LEFT JOIN SIATUBLU.PESSOA PESS1
                                                ON PESS1.ID_PESSOA = IP.ID_PESSOA
                                              LEFT JOIN SIATUBLU.MULTA M
                                                ON M.ID_MULTA = T.ID_MULTA
                                              LEFT JOIN SIATUBLU.LANC_CONTRIBUICAO_MELHORIA LCM
                                                ON LCM.ID_LANC_CONTRIBUICAO_MELHORIA = T.ID_LANC_CONTRIBUICAO_MELHORIA
                                             LEFT JOIN SIATUBLU.FISCALIZ_AUTO_INFRACAO FAI
                                                ON FAI.ID_FISCALIZ_AUTO_INFRACAO = T.ID_FISCALIZ_AUTO_INFRACAO 
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO LS
                                                ON LS.ID_LANCAMENTO_SITUACAO = T.ID_LANCAMENTO_SITUACAO
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO_MOTIVO LSM 
                                                ON LSM.ID_LANCAMENTO_SITUACAO_MOTIVO = T.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                             TABLE(SIATUBLU.PK_LANC_SALDO.fc_retorna_valores_da(T.ID_LANCAMENTO,
                                                                                                      T.ID_TRIBUTO,
                                                                                                      " + dataAtualizacao + @",1)) V
                        WHERE t.id_lancamento=" + idLancamento + @"  ORDER BY T.ID_IMOVEL, T.TRIBUTO";

            return ExecutaSqlQueryAsHashtable(sqlReturn);
        }

        public IList<Hashtable> RetornarLancamentosDA(int? cmc = null, int? numeroCadastro = null, string cpfCnpj = null, int? idPessoa = null, string dataAtualizacao = null)
        {

            if (dataAtualizacao == null)
                dataAtualizacao = DateTime.Today.ToString("dd/MM/yyyy");

            if (string.IsNullOrWhiteSpace(cpfCnpj) && !idPessoa.HasValue && !cmc.HasValue && !numeroCadastro.HasValue)
            {
                return new List<Hashtable>();
            }

            string where = string.Empty;
            string sqlConcat = @",PESS.CPF_CNPJ CPF_CNPJ, PESS.NOME NOME_PESSOA, PESS1.NOME NOME_PESSOA_PROP_IMOVEL, PESS1.CPF_CNPJ CPF_CNPJ_PROP_IMOVEL";
            if (idPessoa.HasValue)
            {
                where = string.Format(" PESS.ID_PESSOA = {0} or PESS1.ID_PESSOA = {0} ", idPessoa.Value);
            }
            else if (cmc.HasValue)
            {
                where = string.Format(" pess.CMC = {0} or pess1.cmc = {0} ", cmc.Value);
            }
            else if (numeroCadastro.HasValue)
            {
                where = string.Format(" i.NUMERO_CADASTRO = {0} ", numeroCadastro.Value);
                sqlConcat = @",NULL CPF_CNPJ, NULL NOME_PESSOA, NULL NOME_PESSOA_PROP_IMOVEL, NULL CPF_CNPJ_PROP_IMOVEL";
            }
            else
            {
                long cpfCnpjLong;
                if (cpfCnpj != null)
                    cpfCnpj = cpfCnpj.Replace("/", "").Replace(".", "").Replace("-", "");
                if (long.TryParse(cpfCnpj, out cpfCnpjLong))
                {
                    where = string.Format(" PESS1.CPF_CNPJ = '{0}' or PESS.CPF_CNPJ = '{0}'", cpfCnpj);
                }
                else
                {
                    return new List<Hashtable>();
                }
            }

            string sqlReturn = (string.Format(@"WITH T AS
                                             (select L.ID_LANCAMENTO,
                                                     L.ID_TRIBUTO,
                                                     T.DESCRICAO TRIBUTO,
                                                     CASE
                                                       WHEN L.ID_TRIBUTO IN (2, 4) THEN
                                                        TO_DATE('01/01/' || L.EXERCICIO)
                                                       ELSE
                                                        L.DATA_ACEITE
                                                     END DATA_ACEITE,
                                                     SIATUBLU.PK_SIATU.TO_REAL(SIATUBLU.PK_LANC_SALDO.fc_SaldoTotal(L.ID_LANCAMENTO)) SALDO,
                                                     L.ID_PESSOA,
                                                     L.ID_IMOVEL,
                                                     L.EXERCICIO,
                                                     CASE
                                                       WHEN FH.NUMERO_ORIGINAL IS NOT NULL THEN
                                                        FH.NUMERO_ORIGINAL
                                                       ELSE
                                                        FH.NUMERO_NOTIFICACAO || TO_CHAR(FH.DATA_ACEITE, 'yy')
                                                     END NOTIFICACAO,
                                                     L.ID_MULTA,
                                                     L.ID_ITBI,
                                                     L2.ID_LANC_CONTRIBUICAO_MELHORIA,
                                                     L2.ID_FISCALIZ_AUTO_INFRACAO,
                                                     L.ID_LANCAMENTO_SITUACAO,
                                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                                     (SELECT COUNT(LD.ID_LANC_DA) COUNT
                                                        FROM SIATUBLU.LANC_DA_CDA LD
                                                       INNER JOIN SIATUBLU.DA_CDA D
                                                          ON D.ID_DA_CDA = LD.ID_DA_CDA
                                                       INNER JOIN SIATUBLU.LANCAMENTO L1
                                                          ON L1.ID_LANCAMENTO = LD.ID_LANC_DA
                                                       WHERE D.ID_DA_CDA_SITUACAO = 1
                                                         AND L1.ID_LANCAMENTO_SITUACAO_MOTIVO = 3
                                                         AND L1.ID_LANCAMENTO = l.id_lancamento
                                                       GROUP BY L.ID_LANCAMENTO, D.NUMERO, L.ID_TRIBUTO
                                                      HAVING COUNT(LD.ID_LANC_DA) > 1) LANC_AJUIZADO_E_PROTESTADO,
                                                     (case
                                                       when NVL((SELECT TIPO
                                                                  FROM SIATUBLU.RENOVAR_LOG_HONOADV REN
                                                                 WHERE REN.ID_LANCAMENTO = L.ID_LANCAMENTO
                                                                   and REN.ID_RENOVAR_LOG_HONOADV =
                                                                       (select max(ID_RENOVAR_LOG_HONOADV)
                                                                          from SIATUBLU.RENOVAR_LOG_HONOADV RL
                                                                         where RL.id_lancamento = REN.ID_LANCAMENTO)),
                                                                0) = 0 then
                                                        'Sim'
                                                       else
                                                        'Não'
                                                     end) AS TIPO2
  
                                                FROM SIATUBLU.LANCAMENTO L
                                               INNER JOIN SIATUBLU.TRIBUTO T
                                                  ON T.ID_TRIBUTO = L.ID_TRIBUTO
                                                LEFT JOIN SIATUBLU.FICHA_HOMOLOGADO FH
                                                  ON FH.ID_FICHA_HOMOLOGADO = L.ID_FICHA_HOMOLOGADO
                                                LEFT JOIN SIATUBLU.LANC_DA LD
                                                  ON LD.ID_LANC_DA = L.ID_LANCAMENTO
                                                LEFT JOIN SIATUBLU.LANCAMENTO L2
                                                  ON L2.ID_LANCAMENTO = LD.ID_LANCAMENTO_ORIGEM
                                               WHERE L.ID_LANCAMENTO_SITUACAO = 1
                                                AND T.EH_DIVIDA_ATIVA='S' and t.id_tributo not in (169,171,248,367))

                                            SELECT UNIQUE T.ID_LANCAMENTO,
                                                   T.DATA_ACEITE,
                                                   (CASE
                                                     WHEN LANC_AJUIZADO_E_PROTESTADO IS NULL THEN
                                                      0
                                                     ELSE
                                                      1
                                                   END) LANC_AJUIZADO_E_PROTESTADO,
                                                   T.EXERCICIO,
                                                   T.TRIBUTO,
                                                   T.ID_TRIBUTO,
                                                   LS.DESCRICAO SITUACAO,
                                                   LSM.DESCRICAO MOTIVO,
                                                   LS.ID_LANCAMENTO_SITUACAO ID_SITUACAO,
                                                   LSM.ID_LANCAMENTO_SITUACAO_MOTIVO ID_MOTIVO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      /*(V.PRINCIPAL + V.CORRECAO) -
                                                      (ROUND((V.PRINCIPAL /
                                                             (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) * 1) *
                                                             V.VALOR_PAGO,
                                                             2) + ROUND((V.CORRECAO / (V.PRINCIPAL + V.CORRECAO +
                                                                         V.MULTA_INFRACAO + V.JUROS) * 1) * V.VALOR_PAGO,
                                                                         2))*/
 T.SALDO
                                                     ELSE
                                                      T.SALDO
                                                   END SALDO,
                                                      (CASE WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                            (V.PRINCIPAL_ATUALIZADO + V.CORRECAO)
                                                        else
                                                       T.SALDO  
                                                          end) PRINCIPAL_ATUALIZADO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      /*ROUND(V.JUROS - (V.JUROS / (V.PRINCIPAL + V.CORRECAO +
                                                            V.MULTA_INFRACAO + V.JUROS) * V.VALOR_PAGO),
                                                            2)*/
                                                       nvl(V.JUROS,0)
                                                     ELSE
                                                      nvl(V.JUROS,0)
                                                   END JUROS,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                     /* ROUND(V.MULTA_INFRACAO -
                                                            (V.MULTA_INFRACAO /
                                                            (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) *
                                                            V.VALOR_PAGO),
                                                            2)*/
V.MULTA_INFRACAO+V.MULTA
                                                     ELSE
                                                      V.MULTA
                                                   END VLR_MULTA,
                                                   V.DESCONTO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      ((V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.multa + V.JUROS) -
                                                      V.VALOR_PAGO)
                                                     ELSE
                                                      V.SUBTOTAL
                                                   END TOTAL,
                                                   T.ID_PESSOA,
                                                   T.ID_IMOVEL,
                                                   T.ID_MULTA,
                                                   T.ID_ITBI,
                                                   T.NOTIFICACAO,
                                                   (M.NUMERO_MULTA || '/' || m.exercicio) MULTA,
                                                   (LCM.NUMERO_EDITAL || '/' || LCM.Exercicio_Edital) EDITAL,
                                                   (FAI.NUMERO || '/' || FAI.exercicio) AUTO_INFRACAO,
                                                   I.NUMERO_CADASTRO,
                                                   PESS.CMC,
                                                   (case
                                                     when LSM.DESCRICAO = 'AJUIZADO' then
                                                      TIPO2
                                                     else
                                                      'Não'
                                                   end) as COBRARHONOR
       
                                                  ,
                                                   NULL CPF_CNPJ,
                                                   NULL NOME_PESSOA,
                                                   NULL NOME_PESSOA_PROP_IMOVEL,
                                                   NULL CPF_CNPJ_PROP_IMOVEL,V.VALOR_PAGO
                                              FROM T
                                              LEFT JOIN SIATUBLU.IMOVEL I
                                                ON I.ID_IMOVEL = T.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.IMOVEL_PROPRIETARIO IP
                                                ON IP.ID_IMOVEL = I.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.PESSOA PESS
                                                ON PESS.ID_PESSOA = T.ID_PESSOA
                                              LEFT JOIN SIATUBLU.PESSOA PESS1
                                                ON PESS1.ID_PESSOA = IP.ID_PESSOA
                                              LEFT JOIN SIATUBLU.MULTA M
                                                ON M.ID_MULTA = T.ID_MULTA
                                              LEFT JOIN SIATUBLU.LANC_CONTRIBUICAO_MELHORIA LCM
                                                ON LCM.ID_LANC_CONTRIBUICAO_MELHORIA = T.ID_LANC_CONTRIBUICAO_MELHORIA
                                             LEFT JOIN SIATUBLU.FISCALIZ_AUTO_INFRACAO FAI
                                                ON FAI.ID_FISCALIZ_AUTO_INFRACAO = T.ID_FISCALIZ_AUTO_INFRACAO 
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO LS
                                                ON LS.ID_LANCAMENTO_SITUACAO = T.ID_LANCAMENTO_SITUACAO
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO_MOTIVO LSM
                                                ON LSM.ID_LANCAMENTO_SITUACAO_MOTIVO = T.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                             TABLE(SIATUBLU.PK_LANC_SALDO.fc_retorna_valores_da(T.ID_LANCAMENTO,
                                                                                                      T.ID_TRIBUTO,
                                                                                                      '{1}',1)) V
                        WHERE {0}  ORDER BY T.ID_IMOVEL, T.TRIBUTO, t.data_aceite", where, dataAtualizacao, sqlConcat));

            return ExecutaSqlQueryAsHashtable(sqlReturn);
        }

        public IList<Hashtable> RetornarLancamentosRenovar2017(int? cmc = null, int? numeroCadastro = null, string cpfCnpj = null, int? idPessoa = null)
        {

            if (string.IsNullOrWhiteSpace(cpfCnpj) && !idPessoa.HasValue && !cmc.HasValue && !numeroCadastro.HasValue)
            {
                return new List<Hashtable>();
            }

            string where = string.Empty;
            string sqlConcat = @",PESS.CPF_CNPJ CPF_CNPJ, PESS.NOME NOME_PESSOA, PESS1.NOME NOME_PESSOA_PROP_IMOVEL, PESS1.CPF_CNPJ CPF_CNPJ_PROP_IMOVEL";
            if (idPessoa.HasValue)
            {
                where = string.Format(" PESS.ID_PESSOA = {0} or PESS1.ID_PESSOA = {0} ", idPessoa.Value);
            }
            else if (cmc.HasValue)
            {
                where = string.Format(" pess.CMC = {0} or pess1.cmc = {0} ", cmc.Value);
            }
            else if (numeroCadastro.HasValue)
            {
                where = string.Format(" i.NUMERO_CADASTRO = {0} ", numeroCadastro.Value);
                sqlConcat = @",NULL CPF_CNPJ, NULL NOME_PESSOA, NULL NOME_PESSOA_PROP_IMOVEL, NULL CPF_CNPJ_PROP_IMOVEL";
            }
            else
            {
                long cpfCnpjLong;
                if (cpfCnpj != null)
                    cpfCnpj = cpfCnpj.Replace("/", "").Replace(".", "").Replace("-", "");
                if (long.TryParse(cpfCnpj, out cpfCnpjLong))
                {
                    where = string.Format(" PESS1.CPF_CNPJ = '{0}' or PESS.CPF_CNPJ = '{0}'", cpfCnpj);
                }
                else
                {
                    return new List<Hashtable>();
                }
            }

            string sqlReturn = (string.Format(@"WITH T AS
                                             (select L.ID_LANCAMENTO,
                                                     L.ID_TRIBUTO,
                                                     T.DESCRICAO TRIBUTO,
                                                     CASE
                                                       WHEN L.ID_TRIBUTO IN (2, 4) THEN
                                                        TO_DATE('01/01/' || L.EXERCICIO)
                                                       ELSE
                                                        L.DATA_ACEITE
                                                     END DATA_ACEITE,
                                                     SIATUBLU.PK_SIATU.TO_REAL(SIATUBLU.PK_LANC_SALDO.fc_SaldoTotal(L.ID_LANCAMENTO)) SALDO,
                                                     L.ID_PESSOA,
                                                     L.ID_IMOVEL,
                                                     L.EXERCICIO,
                                                     CASE
                                                       WHEN FH.NUMERO_ORIGINAL IS NOT NULL THEN
                                                        FH.NUMERO_ORIGINAL
                                                       ELSE
                                                        FH.NUMERO_NOTIFICACAO || TO_CHAR(FH.DATA_ACEITE, 'yy')
                                                     END NOTIFICACAO,
                                                     L.ID_MULTA,
                                                     L.ID_ITBI,
                                                     L2.ID_LANC_CONTRIBUICAO_MELHORIA,
                                                     L2.ID_FISCALIZ_AUTO_INFRACAO,
                                                     L.ID_LANCAMENTO_SITUACAO,
                                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                                     (SELECT COUNT(LD.ID_LANC_DA) COUNT
                                                        FROM SIATUBLU.LANC_DA_CDA LD
                                                       INNER JOIN SIATUBLU.DA_CDA D
                                                          ON D.ID_DA_CDA = LD.ID_DA_CDA
                                                       INNER JOIN SIATUBLU.LANCAMENTO L1
                                                          ON L1.ID_LANCAMENTO = LD.ID_LANC_DA
                                                       WHERE D.ID_DA_CDA_SITUACAO = 1
                                                         AND L1.ID_LANCAMENTO_SITUACAO_MOTIVO = 3
                                                         AND L1.ID_LANCAMENTO = l.id_lancamento
                                                       GROUP BY L.ID_LANCAMENTO, D.NUMERO, L.ID_TRIBUTO
                                                      HAVING COUNT(LD.ID_LANC_DA) > 1) LANC_AJUIZADO_E_PROTESTADO,
                                                     (case
                                                       when NVL((SELECT TIPO
                                                                  FROM SIATUBLU.RENOVAR_LOG_HONOADV REN
                                                                 WHERE REN.ID_LANCAMENTO = L.ID_LANCAMENTO
                                                                   and REN.ID_RENOVAR_LOG_HONOADV =
                                                                       (select max(ID_RENOVAR_LOG_HONOADV)
                                                                          from SIATUBLU.RENOVAR_LOG_HONOADV RL
                                                                         where RL.id_lancamento = REN.ID_LANCAMENTO)),
                                                                0) = 0 then
                                                        'Sim'
                                                       else
                                                        'Não'
                                                     end) AS TIPO2
  
                                                FROM SIATUBLU.LANCAMENTO L
                                               INNER JOIN SIATUBLU.TRIBUTO T
                                                  ON T.ID_TRIBUTO = L.ID_TRIBUTO
                                                LEFT JOIN SIATUBLU.FICHA_HOMOLOGADO FH
                                                  ON FH.ID_FICHA_HOMOLOGADO = L.ID_FICHA_HOMOLOGADO
                                                LEFT JOIN SIATUBLU.LANC_DA LD
                                                  ON LD.ID_LANC_DA = L.ID_LANCAMENTO
                                                LEFT JOIN SIATUBLU.LANCAMENTO L2
                                                  ON L2.ID_LANCAMENTO = LD.ID_LANCAMENTO_ORIGEM
                                               WHERE L.ID_LANCAMENTO_SITUACAO = 1
                                                AND T.ID_TRIBUTO IN (2, 4, 6, 16, 18,19,27, 174, 173, 346, 350, 351))

                                            SELECT UNIQUE T.ID_LANCAMENTO,
                                                   T.DATA_ACEITE,
                                                   (CASE
                                                     WHEN LANC_AJUIZADO_E_PROTESTADO IS NULL THEN
                                                      0
                                                     ELSE
                                                      1
                                                   END) LANC_AJUIZADO_E_PROTESTADO,
                                                   T.EXERCICIO,
                                                   T.TRIBUTO,
                                                   T.ID_TRIBUTO,
                                                   LS.DESCRICAO SITUACAO,
                                                   LSM.DESCRICAO MOTIVO,
                                                   LS.ID_LANCAMENTO_SITUACAO ID_SITUACAO,
                                                   LSM.ID_LANCAMENTO_SITUACAO_MOTIVO ID_MOTIVO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      (V.PRINCIPAL + V.CORRECAO) -
                                                      (ROUND((V.PRINCIPAL /
                                                             (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) * 1) *
                                                             V.VALOR_PAGO,
                                                             2) + ROUND((V.CORRECAO / (V.PRINCIPAL + V.CORRECAO +
                                                                         V.MULTA_INFRACAO + V.JUROS) * 1) * V.VALOR_PAGO,
                                                                         2))
                                                     ELSE
                                                      T.SALDO
                                                   END SALDO,
                                                   V.PRINCIPAL_ATUALIZADO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      ROUND(V.JUROS - (V.JUROS / (V.PRINCIPAL + V.CORRECAO +
                                                            V.MULTA_INFRACAO + V.JUROS) * V.VALOR_PAGO),
                                                            2)
                                                     ELSE
                                                      V.JUROS
                                                   END JUROS,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      ROUND(V.MULTA_INFRACAO -
                                                            (V.MULTA_INFRACAO /
                                                            (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) *
                                                            V.VALOR_PAGO),
                                                            2)
                                                     ELSE
                                                      V.MULTA
                                                   END VLR_MULTA,
                                                   V.DESCONTO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346) THEN
                                                      ((V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) -
                                                      V.VALOR_PAGO)
                                                     ELSE
                                                      V.SUBTOTAL
                                                   END TOTAL,
                                                   T.ID_PESSOA,
                                                   T.ID_IMOVEL,
                                                   T.ID_MULTA,
                                                   T.ID_ITBI,
                                                   T.NOTIFICACAO,
                                                   (M.NUMERO_MULTA || '/' || m.exercicio) MULTA,
                                                   (LCM.NUMERO_EDITAL || '/' || LCM.Exercicio_Edital) EDITAL,
                                                   (FAI.NUMERO || '/' || FAI.exercicio)AUTO_INFRACAO,
                                                   I.NUMERO_CADASTRO,
                                                   PESS.CMC,
                                                   (case
                                                     when LSM.DESCRICAO = 'AJUIZADO' then
                                                      TIPO2
                                                     else
                                                      'Não'
                                                   end) as COBRARHONOR
       
                                                  ,
                                                   NULL CPF_CNPJ,
                                                   NULL NOME_PESSOA,
                                                   NULL NOME_PESSOA_PROP_IMOVEL,
                                                   NULL CPF_CNPJ_PROP_IMOVEL
                                              FROM T
                                              LEFT JOIN SIATUBLU.IMOVEL I
                                                ON I.ID_IMOVEL = T.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.IMOVEL_PROPRIETARIO IP
                                                ON IP.ID_IMOVEL = I.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.PESSOA PESS
                                                ON PESS.ID_PESSOA = T.ID_PESSOA
                                              LEFT JOIN SIATUBLU.PESSOA PESS1
                                                ON PESS1.ID_PESSOA = IP.ID_PESSOA
                                              LEFT JOIN SIATUBLU.MULTA M
                                                ON M.ID_MULTA = T.ID_MULTA
                                              LEFT JOIN SIATUBLU.LANC_CONTRIBUICAO_MELHORIA LCM
                                                ON LCM.ID_LANC_CONTRIBUICAO_MELHORIA = T.ID_LANC_CONTRIBUICAO_MELHORIA
                                               LEFT JOIN SIATUBLU.FISCALIZ_AUTO_INFRACAO FAI
                                                 ON FAI.ID_FISCALIZ_AUTO_INFRACAO = T.ID_FISCALIZ_AUTO_INFRACAO                                              
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO LS
                                                ON LS.ID_LANCAMENTO_SITUACAO = T.ID_LANCAMENTO_SITUACAO
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO_MOTIVO LSM
                                                ON LSM.ID_LANCAMENTO_SITUACAO_MOTIVO = T.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                             TABLE(SIATUBLU.PK_LANC_SALDO.fc_retorna_valores_da(T.ID_LANCAMENTO,
                                                                                                      T.ID_TRIBUTO,
                                                                                                      SYSDATE)) V
                        WHERE {0}  ORDER BY T.ID_IMOVEL, T.TRIBUTO", where, sqlConcat));

            return ExecutaSqlQueryAsHashtable(sqlReturn);
        }

        public IList<Hashtable> RetornarLancamentosRenovar2019(int? cmc = null, int? numeroCadastro = null, string cpfCnpj = null, int? idPessoa = null, string dataAtualizacao = null)
        {
            if (dataAtualizacao == null)
                dataAtualizacao = DateTime.Today.ToString("dd/MM/yyyy");

            if (string.IsNullOrWhiteSpace(cpfCnpj) && !idPessoa.HasValue && !cmc.HasValue && !numeroCadastro.HasValue)
            {
                return new List<Hashtable>();
            }

            string where = string.Empty;
            string sqlConcat = @",PESS.CPF_CNPJ CPF_CNPJ, PESS.NOME NOME_PESSOA, PESS1.NOME NOME_PESSOA_PROP_IMOVEL, PESS1.CPF_CNPJ CPF_CNPJ_PROP_IMOVEL";
            if (idPessoa.HasValue)
            {
                where = string.Format(" PESS.ID_PESSOA = {0} or PESS1.ID_PESSOA = {0} ", idPessoa.Value);
            }
            else if (cmc.HasValue)
            {
                where = string.Format(" pess.CMC = {0} or pess1.cmc = {0} ", cmc.Value);
            }
            else if (numeroCadastro.HasValue)
            {
                where = string.Format(" i.NUMERO_CADASTRO = {0} ", numeroCadastro.Value);
                sqlConcat = @",NULL CPF_CNPJ, NULL NOME_PESSOA, NULL NOME_PESSOA_PROP_IMOVEL,NULL CPF_CNPJ_PROP_IMOVEL";
            }
            else
            {
                long cpfCnpjLong;
                if (cpfCnpj != null)
                    cpfCnpj = cpfCnpj.Replace("/", "").Replace(".", "").Replace("-", "");
                if (long.TryParse(cpfCnpj, out cpfCnpjLong))
                {
                    where = string.Format(" PESS1.CPF_CNPJ = '{0}' or PESS.CPF_CNPJ = '{0}'", cpfCnpj);
                }
                else
                {
                    return new List<Hashtable>();
                }
            }

            string sqlReturn = (string.Format(@"WITH T AS
                                             (select L.ID_LANCAMENTO,
                                                     L.ID_TRIBUTO,
                                                     T.DESCRICAO TRIBUTO,
                                                     CASE
                                                       WHEN L.ID_TRIBUTO IN (2, 4) THEN
                                                        TO_DATE('01/01/' || L.EXERCICIO)
                                                       ELSE
                                                        L.DATA_ACEITE
                                                     END DATA_ACEITE,
                                                     SIATUBLU.PK_SIATU.TO_REAL(SIATUBLU.PK_LANC_SALDO.fc_SaldoTotal(L.ID_LANCAMENTO)) SALDO,
                                                     L.ID_PESSOA,
                                                     L.ID_IMOVEL,
                                                     L.EXERCICIO,
                                                     CASE
                                                       WHEN FH.NUMERO_ORIGINAL IS NOT NULL THEN
                                                        FH.NUMERO_ORIGINAL
                                                       ELSE
                                                        FH.NUMERO_NOTIFICACAO || TO_CHAR(FH.DATA_ACEITE, 'yy')
                                                     END NOTIFICACAO,
                                                     L.ID_MULTA,
                                                     L.ID_ITBI,
                                                     L2.ID_LANC_CONTRIBUICAO_MELHORIA,
                                                     L2.ID_FISCALIZ_AUTO_INFRACAO,
                                                     L.ID_LANCAMENTO_SITUACAO,
                                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                                     (SELECT COUNT(LD.ID_LANC_DA) COUNT
                                                        FROM SIATUBLU.LANC_DA_CDA LD
                                                       INNER JOIN SIATUBLU.DA_CDA D
                                                          ON D.ID_DA_CDA = LD.ID_DA_CDA
                                                       INNER JOIN SIATUBLU.LANCAMENTO L1
                                                          ON L1.ID_LANCAMENTO = LD.ID_LANC_DA
                                                       WHERE D.ID_DA_CDA_SITUACAO = 1
                                                         AND L1.ID_LANCAMENTO_SITUACAO_MOTIVO = 3
                                                         AND L1.ID_LANCAMENTO = l.id_lancamento
                                                       GROUP BY L.ID_LANCAMENTO, D.NUMERO, L.ID_TRIBUTO
                                                      HAVING COUNT(LD.ID_LANC_DA) > 1) LANC_AJUIZADO_E_PROTESTADO,
                                                     (case
                                                       when NVL((SELECT TIPO
                                                                  FROM SIATUBLU.RENOVAR_LOG_HONOADV REN
                                                                 WHERE REN.ID_LANCAMENTO = L.ID_LANCAMENTO
                                                                   and REN.ID_RENOVAR_LOG_HONOADV =
                                                                       (select max(ID_RENOVAR_LOG_HONOADV)
                                                                          from SIATUBLU.RENOVAR_LOG_HONOADV RL
                                                                         where RL.id_lancamento = REN.ID_LANCAMENTO)),
                                                                0) = 0 then
                                                        'Sim'
                                                       else
                                                        'Não'
                                                     end) AS TIPO2
  
                                                FROM SIATUBLU.LANCAMENTO L
                                               INNER JOIN SIATUBLU.TRIBUTO T
                                                  ON T.ID_TRIBUTO = L.ID_TRIBUTO
                                                LEFT JOIN SIATUBLU.FICHA_HOMOLOGADO FH
                                                  ON FH.ID_FICHA_HOMOLOGADO = L.ID_FICHA_HOMOLOGADO
                                                LEFT JOIN SIATUBLU.LANC_DA LD
                                                  ON LD.ID_LANC_DA = L.ID_LANCAMENTO
                                                LEFT JOIN SIATUBLU.LANCAMENTO L2
                                                  ON L2.ID_LANCAMENTO = LD.ID_LANCAMENTO_ORIGEM
                                               WHERE L.ID_LANCAMENTO_SITUACAO = 1
                                                AND T.ID_TRIBUTO IN (2,4,6,16,19,20,24,167,168,169,170,171,173,174,346,348,351,406,487,504,505))

                                            SELECT UNIQUE T.ID_LANCAMENTO,
                                                   T.DATA_ACEITE,
                                                   (CASE
                                                     WHEN LANC_AJUIZADO_E_PROTESTADO IS NULL THEN
                                                      0
                                                     ELSE
                                                      1
                                                   END) LANC_AJUIZADO_E_PROTESTADO,
                                                   T.EXERCICIO,
                                                   T.TRIBUTO,
                                                   T.ID_TRIBUTO,
                                                   LS.DESCRICAO SITUACAO,
                                                   LSM.DESCRICAO MOTIVO,
                                                   LS.ID_LANCAMENTO_SITUACAO ID_SITUACAO,
                                                   LSM.ID_LANCAMENTO_SITUACAO_MOTIVO ID_MOTIVO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346,504,505) THEN
                                                      (V.PRINCIPAL + V.CORRECAO) -
                                                      (ROUND((V.PRINCIPAL /
                                                             (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) * 1) *
                                                             V.VALOR_PAGO,
                                                             2) + ROUND((V.CORRECAO / (V.PRINCIPAL + V.CORRECAO +
                                                                         V.MULTA_INFRACAO + V.JUROS) * 1) * V.VALOR_PAGO,
                                                                         2))
                                                     ELSE
                                                      T.SALDO
                                                   END SALDO,
                                                   V.PRINCIPAL_ATUALIZADO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346,504,505) THEN
                                                      ROUND(V.JUROS - (V.JUROS / (V.PRINCIPAL + V.CORRECAO +
                                                            V.MULTA_INFRACAO + V.JUROS) * V.VALOR_PAGO),
                                                            2)
                                                     ELSE
                                                      V.JUROS
                                                   END JUROS,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346,504,505) THEN
                                                      ROUND(V.MULTA_INFRACAO -
                                                            (V.MULTA_INFRACAO /
                                                            (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) *
                                                            V.VALOR_PAGO),
                                                            2)
                                                     ELSE
                                                      V.MULTA
                                                   END VLR_MULTA,
                                                   V.DESCONTO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346,504,505) THEN
                                                      ((V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) -
                                                      V.VALOR_PAGO)
                                                     ELSE
                                                      V.SUBTOTAL
                                                   END TOTAL,
                                                   T.ID_PESSOA,
                                                   T.ID_IMOVEL,
                                                   T.ID_MULTA,
                                                   T.ID_ITBI,
                                                   T.NOTIFICACAO,
                                                   (M.NUMERO_MULTA || '/' || m.exercicio) MULTA,
                                                   (LCM.NUMERO_EDITAL || '/' || LCM.Exercicio_Edital) EDITAL,
                                                   (SELECT DISTINCT (FA.numero || '/' || FA.exercicio)
             from siatublu.FISCALIZ_AUTO_INFRACAO FA INNER JOIN siatublu.lancamento ll
            ON  FA.id_fiscaliz_auto_infracao = ll.id_fiscaliz_auto_infracao
              WHERE ll.id_lancamento = T.id_lancamento) AUTO_INFRACAO,
                                                   I.NUMERO_CADASTRO,
                                                   PESS.CMC,
                                                   (case
                                                     when LSM.DESCRICAO = 'AJUIZADO' then
                                                      TIPO2
                                                     else
                                                      'Não'
                                                   end) as COBRARHONOR
       
                                                  ,
                                                   nvl(pess.cpf_cnpj,(select pp.cpf_cnpj
                                                                                                 from siatublu.pessoa pp, 
                                                                                                      siatublu.imovel_proprietario ipp 
                                                                                                where pp.id_pessoa= ipp.id_pessoa 
                                                                                                  and ipp.principal='S' and ipp.id_imovel=i.id_imovel)) CPF_CNPJ,
                                                   NULL NOME_PESSOA,
                                                   NULL NOME_PESSOA_PROP_IMOVEL,
                                                   NULL CPF_CNPJ_PROP_IMOVEL
                                              FROM T
                                              LEFT JOIN SIATUBLU.IMOVEL I
                                                ON I.ID_IMOVEL = T.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.IMOVEL_PROPRIETARIO IP
                                                ON IP.ID_IMOVEL = I.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.PESSOA PESS
                                                ON PESS.ID_PESSOA = T.ID_PESSOA
                                              LEFT JOIN SIATUBLU.PESSOA PESS1
                                                ON PESS1.ID_PESSOA = IP.ID_PESSOA
                                              LEFT JOIN SIATUBLU.MULTA M
                                                ON M.ID_MULTA = T.ID_MULTA
                                              LEFT JOIN SIATUBLU.LANC_CONTRIBUICAO_MELHORIA LCM
                                                ON LCM.ID_LANC_CONTRIBUICAO_MELHORIA = T.ID_LANC_CONTRIBUICAO_MELHORIA
                                              LEFT JOIN SIATUBLU.FISCALIZ_AUTO_INFRACAO FAI
                                                ON FAI.ID_FISCALIZ_AUTO_INFRACAO = T.ID_FISCALIZ_AUTO_INFRACAO
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO LS
                                                ON LS.ID_LANCAMENTO_SITUACAO = T.ID_LANCAMENTO_SITUACAO
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO_MOTIVO LSM
                                                ON LSM.ID_LANCAMENTO_SITUACAO_MOTIVO = T.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                             TABLE(SIATUBLU.PK_LANC_SALDO.fc_retorna_valores_da(T.ID_LANCAMENTO,
                                                                                                      T.ID_TRIBUTO,
                                                                                                      '{1}')) V
                        WHERE {0}  ORDER BY T.ID_IMOVEL, T.TRIBUTO", where, dataAtualizacao, sqlConcat));

            return ExecutaSqlQueryAsHashtable(sqlReturn);
        }

        /// <summary>
        /// Retorna os lancamentos validos para o programa
        /// </summary>
        /// <param name="cmc"></param>
        /// <param name="numeroCadastro"></param>
        /// <param name="cpfCnpj"></param>
        /// <param name="idPessoa"></param>
        /// <param name="idsLancamento">String contendo todos os ids lancamentos para a busca, separados por ;</param>
        /// <param name="dataAtualizacao"></param>
        /// <returns></returns>
        public IList<Hashtable> RetornarLancamentosRenovar2021(int? cmc = null, int? numeroCadastro = null, string cpfCnpj = null, int? idPessoa = null, string[] idsLancamento = null, string dataAtualizacao = null)
        {
            if (dataAtualizacao == null)
                dataAtualizacao = DateTime.Today.ToString("dd/MM/yyyy");

            if (string.IsNullOrWhiteSpace(cpfCnpj) && !idPessoa.HasValue && !cmc.HasValue && !numeroCadastro.HasValue && idsLancamento.Length < 1)
            {
                return new List<Hashtable>();
            }

            string where = string.Empty;
            string sqlConcat = @",PESS.CPF_CNPJ CPF_CNPJ, PESS.NOME NOME_PESSOA, PESS1.NOME NOME_PESSOA_PROP_IMOVEL, PESS1.CPF_CNPJ CPF_CNPJ_PROP_IMOVEL";
            if (idPessoa.HasValue)
            {
                where = string.Format("( PESS.ID_PESSOA = {0} or PESS1.ID_PESSOA = {0} )", idPessoa.Value);
            }
            else if (cmc.HasValue)
            {
                where = string.Format("( pess.CMC = {0} or pess1.cmc = {0} )", cmc.Value);
            }
            else if (numeroCadastro.HasValue)
            {
                where = string.Format(" i.NUMERO_CADASTRO = {0} ", numeroCadastro.Value);
                sqlConcat = @",NULL CPF_CNPJ, NULL NOME_PESSOA, NULL NOME_PESSOA_PROP_IMOVEL,NULL CPF_CNPJ_PROP_IMOVEL";
            }
            else
            {
                if (idsLancamento != null && idsLancamento.Length > 0)
                {
                    string ids = "";
                    for (int i = 0; i < idsLancamento.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(ids))
                            ids += "," + idsLancamento[i];
                        else
                            ids += idsLancamento[i];
                    }
                    where = string.Format(" T.ID_LANCAMENTO in ( {0} ) ", ids);
                }
                else
                {
                    long cpfCnpjLong;
                    if (cpfCnpj != null)
                        cpfCnpj = cpfCnpj.Replace("/", "").Replace(".", "").Replace("-", "");
                    if (long.TryParse(cpfCnpj, out cpfCnpjLong))
                    {
                        where = string.Format("( PESS1.CPF_CNPJ = '{0}' or PESS.CPF_CNPJ = '{0}' )", cpfCnpj);
                    }
                    else
                    {
                        return new List<Hashtable>();
                    }
                }
            }

            //Pegar somente os tributos menores que a data do renovar. Ex: Renovar 2021 - Pegar somente tudo que é 2020 e anterior
            //where += " and T.Exercicio <= " + Convert.ToDateTime(dataAtualizacao).AddYears(-1).Year.ToString();
            string sqlReturn = (string.Format(@"WITH T AS
                                             (select L.ID_LANCAMENTO,
                                                     L.ID_TRIBUTO,
                                                     T.DESCRICAO TRIBUTO,
                                                     CASE
                                                       WHEN L.ID_TRIBUTO IN (2, 4) THEN
                                                        TO_DATE('01/01/' || L.EXERCICIO)
                                                       ELSE
                                                        L.DATA_ACEITE
                                                     END DATA_ACEITE,
                                                     SIATUBLU.PK_SIATU.TO_REAL(SIATUBLU.PK_LANC_SALDO.fc_SaldoTotal(L.ID_LANCAMENTO)) SALDO,
                                                     L.ID_PESSOA,
                                                     L.ID_IMOVEL,
                                                     L.EXERCICIO,
                                                     CASE
                                                       WHEN FH.NUMERO_ORIGINAL IS NOT NULL THEN
                                                        FH.NUMERO_ORIGINAL
                                                       ELSE
                                                        FH.NUMERO_NOTIFICACAO || TO_CHAR(FH.DATA_ACEITE, 'yy')
                                                     END NOTIFICACAO,
                                                     L.ID_MULTA,
                                                     L.ID_ITBI,
                                                     L2.ID_LANC_CONTRIBUICAO_MELHORIA,
                                                     L2.ID_FISCALIZ_AUTO_INFRACAO,
                                                     L.ID_LANCAMENTO_SITUACAO,
                                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                                     (SELECT COUNT(LD.ID_LANC_DA) COUNT
                                                        FROM SIATUBLU.LANC_DA_CDA LD
                                                       INNER JOIN SIATUBLU.DA_CDA D
                                                          ON D.ID_DA_CDA = LD.ID_DA_CDA
                                                       INNER JOIN SIATUBLU.LANCAMENTO L1
                                                          ON L1.ID_LANCAMENTO = LD.ID_LANC_DA
                                                       WHERE D.ID_DA_CDA_SITUACAO = 1
                                                         AND L1.ID_LANCAMENTO_SITUACAO_MOTIVO = 3
                                                         AND L1.ID_LANCAMENTO = l.id_lancamento
                                                       GROUP BY L.ID_LANCAMENTO, D.NUMERO, L.ID_TRIBUTO
                                                      HAVING COUNT(LD.ID_LANC_DA) > 1) LANC_AJUIZADO_E_PROTESTADO,
                                                     (case
                                                       when NVL((SELECT TIPO
                                                                  FROM SIATUBLU.RENOVAR_LOG_HONOADV REN
                                                                 WHERE REN.ID_LANCAMENTO = L.ID_LANCAMENTO
                                                                   and REN.ID_RENOVAR_LOG_HONOADV =
                                                                       (select max(ID_RENOVAR_LOG_HONOADV)
                                                                          from SIATUBLU.RENOVAR_LOG_HONOADV RL
                                                                         where RL.id_lancamento = REN.ID_LANCAMENTO)),
                                                                0) = 0 then
                                                        'Sim'
                                                       else
                                                        'Não'
                                                     end) AS TIPO2
  
                                                FROM SIATUBLU.LANCAMENTO L
                                               INNER JOIN SIATUBLU.TRIBUTO T
                                                  ON T.ID_TRIBUTO = L.ID_TRIBUTO
                                                LEFT JOIN SIATUBLU.FICHA_HOMOLOGADO FH
                                                  ON FH.ID_FICHA_HOMOLOGADO = L.ID_FICHA_HOMOLOGADO
                                                LEFT JOIN SIATUBLU.LANC_DA LD
                                                  ON LD.ID_LANC_DA = L.ID_LANCAMENTO
                                                LEFT JOIN SIATUBLU.LANCAMENTO L2
                                                  ON L2.ID_LANCAMENTO = LD.ID_LANCAMENTO_ORIGEM
                                               WHERE L.ID_LANCAMENTO_SITUACAO = 1
                                                AND T.ID_TRIBUTO IN (2,4,6,16,19,20,24,167,168,169,170,171,173,174,346,348,351,406,487,504,505))

                                            SELECT UNIQUE T.ID_LANCAMENTO,
                                                   T.DATA_ACEITE,
                                                   (CASE
                                                     WHEN LANC_AJUIZADO_E_PROTESTADO IS NULL THEN
                                                      0
                                                     ELSE
                                                      1
                                                   END) LANC_AJUIZADO_E_PROTESTADO,
                                                   T.EXERCICIO,
                                                   T.TRIBUTO,
                                                   T.ID_TRIBUTO,
                                                   LS.DESCRICAO SITUACAO,
                                                   LSM.DESCRICAO MOTIVO,
                                                   LS.ID_LANCAMENTO_SITUACAO ID_SITUACAO,
                                                   LSM.ID_LANCAMENTO_SITUACAO_MOTIVO ID_MOTIVO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346,504,505) THEN
                                                      (V.PRINCIPAL + V.CORRECAO) -
                                                      (ROUND((V.PRINCIPAL /
                                                             (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) * 1) *
                                                             V.VALOR_PAGO,
                                                             2) + ROUND((V.CORRECAO / (V.PRINCIPAL + V.CORRECAO +
                                                                         V.MULTA_INFRACAO + V.JUROS) * 1) * V.VALOR_PAGO,
                                                                         2))
                                                     ELSE
                                                      T.SALDO
                                                   END SALDO,
                                                   V.PRINCIPAL_ATUALIZADO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346,504,505) THEN
                                                      ROUND(V.JUROS - (V.JUROS / (V.PRINCIPAL + V.CORRECAO +
                                                            V.MULTA_INFRACAO + V.JUROS) * V.VALOR_PAGO),
                                                            2)
                                                     ELSE
                                                      V.JUROS
                                                   END JUROS,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346,504,505) THEN
                                                      ROUND(V.MULTA_INFRACAO -
                                                            (V.MULTA_INFRACAO /
                                                            (V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) *
                                                            V.VALOR_PAGO),
                                                            2)
                                                     ELSE
                                                      V.MULTA
                                                   END VLR_MULTA,
                                                   V.DESCONTO,
                                                   CASE
                                                     WHEN T.ID_TRIBUTO IN (16, 19, 174, 173, 346,504,505) THEN
                                                      ((V.PRINCIPAL + V.CORRECAO + V.MULTA_INFRACAO + V.JUROS) -
                                                      V.VALOR_PAGO)
                                                     ELSE
                                                      V.SUBTOTAL
                                                   END TOTAL,
                                                   T.ID_PESSOA,
                                                   T.ID_IMOVEL,
                                                   T.ID_MULTA,
                                                   T.ID_ITBI,
                                                   T.NOTIFICACAO,
                                                   (M.NUMERO_MULTA || '/' || m.exercicio) MULTA,
                                                   (LCM.NUMERO_EDITAL || '/' || LCM.Exercicio_Edital) EDITAL,
                                                   (SELECT DISTINCT (FA.numero || '/' || FA.exercicio)
             from siatublu.FISCALIZ_AUTO_INFRACAO FA INNER JOIN siatublu.lancamento ll
            ON  FA.id_fiscaliz_auto_infracao = ll.id_fiscaliz_auto_infracao
              WHERE ll.id_lancamento = T.id_lancamento) AUTO_INFRACAO,
                                                   I.NUMERO_CADASTRO,
                                                   PESS.CMC,
                                                   (case
                                                     when LSM.DESCRICAO = 'AJUIZADO' then
                                                      TIPO2
                                                     else
                                                      'Não'
                                                   end) as COBRARHONOR
       
                                                  ,
                                                   nvl(pess.cpf_cnpj,(select pp.cpf_cnpj
                                                                                                 from siatublu.pessoa pp, 
                                                                                                      siatublu.imovel_proprietario ipp 
                                                                                                where pp.id_pessoa= ipp.id_pessoa 
                                                                                                  and ipp.principal='S' and ipp.id_imovel=i.id_imovel)) CPF_CNPJ,
                                                   NULL NOME_PESSOA,
                                                   NULL NOME_PESSOA_PROP_IMOVEL,
                                                   NULL CPF_CNPJ_PROP_IMOVEL
                                              FROM T
                                              LEFT JOIN SIATUBLU.IMOVEL I
                                                ON I.ID_IMOVEL = T.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.IMOVEL_PROPRIETARIO IP
                                                ON IP.ID_IMOVEL = I.ID_IMOVEL
                                              LEFT JOIN SIATUBLU.PESSOA PESS
                                                ON PESS.ID_PESSOA = T.ID_PESSOA
                                              LEFT JOIN SIATUBLU.PESSOA PESS1
                                                ON PESS1.ID_PESSOA = IP.ID_PESSOA
                                              LEFT JOIN SIATUBLU.MULTA M
                                                ON M.ID_MULTA = T.ID_MULTA
                                              LEFT JOIN SIATUBLU.LANC_CONTRIBUICAO_MELHORIA LCM
                                                ON LCM.ID_LANC_CONTRIBUICAO_MELHORIA = T.ID_LANC_CONTRIBUICAO_MELHORIA
                                              LEFT JOIN SIATUBLU.FISCALIZ_AUTO_INFRACAO FAI
                                                ON FAI.ID_FISCALIZ_AUTO_INFRACAO = T.ID_FISCALIZ_AUTO_INFRACAO
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO LS
                                                ON LS.ID_LANCAMENTO_SITUACAO = T.ID_LANCAMENTO_SITUACAO
                                              LEFT JOIN SIATUBLU.LANCAMENTO_SITUACAO_MOTIVO LSM
                                                ON LSM.ID_LANCAMENTO_SITUACAO_MOTIVO = T.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                             TABLE(SIATUBLU.PK_LANC_SALDO.fc_retorna_valores_da(T.ID_LANCAMENTO,
                                                                                                      T.ID_TRIBUTO,
                                                                                                      '{1}')) V
                        WHERE {0} and T.ID_LANCAMENTO =    (CASE
                                                     WHEN T.DATA_ACEITE > '01/01/2021' AND ID_TRIBUTO <> 16 THEN
                                                    0
                                                     ELSE
                                                       T.ID_LANCAMENTO
                                                   END)  ORDER BY T.ID_IMOVEL, T.TRIBUTO", where, dataAtualizacao, sqlConcat));

            return ExecutaSqlQueryAsHashtable(sqlReturn);
        }


        public IList<LancamentoCDL> GetLancamentoPorParcelamentoTipo(int idParcelamento, int tipo)
        {
            String SQLquery = "";
            if (tipo == 0)
            {
                SQLquery = @"SELECT l.*
                             FROM siatublu.vi_lancamento l, siatublu.multa_parc_lanc mpl
                             WHERE l.id_lancamento = mpl.id_lancamento and mpl.id_multa_parcelamento = " + idParcelamento.ToString();
            }
            else if (tipo == 4)
            {
                SQLquery = @"SELECT l.*
                             FROM siatublu.vi_lancamento l, siatublu.iss_parc_lanc ipl
                             WHERE l.id_lancamento = ipl.id_lancamento and ipl.id_iss_parcelamento = " + idParcelamento.ToString();
            }
            else if (tipo == 9)
            {
                SQLquery = @"SELECT l.*
                             FROM siatublu.vi_lancamento l, siatublu.CONTRIBMELH_PARCELAMENTO cp
                             WHERE l.id_lancamento = cp.id_lancamento and cp.Id_Contribmelh_Parcelamento = " + idParcelamento.ToString();
            }
            else if (tipo == 10)
            {
                SQLquery = @"SELECT l.*
                             FROM siatublu.vi_lancamento l, siatublu.APROV_HABITACAO_PARC_LANC    ahpl
                             WHERE l.id_lancamento = ahpl.id_lancamento and ahpl.id_aprov_habitacao_parc = " + idParcelamento.ToString();
            }
            else if (tipo == 14)
            {
                SQLquery = @"SELECT l.*
                             FROM siatublu.vi_lancamento l, siatublu.COMP_URBANISTICA_PARC_LANC    ahpl
                             WHERE l.id_lancamento = ahpl.id_lancamento and ahpl.id_comp_urbanistica_parc = " + idParcelamento.ToString();
            }
            else if (tipo == 15)
            {
                SQLquery += "and p.id_parcelamento =" + idParcelamento.ToString();
                SQLquery = @"SELECT l.*
                             FROM siatublu.vi_lancamento l, siatublu.PARC_LANCAMENTO pl
                             WHERE l.id_lancamento = pl.id_lancamento and pl.ID_PARCELAMENTO = " + idParcelamento.ToString();
            }

            IQuery query = ConnectionFactory.Instance().
                 Session.
                 GetCurrentSession().
                 CreateSQLQuery(SQLquery.ToString()).
                    AddEntity(typeof(LancamentoCDL));

            return query.List<LancamentoCDL>();
        }

        public IList<LancamentoCDL> RetornaLancamentosIdITBI(int idITBI)
        {
            string sql = @"select * from SIATUBLU.VI_LANCAMENTO l 
                              where l.ID_ITBI =" + idITBI.ToString();
            return ExecutaSqlQuery(sql);
        }
        public LancamentoCDL GetLancamentoIdITBI(int idITBI)
        {
            string sql = @"select * from SIATUBLU.VI_LANCAMENTO l 
                              where l.ID_ITBI =" + idITBI.ToString();
            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            return query.UniqueResult<LancamentoCDL>();
        }

        public int? RetornaIdLancamentoImovel(int idImovel, int exercicio)
        {
            var lista = ExecutaSqlQueryAsHashtable("select lanc.id_lancamento from siatublu.lancamento lanc where lanc.id_tributo = 1 and lanc.id_imovel = " + idImovel + " and lanc.exercicio = " + exercicio);
            if (lista != null)
                return int.Parse(lista.First()["ID_LANCAMENTO"].ToString());
            else
                return null;
                //throw new Exception("Não foi possivel recuperar o lancamento do imovel " + idImovel);
        }

        public int RetornaIdLancamentoIdPessoa(int idPessoa, int exercicio, int idTributo)
        {
            string sql = @"select lanc.id_lancamento 
                            from siatublu.lancamento lanc
                        where 
                            lanc.id_pessoa = " + idPessoa +
                            " and lanc.exercicio = " + exercicio +
                            " and lanc.id_tributo = " + idTributo +
                            " and lanc.ID_ORIGEM_LANCAMENTO = 1";
            var lista = ExecutaSqlQueryAsHashtable(sql);
            return int.Parse(lista.First()["ID_LANCAMENTO"].ToString());

        }
    }

    public enum SituacaoMotivoLancamento
    {
        AtivoEmAberto = 0,
        InativoPaga = 1,
        InativoCancelada = 2,
        NaoEncontrado = 3
    }
}