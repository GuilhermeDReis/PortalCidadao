using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.Data;
using FEESC.Framework.DynamicFactory.Mensagens;
using System.Text.RegularExpressions;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.Globalization;
using DevExpress.Web;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class InclusaoTecnico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }
        }

        protected void btAddTecResp_Click(object sender, EventArgs e)
        {
            var cpf = textboxCpf.Text;

            if (string.IsNullOrEmpty(cpf))
            {
                DevExpressMessage.ShowMessage("Informe um CPF!", 400, 60);
                return;
            }

            cpf = Regex.Replace(cpf, "(\\.|-)", "");

            ResponsavelTecnicoCDL tecnico = Singleton<ResponsavelTecnicoBLL>.Instance.GetTecnicoByCPF(cpf);
            ViPessoaTodasCDL pessoa = null;
            if (tecnico == null)
            {
                pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(cpf);
                if (pessoa != null && (pessoa.Tipo == "PF" || pessoa.Tipo == "PFC"))
                {
                    tecnico = new ResponsavelTecnicoCDL();
                    tecnico.Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(pessoa.Id);
                }
            }
            if (tecnico != null && pessoa != null)
            {
                popupInfoTecnico.ShowOnPageLoad = true;
                tbxNomeTecnico.Text = pessoa.Nome;
                hfIdPessoa.Set("idpessoa", pessoa.Id);
            }
            else if (tecnico == null)
            {
                popupControlAvisoCpf.ShowOnPageLoad = true;
            }
            else
            {
                if (Singleton<VsAlvaraSanitIncRtBLL>.Instance.IsRtInseridoPeticao(Master.AlvaraSanitario.Id, tecnico.Id))
                {
                    DevExpressMessage.ShowMessage("O técnico responsável " + tecnico.Pessoa.Nome + " já foi adicionado na lista!", 400, 80);
                    return;
                }
                if (Singleton<VsAlvaraSanitIncRtBLL>.Instance.IsRtAguardandoAnalise(Master.AlvaraSanitario.Id, tecnico.Id))
                {
                    DevExpressMessage.ShowMessage("O técnico responsável " + tecnico.Pessoa.Nome + " já está em um processo de inclusão e está aguardando análise!", 400, 80);
                    return;
                }
                if (Singleton<AlvaraSanitarioTecnicoBLL>.Instance.IsRtAdicionadoAlvara(Master.AlvaraSanitario.Id, tecnico.Id))
                {
                    DevExpressMessage.ShowMessage("O técnico responsável " + tecnico.Pessoa.Nome + " já pertence ao Alvará Sanitário!", 400, 80);
                    return;
                }

                var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaInclusaoPeticao(Master.AlvaraSanitario.Id);

                var trans = Singleton<VsAlvsanRespTecIncBLL>.Instance.CurrentSession.BeginTransaction();

                try
                {
                    Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Evict(Master.AlvaraSanitario);
                    Singleton<VsAlvsanRespTecIncBLL>.Instance.AdicionarTecnicoInclusaoPeticao(inclusao, tecnico);
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    DevExpressMessage.ShowMessage("Erro ao gravar inclusão! " + ex.Message, 400, 70);
                    return;
                }
                

                gvTecnicos.DataBind();
            }
            textboxCpf.Text = "";
        }

        protected void btProximo_Click(object sender, EventArgs e)
        {
            gvTecnicos.DataBind();
            if (gvTecnicos.VisibleRowCount == 0)
            {
                DevExpressMessage.ShowMessage("Para prosseguir você deve adicionar ao menos um Responsável Técnico.", 400, 70);
                return;
            }

            Response.Redirect("AlvaraFinalizacao.aspx?id=" + Master.GetIdCriptografado() + "&tpproc=" + Singleton<ClassUCrypt>.Instance.Encrypt(TipoProcessoCDL.proc_resp_tecnico_inclusao.ToString()), false);
        }

        protected void btAnterior_Click(object sender, EventArgs e)
        {
            Response.Redirect("AlvaraSanitario.aspx", false);
        }

        protected void odsTecnicos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idAlvaraSanitario"] = Master.AlvaraSanitario.Id;
        }

        protected void btSalvarTecnico_Click(object sender, EventArgs e)
        {
            if (!hfIdPessoa.Contains("idpessoa"))
                return;

            var idPessoa = (int)hfIdPessoa["idpessoa"];
            var trans = Singleton<ResponsavelTecnicoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var tecnico = new ResponsavelTecnicoCDL();
                tecnico.Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(idPessoa);
                tecnico.ConselhoTecnico = Singleton<ConselhoTecnicoBLL>.Instance.SelectByKey((int)cbxConselho.Value);
                tecnico.NroConselho = tbxNroConselho.Text;

                Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Evict(Master.AlvaraSanitario);
                Singleton<ResponsavelTecnicoBLL>.Instance.Insert(tecnico);

                var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaInclusaoPeticao(Master.AlvaraSanitario.Id);
                var alvsantecinc = new VsAlvsanRespTecIncCDL();
                alvsantecinc.InclusaoRt = inclusao;
                alvsantecinc.ResponsavelTecnico = tecnico;

                Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Evict(Master.AlvaraSanitario);
                Singleton<VsAlvsanRespTecIncBLL>.Instance.Insert(alvsantecinc);

                gvTecnicos.DataBind();

                popupInfoTecnico.ShowOnPageLoad = false;

                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Erro ao gravar inclusão! " + ex.Message, 400, 70);
            }
        }

        protected void odsTecnicosAlvara_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idAlvara"] = Master.AlvaraSanitario.Id;
        }
    }
}
