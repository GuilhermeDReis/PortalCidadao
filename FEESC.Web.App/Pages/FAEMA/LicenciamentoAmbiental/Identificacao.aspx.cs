using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.DynamicFactory.Mensagens;

namespace FEESC.Web.App.Pages.FAEMA.LicenciamentoAmbiental
{
    public partial class Identificacao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        /*protected void btProximo_Click(object sender, EventArgs e)
        {
            if (UcPesquisaPessoaFAEMA1.sSessionIdPessoa > 0)
            {
                mvPesquisa.SetActiveView(viewPesquisaPessoa2);
            }
            else
                DevExpressMessage.ShowMessage("Nenhum contribuinte selecionado.");
        }


        protected void btVoltar_Click(object sender, EventArgs e)
        {
            mvPesquisa.SetActiveView(viewPesquisaPessoa2);
        }
        
        protected void btProximo2_Click(object sender, EventArgs e)
        {
            if (UcPesquisaImovelSIATU2.SessionImovel != null)
                Response.Redirect("~/Pages/FAEMA/Projetos/ProjetoLicenciamentoASolicitacao.aspx");
            else
                DevExpressMessage.ShowMessage("Nenhum imóvel selecionado.");
        }

        protected void btVoltarImovel_Click(object sender, EventArgs e)
        {
            mvPesquisa.SetActiveView(viewPesquisaImovel0);
        }

        protected void btProximoImovel_Click(object sender, EventArgs e)
        {
            if (UcPesquisaPessoaFAEMA2.sSessionIdPessoa > 0)
            {
                mvPesquisa.SetActiveView(viewPesquisaImovel0);
            }
            else
                DevExpressMessage.ShowMessage("Nenhum contribuinte selecionado.");
        }

        protected void btVoltarPPessoa_Click(object sender, EventArgs e)
        {
            mvPesquisa.SetActiveView(viewPesquisaPessoa);            
        }*/

        protected void btProximo_Click1(object sender, EventArgs e)
        {
            switch(mvPesquisa.ActiveViewIndex){
                case 0:
                    if (UcPesquisaPessoaFAEMA1.sSessionIdPessoa > 0)
                    {
                        mvPesquisa.ActiveViewIndex++;
                        btVoltar.Enabled = true;
                    }
                    else
                        DevExpressMessage.ShowMessage("Nenhum contribuinte selecionado.");
                    break;
                case 1:
                    if (UcPesquisaPessoaFAEMA2.sSessionIdPessoa > 0)
                        mvPesquisa.ActiveViewIndex++;
                    else
                        DevExpressMessage.ShowMessage("Nenhum contribuinte selecionado.");
                    break;
                case 2:
                    if (UcPesquisaImovelSIATU2.SessionImovel != null)
                        Response.Redirect("~/Pages/FAEMA/LicenciamentoAmbiental/TipoSolicitacao.aspx");
                    else
                        DevExpressMessage.ShowMessage("Nenhum imóvel selecionado.");
                    break;
            }
        }

        protected void btVoltar_Click1(object sender, EventArgs e)
        {
            switch (mvPesquisa.ActiveViewIndex)
            {
                case 1:
                    mvPesquisa.ActiveViewIndex--;
                    btVoltar.Enabled = false;
                    break;
                case 2:
                    mvPesquisa.ActiveViewIndex--;
                    break;
            }
        }
    }
}
