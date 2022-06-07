using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.DAL;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Faema.Termo;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
namespace FEESC.Model.BLL.Siatu
{
    public class LancamentoSiatuBLL : GenericBLL<LancamentoSiatuCDL>
    {

        public IList<LancamentoSiatuCDL> GetLancamentosDAParcelados(int idDAParcelamento)
        {
            return ExecutaSqlQuery(string.Format(@"SELECT L.*
                                                  FROM SIATUBLU.LANCAMENTO L
                                                  INNER JOIN SIATUBLU.DA_PARC_LANC DPL
                                                     ON SIATUBLU.DPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                                                  INNER JOIN SIATUBLU.DA_PARCELAMENTO DP
                                                     ON DP.ID_DA_PARCELAMENTO = DPL.ID_DA_PARCELAMENTO  
                                                  WHERE DP.ID_DA_PARC_SITUACAO = 1
                                                   AND SIATUBLU.PK_SIATU.TO_REAL(SIATUBLU.PK_LANC_SALDO.FC_SALDOTOTAL(L.ID_LANCAMENTO)) > 0
                                                    AND DPL.ID_DA_PARCELAMENTO = {0}", idDAParcelamento));
        }

        public IList<LancamentoSiatuCDL> GetLancamentosISSParcelados(int idISSParcelamento)
        {
            return ExecutaSqlQuery(string.Format(@"SELECT L.*
                                                  FROM SIATUBLU.LANCAMENTO L
                                                  INNER JOIN SIATUBLU.ISS_PARC_LANC IPL
                                                     ON IPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                                                  INNER JOIN SIATUBLU.ISS_PARCELAMENTO IP
                                                     ON IP.ID_ISS_PARCELAMENTO = IPL.ID_ISS_PARCELAMENTO  
                                                  WHERE IP.ID_ISS_PARC_SITUACAO = 1
                                                    AND SIATUBLU.PK_SIATU.TO_REAL(SIATUBLU.PK_LANC_SALDO.FC_SALDOTOTAL(L.ID_LANCAMENTO)) > 0
                                                    AND IPL.ID_ISS_PARCELAMENTO = {0}", idISSParcelamento));
        }

        public LancamentoSiatuCDL RetornaLancamentoPorIdMulta(int idMulta)
        {
            var sql = @"select * from siatublu.lancamento where id_multa = " + idMulta;

            IList<LancamentoSiatuCDL> list = ExecutaSqlQuery(sql);

            if (list != null && list.Count > 0)
                return list[0];
            else
                return null;
        }

        public LancamentoSiatuCDL GetLancamentoITBI(int idItbi)
        {
            string sql = @"SELECT L.*                         
                           FROM SIATUBLU.LANCAMENTO L                             
                           WHERE L.ID_ITBI=" + idItbi.ToString() +
                          " and l.ID_LANCAMENTO_SITUACAO = 1 ";
            IQuery query = this.CurrentSession.
                 CreateSQLQuery(sql.ToString()).
                 AddEntity(typeof(LancamentoSiatuCDL));
            return query.UniqueResult<LancamentoSiatuCDL>();
        }

        public IList<LancamentoSiatuCDL> RetornaLancamentosPorProcesso(int idProcesso)
        {
            string sql = "select * from siatublu.lancamento where id_processo = " + idProcesso;

            return ExecutaSqlQuery(sql);
        }

        public void CancelaLancametoTermoFAEMA(FmTermoCDL termoFAEMA)
        {
            try
            {
                LancamentoSiatuCDL lancamento = SelectByKey(termoFAEMA.Lancamento.Id);
                lancamento.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(2);
                lancamento.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(402);
                Update(lancamento);
            }
            catch (Exception ex)
            {
                throw new Exception("Não foi possível cancelar o lançamento: " + ex.Message);
            }
        }

        private IDbDataParameter GetParametro(IDbCommand cmd, DbType paramType, string paramName,
            object paramValue, ParameterDirection paramDirection = ParameterDirection.Input)
        {
            IDbDataParameter param = cmd.CreateParameter();
            param.ParameterName = paramName;
            param.DbType = paramType;
            param.Direction = paramDirection;
            param.Value = paramValue;

            return param;
        }

        public void InscreveDividaAtivaTermoFAEMA(FmTermoCDL termoFAEMA)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            command.CommandText = "siatublu.pk_divida_ativa.Inscreve_Auto_Infracao";
            command.CommandType = CommandType.StoredProcedure;
            ITransaction transacao = Singleton<LancamentoBLL>.Instance.CurrentSession.Transaction;
            transacao.Enlist(command);

            #region Parametros da procedure
            command.Parameters.Add(GetParametro(command, DbType.Int32, "pidpessoa", termoFAEMA.Pessoa.Id));
            command.Parameters.Add(GetParametro(command, DbType.Int32, "pidusuario", termoFAEMA.UsuarioCriacao.Id));
            command.Parameters.Add(GetParametro(command, DbType.String, "pdataaceite", termoFAEMA.DataAssinatura.Value.ToString("dd/MM/yyyy")));
            command.Parameters.Add(GetParametro(command, DbType.String, "pdatainscricao", termoFAEMA.DataCriacao.Value.ToString("dd/MM/yyyy")));
            command.Parameters.Add(GetParametro(command, DbType.Decimal, "pvalorinscrito", termoFAEMA.Lancamento.ValorLancamentoUfir));
            command.Parameters.Add(GetParametro(command, DbType.Decimal, "pvalorlancado", termoFAEMA.Lancamento.ValorLancamentoUfir));
            command.Parameters.Add(GetParametro(command, DbType.Int32, "pidlancamentoorigem", termoFAEMA.Lancamento.Id));
            command.Parameters.Add(GetParametro(command, DbType.Int32, "pidautoinfracao", DBNull.Value));
            command.Parameters.Add(GetParametro(command, DbType.String, "pobservacao", "INSCRIÇÃO DA TERMO FAEMA (FAEMA WEB)"));
            command.Parameters.Add(GetParametro(command, DbType.Int32, "pidmulta", DBNull.Value));
            command.Parameters.Add(GetParametro(command, DbType.Int32, "PIdFichaHomologado", DBNull.Value));
            #endregion

            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Não foi possível inserir divida ativa.", ex);
            }
        }

        public LancamentoCDL GeraLancamentoTermoFAEMA(PessoaCDL pessoa, DateTime dataAssinatura, double valorTermo)
        {
            LancamentoSiatuCDL lanc = new LancamentoSiatuCDL();
            lanc.DataEmissao = dataAssinatura;
            lanc.DataAceite = dataAssinatura;
            lanc.Exercicio = DateTime.Now.Year;
            lanc.ValorLancamento = DocArrecadacaoBLL.ToUfir(valorTermo, dataAssinatura);
            lanc.Tributo = Singleton<TributoBLL>.Instance.SelectByKey(366);
            lanc.IdPessoa = pessoa.Id;
            lanc.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);
            lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(401);
            lanc.OrigemLancamento = Singleton<OrigemLancamentoBLL>.Instance.SelectByKey(5);
            this.Insert(lanc);
            return Singleton<LancamentoBLL>.Instance.SelectByKey(lanc.Id);
        }

        public LancamentoSiatuCDL GeraLancamentoItbi(
                double pValorLancamento,
                int pIdTributo,
                int? pIdImovel,
                int pIdItbi)
        {
            try
            {
                LancamentoSiatuCDL lanc = new LancamentoSiatuCDL();
                lanc.DataEmissao = DateTime.Parse(DateTime.Now.ToString("dd/MM/yyyy"));
                lanc.DataAceite = DateTime.Parse(DateTime.Now.ToString("dd/MM/yyyy"));
                lanc.Exercicio = DateTime.Now.Year;
                lanc.ValorLancamento = pValorLancamento;
                lanc.Tributo = Singleton<TributoBLL>.Instance.SelectByKey(pIdTributo);
                if (pIdImovel != null)
                    lanc.IdImovel = pIdImovel;
                lanc.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);
                lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(103);
                lanc.IdItbi = pIdItbi;
                lanc.OrigemLancamento = Singleton<OrigemLancamentoBLL>.Instance.SelectByKey(5);
                this.Insert(lanc);
                InseriLancClassContabil(lanc.Id, 0, "RENOVAR ITBI");
                InseriClassContabil(lanc.Id);
                return lanc;
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public void InseriLancClassContabil(int idLancamento, double pValorabatimento, string pTela)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                command.CommandText = "siatublu.PK_CLASS_CONTABIL.PR_INSERE_LANC_CLASS_CONTABIL";
                command.CommandType = CommandType.StoredProcedure;
                ITransaction transacao = Singleton<LancamentoSiatuBLL>.Instance.CurrentSession.Transaction;
                transacao.Enlist(command);
                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pidlancamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idLancamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pValorAbatimento";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = pValorabatimento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pTela";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = pTela;
                command.Parameters.Add(param);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public void InseriClassContabil(int idLancamento)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                command.CommandText = "siatublu.PK_CLASS_CONTABIL.PR_INSERE_CLASS_CONTABIL";
                command.CommandType = CommandType.StoredProcedure;
                ITransaction transacao = Singleton<LancamentoSiatuBLL>.Instance.CurrentSession.Transaction;
                transacao.Enlist(command);

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pidlancamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idLancamento;
                command.Parameters.Add(param);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public IList<LancamentoSiatuCDL> GetLancamentosDividasTributariasPorPessoaImovel(int? idPessoa = null, int? idImovel = null, params int[] idsTributo)
        {
            string paramPessoaImovel = idPessoa.HasValue ? " and v.id_pessoa = " + idPessoa.Value : string.Empty;
            paramPessoaImovel += idImovel.HasValue ? " and v.id_imovel = " + idImovel.Value : string.Empty;
            string sql = string.Format(@"select lanc.* from siatublu.vi_dividas_tributarias_pessoa v
                                         inner join siatublu.lancamento lanc on lanc.id_lancamento = v.id_lancamento
                                         inner join siatublu.tributo trb on trb.id_tributo = v.id_tributo
                                         where nvl(lanc.id_origem_lancamento,1)=1 and 1=1  {0} {1} ", paramPessoaImovel,
                                        idsTributo == null || !idsTributo.Any() ?
                                        string.Empty : string.Format(" and lanc.id_tributo in ({0})", string.Join(",", idsTributo)));

            return ConnectionFactory.Instance().Session.GetCurrentSession().
                CreateSQLQuery(sql).AddEntity(typeof(LancamentoSiatuCDL)).List<LancamentoSiatuCDL>();
        }

        #region Amigos do Batalhão
        // O cara criou o método com letra minúscula... assim n da
        public double retornaValorContribuicaoBatalhaoExercicioAtual(int idPessoa)
        {
            PessoaPjContribuinteCDL pessoa = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(idPessoa);

            if (!pessoa.IdPessoaAtividadeEconomica.HasValue)
                throw new Exception("A pessoa jurídica com o id " + pessoa.Id + " não possui atividade econômica definida");

            return retornaValorContribuicaoBatalhao(pessoa.IdPessoaAtividadeEconomica.Value, DateTime.Now.Year, pessoa.AreaUtilizada);
        }

        public double RetornaValorContribuicaoBatalhao(int idPessoa)
        {
            PessoaPjContribuinteCDL pessoaPj = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(idPessoa);
            if (pessoaPj != null)
            {
                var sql = @"select codigo from siatublu.pessoa_atividade_economica where id_pessoa_atividade_economica = " + pessoaPj.IdPessoaAtividadeEconomica;

                string codigo = ExecutaSqlQueryUniqueResult(sql).ToString().Trim();

                switch (codigo)
                {
                    case "CS":
                    case "VT":
                    case "RC1":
                    case "RC2":
                    case "I":
                        {
                            var area = pessoaPj.AreaUtilizada;

                            if (pessoaPj.IdPessoaAtividadeEconomica == 34)
                                return Singleton<UfirBLL>.Instance.ConverteUfirParaReal(205.2025622069244, DateTime.Now.Year); //R$ 666.43 (2015);
                            else if (area > 150 && area <= 1500)
                                return Singleton<UfirBLL>.Instance.ConverteUfirParaReal(28.17405345187579, DateTime.Now.Year); //R$ 91.50 (2015);
                            else if (area > 1500 && !codigo.Equals("I"))
                                return Singleton<UfirBLL>.Instance.ConverteUfirParaReal(79.2137376068805, DateTime.Now.Year); //R$ 257.26 (2015);
                            else if (area > 1500 && area <= 3000)
                                return Singleton<UfirBLL>.Instance.ConverteUfirParaReal(92.58024755601633, DateTime.Now.Year); //R$ 300.67 (2015);
                            else if (area > 3000 && area <= 15000)
                                return Singleton<UfirBLL>.Instance.ConverteUfirParaReal(205.2025622069244, DateTime.Now.Year); //R$ 666.43 (2015);
                            else if (area > 15000)
                                return Singleton<UfirBLL>.Instance.ConverteUfirParaReal(404.5763284374116, DateTime.Now.Year); //R$ 1313.93 (2015);                                

                            return Singleton<UfirBLL>.Instance.ConverteUfirParaReal(18.7395944599034, DateTime.Now.Year); //R$ 60.86 (2015);
                        }
                    default:
                        {
                            return Singleton<UfirBLL>.Instance.ConverteUfirParaReal(18.7395944599034, DateTime.Now.Year); //R$ 60.86 (2015);
                        }
                }
            }
            else
            {
                PessoaPfContribuinteCDL pessoaPf = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(idPessoa);

                if (pessoaPf.PessoaAtividadeEconomica == 36 || pessoaPf.PessoaAtividadeEconomica == 37)
                    return Singleton<UfirBLL>.Instance.ConverteUfirParaReal(9.991782, DateTime.Now.Year); //R$ 32.45 (2015)
                else
                    return 0;
            }

        }

        public double retornaValorContribuicaoBatalhao(int idPessoaAtividadeEconomica, int exercicio, double areaUtilizada)
        {
            /*IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();

            command.CommandText = "siatublu.pk_iss_tll.CalculaTLL_2008(" +
                idPessoaAtividadeEconomica + ", " +
                areaUtilizada + ", " +
                exercicio + ", NULL" +
                ")";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter paramRetorno = command.CreateParameter();
            paramRetorno.ParameterName = "retorno";
            paramRetorno.DbType = DbType.Double;
            paramRetorno.Direction = ParameterDirection.ReturnValue;
            command.Parameters.Add(paramRetorno);

            if (Singleton<LancamentoSiatuBLL>.Instance.CurrentSession.Transaction != null)
                Singleton<LancamentoSiatuBLL>.Instance.CurrentSession.Transaction.Enlist(command);
            command.ExecuteNonQuery();

            return Convert.ToDouble(paramRetorno.Value);*/

            var sql = @"select siatublu.pk_iss_tll.CalculaTLL_2008({0}, {1}, {2}, NULL) from dual";

            sql = String.Format(sql, idPessoaAtividadeEconomica.ToString(), areaUtilizada.ToString(), exercicio.ToString());

            return Convert.ToDouble(ExecutaSqlQueryUniqueResult(sql));
        }

        public LancamentoSiatuCDL retornaLancamentoContribuicaoBatalhaoPessoa(int idPessoa, int exercicio)
        {
            string sql = @"select *
                              from siatublu.lancamento l
                             where l.id_pessoa = " + idPessoa + @"
                               and l.id_tributo = 354
                               and l.exercicio = " + exercicio + @"
                               and ((l.id_lancamento_situacao = 1 and l.id_lancamento_situacao_motivo = 1) 
                                    or
                                   (l.id_lancamento_situacao = 2 and l.id_lancamento_situacao_motivo = 2))";

            IList<LancamentoSiatuCDL> lista = ExecutaSqlQuery(sql);
            if (lista.Count > 0)
                return lista[0];
            else
                return null;
        }

        public LancamentoSiatuCDL InserirLancamentoContribuicaoBatalhao(int idPessoa, int exercicio, double valorUfir)
        {
            ////verificar se a pessoa já possui lançamento aberto ou pago
            //LancamentoCDL lancamentoExistente = retornaLancamentoContribuicaoBatalhaoPessoa(idPessoa, exercicio);
            //if (lancamentoExistente != null) { 

            //}

            //calcular a data de vencimento
            //DateTime dataVencimento = DateTime.Now.Date.AddDays(30);
            //if (dataVencimento < new DateTime(exercicio, 4, 30))
            //    dataVencimento = new DateTime(exercicio, 4, 30); //a menor data de vencimento deve ser 30 de abril do exercício atual
            //else if (dataVencimento.Year > DateTime.Now.Year)
            //    dataVencimento = new DateTime(DateTime.Now.Year, 12, 31); //a maior data de vencimento deve ser 31 de dezembro do exercício atual
            //else
            //    dataVencimento = DateTime.Now.Date.AddDays(30);

            //dataVencimento = Singleton<DocArrecadacaoBLL>.Instance.DiaUtilMes(dataVencimento);

            //inserir o lançamento 
            LancamentoSiatuCDL lancamento = new LancamentoSiatuCDL();
            lancamento.IdPessoa = idPessoa;
            lancamento.Tributo = Singleton<TributoBLL>.Instance.SelectByKey(354);
            lancamento.ValorLancamento = valorUfir;
            lancamento.Exercicio = exercicio;
            lancamento.DataEmissao = DateTime.Now.Date;
            lancamento.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);
            lancamento.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(1);

            Singleton<LancamentoSiatuBLL>.Instance.Insert(lancamento);

            // lançamento componente class contabel -- neto

            InseriLancClassContabil(lancamento.Id, 0, "");

            //recuperar Receita Conta da tabela Tributo_class_contabil
            var tributoClassContabil = Singleton<TributoClassContabilBLL>.Instance.GetClassContabilTributo(exercicio, lancamento.Tributo);

            //lançamento componente
            LancamentoComponenteCDL componente = new LancamentoComponenteCDL();
            componente.Descricao = tributoClassContabil.ContaReceitaPrincipal.Descricao;
            componente.IdLancamento = lancamento.Id;
            componente.Percentual = 100;
            componente.Valor = valorUfir;
            componente.IdReceitaConta = tributoClassContabil.ContaReceitaPrincipal.Id;

            Singleton<LancamentoComponenteBLL>.Instance.Insert(componente);

            return lancamento;
        }

        #endregion
    }
}
