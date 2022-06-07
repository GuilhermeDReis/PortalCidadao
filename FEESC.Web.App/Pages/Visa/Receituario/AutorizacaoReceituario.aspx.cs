using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Report.Visa.Receituario;
using System.IO;
using FEESC.Model.CDL.Visa;
using FEESC.Framework.DynamicFactory.Mensagens;
using NHibernate;

namespace FEESC.Web.App.Pages.Visa.Receituario
{
    public partial class AutorizacaoReceituario : System.Web.UI.Page
    {

        private int idPessoaColaborador
        {
            set { ViewState["idPessoaColaborador"] = value; }
            get
            {
                if (ViewState["idPessoaColaborador"] == null)
                    ViewState["idPessoaColaborador"] = 0;
                return int.Parse(ViewState["idPessoaColaborador"].ToString());
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            int idPessoaMedico = Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
            IList<VsPostoSaudeColaboradorCDL> lista =
                Singleton<VsPostoSaudeColaboradorBLL>.Instance.retornaPostosSaudeMedico(idPessoaMedico);

            if (lista != null)
                foreach (var c in lista)
                {
                    UcLookupPostoSaude1.ListaEntrada.Add(c.PessoaPostoSaude);
                }
            else
                Response.Redirect("~/Default.aspx");
        }

        protected void btImprimir_Click(object sender, EventArgs e)
        {
            VsPostoSaudeColaboradorCDL colaborador;

            ITransaction trans = Singleton<VsPostoSaudeColaboradorBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                //verifica se a pessoa é um colaborador ativo
                colaborador =
                    Singleton<VsPostoSaudeColaboradorBLL>.Instance.retornaColaboradorPostoSaude(
                        UcLookupPostoSaude1.Selecionado,
                        idPessoaColaborador
                    );

                if (colaborador != null)
                {
                    DevExpressMessage.ShowMessage("A pessoa já está registrada como colaborador do posto de saúde.");
                    return;
                }

                colaborador =
                    Singleton<VsPostoSaudeColaboradorBLL>.Instance.inserirPostoSaudeColaborador(
                            idPessoaColaborador,
                            UcLookupPostoSaude1.Selecionado,
                            txtMatricula.Text
                        );
                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um erro ao solicitar a autorização.");
                return;
            }

            AutorizacaoTerceiros Relatorio = new AutorizacaoTerceiros();
            Relatorio.IdPostoSaudeColaborador = colaborador.Id;
            Relatorio.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            Relatorio.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Session.Remove("feesc_session_report");
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=AutorizacaoTerceiros.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }

        protected void btLocalizarCPF_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(txtCPF.Text))
            {
                IList<ViPessoaPfPjSiatuCDL> pessoa =
                    Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByCPF(txtCPF.Text.Replace(".", "").Replace("-", ""));

                if (pessoa == null)
                {
                    DevExpressMessage.ShowMessage("O CPF em questão não foi encontrado na base de dados da prefeitura.");
                    btImprimir.Enabled = false;
                    idPessoaColaborador = 0;
                    pnlColaborador.Visible = false;
                    return;
                }
                else
                {
                    idPessoaColaborador = pessoa[0].IdPessoa;
                    lblNomePessoa.Text = "Nome: " + pessoa[0].Nome;
                    pnlColaborador.Visible = true;
                    btImprimir.Enabled = true;
                }
            }
        }
    }
}
