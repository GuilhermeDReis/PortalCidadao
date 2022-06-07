using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using UCrypt.vb.ClassUCrypt;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class LicencaTransporte : System.Web.UI.MasterPage
    {
        private bool LoginContadorPraca()
        {
            if (Session["contador"] != null)
            {
                if (Session["contador"] == Session["PESSOA_LOGADA_PORTAL"])
                    return false;
            }
            if (Session["USUARIO_PRACA"] != null)
            {
                if (Session["PESSOA_LOGADA_PORTAL"] == null)
                    return false;
            }
            return true;
        }

        private AlvaraSanitarioCDL _alvaraSanitario;
        public AlvaraSanitarioCDL AlvaraSanitario
        {
            get
            {
                if (_alvaraSanitario != null)
                    return _alvaraSanitario;

                int id = 0;
                if (Request.Params["id"] != null && !int.TryParse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["id"]), out id))
                {
                    return null;
                }

                _alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(id);

                /*var tipoProcesso = GetTipoProcesso();

                if (_alvaraSanitario != null && tipoProcesso != null)
                {
                    _alvaraSanitario.TipoProcesso = tipoProcesso;
                }*/

                return _alvaraSanitario;
            }
        }
        public int IdAlvaraSanitario
        {
            get
            {
                int id = 0;
                if (Request.Params["id"] != null && int.TryParse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["id"]), out id))
                    return id;

                return id;
            }
        }

        private ProcessoCDL _processo;
        public ProcessoCDL Processo
        {
            get
            {
                if (_processo != null)
                    return _processo;

                int id = 0;
                if (Request.Params["idProcesso"] != null && !int.TryParse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"]), out id))
                {
                    return null;
                }

                _processo = Singleton<ProcessoBLL>.Instance.SelectByKey(id);
                return _processo;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!LoginContadorPraca())
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // verifica se não foi passado o parâmetro idProcesso
                if (Request.Params["idProcesso"] == null)
                {
                    if (Request.Params["id"] != null)
                    {
                        int id;
                        if (!int.TryParse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["id"]), out id))
                            Response.Redirect("~/Default.aspx");

                        var alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(id);
                        if (alvara != null)
                        {
                            // se o id da pessoa do alvará não for igual a o id da pessoa logada, redireciona para o Default.aspx
                            if (alvara.Pessoa.Id != Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id)
                            {
                                Response.Redirect("~/Default.aspx");
                            }
                        }
                        else
                            Response.Redirect("~/Default.aspx");
                    }
                    else
                        Response.Redirect("~/Default.aspx");
                }
            }

        }

        /// <summary>
        /// Retorna o Id do AlvaraSanitario atual criptografado. Utilizado para passar de uma página
        /// para a outra.
        /// </summary>
        /// <returns>id criptografado</returns>
        public string GetIdCriptografado()
        {
            return GetIdCriptografado(AlvaraSanitario);
        }

        /// <summary>
        /// Retorna o Id do AlvaraSanitario passado de parâmetro criptografado. Utilizado para passar de uma página
        /// para a outra.
        /// </summary>
        /// <param name="alvaraSanitario"></param>
        /// <returns></returns>
        public string GetIdCriptografado(AlvaraSanitarioCDL alvaraSanitario)
        {
            if (alvaraSanitario != null)
                return Singleton<ClassUCrypt>.Instance.Encrypt(alvaraSanitario.Id.ToString());
            return null;
        }

        private TipoProcessoCDL GetTipoProcesso()
        {
            int id = 0;
            if (Request.Params["tpproc"] != null)
            {
                if (!int.TryParse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["tpproc"]), out id))
                    return null;
            }

            return Singleton<TipoProcessoBLL>.Instance.SelectByKey(id);
        }
    }
}
