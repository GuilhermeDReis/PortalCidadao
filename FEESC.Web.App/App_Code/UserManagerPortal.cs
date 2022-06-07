using System;
using System.Security;
using System.Web.Security;
using System.Web;
using System.Configuration;
using FEESC.Framework.DAL;
using FEESC.Framework.CDL;
using NHibernate;
using System.Collections.Specialized;
using System.Collections;
using FEESC.Framework.List;
using System.Text;
using System.Security.Cryptography;
using System.Web.Configuration;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Erp;
using System.Collections.Generic;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;

namespace FEESC.Web.App
{
    /// <summary>
    /// Classe UserManager
    /// </summary>
    public class UserManagerPortal : MembershipProvider
    {
        /// <summary>
        /// Retorna um usuário pelo seu Login
        /// </summary>
        /// <param name="username"></param>
        /// <param name="userIsOnline"></param>
        /// <returns></returns>
        public override MembershipUser GetUser(string username, bool userIsOnline)
        {
            
            ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.GetPessoaByInscricao(int.Parse(username));
            if (pessoa == null)
                throw new Exception("A pessoa não existe na base de dado");
            return GetMerbershipUser(username, pessoa);
        }

        public MembershipUser GetMerbershipUser(string username, ViPessoaTodasCDL pessoa)
        {
            MembershipUser user =
                new MembershipUser("Provider.Portal",
                username,
                (object)pessoa.Id,
                pessoa.Email,
                "",
                "",
                true,
                false,
                DateTime.Now,
                DateTime.Now,
                DateTime.Now,
                DateTime.Now,
                DateTime.Now);
            return user;
        }

        public IList<SisGrupoUsuarioCDL> GetGrupoUsuario()
        {
            IList<SisGrupoUsuarioCDL> listaGrupo = new List<SisGrupoUsuarioCDL>();
            listaGrupo.Add(Singleton<SisGrupoUsuarioBLL>.Instance.SelectByKey(222));//USUÁRIO PRAÇA CIDADÃO - PMB
            listaGrupo.Add(Singleton<SisGrupoUsuarioBLL>.Instance.SelectByKey(57));//Distribuitor de Títulos CDA
            listaGrupo.Add(Singleton<SisGrupoUsuarioBLL>.Instance.SelectByKey(58));//Administrador CDA

            return listaGrupo;
        }

        // PARA VER A SENHA DO USUARIO NO PORTAL
        /*
        public bool VUser(string username, string password)
        {
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuario(username);

            if (user != null && CheckPassword(password, user.Senha) && user.Ativo.Equals(true))
            {
                user.DataUltimoLogin = DateTime.Now;
                Singleton<SisUsuarioBLL>.Instance.Update(user);
                return true;
            }
            else
            {
                return false;
            }
        }

        protected bool CheckPassword(string password, string dbpassword)
        {
            string pass1 = password;
            string pass2 = dbpassword;

            pass2 = UnEncodePassword(dbpassword);

            if (pass1 == pass2)
                return true;

            return false;
        }

        public string UnEncodePassword(string encodedPassword)
        {
            string password = encodedPassword;
            password = Encoding.Unicode.GetString(DecryptPassword(Convert.FromBase64String(password)));
            return password;
        }*/

        /// <summary>
        /// Valida usuário
        /// </summary>
        /// <param name="username">Login do usuário</param>
        /// <param name="password">senha do usuário</param>
        /// <returns>True - Usuário validade com sucesso; False - Problemas</returns>
        public override bool ValidateUser(string username, string password)
        {
            HttpContext.Current.Session["USUARIO_CIDADAO"] = null;

            /* string string_letras = string.Empty;
             foreach (char s in username)
             {
                 if (Char.IsLetter(s))
                 {
                     string_letras += s;
                 }
             }*/
            //if (Convert.ToInt32(string_letras.Length) == 0) {
            // TENTA VALIDAR A PESSOA PARA VER SE É USUARIO DO VISA
            SisUsuarioCDL usu = Singleton<SisUsuarioBLL>.Instance.GetUsuario(username);
                     

            if ((Singleton<FEESC.Framework.BLL.UserManager>.Instance.ValidateUser(username, password)) &&
                (Singleton<SisGrupoUsuarioBLL>.Instance.VerificaUsuarioNoGrupo(usu, GetGrupoUsuario())))
            {
                if (Singleton<LogPortalBLL>.Instance.VerificaLogin(int.Parse(usu.IdUsuarioSiatu), 0) == 0)
                {
                    LogPortalCDL log = new LogPortalCDL();

                    log.IDUsuario = int.Parse(usu.IdUsuarioSiatu);
                    log.ChaveErp = 0;
                    Singleton<LogPortalBLL>.Instance.Insert(log);

                    LogAcessoPortalCDL logacesso = new LogAcessoPortalCDL();
                    logacesso.ID_LOG_USUARIO = log.Id;
                    logacesso.DataHora = DateTime.Now;
                    HttpContext.Current.Session["LOG_PORTAL"] = log.Id;

                    Singleton<LogAcessoPortalBLL>.Instance.Insert(logacesso);
                }
                else
                {
                    int log = Singleton<LogPortalBLL>.Instance.VerificaLogin(int.Parse(usu.IdUsuarioSiatu), 0);
                    LogAcessoPortalCDL logacesso = new LogAcessoPortalCDL();
                    logacesso.ID_LOG_USUARIO = log;
                    logacesso.DataHora = DateTime.Now;
                    HttpContext.Current.Session["LOG_PORTAL"] = log;

                    Singleton<LogAcessoPortalBLL>.Instance.Insert(logacesso);
                }
                return true;
            }
            else
            {
                ViPessoaTodasCDL pessoa;
                bool res = Singleton<ViPessoaTodasBLL>.Instance.ValidaPessoa(int.Parse(username), password, out pessoa);
                if (res)
                {
                    pessoa.ChaveErp = int.Parse(username);

                    //if (!Singleton<UserManagerPortal>.Instance.VerificaPessoaContador(username))
                    //    HttpContext.Current.Session["USUARIO_CIDADAO"] = pessoa;
                    //else
                    //    return false;//se for contador deve ser feito login de contador

                    HttpContext.Current.Session["USUARIO_CIDADAO"] = pessoa;

                    Singleton<PessoaLogada>.Instance.SetPessoaLogada(pessoa);
                    if (Singleton<LogPortalBLL>.Instance.VerificaLogin(0, pessoa.ChaveErp) == 0)
                    {
                        LogPortalCDL log = new LogPortalCDL();

                        log.IDUsuario = 0;
                        log.ChaveErp = pessoa.ChaveErp;
                        Singleton<LogPortalBLL>.Instance.Insert(log);

                        LogAcessoPortalCDL logacesso = new LogAcessoPortalCDL();
                        logacesso.ID_LOG_USUARIO = log.Id;
                        logacesso.DataHora = DateTime.Now;
                        HttpContext.Current.Session["LOG_PORTAL"] = log.Id;

                        Singleton<LogAcessoPortalBLL>.Instance.Insert(logacesso);
                    }
                    else
                    {
                        int log = Singleton<LogPortalBLL>.Instance.VerificaLogin(0, pessoa.ChaveErp);
                        LogAcessoPortalCDL logacesso = new LogAcessoPortalCDL();
                        logacesso.ID_LOG_USUARIO = log;
                        logacesso.DataHora = DateTime.Now;
                        HttpContext.Current.Session["LOG_PORTAL"] = log;

                        Singleton<LogAcessoPortalBLL>.Instance.Insert(logacesso);
                    }
                    return true;
                }
                return false;
            }
        }

        public bool VerificaPessoaContador(string ChaveErp)
        {
            String sQuery = @"SELECT unique ie.CHAVE_DESTINO
                            FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pj_contribuinte empresas
                            ON (ie.chave_origem = to_char(empresas.id_pessoa_contador)) 
                            where ie.CHAVE_DESTINO = :chaveErp
                              
                            union                             
                            SELECT unique ie.CHAVE_DESTINO
                            FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pf_contribuinte empresas
                            ON (ie.chave_origem = to_char(empresas.id_pessoa_contador))                            
                            where ie.CHAVE_DESTINO = :chaveErp";


            /*sQuery = @"SELECT unique ie.CHAVE_DESTINO
                            FROM siatublu.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pj_contribuinte empresas
                            ON (ie.chave_origem = empresas.id_pessoa_contador) 
                            where ie.CHAVE_DESTINO = :chaveErp
                              
                            union                             
                            SELECT unique ie.CHAVE_DESTINO
                            FROM siatublu.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pf_contribuinte empresas
                            ON (ie.chave_origem = empresas.id_pessoa_contador)                            
                            where ie.CHAVE_DESTINO = :chaveErp";*/

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddScalar("CHAVE_DESTINO", NHibernateUtil.String);

            query.SetString("chaveErp", ChaveErp);

            String contador = (string)query.UniqueResult();
            if (!string.IsNullOrEmpty(contador))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Retorna os ID's pessoa contador
        /// </summary>
        /// <param name="ChaveErp"></param>
        /// <returns></returns>
        public IList<string> BuscaIDPessoaContador(string ChaveErp)
        {
            String sQuery = @"SELECT unique empresas.id_pessoa_contador
                            FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pj_contribuinte empresas
                            ON (ie.chave_origem = to_char(empresas.id_pessoa_contador)) 
                            where ie.CHAVE_DESTINO = :chaveErp
                              
                            union                             
                            SELECT unique empresas.id_pessoa_contador
                            FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pf_contribuinte empresas
                            ON (ie.chave_origem = to_char(empresas.id_pessoa_contador))                            
                            where ie.CHAVE_DESTINO = :chaveErp";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddScalar("ID_PESSOA_CONTADOR", NHibernateUtil.String);

            query.SetString("chaveErp", ChaveErp);

            return query.List<string>();
        }

        public bool VerificaContadorDuplicado(String userName)
        {
            string sql = @"select pj.id_pessoa_pj_contribuinte as ID
                          from siatublu.pessoa_pj_contribuinte pj
                         where pj.id_pessoa_contador in
                               (SELECT distinct p2.id_pessoa
                                  FROM pessoa p, erp.bas$_integracao_e ie, pessoa p2
                                 WHERE ie.CHAVE_DESTINO = :chaveDestino 
                                   and to_char(P.ID_PESSOA) = IE.CHAVE_ORIGEM
                                   and p.cpf_cnpj = p2.cpf_cnpj)
                        union
                        select pf.id_pessoa_pf_contribuinte as ID
                          from siatublu.pessoa_pf_contribuinte pf
                         where pf.id_pessoa_contador in
                               (SELECT distinct p2.id_pessoa
                                  FROM pessoa p, erp.bas$_integracao_e ie, pessoa p2
                                 WHERE ie.CHAVE_DESTINO = :chaveDestino
                                   and to_char(P.ID_PESSOA) = IE.CHAVE_ORIGEM
                                   and p.cpf_cnpj = p2.cpf_cnpj)";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sql)
                    .AddScalar("ID", NHibernateUtil.Int32)
                    .SetString("chaveDestino", userName);

            IList retorno = query.List();

            if (retorno != null)
            {
                if (retorno.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public IList<ViPessoaTodasCDL> GetEmpresasContadorByCpfCnpj(String pCpf_cnpj)
        {
            ViPessoaTodasCDL contador = (ViPessoaTodasCDL)HttpContext.Current.Session["Contador"];

            String sQuery = @"SELECT   distinct *
    FROM (SELECT pes.*
            FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pj_contribuinte empresas
                 ON (ie.chave_origem = to_char(empresas.id_pessoa_contador))
                 INNER JOIN siatublu.vi_pessoa_todas pes
                 ON (    empresas.id_pessoa_pj_contribuinte = pes.id_pessoa
                     AND pes.cmc IS NOT NULL
                    )
           WHERE empresas.data_encerramento IS NULL
             AND empresas.id_pessoa_situacao_alvara = 1
             AND pes.cpf_cnpj = :Cpf_cnpj
             AND EXISTS (SELECT * FROM siatublu.vi_empresa_contador VI WHERE VI.ID_PESSOA = PES.ID_PESSOA AND VI.id_pessoa_contador = :Contador)
          UNION ALL
          SELECT pes.*
            FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pf_contribuinte empresas
                 ON (ie.chave_origem = to_char(empresas.id_pessoa_contador))
                 INNER JOIN siatublu.vi_pessoa_todas pes
                 ON (    empresas.id_pessoa_pf_contribuinte = pes.id_pessoa
                     AND pes.cmc IS NOT NULL
                    )
           WHERE empresas.data_encerramento IS NULL
             AND empresas.id_pessoa_situacao_alvara = 1
             AND pes.cpf_cnpj = :Cpf_cnpj
             AND EXISTS (SELECT * FROM siatublu.vi_empresa_contador VI WHERE VI.ID_PESSOA = PES.ID_PESSOA AND VI.id_pessoa_contador = :Contador)
)
ORDER BY nome";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddEntity(typeof(ViPessoaTodasCDL))
                    .SetString("Cpf_cnpj", pCpf_cnpj)
                    .SetString("Contador", contador.Id.ToString());

            IList<ViPessoaTodasCDL> empresas = query.List<ViPessoaTodasCDL>();
            return empresas;
        }

        public IList<ViPessoaTodasCDL> GetEmpresasContadorTodas(String chaveErpContador)
        {
            String sQuery = @"SELECT   *
    FROM (SELECT pes.*
            FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pj_contribuinte empresas
                 ON (ie.chave_origem = to_char(empresas.id_pessoa_contador))
                 INNER JOIN siatublu.vi_pessoa_todas pes
                 ON (    empresas.id_pessoa_pj_contribuinte = pes.id_pessoa
                     AND pes.cmc IS NOT NULL
                    )
           WHERE ie.chave_destino = :chaveErp
             AND empresas.data_encerramento IS NULL
          UNION ALL
          SELECT pes.*
            FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pf_contribuinte empresas
                 ON (ie.chave_origem = to_char(empresas.id_pessoa_contador))
                 INNER JOIN siatublu.vi_pessoa_todas pes
                 ON (    empresas.id_pessoa_pf_contribuinte = pes.id_pessoa
                     AND pes.cmc IS NOT NULL
                    )
           WHERE ie.chave_destino = :chaveErp
             AND empresas.data_encerramento IS NULL)
ORDER BY nome";

            /*sQuery = @"SELECT pes.*
                             FROM siatublu.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pj_contribuinte empresas
                             ON (ie.chave_origem = empresas.id_pessoa_contador)
                             INNER JOIN siatublu.vi_pessoa_todas pes
                             ON (empresas.CPF_CNPJ = pes.CPF_CNPJ and pes.cmc is not null)
                             where ie.CHAVE_DESTINO = :chaveErp
                             Order by pes.nome";*/

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddEntity(typeof(ViPessoaTodasCDL))
                    .SetString("chaveErp", chaveErpContador);

            IList<ViPessoaTodasCDL> empresas = query.List<ViPessoaTodasCDL>();
            return empresas;
        }

        public IList<ViEmpresaContadorCDL> BuscaEmpresasContador(String chaveErpContador)
        {
            var idsContador = BuscaIDPessoaContador(chaveErpContador);
            String sQuery = @"select distinct * from siatublu.vi_empresa_contador where id_pessoa_contador in (" + String.Join(",", idsContador) + ") order by REVALIDADO_ALV_EXERCICIO ASC, nome";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddEntity(typeof(ViEmpresaContadorCDL));

            IList<ViEmpresaContadorCDL> empresas = query.List<ViEmpresaContadorCDL>();
            return empresas;
        }

        public ViPessoaTodasCDL GetEmpresaContadorAtiva(int idpessoa)
        {
            String sQuery = @"SELECT   *
    FROM (SELECT pes.*
            FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pj_contribuinte empresas
                 ON (ie.chave_origem = to_char(empresas.id_pessoa_contador))
                 INNER JOIN siatublu.vi_pessoa_todas pes
                 ON (    empresas.id_pessoa_pj_contribuinte = pes.id_pessoa
                     AND pes.cmc IS NOT NULL
                    )
           WHERE empresas.id_pessoa_pj_contribuinte=:idpessoa
             AND empresas.data_encerramento IS NULL
             AND empresas.id_pessoa_situacao_alvara = 1
          UNION ALL
          SELECT pes.*
            FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pf_contribuinte empresas
                 ON (ie.chave_origem = to_char(empresas.id_pessoa_contador))
                 INNER JOIN siatublu.vi_pessoa_todas pes
                 ON (    empresas.id_pessoa_pf_contribuinte = pes.id_pessoa
                     AND pes.cmc IS NOT NULL
                    )
           WHERE empresas.id_pessoa_pf_contribuinte=:idpessoa
             AND empresas.data_encerramento IS NULL
             AND empresas.id_pessoa_situacao_alvara = 1)
ORDER BY nome";
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddEntity(typeof(ViPessoaTodasCDL))
                    .SetInt32("idpessoa", idpessoa);

            ViPessoaTodasCDL empresas = query.UniqueResult<ViPessoaTodasCDL>();
            return empresas;
        }

        public IList<ViPessoaPfPjSiatuCDL> GetEmpresasContadorPfPj(String chaveErpContador)
        {
            String sQuery = @"SELECT   pes.*
                                FROM erp.bas$_integracao_e ie INNER JOIN siatublu.pessoa_pj_contribuinte empresas
                                     ON (ie.chave_origem = to_char(empresas.id_pessoa_contador))
                                     INNER JOIN VI_PESSOA_PF_PJ_SIATU pes
                                     ON (empresas.ID_PESSOA_PJ_CONTRIBUINTE = pes.ID_PESSOA AND pes.cmc IS NOT NULL)         
                               WHERE ie.chave_destino = :chaveErp
                                 AND empresas.data_encerramento IS NULL
                                 AND empresas.id_pessoa_situacao_alvara = 1
                            ORDER BY pes.nome";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddEntity(typeof(ViPessoaPfPjSiatuCDL))
                    .SetString("chaveErp", chaveErpContador);

            IList<ViPessoaPfPjSiatuCDL> empresas = query.List<ViPessoaPfPjSiatuCDL>();
            return empresas;
        }

        /// <summary>
        /// Alteração de Senhas
        /// </summary>
        /// <param name="username">Login do usuário</param>
        /// <param name="oldPassword">senha atual do usuário</param>
        /// <param name="newPassword">nova senha</param>
        /// <returns>True - Senha Alterada com Sicesso; False - Problemas</returns>
        public override bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override string ApplicationName
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
            set
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override bool DeleteUser(string username, bool deleteAllRelatedData)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override bool EnablePasswordReset
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }

        public override bool EnablePasswordRetrieval
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }

        public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override int GetNumberOfUsersOnline()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override string GetPassword(string username, string answer)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override MembershipUser GetUser(object providerUserKey, bool userIsOnline)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override string GetUserNameByEmail(string email)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override int MaxInvalidPasswordAttempts
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }

        public override int MinRequiredNonAlphanumericCharacters
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }

        public override int MinRequiredPasswordLength
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }

        public override int PasswordAttemptWindow
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }

        public override MembershipPasswordFormat PasswordFormat
        {
            get { return MembershipPasswordFormat.Clear; }
        }

        public override string PasswordStrengthRegularExpression
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }

        public override bool RequiresQuestionAndAnswer
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }

        public override bool RequiresUniqueEmail
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }

        public override string ResetPassword(string username, string answer)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override bool UnlockUser(string userName)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override void UpdateUser(MembershipUser user)
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}
