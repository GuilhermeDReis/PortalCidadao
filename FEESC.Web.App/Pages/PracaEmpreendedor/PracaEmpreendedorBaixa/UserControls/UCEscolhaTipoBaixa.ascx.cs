using FEESC.Componentes.Generico;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControls
{
    public partial class UCEscolhaTipoBaixa : System.Web.UI.UserControl
    {
        public BcBoletimTipoServico TipoServico { get; private set; }

        public int IdPessoaContribuinte { get; set; }

        public RetornoUsuario RetornoUsuarioMensagem { get; set; }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            DefineTipoServico();
        }

        public RetornoUsuario TemPendencias(int idPessoa) // retornar o objeto do retorno com a mensagem.
        {           
            return Singleton<LancamentoBLL>.Instance.VerificaSeTemAlgumLancamentoPendentePorIdPessoa(idPessoa);
        }

        protected void cbVerificaPendencias_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var idPessoa = Convert.ToInt32(Session["PRACA_EMP_BAIXA_INF_ID_PESSOA"]);


            RetornoUsuarioMensagem = TemPendencias(idPessoa);
             
            e.Result = RetornoUsuarioMensagem.MensagemUsuarioToString(RetornoUsuarioMensagem.Notifications); //Select(x => x.Mensagem.ToString()).FirstOrDefault();
        }

        public void DefineTipoServico()
        {
            if (rblTipoServico.Value != null)
            {
                TipoServico = (BcBoletimTipoServico)rblTipoServico.Value;
            }
        }

        public void DefineTipoServico(BcBoletimTipoServico tipoServico)
        {
            TipoServico = tipoServico;
        }

        public void LimparCampos()
        {
            rblTipoServico.SelectedIndex = -1;
            IdPessoaContribuinte = 0;
        }

        public void DefineValorInicialControles()
        {
            rblTipoServico.Value = BcBoletimTipoServico.BaixaNormal;
        }

        //public bool Validate()
        //{
        //    if (rblTipoServico.Value == null)
        //    {
        //        return false;
        //    }

        //    return true;
        //}
    }
}