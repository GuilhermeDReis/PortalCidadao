using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Framework.DynamicFactory.Mensagens;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Visa.Peticoes.AlvaraSanitario
{
    public partial class ClasseProduto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master.AlvaraSanitario == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            CarregarClasses();

            var classesSelecionadas = Singleton<VsClasseProdutoEmpresaBLL>.Instance.ListaClasseProcesso(Master.AlvaraSanitario.Processo.Id);
            if (classesSelecionadas != null && classesSelecionadas.Count > 0)
            {
                var selecionados = classesSelecionadas.Select(item => item.Id).ToList<int>();
                UcSelecaoClasseProduto1.SelecionarItens(selecionados);
            }

            var outraClasseProduto = Singleton<VsClasseProdutoEmpresaBLL>.Instance.OutraClasseProcesso(Master.AlvaraSanitario.Processo.Id);
            if (!string.IsNullOrEmpty(outraClasseProduto))
            {
                ASPxMemo1.Text = outraClasseProduto;
            }
        }

        private void CarregarClasses()
        {
            var datasource = Singleton<VsClasseProdutoEmpresaBLL>.Instance.Select();
            UcSelecaoClasseProduto1.ListaEntrada = datasource;
            UcSelecaoClasseProduto1.Processamento();
        }

        //TODO: colocar este método numa classe separada pois pode ser utilizada em vrios lugares.
        public TipoProcessoCDL GetTipoProcesso()
        {
            int id = 0;
            if (Request.Params["tpproc"] != null)
            {
                if (!int.TryParse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["tpproc"]), out id))
                    return null;
            }

            return Singleton<TipoProcessoBLL>.Instance.SelectByKey(id);
        }

        protected void btProximo_Click(object sender, EventArgs e)
        {
            var selecionados = UcSelecaoClasseProduto1.Selecionados;
            var memo = ASPxMemo1.Text;

            if ((selecionados == null || selecionados.Count == 0) && string.IsNullOrEmpty(memo))
            {
                DevExpressMessage.ShowMessage("Selecione ao menos uma classe ou informe uma manualmente!", 500, 70);
                return;
            }

            foreach (var selecionado in selecionados)
            {
                VsClasseProdutoProcessoCDL classe = new VsClasseProdutoProcessoCDL();
                classe.IdClasseProdutoEmpresa = selecionado;
                classe.IdProcesso = Master.AlvaraSanitario.Processo.Id;

                //Singleton<VsClasseProdutoProcessoBLL>.Instance.Insert(classe);
            }

            if (!string.IsNullOrEmpty(memo))
            {
                VsClasseProdutoProcessoCDL classe = new VsClasseProdutoProcessoCDL();
                classe.IdClasseProdutoEmpresa = 0;
                classe.IdProcesso = Master.AlvaraSanitario.Processo.Id;

                if (memo.Length > 300)
                    memo = memo.Substring(0, 300);

                classe.OutraClasse = memo;

                //Singleton<VsClasseProdutoProcessoBLL>.Instance.Insert(classe);
            }

            var tipoProcesso = GetTipoProcesso();

            var tpProcEncrypt = "";

            if (tipoProcesso != null)
                tpProcEncrypt = Singleton<ClassUCrypt>.Instance.Encrypt(tipoProcesso.Id.ToString());

            Response.Redirect("AlvaraFinalizacao.aspx?id=" + Singleton<ClassUCrypt>.Instance.Encrypt(Master.AlvaraSanitario.Id.ToString() +
                               "&tpproc=" + tpProcEncrypt));
        }
    }
}