using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NHibernate.Context;
using FEESC.Framework.DAL;

namespace FEESC.Web.App
{
    public class NHibernateModule : System.Web.IHttpModule
    {
        #region IHttpModule Members

        public void Dispose()
        {

        }

        public void Init(HttpApplication context)
        {
            context.BeginRequest += context_BeginRequest;
            context.EndRequest += context_EndRequest;
        }

        #endregion

        private static void context_BeginRequest(object sender, EventArgs e)
        {
            var application = (HttpApplication)sender;
            var context = application.Context;

            BindSession(context);
        }

        private static void BindSession(HttpContext context)
        {
            // Abre uma nova sessão do NHibernate
            var session = ConnectionFactory.Instance().Session.OpenSession();
         
            //Em alguns casos a configuração de sessão do oracle pode ter formatos diferentes, os comandos abaixo resolverão o problema
            session.CreateSQLQuery("ALTER SESSION SET NLS_DATE_FORMAT='DD/MM/YYYY'").ExecuteUpdate();
            //session.CreateSQLQuery("ALTER SESSION SET NLS_LANGUAGE ='BRAZILIAN PORTUGUESE'").ExecuteUpdate();
            //session.CreateSQLQuery("ALTER SESSION SET NLS_TERRITORY = 'BRAZIL'").ExecuteUpdate();
            //session.CreateSQLQuery("ALTER SESSION SET NLS_NUMERIC_CHARACTERS=',.'").ExecuteUpdate();

            session.Flush();
            // Coloca a sessão do NH no Session do asp.net
            ManagedWebSessionContext.Bind(context, session);
        }

        private static void context_EndRequest(object sender, EventArgs e)
        {
            var application = (HttpApplication)sender;
            var context = application.Context;

            UnbindSession(context);
        }

        private static void UnbindSession(HttpContext context)
        {
            // busca a session factory
            var factory = ConnectionFactory.Instance().Session;

            // remove a sessão do NH da sessão do asp.net
            var session = ManagedWebSessionContext.Unbind(context, factory);

            if (session == null) return;
            session.Clear();
            session.Flush();
            session.Close();
        }
    }
}
