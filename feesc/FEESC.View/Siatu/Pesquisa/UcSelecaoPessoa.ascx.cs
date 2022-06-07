using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.DynamicFactory.Mensagens;

namespace FEESC.View.Siatu.Pesquisa
{
    public partial class UcSelecaoPessoa : System.Web.UI.UserControl
    {

        #region Configurações

        private const string NOME_VIEW_STATE_SELECIONADO = "id_pessoa_selecionada";

        #endregion

        #region Delegates

        public delegate void OnIndexChange();

        private OnIndexChange _delegateIndexChange;

        public OnIndexChange DelegateIndexChange
        {
            get { return _delegateIndexChange; }
            set { _delegateIndexChange = value; }
        }


        #endregion

        #region Propriedades de entrada

       
        #endregion

        #region Propriedades de saída

        public int Selecionado
        {
            set
            {
                ViewState[NOME_VIEW_STATE_SELECIONADO] = value;
            }
            get
            {
                if (ViewState[NOME_VIEW_STATE_SELECIONADO] == null)
                    ViewState[NOME_VIEW_STATE_SELECIONADO] = 0;
                return (int)ViewState[NOME_VIEW_STATE_SELECIONADO];
            }
        }

        #endregion

        #region Página (PageLoad, OnClick, etc)

        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void btPesquisar_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(txtCPFCNPJ.Text))
            {
                var lista = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoaCpfCnpj(txtCPFCNPJ.Text);
                if (lista != null)
                {
                    lbNomePessoa.Text = lista[0].Nome;
                    mvPessoa.SetActiveView(viewPessoa);
                    Selecionado = lista[0].Id;
                    if (DelegateIndexChange != null)
                    {
                        DelegateIndexChange();
                    }
                }
                else
                {
                    DevExpressMessage.ShowMessage("CPF/CNPJ não encontrado na base de dados da Prefeitura.");
                }
            }
            else
            {
                DevExpressMessage.ShowMessage("Informe um CPF/CNPJ para realizar a pesquisa.");
            }
        }

        #endregion

        protected void linkSelecionarOutra_Click(object sender, EventArgs e)
        {
            Selecionado = 0;
            mvPessoa.SetActiveView(viewPesquisa);
        }

        #region Processamento

        #endregion
    }
}