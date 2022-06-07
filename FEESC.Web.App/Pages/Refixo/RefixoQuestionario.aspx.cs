using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using NHibernate;
using FEESC.Framework.DAL;
using System.Text;
using System.Security.Cryptography;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Framework.CooliteTool.MessageFactory;
using System.Data.SqlClient;
using System.Collections;
using FEESC.Web.App.RefixoLoginController;

namespace FEESC.Web.App.Pages.Refixo
{
    public partial class RefixoQuestionario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                var token = new RefixoLoginController.Token();

                var idTipoUsuario = 0;
                var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                string cnpjRaiz;
                if (pessoaLogada != null)
                {

                    cnpjRaiz = Convert.ToString(pessoaLogada.CpfCnpj).Substring(0, 8);

                    var sql = @"SELECT VI_REFIXO.ID_PESSOA_PJ_CONTRIBUINTE
                        FROM siatublu.VI_SOCIEDADES_REFIXO VI_REFIXO
                           WHERE VI_REFIXO.CPF_CNPJ = " + Convert.ToString(pessoaLogada.CpfCnpj);
                    var idPessoaContribuinte = Singleton<PessoaPjContribuinteBLL>.Instance.ExecutaSqlQueryUniqueResult(sql);

                    if (idPessoaContribuinte != null)
                    {
                        idTipoUsuario = VerificaTipoUsuario(Convert.ToInt32(idPessoaContribuinte));
                        string chaveSecretaAplicacao = "GuKZQP5p4X";
                        string chaveAplicacao = "Pif6zfGMM0";
                        int idUsuario = token.CadastrarUsuario(pessoaLogada.CpfCnpj, pessoaLogada.Nome, Convert.ToInt32(idTipoUsuario), Convert.ToInt32(idPessoaContribuinte), chaveAplicacao);
                        Int32 unixTimestamp = (Int32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
                        string assinatura = ObterSha512Hash(chaveSecretaAplicacao, idUsuario + unixTimestamp + chaveAplicacao + chaveSecretaAplicacao);
                        string tokenAcesso = token.ObterTokenAcesso(assinatura, idUsuario, unixTimestamp, chaveAplicacao);

                        var filiais = BuscarFiliais(cnpjRaiz);

                        token.CadastrarFiliaisSociedade(cnpjRaiz, filiais, tokenAcesso, chaveAplicacao);

                        Response.Redirect(@"http://www.blumenau.sc.gov.br/refixo/?access=" + tokenAcesso);
                    }
                    else
                        DevExpressMessage.ShowMessage("Contribuinte não autorizado a efetuar o Re-Fixo. Para mais informações entre em contato pelo e-mail: issfixo@blumenau.sc.gov.br");

                }
                else
                    DevExpressMessage.ShowMessage("Ops!s Usuário da Praça não autorizado a acessar o Re-Fixo.");
            }
            catch (Exception ex)
            {
                throw new Exception("Ocorreu um erro ou o tempo limite da requisição foi atingido.", ex);
            }

        }

        private Filial[] BuscarFiliais(string cnpjRaiz)
        {
            List<Filial> listaFiliais= new List<Filial>();
            var sqlFilial = @"select filial.cpf_cnpj, filial.cmc
                                from siatublu.pessoa_pj_contribuinte filial
                                where substr(filial.cpf_cnpj, 1, 8) = " + cnpjRaiz;
            var filial = Singleton<PessoaPfContribuinteBLL>.Instance.ExecutaSqlQueryAsHashtable(sqlFilial);

            foreach (var f in filial)
            {
                listaFiliais.Add(new Filial()
                {
                    Cmc = f["CMC"].ToString(),
                    Cnpj = f["CPF_CNPJ"].ToString()
                });
            }
            return listaFiliais.ToArray();
        }

        private int VerificaTipoUsuario(int idPessoaContribuinte)
        {
            // 4 = Contribuinte
            // 5 = Contador
            //Se estiver logado como contador e for o próprio contador da empresa, siginifica que é Contribuinte. Se não, é contador autorizado logado como contribuinte.
            var sqlContador = @"SELECT PJ.ID_PESSOA_CONTADOR FROM siatublu.PESSOA_PJ_CONTRIBUINTE PJ 
                                    WHERE PJ.ID_PESSOA_PJ_CONTRIBUINTE = PJ.ID_PESSOA_CONTADOR 
                                     AND PJ.ID_PESSOA_PJ_CONTRIBUINTE  = " + idPessoaContribuinte;
            var idPessoaContador = Singleton<PessoaPjContribuinteBLL>.Instance.ExecutaSqlQueryUniqueResult(sqlContador);
            if (Session["Contador"] != null)
            {
                if (idPessoaContador != null)
                    return 4;
                else
                    return 5;

            }
            return 4;
        }       

        private string ObterSha512Hash(string secretKey, string text)
        {
            byte[] secretData = Encoding.UTF8.GetBytes(secretKey);
            byte[] data = Encoding.UTF8.GetBytes(text);

            using (var alg = new HMACSHA512(secretData))
            {
                alg.ComputeHash(data);
                return BitConverter.ToString(alg.Hash);
            }
        }
    }
}