using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using NHibernate;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class BaixaTecnico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        { }

        protected void odsAlvaraSanitarioTecnico_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idAlvaraSanitario"] = Master.AlvaraSanitario.Id;
        }

        protected void btAvancar_click(object sender, EventArgs e)
        {
            var ids = gvTecnicos.GetSelectedFieldValues("Id");
            if (ids == null || ids.Count == 0 || ids[0] == null)
            {
                DevExpressMessage.ShowMessage("Selecione um técnico para gerar baixa!", 400, 70);
                return;
            }

            var idRtAlv = (int)ids[0];
            var idRt = Singleton<AlvaraSanitarioTecnicoBLL>.Instance.SelectByKey(idRtAlv).ResponsavelTecnico.Id;

            var trans = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Evict(Master.AlvaraSanitario);
                var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.GravarBaixaRtPeticao(Master.AlvaraSanitario.Id, idRt);
                var baixaIdCript = Singleton<ClassUCrypt>.Instance.Encrypt(baixa.Id.ToString());

                trans.Commit();

                Response.Redirect("AlvaraFinalizacao.aspx?id=" + Master.GetIdCriptografado() + "&baixaTec=" + baixaIdCript + "&tpproc=" + Singleton<ClassUCrypt>.Instance.Encrypt(TipoProcessoCDL.proc_resp_tecnico_baixa.ToString()), false);
            }
            catch (Exception ex)
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um erro ao salvar a baixa. " + ex.Message, 400, 70);
            }
        }

        protected void btAnterior_Click(object sender, EventArgs e)
        {
            Response.Redirect("AlvaraSanitario.aspx", false);
        }
    }
}
