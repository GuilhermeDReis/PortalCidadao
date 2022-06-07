using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Framework.CooliteTool.MessageFactory;
using UCrypt.vb.ClassUCrypt;


namespace FEESC.Web.App.Pages.ConsultasWeb
{
    public partial class MinhasConsultas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                string chave = Singleton<ClassUCrypt>.Instance.Encrypt(pessoa.Id.ToString());
                ifMinhasConsultas.Attributes["src"] = "http://www.blumenau.sc.gov.br/pedidoviabilidade/Pages/Publico/ConsultasCidadao.aspx?p=" + chave;                
            }
        }
    }
}
