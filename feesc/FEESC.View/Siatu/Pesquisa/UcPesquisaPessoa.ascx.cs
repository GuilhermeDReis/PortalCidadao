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

namespace FEESC.View.Siatu.Pesquisa
{
    public partial class UcPesquisaPessoa : System.Web.UI.UserControl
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
            get
            {
                if (Session["IdentificaPessoa_id" + this.ID] == null)
                    Session["IdentificaPessoa_id" + this.ID] = 0;
                return (int)Session["IdentificaPessoa_id" + this.ID];
            }
            set { Session["IdentificaPessoa_id" + this.ID] = value; }
        }

        public string sSessionNome
        {
            get
            {
                if (Session["IdentificaPessoa_Nome" + this.ID] == null)
                    Session["IdentificaPessoa_Nome" + this.ID] = string.Empty;
                return (string)Session["IdentificaPessoa_Nome" + this.ID];
            }
            set { Session["IdentificaPessoa_Nome" + this.ID] = value; }
        }

        #endregion

        //Funções públicas fornecidas pelo UserControl
        #region Métodos públicos

        public void AtualizaPessoaConsulta()
        {
            if (sSessionIdPessoa > 0)
            {
                mvPessoa.ActiveViewIndex = 1;
                if (string.IsNullOrEmpty(sSessionNome))
                    sSessionNome = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornNomePessoa(sSessionIdPessoa);

                int chave = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(sSessionIdPessoa);
                if (chave > 0)
                    lbPessoaLogada.Text = sSessionNome + "\n Inscrição: " + chave.ToString();
                else
                    lbPessoaLogada.Text = sSessionNome + "\n \n Inscrição: não possui usuário e senha de acesso na prefeitura. \n Necessita realizar o cadastro. \n Pode dar prosseguimento ao processo.";                
            }
        }

        #endregion

        //Funções usadas somente dentro do UserControl
        #region Métodos privados


        private void AtualizaTela()
        {
            if (sSessionIdPessoa > 0)
            {
                //ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(sSessionIdPessoa);
                ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(sSessionIdPessoa);
                lbPessoaLogada.Text = pessoa.Nome;
                mvPessoa.ActiveViewIndex = 1;

                int chave = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(sSessionIdPessoa);
                if (chave > 0)
                    lbPessoaLogada.Text = sSessionNome + "\n Inscrição: " + chave.ToString();
                else
                    lbPessoaLogada.Text = sSessionNome + "\n \n Inscrição: não possui usuário e senha de acesso na prefeitura. \n Necessita realizar o cadastro.";                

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
            CarregaPessoaCpfCnpj();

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
                IList<ViPessoaTodasCDL> pessoas = Singleton<ViPessoaTodasBLL>.Instance.retornaListaPessoaPorCpfCnpjCartografia(txtCPFCNPJPessoa.Text.Trim());

                if (pessoas == null)
                {
                    DevExpressMessage.ShowMessage("Não foi localizado Contribuinte com o CPF/CNPJ informado!");
                    return;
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
                        criaGridSelecaoPessoa(pessoas);
                        popPessoa.ShowOnPageLoad = true;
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

        protected void gvPessoaSelecionada_SelectionChanged(object sender, EventArgs e)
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
                    popPessoa.ShowOnPageLoad = false;                    
                    return;
                }
            }
        }

        protected void gvPessoaSelecionada_PageIndexChanged(object sender, EventArgs e)
        {            
            IList<ViPessoaTodasCDL> pessoas = Singleton<ViPessoaTodasBLL>.Instance.retornaListaPessoaPorCpfCnpjCartografia(txtCPFCNPJPessoa.Text.Trim());
            criaGridSelecaoPessoa(pessoas);
        }
    }
}