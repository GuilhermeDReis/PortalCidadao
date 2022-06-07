using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using NHibernate;
using System.Web;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Erp;
using FEESC.Framework;
using System.Web.Security;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Web.App
{
    public class PessoaLogada
    {
        private ViPessoaTodasCDL Pessoa { get; set; }

        public void SetPessoaLogada(ViPessoaTodasCDL pessoa)
        {
            HttpContext.Current.Session["PESSOA_LOGADA_PORTAL"] = pessoa.Id;
            Pessoa = pessoa;
        }
        public bool UsuarioLogadoOficioImoveis()
        {
            bool retorno = false;
            //idPessoa dos oficio de imoveis
            string[] oficioImoveis = new string[3];
            oficioImoveis[0] = "754520";//3º
            oficioImoveis[1] = "754521";//2º
            oficioImoveis[2] = "754522";//1º
            ViPessoaTodasCDL pessLogada = GetPessoaLogada();
            if (pessLogada != null)
            {
                foreach (string valor in oficioImoveis)
                {
                    if (valor == pessLogada.Id.ToString())
                        retorno = true;
                }
            }
            return retorno;
        }

        public ViPessoaTodasCDL GetPessoaLogada()
        {
            if (HttpContext.Current.Session["PESSOA_LOGADA_PORTAL"] == null)
            {
                if (HttpContext.Current.Session["USUARIO_PRACA"] == null)
                {
                    try
                    {
                        var user = Membership.GetUser();
                        var p = Singleton<ViPessoaTodasBLL>.Instance.GetPessoaByInscricao(int.Parse(user.UserName));
                        if (p != null)
                            SetPessoaLogada(p);
                        else
                            throw new Exception("Inscrição do usuário não foi encontrada no sistema.");
                    }
                    catch
                    {
                        Pessoa = null;//se for usuarioPraca deve retornar null pois o usuario praça não é uma viPessoaTodas
                        //return null;
                    }
                }
                else
                {
                    Pessoa = null;
                }
            }
            else
            {
                //return Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(int.Parse(HttpContext.Current.Session["PESSOA_LOGADA_PORTAL"].ToString()));
                int idPessoaLogada = int.Parse(HttpContext.Current.Session["PESSOA_LOGADA_PORTAL"].ToString());
                if (Pessoa == null || Pessoa.Id != idPessoaLogada)
                    Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idPessoaLogada);
            }
            return Pessoa;
        }

        /// <summary>
        /// Retorna o contador logado no portal
        /// </summary>
        /// <returns></returns>
        public int RetornaIdPessoaContadorLogado()
        {
            if (HttpContext.Current.Session["Contador"] != null)
            {
                ViPessoaTodasCDL pessoa = (ViPessoaTodasCDL)HttpContext.Current.Session["Contador"];
                return pessoa.Id;
            }
            else
                return 0;
        }

        public int RetornaIdUsuarioSiatuPracaLogado()
        {
            if (HttpContext.Current.Session["USUARIO_PRACA"] != null)
            {
                SisUsuarioCDL usuarioPraca = (SisUsuarioCDL)HttpContext.Current.Session["USUARIO_PRACA"];
                int idUsuarioSiatu;
                if (int.TryParse(usuarioPraca.IdUsuarioSiatu, out idUsuarioSiatu))
                {
                    return idUsuarioSiatu;
                }
                else
                {
                    throw new ApplicationException("Erro ao tentar efetura a autenticação com usuário da praça: não foi possível converter o valor para inteiro.");
                }


            }
            else
                return 0;
        }

        /// <summary>
        /// No caso de uma contabilidade estar emitindo boletos para seus clientes, sistema deve registra a contabilidade como usuário de impressão
        /// </summary>
        /// <returns></returns>
        public int retornaIdPessoaImpressaoBoleto()
        {
            int idContador = RetornaIdPessoaContadorLogado();
            if (idContador > 0)
                return idContador;
            else
                return GetPessoaLogada().Id;

        }
    }
}
