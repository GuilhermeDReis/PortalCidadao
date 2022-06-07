using System;
using System.Data;
using System.Data.Common;
using System.Configuration;
using System.Web;
using NHibernate;
using FEESC.Framework.CDL;
using FEESC.Framework.DAL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using System.Collections;
using FEESC.Framework.Util;
using FEESC.Framework;
using System.Text;
using System.Data.OracleClient;
using NHibernate.Criterion;
using System.Linq;

namespace FEESC.Model.BLL.Siatu
{
    public class WebCNDBLLWandall : GenericBLL<WebCNDCDL>
    {

        public WebCNDCDL SelectConfirmacao(String NumeroCND, String AssinaturaDigital, DateTime DataEmissao)
        {
            DateTime DataEmissao2 = new DateTime(DataEmissao.Year, DataEmissao.Month, DataEmissao.Day, 23, 59, 59);

            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("NumeroCND", NumeroCND));
            criteria.Add(Expression.Like("AssinaturaDigital", AssinaturaDigital.ToUpper() + "%"));
            criteria.Add(Expression.Between("DataEmissao", DataEmissao, DataEmissao2));
            IList<WebCNDCDL> list = criteria.List<WebCNDCDL>();
            if (list.Count > 0)
                return list[0];
            else
                return null;
        }

        public IList ConsultaDebitosCNDPessoa(IList<ViPessoaTodasCDL> listaPessoas)
        {
            var idsPessoas = string.Join(",", listaPessoas.Select(x => x.Id));
            IList lista = ConsultarDebitosCNDPorWhere("ID_PESSOA IN (" + idsPessoas + ")");

            //IdTipoCertidao = 0;
            //if (lista.Count == 0)
            //    IdTipoCertidao = 1; // "Certidão Negativa de Débito"
            //else
            //{
            //    //Como é possível escolher na tela qual é o tipo da certidão, não em por que fazer esse
            //    if (deveBuscarTipoCertidao)
            //        IdTipoCertidao = BuscarIdTipoCertidaoPelaSituacaoCND(0, listaPessoas);
            //}
            return lista;
        }
        public IList ConsultaDebitosCNDImovel(int IdImovel)
        {
            IList lista = ConsultarDebitosCNDPorWhere("ID_IMOVEL = " + IdImovel.ToString());
            //IdTipoCertidao = 0;
            //if (lista.Count == 0)
            //    IdTipoCertidao = 1; // "Certidão Negativa de Débito"
            //else
            //{
            //    IdTipoCertidao = BuscarIdTipoCertidaoPelaSituacaoCND(IdImovel, null);
            //}
            return lista;
        }
        private IList ConsultarDebitosCNDPorWhere(string where)
        {
            String textoSQL = "SELECT ORIGEM, ID_TRIBUTO, ID_PESSOA, ID_IMOVEL, SIGLA, " +
                              "   ID_LANCAMENTO, EXERCICIO, ID_LANCAMENTO_SITUACAO_MOTIVO, " +
                              "   ID_PARCELA, NRO_PARCELA, DATA_VENCIMENTO, DATA_PAGAMENTO, " +
                              "   VALOR_PARCELA, EH_DIVIDA_ATIVA, NOTIFICACAO, TERMO, " +
                              "   NUMERO_CADASTRO, NRO_PROCESSO_JUDICIAL, ID_ORIGEM " +
                              "FROM siatublu.VI_CERTIDAO WHERE " + where +
                              " ORDER BY EXERCICIO, SIGLA, DATA_VENCIMENTO, ID_LANCAMENTO, NRO_PARCELA";
            IList lista = CurrentSession.CreateSQLQuery(textoSQL)
                            .AddScalar("ORIGEM", NHibernateUtil.String)
                            .AddScalar("ID_TRIBUTO", NHibernateUtil.Int64)
                            .AddScalar("ID_PESSOA", NHibernateUtil.Int64)
                            .AddScalar("ID_IMOVEL", NHibernateUtil.Int64)
                            .AddScalar("SIGLA", NHibernateUtil.String)
                            .AddScalar("ID_LANCAMENTO", NHibernateUtil.Int64)
                            .AddScalar("EXERCICIO", NHibernateUtil.Int64)
                            .AddScalar("ID_LANCAMENTO_SITUACAO_MOTIVO", NHibernateUtil.Int64)
                            .AddScalar("ID_PARCELA", NHibernateUtil.Int64)
                            .AddScalar("NRO_PARCELA", NHibernateUtil.Int64)
                            .AddScalar("DATA_VENCIMENTO", NHibernateUtil.DateTime)
                            .AddScalar("DATA_PAGAMENTO", NHibernateUtil.DateTime)
                            .AddScalar("VALOR_PARCELA", NHibernateUtil.Double)
                            .AddScalar("EH_DIVIDA_ATIVA", NHibernateUtil.String)
                            .AddScalar("NOTIFICACAO", NHibernateUtil.String)
                            .AddScalar("TERMO", NHibernateUtil.String)
                            .AddScalar("NUMERO_CADASTRO", NHibernateUtil.String)
                            .AddScalar("NRO_PROCESSO_JUDICIAL", NHibernateUtil.String)
                            .AddScalar("ID_ORIGEM", NHibernateUtil.Int64)
                            .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                            .List();
            return lista;
        }

        private int BuscarIdTipoCertidao(int IdImovel, IList<ViPessoaTodasCDL> listaPessoas)
        {
            int IdTipoCertidao = 1;
            //****** Regra de negócio migrada para PK_DIVIDA_ATIVA para uso comum entre Siatu e Portal - José 16/04/2012 *****
            string retornoSituacao = "1";
            if (IdImovel == 0)
            {
                //Pega situação CND por pessoa
                foreach (ViPessoaTodasCDL pes in listaPessoas)
                {
                    string retornoCndPessoa = ObterSituacaoCnd(0, pes.Id);

                    if (retornoCndPessoa == "0")
                    {
                        retornoSituacao = retornoCndPessoa;
                        break;
                    }
                    else if (Convert.ToInt32(retornoCndPessoa) > 1)
                        retornoSituacao = retornoCndPessoa;
                }
            }
            else
                //Pega situação CND por Imóvel
                retornoSituacao = ObterSituacaoCnd(IdImovel, 0);
            switch (retornoSituacao)
            {
                case ("0"):
                    IdTipoCertidao = 2; // "Certidão Positiva de Débito"
                    break;
                case ("2"):
                    IdTipoCertidao = 4; // "Certidão Positiva de Débito com Exigibilidade Suspensa "
                    break;
                case ("3"):
                    IdTipoCertidao = 3;//"Certidão Positiva de Débito com efeito de Negativa"
                    break;
                default:
                    IdTipoCertidao = 1; // Negativa quando há IF_ISS_DOC com a ORIGEM igual a 2 ou 3 - OC:49432 - Ademir           
                    break;
            }
            return IdTipoCertidao;
        }

        private string ObterSituacaoCnd(int IdImovel, int idPessoa)
        {
            ITransaction transacao = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transacao != null)
                transacao.Enlist(command);
            command.CommandText = "Siatublu.PK_DIVIDA_ATIVA.Fc_retorna_situacao_cnd";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "pidimovel";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = IdImovel;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pidpessoa";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa.ToString();
            command.Parameters.Add(param);

            IDbDataParameter paramOut = command.CreateParameter();
            paramOut.ParameterName = "Resultado";
            paramOut.DbType = DbType.String;
            paramOut.Size = 10;
            paramOut.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramOut);

            command.ExecuteNonQuery();

            transacao.Commit();

            return paramOut.Value.ToString();
        }

        //        private Boolean CarneNaoVencidos(Int64 idCarne)
        //        {
        //            String sql = @" select sum(a.qtd + b.qtd) as qtd from
        //                            (SELECT DISTINCT count(c.id_carne) as qtd
        //                                       FROM siatublu.lancamento l,
        //                                            siatublu.carne_lancamento cl,
        //                                            siatublu.carne c,
        //                                            siatublu.parcela p
        //                                      WHERE l.id_lancamento = cl.id_lancamento
        //                                        AND cl.id_carne = c.id_carne
        //                                        AND p.id_carne = c.id_carne
        //                                        AND p.tipo_parcela <> 1
        //                                        AND c.id_carne = :pid_carne
        //                                        AND NOT EXISTS (
        //                                               SELECT *
        //                                                 FROM siatublu.parcela parc
        //                                                WHERE parc.id_parcela = p.id_parcela
        //                                                  AND parc.data_vencimento < TRUNC (SYSDATE)
        //                                                  AND parc.valor_pago IS NULL)) a,
        //                            (SELECT DISTINCT count(c.id_carne) as qtd
        //                                       FROM siatublu.if_iss_doc i,
        //                                            siatublu.lancamento l,
        //                                            siatublu.carne_lancamento cl,
        //                                            siatublu.carne c
        //                                      WHERE i.id_if_iss_doc = l.id_if_iss_doc
        //                                        AND l.id_lancamento = cl.id_lancamento
        //                                        AND cl.id_carne = c.id_carne
        //                                        AND c.id_carne = :pid_carne
        //                                        AND i.data_vencimento >= TRUNC (SYSDATE)) b ";

        //            Object quant = CurrentSession.CreateSQLQuery(sql)
        //                                .AddScalar("qtd", NHibernateUtil.Int32)
        //                                .SetInt64("pid_carne", idCarne)
        //                                .UniqueResult();
        //            if (Convert.ToInt32(quant) > 0)
        //                return true;
        //            else
        //                return false;
        //        }

        //        private Boolean LancNaoVencidos(Int64 idLanc)
        //        {
        //            String sql = @" SELECT COUNT(*) as qtd 
        //                              FROM SIATUBLU.IF_ISS_DOC I,
        //                                   SIATUBLU.LANCAMENTO L 
        //                             WHERE I.ID_IF_ISS_DOC = L.ID_IF_ISS_DOC 
        //                               AND L.ID_LANCAMENTO = :pid_lancamento
        //                               AND I.DATA_VENCIMENTO >= TRUNC(SYSDATE) ";

        //            Object quant = CurrentSession.CreateSQLQuery(sql)
        //                                .AddScalar("qtd", NHibernateUtil.Int32)
        //                                .SetInt64("pid_lancamento", idLanc)
        //                                .UniqueResult();
        //            if (Convert.ToInt32(quant) > 0)
        //                return true;
        //            else
        //                return false;
        //        }

        //        private Boolean IssNaoVencidos(Int64 idIss)
        //        {
        //            String sql = @" select count(*) as qtd
        //                              from siatublu.parcela p
        //                             where p.id_iss_parcelamento = :pid_iss
        //                               and not exists (select 0 from siatublu.parcela par 
        //                                                where p.id_parcela = par.id_parcela                    
        //                                                  and par.data_pagamento is null 
        //                                                  and par.data_vencimento < trunc(sysdate))
        //                               and p.data_vencimento >= trunc(sysdate)";

        //            Object quant = CurrentSession.CreateSQLQuery(sql)
        //                                .AddScalar("qtd", NHibernateUtil.Int32)
        //                                .SetInt64("pid_iss", idIss)
        //                                .UniqueResult();
        //            if (Convert.ToInt32(quant) > 0)
        //                return true;
        //            else
        //                return false;
        //        }

        //        private Boolean ExisteCarneParcelaUnicaNaoVencida(Int64 idCarne)
        //        {
        //            String textoSQL = @" select parc.* " +
        //                               " from siatublu.parcela parc " +
        //                               " where parc.id_carne = " + idCarne.ToString() +
        //                               "   and parc.data_vencimento >= trunc(sysdate) and parc.tipo_parcela = 1 " +
        //                               "  union all " +
        //                               " select parc.*  " +
        //                               "   from siatublu.parcela parc, siatublu.carne_lancamento cl, siatublu.lancamento l " +
        //                               "  where parc.ID_CARNE = cl.id_carne " +
        //                               "    and cl.id_lancamento = l.id_lancamento " +
        //                               "    and l.id_tributo in (22,173,174) and parc.data_vencimento >= trunc(sysdate) " +       ///ITBI
        //                               "    and parc.id_carne = " + idCarne.ToString();


        //            IQuery query = this.CurrentSession.
        //                CreateSQLQuery(textoSQL.ToString()).
        //                AddEntity(typeof(ParcelaCDL));

        //            if (query.List<ParcelaCDL>().Count > 0)
        //                return true;
        //            else
        //                return false;
        //        }

        private void AppendTextoRegistroCND(StringBuilder texto, Hashtable reg)
        {
            texto.AppendLine("Exercício: ").Append(reg["EXERCICIO"].ToString()).Append("  Tributo: ").Append(reg["SIGLA"].ToString());
            if (reg["NUMERO_CADASTRO"] != null)
                texto.Append("   Imóvel: ").Append(reg["NUMERO_CADASTRO"].ToString());
            if ((Int64)reg["ID_TRIBUTO"] == 16 || (Int64)reg["ID_TRIBUTO"] == 19)
                if (reg["NOTIFICACAO"] != null)
                    texto.Append("   Notificação: ").Append(reg["NOTIFICACAO"].ToString());
            if (reg["TERMO"] != null)
                if (reg["TERMO"] != null)
                    texto.Append("   Termo: ").Append(reg["TERMO"].ToString());
            if ((String)reg["ORIGEM"] == "AJUIZADO" && reg["NRO_PROCESSO_JUDICIAL"] != null)
            {
                String str = reg["NRO_PROCESSO_JUDICIAL"].ToString();
                str = str.Substring(0, 3) + "." + str.Substring(3, 2) + "." + str.Substring(5, 6) + "-" + str.Substring(11, 1);
                texto.Append("   Nro Proc Judicial: ").Append(str);
            }
            if ((String)reg["ORIGEM"] == "MULTA" && reg["NOTIFICACAO"] != null)
                texto.Append("   Multa: ").Append(reg["NOTIFICACAO"].ToString());
        }

        private void AppendTextoDebitos(StringBuilder texto, int IdTipoCertidao, IList lista)
        {
            //if (IdTipoCertidao == 1) // "Certidão Negativa de Débito"
            //    return texto.ToString();
            if (IdTipoCertidao == 2)
            {   // "Certidão Positiva de Débito"
                int IdLancamento = -1;
                foreach (Hashtable reg in lista)
                {
                    int idLancRegistro = int.Parse(reg["ID_LANCAMENTO"].ToString());
                    if (idLancRegistro != IdLancamento)
                    {
                        var origem = (String)reg["ORIGEM"];
                        if (origem == "LANCAMENTO" || origem == "MULTA" || origem == "AJUIZADO" || origem == "PROCESSO_ADMINISTRATIVO" ||
                            (reg["DATA_VENCIMENTO"] != null && DateTime.Compare((DateTime)reg["DATA_VENCIMENTO"], DateTime.Today) < 0))
                        {
                            AppendTextoRegistroCND(texto, reg);
                            IdLancamento = idLancRegistro;
                        }
                    }
                }
            }
            else if (IdTipoCertidao == 3 || IdTipoCertidao == 4)
            {   // "Certidão Positiva de Débito com efeito de Negativa"
                // "Certidão Positiva de Débito com Exigibilidade Suspensa "
                int IdLancamento = 0;
                foreach (Hashtable reg in lista)
                {
                    int idLancRegistro = int.Parse(reg["ID_LANCAMENTO"].ToString());
                    if (idLancRegistro != IdLancamento)
                    {
                        AppendTextoRegistroCND(texto, reg);
                        IdLancamento = idLancRegistro;
                    }
                }
            }
        }

        private IList SelectImoveisPessoa(string CpfCnpjPessoa)
        {
            String textoSQL = "select id_imovel from siatublu.imovel_proprietario ip, siatublu.vi_pessoa_todas p " +
                              "where p.cpf_cnpj = :cpf_cnpj " +
                //"  and (p.id_pessoa_situacao_alvara is null OR p.id_pessoa_situacao_alvara in (1,7,9)) " +
                              "  and ip.id_pessoa = p.id_pessoa ";

            return CurrentSession.CreateSQLQuery(textoSQL)
                                        .AddScalar("id_imovel", NHibernateUtil.Int32)
                                        .SetString("cpf_cnpj", CpfCnpjPessoa)
                                        .List();
        }

        public WebCNDCDL InserirCNDPessoa(string cpfCnpjPessoa, int idPessoa, IList<ViPessoaTodasCDL> listaPessoas,
            int idFinalidade, string especial, int? idTipoCertidao = null, string qtdeDias = null)
        {

            int idTipoCertidaoTmp = 0;
            StringBuilder textoDebitos = new StringBuilder();
            IList lista = ConsultaDebitosCNDPessoa(listaPessoas);
            idTipoCertidaoTmp = BuscarIdTipoCertidao(0, listaPessoas);
            AppendTextoDebitos(textoDebitos, idTipoCertidaoTmp, lista);
            // Certidao de PF/PJ verificar imoveis da pessoa

            IList listaImoveis = SelectImoveisPessoa(cpfCnpjPessoa);
            int idTipoCertidaoForeach = 0;
            foreach (int idImovelTmp in listaImoveis)
            {
                lista = ConsultaDebitosCNDImovel(idImovelTmp);
                idTipoCertidaoTmp = BuscarIdTipoCertidao(idImovelTmp, null);
                AppendTextoDebitos(textoDebitos, idTipoCertidaoTmp, lista);
                if (idTipoCertidaoForeach == 2)
                    idTipoCertidaoTmp = 2;
                else if (idTipoCertidaoForeach == 4 && idTipoCertidaoTmp != 2)
                    idTipoCertidaoTmp = 4;
                else if (idTipoCertidaoForeach == 3 && idTipoCertidaoTmp != 2 && idTipoCertidaoTmp != 4)
                    idTipoCertidaoTmp = 3;
            }

            if (!idTipoCertidao.HasValue)
                idTipoCertidao = idTipoCertidaoTmp;

            return InserirCND(idPessoa, null, null, idFinalidade, especial, idTipoCertidao, qtdeDias, textoDebitos);

        }
        public WebCNDCDL InserirCNDImovel(int idImovel, string CpfCnpjRequerente, int? idRequerente, int IdFinalidade, string Especial, string qtdeDias = null)
        {
            if (String.IsNullOrEmpty(CpfCnpjRequerente))
                throw new ArgumentNullException("O CPF/CNPJ do requerente é obrigatório em CND de imóvel.");

            StringBuilder textoDebitos = new StringBuilder();
            IList lista = ConsultaDebitosCNDImovel(idImovel);
            int idTipoCertidao = BuscarIdTipoCertidao(idImovel, null);
            AppendTextoDebitos(textoDebitos, idTipoCertidao, lista);
            //se for imovel, pega como estava anteriormente

            return InserirCND(null, idImovel, idRequerente, IdFinalidade, Especial, idTipoCertidao, qtdeDias, textoDebitos);
        }
        private WebCNDCDL InserirCND(int? idPessoa, int? idImovel, int? idRequerente, int IdFinalidade, string Especial, int? IdTipoCertidao, string qtdeDias, StringBuilder textoDebitos)
        {
            if (string.IsNullOrWhiteSpace(qtdeDias))
                qtdeDias = "180";
            var finalidadeCND = Singleton<WebCNDFinalidadeBLL>.Instance.SelectByKey(IdFinalidade);
            string textoCND = ObterTextoCND(idImovel.HasValue, Especial, IdTipoCertidao, qtdeDias, textoDebitos, finalidadeCND.Descricao);
            int idWebCND = Convert.ToInt32(CurrentSession.GetNamedQuery("SQWebCNDNextval").UniqueResult());
            string numeroCnd = GerarNumeroCND(idWebCND);

            var dataValidade = DateTime.Today.AddDays(Convert.ToInt32(qtdeDias));
            // Controle para CND Especial
            if (Especial == "S" && IdTipoCertidao == 2)
            {
                IdTipoCertidao = 1;
            }
            var transc = CurrentSession.BeginTransaction();
            try
            {
                var webCnd = new WebCNDCDL();
                //o Id não é gerado automaticamente. É necessário pois o NumeroCND usa o Id.
                webCnd.Id = idWebCND;
                webCnd.AssinaturaDigital = FeescUtil.GetCertificado(numeroCnd).ToUpper();
                webCnd.DataEmissao = DateTime.Now;
                webCnd.DataValidade = dataValidade;
                webCnd.Especial = Especial;
                webCnd.IdImovel = idImovel;
                webCnd.IdPessoa = idPessoa;
                webCnd.IdRequerente = idRequerente;
                webCnd.NumeroCND = numeroCnd;
                webCnd.TextoCND = textoCND;
                webCnd.TipoWebCND = Singleton<TipoWebCNDBLL>.Instance.SelectByKey(IdTipoCertidao);
                webCnd.WebCNDFinalidade = finalidadeCND;
                Insert(webCnd);
                transc.Commit();
                return webCnd;
            }
            catch (Exception ex)
            {
                transc.Rollback();
                throw ex;
            }
        }

        private string ObterTextoCND(bool ehCndImovel, string Especial, int? IdTipoCertidao,
            string qtdeDias, StringBuilder textoDebitos, string finalidadeCNDDescricao)
        {
            string textoCND = "";

            string strDias = qtdeDias + " (" + Util.ValorPorExtenso(qtdeDias + ".00").Replace("reais", "").Trim() + ")";

            if (IdTipoCertidao == 1) // "Certidão Negativa de Débito"
            {
                textoCND = CriarTextoCertidaoNegativaDebito(ehCndImovel, finalidadeCNDDescricao, strDias);
            }
            else if (IdTipoCertidao == 2) // "Certidão Positiva de Débito"
            {
                if (Especial == "N")
                {
                    // Exceção para nao emitir Certidao Positiva
                    throw new Exception("Não pode emitir. para");

                } //Controle para CND Especial Positiva. OC:49546 - Ademir
                else if (Especial == "P")
                {
                    textoCND = CriarTextoCertidaoEspecialPositiva(ehCndImovel, textoDebitos, finalidadeCNDDescricao);
                }
            }
            else
            {
                // "Certidão Positiva de Débito com efeito de Negativa"
                // "Certidão Positiva de Débito - Exigibilidade Suspensa "
                textoCND = CriarTextoCertidaoPositivaEfeitoNegativa(ehCndImovel, textoDebitos, finalidadeCNDDescricao, strDias);
            }
            return textoCND;
        }

        private string GerarNumeroCND(int idWebCND)
        {
            // Gera Numero CND
            String mes = DateTime.Today.ToString("MM");
            String ano = DateTime.Today.ToString("yy");
            string numeroCnd = idWebCND.ToString() + mes + ano;
            numeroCnd = numeroCnd + FeescUtil.Modulo11(long.Parse(numeroCnd)).ToString();
            return numeroCnd;
        }
        private string CriarTextoCertidaoPositivaEfeitoNegativa(bool ehCndImovel, StringBuilder textoDebitos, string finalidadeCNDDescricao, string strDias)
        {
            string textoCND = "Para fins de " + finalidadeCNDDescricao + ".";
            textoCND = textoCND + "\n\n";
            if (ehCndImovel)
                textoCND = textoCND + "Certificamos, nos termos do Artigo 3º do Decreto N° 9.101 de 29/01/2010, que em nome e/ou endereço do contribuinte supra, consta a existência de débito, não vencido, a seguir relacionado(s).";
            else
                textoCND = textoCND + "Certificamos, nos termos do Artigo 3º do Decreto N° 9.101 de 29/01/2010, que referente ao imóvel supra, consta a existência de débito, não vencido, a seguir relacionado(s).";
            textoCND = textoCND + "\n\n";
            textoCND = textoCND + textoDebitos;
            textoCND = textoCND + "\n";

            //textoCND = textoCND + "A presente Certidão Positiva de Débito, com efeitos de Certidão Negativa de Débito, tem validade pelo prazo de 180 (cento e oitenta) dias, contados da data de sua expedição. " +
            textoCND = textoCND + "A presente Certidão Positiva de Débito, com efeitos de Certidão Negativa de Débito, tem validade pelo prazo de " + strDias + " dias, contados da data de sua expedição. " +
              "Esta certidão refere-se a débitos municipais. Ressalvado ao Município de Blumenau o direito de cobrar qualquer importância que venha a ser apurada.";

            return textoCND;
        }
        private string CriarTextoCertidaoEspecialPositiva(bool ehCndImovel, StringBuilder textoDebitos, string finalidadeCNDDescricao)
        {
            string textoCND = "Para fins de " + finalidadeCNDDescricao + ".";
            textoCND = textoCND + "\n\n";
            if (ehCndImovel)
                textoCND = textoCND + "Certificamos que, nos termos do Artigo 4º do Decreto N° 9.101 de 29/01/2010, em nome e/ou endereço do contribuinte supra, consta(m) o(s) seguinte(s) débito(s) relacionados abaixo.";
            else
                textoCND = textoCND + "Certificamos que, nos termos do Artigo 4º do Decreto N° 9.101 de 29/01/2010, referente ao imóvel supra, consta(m) o(s) seguinte(s) débito(s) relacionados abaixo.";
            textoCND = textoCND + "\n\n";
            textoCND = textoCND + textoDebitos;
            return textoCND;
        }
        private string CriarTextoCertidaoNegativaDebito(bool ehCndImovel, string finalidadeCNDDescricao, string strDias)
        {
            string textoCND = "Para fins de " + finalidadeCNDDescricao + ".";
            textoCND = textoCND + "\n\n";
            if (ehCndImovel)
                textoCND = textoCND + "Certificamos, nos termos do Artigo 2º do Decreto N° 9.101 de 29/01/2010, que inexiste débito impeditivo para a expedição desta Certidão em nome do contribuinte acima identificado, ressalvado ao Município de Blumenau o direito de cobrar qualquer importância que venha a ser apurada.";
            else
                textoCND = textoCND + "Certificamos, nos termos do Artigo 5º do Decreto N° 9.101 de 29/01/2010, que inexiste débito impeditivo para a expedição desta Certidão referente ao imóvel acima identificado, ressalvado ao Município de Blumenau o direito de cobrar qualquer importância que venha a ser apurada.";
            textoCND = textoCND + "\n\n";

            //textoCND = textoCND + "A presente Certidão Negativa de Débito, tem validade pelo prazo de 180 (cento e oitenta) dias, contados da data de sua expedição. Esta certidão refere-se a débitos municipais.";
            textoCND = textoCND + "A presente Certidão Negativa de Débito, tem validade pelo prazo de " + strDias + " dias, contados da data de sua expedição. Esta certidão refere-se a débitos municipais.";
            return textoCND;
        }
    }
}
