using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using FEESC.Framework.DAL;
using System.Data;
using FEESC.Framework.CDL;
using FEESC.Framework;
using System.Linq;

namespace FEESC.Model.BLL.Siatu
{
    public class ViParcelamentosAbertoPessoaBLL : GenericBLL<ViParcelamentosAbertoPessoaCDL>
    {

        public IList<ViParcelamentosAbertoPessoaCDL> GetParcelamentosAbertoPorPessoa(int idPessoa)
        {
            String SQLquery = @" select v.* from siatublu.vi_parcelamentos_aberto_pessoa v
                                    where v.id_pessoa = " + idPessoa.ToString() + "order by v.tributo";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViParcelamentosAbertoPessoaCDL));

            IList<ViParcelamentosAbertoPessoaCDL> list = query.List<ViParcelamentosAbertoPessoaCDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        //Criado para cancelar um parcelamento de dívida ativa, poderá ser feito pelo idLancamento ou direto pelo id parcelamento DA - Criado em 05/05/2017
        public void CancelarParcelamentoDA(int idTributo, int? idUsuarioSiatu, string obsParcelamento,
            string obsLancOcorrencia, ITransaction trans,
            int? idLancamento = null, int? idDaParcelamento = null)
        {
            IList<LancamentoSiatuCDL> lancamentos = new List<LancamentoSiatuCDL>();
            UsuarioCDL usuario = idUsuarioSiatu.HasValue ? Singleton<UsuarioBLL>.Instance.SelectByKey(idUsuarioSiatu.Value) : null;
            ISSParcelamentoCDL issParc = null;
            DaParcelamentoCDL daParc = null;
            if (idLancamento.HasValue)
            {
                if (idTributo.Equals(16) || idTributo.Equals(174) || idTributo.Equals(173)) //ISS - NOTIFICACAO
                {
                    issParc = Singleton<ISSParcelamentoBLL>.Instance.GetISSParcelamentoByLancamento(idLancamento.Value);
                    if (issParc != null)
                    {
                        lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosISSParcelados(issParc.Id);
                    }
                }
                else
                {
                    daParc = Singleton<DaParcelamentoBLL>.Instance.GetDAParcelamentoByLancamento(idLancamento.Value);
                    if (daParc != null)
                    {
                        lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosDAParcelados(daParc.Id);
                    }
                }
            }
            else if (idDaParcelamento.HasValue)
            {
                if (idTributo.Equals(16) || idTributo.Equals(174) || idTributo.Equals(173)) //ISS - NOTIFICACAO
                {
                    lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosISSParcelados(idDaParcelamento.Value);
                }
                else
                {
                    lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosDAParcelados(idDaParcelamento.Value);
                }
            }
            else
            {
                throw new Exception("Nenhum parâmetro de parcelamento ou lançamento foi enviado.");
            }

            foreach (LancamentoSiatuCDL lanc in lancamentos)
            {
                //INSERE LANCAMENTO OCORRENCIA
                LancamentoOcorrenciaCDL lancOcorrencia = new LancamentoOcorrenciaCDL();
                lancOcorrencia.Lancamento = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(lanc.Id);
                lancOcorrencia.LancamentoSituacaoMotivo = lanc.LancamentoSituacaoMotivo;
                lancOcorrencia.Usuario = usuario;
                lancOcorrencia.DataOcorrencia = DateTime.Now;
                lancOcorrencia.DataInicio = DateTime.Now;
                lancOcorrencia.DataFim = DateTime.Now;
                lancOcorrencia.Observacoes = obsLancOcorrencia;//"ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2021";
                Singleton<LancamentoOcorrenciaBLL>.Instance.Insert(lancOcorrencia);

                lanc.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO
                if (idTributo.Equals(16) || idTributo.Equals(174) || idTributo.Equals(173)) //ISS - NOTIFICACAO
                {
                    //ATUALIZA PARA EM ABERTO O LANCAMENTO
                    lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(1);//EM ABERTO

                    Singleton<TributoClassContabilBLL>.Instance.PrCancelaLancClassContabil(lanc.Id, 3, "", trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrCancelaClassContabil(lanc.Id, 3, trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrInsereLancClassContabil(lanc.Id, 0, "", trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrInsereClassContabil(lanc.Id, trans);
                }
                else
                {
                    LancamentoOcorrenciaCDL lancOcorr = Singleton<LancamentoOcorrenciaBLL>.Instance.GetUltimaOcorrenciaLancada(lanc.Id);
                    int[] arrayIdsProtesto = new int[] { 381, 382, 383 };
                    if (arrayIdsProtesto.Any(id => id.Equals(lancOcorr.LancamentoSituacaoMotivo.Id)))
                    {
                        switch (lancOcorr.LancamentoSituacaoMotivo.Id)
                        {
                            case 381: //ENVIADO CARTÓRIO BUCH
                                lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(322);//PROTESTO CARTÓRIO BUCH
                                break;
                            case 382://ENVIADO CARTÓRIO MARGARIDA
                                lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(342);//PROTESTO CARTÓRIO MARGARIDA
                                break;
                            case 383://ENVIADO CARTÓRIO NÓBREGA
                                lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(341);//PROTESTO CARTÓRIO NÓBREGA
                                break;
                        }
                    }
                    else if (Singleton<LancamentoBLL>.Instance.ExisteExecucaoFiscalLancamento(lanc.Id, daParc.Id))
                    {
                        lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(3);//AJUIZADO
                    }
                    else if (Singleton<LancamentoBLL>.Instance.ExisteCDAEmitidaLancamento(lanc.Id, daParc.Id))
                    {
                        lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(6);//EMITIDO CDA
                    }

                    Singleton<TributoClassContabilBLL>.Instance.PrCancelaLancClassContabil(lanc.Id, 5, "", trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrCancelaClassContabil(lanc.Id, 5, trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrInsereLancClassContabil(lanc.Id, 0, "", trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrInsereClassContabil(lanc.Id, trans);
                }
                Singleton<LancamentoSiatuBLL>.Instance.Update(lanc);
            }

            if (issParc != null)
            {
                lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosISSParcelados(issParc.Id);
                ISSParcOcorrenciaCDL issParcOcorrencia = new ISSParcOcorrenciaCDL();
                issParcOcorrencia.DataOcorrencia = DateTime.Now;
                issParcOcorrencia.ISSParcelamento = issParc;
                issParcOcorrencia.Observacoes = obsParcelamento;//"PARCELAMENTO CANCELADO POR ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2017";
                issParcOcorrencia.Usuario = usuario;
                issParcOcorrencia.ISSParcSituacao = issParc.ISSParcSituacao;
                issParcOcorrencia.ISSParcSituacaoMotivo = issParc.ISSParcSituacaoMotivo;
                Singleton<ISSParcOcorrenciaBLL>.Instance.Insert(issParcOcorrencia);

                issParc.ISSParcSituacao = Singleton<ISSParcSituacaoBLL>.Instance.SelectByKey(3); //CANCELADO
                issParc.ISSParcSituacaoMotivo = Singleton<ISSParcSituacaoMotivoBLL>.Instance.SelectByKey(23); //INCLUSÃO PROGRAMA RENOVAR BLUMENAU
                Singleton<ISSParcelamentoBLL>.Instance.Update(issParc);
            }
            else if (daParc != null)
            {
                lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosDAParcelados(daParc.Id);
                DaParcOcorrenciaCDL daParcOcorrencia = new DaParcOcorrenciaCDL();
                daParcOcorrencia.DaParcelamento = daParc;
                daParcOcorrencia.DaParcSituacao = daParc.DaParcSituacao;
                daParcOcorrencia.DaParcSituacaoMotivo = daParc.DaParcSituacaoMotivo;
                daParcOcorrencia.DataOcorrencParc = DateTime.Now;
                daParcOcorrencia.Usuario = usuario;
                daParcOcorrencia.Observacoes = obsParcelamento;//"PARCELAMENTO CANCELADO POR ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2017";
                Singleton<DaParcOcorrenciaBLL>.Instance.Insert(daParcOcorrencia);

                daParc.DaParcSituacao = Singleton<DaParcSituacaoBLL>.Instance.SelectByKey(3); //CANCELADO
                daParc.DaParcSituacaoMotivo = Singleton<DaParcSituacaoMotivoBLL>.Instance.SelectByKey(166);//INCLUSÃO PROGRAMA RENOVAR BLUMENAU
                Singleton<DaParcelamentoBLL>.Instance.Update(daParc);
            }


        }


        public void CancelarLancamentoDA(int idTributo, int? idUsuarioSiatu, string obsParcelamento,
            string obsLancOcorrencia, ITransaction trans,
            int? idLancamento = null, int? idDaParcelamento = null)
        {
            #region GetLançamentos
            IList<LancamentoSiatuCDL> lancamentos = new List<LancamentoSiatuCDL>();
            UsuarioCDL usuario = idUsuarioSiatu.HasValue ? Singleton<UsuarioBLL>.Instance.SelectByKey(idUsuarioSiatu.Value) : null;
            ISSParcelamentoCDL issParc = null;
            DaParcelamentoCDL daParc = null;
            if (idLancamento.HasValue)
            {
                if (idTributo.Equals(16) || idTributo.Equals(174) || idTributo.Equals(173)) //ISS - NOTIFICACAO
                {
                    issParc = Singleton<ISSParcelamentoBLL>.Instance.GetISSParcelamentoByLancamento(idLancamento.Value);
                    if (issParc != null)
                    {
                        lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosISSParcelados(issParc.Id);
                    }
                }
                else
                {
                    daParc = Singleton<DaParcelamentoBLL>.Instance.GetDAParcelamentoByLancamento(idLancamento.Value);
                    if (daParc != null)
                    {
                        lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosDAParcelados(daParc.Id);
                    }
                    else
                    {
                        lancamentos.Add(Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(Convert.ToInt32(idLancamento.Value)));
                    }
                }
            }
            else if (idDaParcelamento.HasValue)
            {
                if (idTributo.Equals(16) || idTributo.Equals(174) || idTributo.Equals(173)) //ISS - NOTIFICACAO
                {
                    lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosISSParcelados(idDaParcelamento.Value);
                }
                else
                {
                    lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosDAParcelados(idDaParcelamento.Value);
                }
            }
            else
            {
                throw new Exception("Nenhum parâmetro de parcelamento ou lançamento foi enviado.");
            }

            //Tentar pegar os parcelamentos, se nao tiver nenhum é pq é a vista
            if ((issParc == null) && (daParc == null) && (lancamentos.Count < 1))
                lancamentos.Add(Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(Convert.ToInt32(idLancamento.Value)));


            #endregion




            foreach (LancamentoSiatuCDL lanc in lancamentos)
            {
                //INSERE LANCAMENTO OCORRENCIA
                LancamentoOcorrenciaCDL lancOcorrencia = new LancamentoOcorrenciaCDL();
                lancOcorrencia.Lancamento = Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(lanc.Id);
                lancOcorrencia.LancamentoSituacaoMotivo = lanc.LancamentoSituacaoMotivo;
                lancOcorrencia.Usuario = usuario;
                lancOcorrencia.DataOcorrencia = DateTime.Now;
                lancOcorrencia.DataInicio = DateTime.Now;
                lancOcorrencia.DataFim = DateTime.Now;
                lancOcorrencia.Observacoes = obsLancOcorrencia;//"ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2021";
                Singleton<LancamentoOcorrenciaBLL>.Instance.Insert(lancOcorrencia);

                lanc.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(2);//INATIVO - Definido para 2021

                if (idTributo.Equals(16) || idTributo.Equals(174) || idTributo.Equals(173)) //ISS - NOTIFICACAO
                {
                    //Foi definido para 2021 que ao parcelar deve-se cancelar o lançamento.
                    //ATUALIZA PARA EM ABERTO O LANCAMENTO
                    lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(4);//Cancelada

                    Singleton<TributoClassContabilBLL>.Instance.PrCancelaLancClassContabil(lanc.Id, 3, "", trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrCancelaClassContabil(lanc.Id, 3, trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrInsereLancClassContabil(lanc.Id, 0, "", trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrInsereClassContabil(lanc.Id, trans);
                }
                else
                {
                    LancamentoOcorrenciaCDL lancOcorr = Singleton<LancamentoOcorrenciaBLL>.Instance.GetUltimaOcorrenciaLancada(lanc.Id);
                    int[] arrayIdsProtesto = new int[] { 381, 382, 383 };
                    if (arrayIdsProtesto.Any(id => id.Equals(lancOcorr.LancamentoSituacaoMotivo.Id)))
                    {
                        switch (lancOcorr.LancamentoSituacaoMotivo.Id)
                        {
                            case 381: //ENVIADO CARTÓRIO BUCH
                                lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(322);//PROTESTO CARTÓRIO BUCH
                                break;
                            case 382://ENVIADO CARTÓRIO MARGARIDA
                                lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(342);//PROTESTO CARTÓRIO MARGARIDA
                                break;
                            case 383://ENVIADO CARTÓRIO NÓBREGA
                                lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(341);//PROTESTO CARTÓRIO NÓBREGA
                                break;
                        }
                    }
                    else if (daParc != null)
                    {
                        if (Singleton<LancamentoBLL>.Instance.ExisteExecucaoFiscalLancamento(lanc.Id, daParc.Id))
                        {
                            lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(3);//AJUIZADO
                        }
                        else if (Singleton<LancamentoBLL>.Instance.ExisteCDAEmitidaLancamento(lanc.Id, daParc.Id))
                        {
                            lanc.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(6);//EMITIDO CDA
                        }
                    }

                    Singleton<TributoClassContabilBLL>.Instance.PrCancelaLancClassContabil(lanc.Id, 5, "", trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrCancelaClassContabil(lanc.Id, 5, trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrInsereLancClassContabil(lanc.Id, 0, "", trans);
                    Singleton<TributoClassContabilBLL>.Instance.PrInsereClassContabil(lanc.Id, trans);
                }
                Singleton<LancamentoSiatuBLL>.Instance.Update(lanc);
            }

            if (issParc != null)
            {
                lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosISSParcelados(issParc.Id);
                ISSParcOcorrenciaCDL issParcOcorrencia = new ISSParcOcorrenciaCDL();
                issParcOcorrencia.DataOcorrencia = DateTime.Now;
                issParcOcorrencia.ISSParcelamento = issParc;
                issParcOcorrencia.Observacoes = obsParcelamento;//"PARCELAMENTO CANCELADO POR ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2017";
                issParcOcorrencia.Usuario = usuario;
                issParcOcorrencia.ISSParcSituacao = issParc.ISSParcSituacao;
                issParcOcorrencia.ISSParcSituacaoMotivo = issParc.ISSParcSituacaoMotivo;
                Singleton<ISSParcOcorrenciaBLL>.Instance.Insert(issParcOcorrencia);

                issParc.ISSParcSituacao = Singleton<ISSParcSituacaoBLL>.Instance.SelectByKey(3); //CANCELADO
                issParc.ISSParcSituacaoMotivo = Singleton<ISSParcSituacaoMotivoBLL>.Instance.SelectByKey(23); //INCLUSÃO PROGRAMA RENOVAR BLUMENAU
                Singleton<ISSParcelamentoBLL>.Instance.Update(issParc);
            }
            else if (daParc != null)
            {
                lancamentos = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentosDAParcelados(daParc.Id);
                DaParcOcorrenciaCDL daParcOcorrencia = new DaParcOcorrenciaCDL();
                daParcOcorrencia.DaParcelamento = daParc;
                daParcOcorrencia.DaParcSituacao = daParc.DaParcSituacao;
                daParcOcorrencia.DaParcSituacaoMotivo = daParc.DaParcSituacaoMotivo;
                daParcOcorrencia.DataOcorrencParc = DateTime.Now;
                daParcOcorrencia.Usuario = usuario;
                daParcOcorrencia.Observacoes = obsParcelamento;//"PARCELAMENTO CANCELADO POR ADESÃO AO PROGRAMA RENOVAR BLUMENAU 2017";
                Singleton<DaParcOcorrenciaBLL>.Instance.Insert(daParcOcorrencia);

                daParc.DaParcSituacao = Singleton<DaParcSituacaoBLL>.Instance.SelectByKey(3); //CANCELADO
                daParc.DaParcSituacaoMotivo = Singleton<DaParcSituacaoMotivoBLL>.Instance.SelectByKey(166);//INCLUSÃO PROGRAMA RENOVAR BLUMENAU
                Singleton<DaParcelamentoBLL>.Instance.Update(daParc);
            }


        }


        public void CancelaDaParcelamento(int idParcelamento, int idUsuario, int idTributo, string NomeUsuario)
        {
            ITransaction transc = CurrentSession.BeginTransaction();
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);

                if (idUsuario == 0)
                {
                    //SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    idUsuario = 110376;//PORTAL DO CIDADÃO //int.Parse(usuario.IdUsuarioSiatu);
                }

                command.CommandText = "SIATUBLU.PK_LANC_SALDO.PR_CANCELA_PARCELAMENTO_DA";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pidusuario";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = idUsuario;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pid_da_parcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pidTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idTributo;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pNomeUsuario";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (NomeUsuario == null)
                    param.Value = DBNull.Value;
                else
                    param.Value = NomeUsuario;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();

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

        public void AtualizaFichaHomologado(int idLancamento, string dataReferencia)
        {
            ITransaction transc = CurrentSession.BeginTransaction();
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);

                command.CommandText = "SIATUBLU.PK_LANC_SALDO.pr_ReajustaSaldoISSHomologado";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pidLancamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idLancamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pDataReferencia";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = dataReferencia;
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
    }
}
