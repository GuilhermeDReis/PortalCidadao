using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using FEESC.Framework.BLL;
using FEESC.Framework.DAL;
using FEESC.Framework;
using System.Reflection;
using FEESC.Model.CDL;
using FEESC.Model;
using FEESC.Componentes.Log;
using FEESC.Componentes.Log.Token;
using System.Timers;
using System.IO;
using FEESC.Model.BLL.Siatu;
using NHibernate.Context;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Web.App.Pages.Visa.Relatorio;
using FEESC.Web.App.Bradesco;

namespace FEESC.Web.App
{
    public class Global : System.Web.HttpApplication
    {
        public static FeescLog FeescLog { get { return FeescLog.Instance; } }
        private static FeescLogHtml _feescLogHtml { get; set; }

        protected void Session_OnStart(object sender, EventArgs e)
        {

        }
        protected void Session_OnEnd(object sender, EventArgs e)
        {
            Session.Abandon();
        }

        protected void Application_Start(object sender, EventArgs e)
        {
            _feescLogHtml = new FeescLogHtml();
            _feescLogHtml.OnLogCreated += new FeescLogHtmlEvent(_feescLogHtml_OnLogCreated);
            FeescLog.AdicionarHandler(
                new FeescLogDatabase(ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString, "Portal")
            );

            AppSettings.AppAssembly = Assembly.GetExecutingAssembly();
            //Adiciona assembly para ser carregado pelo nhibernate
            ConnectionFactory.Instance().AddAssembly(typeof(ModelCDL).Assembly);
            //Carrega dados do nhibernate
            ConnectionFactory.Instance().BuildCDL();
            TimerEnviaEmail.Instance.Iniciar();
            //BradescoBoleto.Instance.Iniciar();
        }

        void _feescLogHtml_OnLogCreated(string htmlGerado, Exception ex, FEESC.Componentes.Log.Token.LogToken token)
        {
            try
            {
                HttpContext.Current.Response.Write(htmlGerado);
                HttpContext.Current.Response.End();
            }
            catch { }
        }

        protected void Application_Error(Object sender, EventArgs e)
        {
            var ex = Server.GetLastError();
            var token = Log(ex);
            _feescLogHtml.Log(token, null, ex);
            /*Exception error = Server.GetLastError();
            if (error != null)
            {
                string param = "";
                if (HttpContext.Current != null && HttpContext.Current.Session != null)
                {
                    HttpContext.Current.Session["app_error"] = error;
                    string strRedirect = string.Format("http://{0}:{1}/", Request.Url.Host, Request.Url.Port);
                    if (Request.ApplicationPath.Trim() != "/")
                        strRedirect += Request.ApplicationPath + "/";
                    strRedirect += string.Format("Error.aspx{0}", param);
                    Response.Redirect(strRedirect);
                }
            }*/
        }

        void Session_Start(object sender, EventArgs e)
        {
            //Application["UsuariosOnline"] = (Application["UsuariosOnline"] == null ? 0 : int.Parse(Application["UsuariosOnline"].ToString())) + 1;
            
            //Processar fila e esperar 1 minuto até processar novamente
            //IniciarServicoIntegracaoRegin();
        }

        void Session_End(object sender, EventArgs e)
        {
            //Application["UsuariosOnline"] = (Application["UsuariosOnline"] == null ? 0 : int.Parse(Application["UsuariosOnline"].ToString())) - 1;

        }

        protected void Application_End(object sender, EventArgs e)
        {
            //Application["UsuariosOnline"] = (Application["UsuariosOnline"] == null ? 0 : int.Parse(Application["UsuariosOnline"].ToString())) - 1;
        }

        public static LogToken Log(Exception ex)
        {
            return FeescLog.Log(ex);
        }

        public static LogToken Log(string msg, Exception ex)
        {
            return FeescLog.Log(msg, ex);
        }

        private static void IniciarServicoIntegracaoRegin()
        {
            System.Web.Hosting.HostingEnvironment.QueueBackgroundWorkItem(async (token) =>
            {
                while (!token.IsCancellationRequested)
                {
                    var session = ConnectionFactory.Instance().Session.OpenSession();
                    try
                    {
                        System.Diagnostics.Debug.WriteLine(String.Format("[{0}] Iniciando a execução do método", DateTime.Now.ToString("hh:mm:ss")));
                        FEESC.Framework.Singleton<FEESC.Model.BLL.Regin.Retorno.ProtocoloReginRespostaBLL>.Instance.ProcessarFilaRespostasPendentes(session);

                        System.Diagnostics.Debug.WriteLine(String.Format("[{0}] Execução concluída. Aguardando próxima iteração.", DateTime.Now.ToString("hh:mm:ss")));
                    }
                    finally
                    {
                        session.Close();
                    }

                    await System.Threading.Tasks.Task.Delay(1000 * 60 * 1, token);
                }

                System.Diagnostics.Debug.WriteLine(String.Format("[{0}] Encerrando...", DateTime.Now.ToString("hh:mm:ss")));
            });
        }
    }
}