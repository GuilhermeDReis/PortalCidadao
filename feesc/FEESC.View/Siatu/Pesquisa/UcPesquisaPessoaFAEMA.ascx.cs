using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Erp;
using System.Drawing;

namespace FEESC.View.Siatu.Pesquisa
{
    public partial class UcPesquisaPessoaFAEMA : System.Web.UI.UserControl
    {
        #region Delagates

        public delegate void DelCliqueBotao();
        private DelCliqueBotao _delBotao;

        public DelCliqueBotao DelBotao
        {
            get { return _delBotao; }
            set { _delBotao = value; }
        }

        #endregion


        #region Propriedades de configuração

        #endregion

        //Dados de fora do domínio do UserControl. Deve ser usado para passar parâmetros para o UserControl
        #region Propriedades de entrada

        private string _labelPessoaSelecionada;

        public string LabelPessoaSelecionada
        {
            get { return _labelPessoaSelecionada; }
            set { _labelPessoaSelecionada = value; }
        }

        private string _eCpfCnpj;

        public string eCpfCnpj
        {
            get { return _eCpfCnpj; }
            set { _eCpfCnpj = value; }
        }

        private ViPessoaTodasCDL _ePessoaLogada;

        public ViPessoaTodasCDL ePessoaLogada
        {
            get { return _ePessoaLogada; }
            set { _ePessoaLogada = value; }
        }

        #endregion

        //Resultods obtidos pelo processamento do UserControl
        #region Propriedades de saída

        public int sSessionIdPessoa
        {
            set { Session["sSessionIdPessoa"] = value; }
            get
            {
                if (Session["sSessionIdPessoa"] != null)
                    return (int)Session["sSessionIdPessoa"];
                else return 0;
            }
        }

        public string sSessionNome
        {
            set { Session["sSessionNome"] = value; }
            get { return (string)Session["sSessionNome"]; }
        }

        #endregion

        //Funções públicas fornecidas pelo UserControl
        #region Métodos públicos

        public void AtualizaPessoaConsulta()
        {
            if (sSessionIdPessoa > 0)
            {
                lbPessoaLogada.ForeColor = Color.Black;
                mvPessoa.ActiveViewIndex = 1;
                if (string.IsNullOrEmpty(sSessionNome))
                    sSessionNome = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornNomePessoa(sSessionIdPessoa);

                int chave = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(sSessionIdPessoa);
                if (chave > 0)
                    lbPessoaLogada.Text = sSessionNome + "\n Inscrição: " + chave.ToString();
                else
                    lbPessoaLogada.Text = sSessionNome + "\n \n 1- Inscrição: não possui usuário e senha de acesso na prefeitura. \n 2- Necessita realizar o cadastro para ter acesso a seus Processos.\n 3- Pode dar prosseguimento a abertura do processo de Licenciamento.";
            }
            else
            {
                mvPessoa.ActiveViewIndex = 1;
                lbPessoaLogada.ForeColor = Color.Salmon;
                lbPessoaLogada.Text = "Não foi localizado nenhum contribuinte cadastrado na base do município através do CPF/CNPJ digitado.";
            }
        }

        #endregion

        //Funções usadas somente dentro do UserControl
        #region Métodos privados


        private void AtualizaTela()
        {
            if (sSessionIdPessoa > 0)
            {
                ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(sSessionIdPessoa);
                lbPessoaLogada.Text = pessoa.Nome;
                mvPessoa.ActiveViewIndex = 1;

                int chave = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(sSessionIdPessoa);
                if (chave > 0)
                    lbPessoaLogada.Text = sSessionNome + "\n Inscrição: " + chave.ToString();
                else
                    lbPessoaLogada.Text = sSessionNome + "\n \n 1- Inscrição: não possui usuário e senha de acesso na prefeitura. \n 2- Necessita realizar o cadastro.\n 3- Pode dar prosseguimento a abertura do processo de Licenciamento.";

            }
            else
            {
                lbPessoaLogada.Text = string.Empty;
                mvPessoa.ActiveViewIndex = 0;
            }

        }

        #endregion

        //Métodos da página (Init, Load, Click, etc...)
        #region Página

        protected void Page_Load(object sender, EventArgs e)
        {
            AtualizaPessoaConsulta();
            AtualizaTela();

            //atualiza o label da pessoa selecionada
            if (!String.IsNullOrEmpty(LabelPessoaSelecionada))
                lblPessoaSelecionada.Text = LabelPessoaSelecionada + ":";

        }

        protected void lkAlterar_Click(object sender, EventArgs e)
        {
            sSessionIdPessoa = 0;
            sSessionNome = string.Empty;
            mvPessoa.ActiveViewIndex = 0;
        }

        protected void btnPesquisarPessoa_Click(object sender, EventArgs e)
        {
            //CarregaPessoaCpfCnpj();
        }

        #endregion

        #region Inicialização

        public void InicializaPropriedadeEntrada()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Processamento dos dados

        //Processamento principal do user control
        public void Processamento()
        {
            GeraSaidas();
        }

        #endregion

        #region Geração das saídas (respostas) do UserControl

        public void GeraSaidas()
        {
        }

        private void CarregaPessoaCpfCnpj()
        {
            try
            {
                if (string.IsNullOrEmpty(txtCPFCNPJPessoa.Text.Trim()))
                {
                    DevExpressMessage.ShowMessage("Informe um CPF/CNPJ!");
                    return;
                }
                eCpfCnpj = txtCPFCNPJPessoa.Text.Replace(".", "").Replace("/", "").Replace("-", "");
                if (eCpfCnpj.Length < 11)
                {
                    sSessionIdPessoa = 0;
                    DevExpressMessage.ShowMessage("Informe um CPF ou CNPJ válidos");
                    return;
                }
                else
                {
                    IList<ViPessoaTodasCDL> pessoas = Singleton<ViPessoaTodasBLL>.Instance.retornaListaPessoaPorCpfCnpjCartografia(eCpfCnpj);
                    if (pessoas == null)
                    {
                        //DevExpressMessage.ShowMessage("Não foi localizado Contribuinte com o CPF/CNPJ informado!");
                        sSessionNome = "Não foi encontrado contribuinte com esse CPF/CNPJ";
                        sSessionIdPessoa = 0;
                        AtualizaPessoaConsulta();
                    }
                    else
                    {
                        if (pessoas.Count == 1)
                        {
                            sSessionIdPessoa = pessoas[0].Id;
                            sSessionNome = pessoas[0].Nome;
                            AtualizaPessoaConsulta();
                            if (_delBotao != null)
                                _delBotao.Invoke();
                        }
                        else
                        {
                            mostrarPopupPessoa = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                FEESC.Framework.DynamicFactory.Mensagens.DevExpressMessage.ShowMessage("Ocorreu o seguinte erro ao pesquisar o Contribuinte: " + ex.Message);
            }
        }

        #endregion

        #region Persistencia na base de dados
        public void Gravacao(bool gravar)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Mensagens para o usuário

        public void ProcessaMensagem()
        {
            throw new NotImplementedException();
        }

        private const string MSG_LOTE_JA_INSERIDO = "Este lote já foi previamente selecionado";

        #endregion

        #region Preenchimentos dos dados para geração de relatório

        public void PreencheRelatorio()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Métodos para limpar a sessão deste UserControl

        public void LimpaSessao()
        {
            Session.Remove("IdentificaPessoa_id");
            Session.Remove("IdentificaPessoa_Nome");
            AtualizaPessoaConsulta();
        }

        #endregion

        #region Cria grid com as pessoas do CPF/CNPJ

        private void criaGridSelecaoPessoa(IList<ViPessoaTodasCDL> listaPessoas)
        {
            if (listaPessoas != null)
            {
                gvPessoaSelecionada.DataSource = listaPessoas;
                gvPessoaSelecionada.DataBind();
            }
        }

        #endregion


        protected void gvPessoaSelecionada_PageIndexChanged(object sender, EventArgs e)
        {
            IList<ViPessoaTodasCDL> pessoas = Singleton<ViPessoaTodasBLL>.Instance.retornaListaPessoaPorCpfCnpjCartografia(txtCPFCNPJPessoa.Text.Trim());
            criaGridSelecaoPessoa(pessoas);
        }

        bool mostrarPopupPessoa = false;
        protected void ASPxCallback1_CustomJSProperties(object sender, DevExpress.Web.CustomJSPropertiesEventArgs e)
        {
            e.Properties["cpMostrarPopupPessoa"] = mostrarPopupPessoa;
        }

        protected void gvPessoaSelecionada_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Parameters))
            {
                if (e.Parameters.Equals("carregarPessoa"))
                {
                    eCpfCnpj = txtCPFCNPJPessoa.Text.Replace(".", "").Replace("/", "").Replace("-", "");
                    IList<ViPessoaTodasCDL> pessoas = Singleton<ViPessoaTodasBLL>.Instance.retornaListaPessoaPorCpfCnpjCartografia(eCpfCnpj);
                    criaGridSelecaoPessoa(pessoas);
                }
            }
            else
            {
                IList<object> o = gvPessoaSelecionada.GetSelectedFieldValues("Id");
                if (o != null)
                {
                    if (o.Count > 0)
                    {
                        ViPessoaTodasCDL p = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey((int)o[0]);
                        sSessionIdPessoa = p.Id;
                        sSessionNome = p.Nome;
                        AtualizaPessoaConsulta();
                        if (_delBotao != null)
                            _delBotao.Invoke();
                        mostrarPopupPessoa = false;
                        return;
                    }
                }
            }
        }

        protected void cbpPesquisa_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (e.Parameter.Equals("pesquisar"))
            {
                CarregaPessoaCpfCnpj();
            }
            else if (e.Parameter.Equals("limpar"))
            {
                sSessionIdPessoa = 0;
                sSessionNome = string.Empty;
                mvPessoa.ActiveViewIndex = 0;
            }
            else
            {
                AtualizaPessoaConsulta();
            }
        }
    }
}