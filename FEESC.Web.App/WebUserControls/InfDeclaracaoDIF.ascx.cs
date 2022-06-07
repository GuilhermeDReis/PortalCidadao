using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;
using System.Collections.Generic;

namespace FEESC.Web.App.WebUserControls
{
    public partial class InfDeclaracaoDIF : System.Web.UI.UserControl
    {
        /*
            MANDAMENTOS (LEIA):
         
            1- REMOVER AS SESSÕES DO DESTE USER CONTROL QUANDO ELAS NÃO FOREM MAIS UTILIZADAS!
            2- SÓ É PERMITIDO USAR SESSÕES QUANDO ELAS FOREM REFERENCIADAS NAS PROPRIEDADES DE ENTRADA;
            3- TRATAR SOMENTE DA REGRA DE NEGÓCIO ESPECÍFICA NA QUAL SE DESTINA O USER CONTROL;
            4- REALIZAR A PERSISTENCIA DOS DADOS SOMENTE NA BLL;
            5- NUNCA CRIAR PROPRIEDADES QUE REFERENCIAM PÁGINAS E OUTROS WebUserControls;
            6- ESTE WebUserControl DEVE TRATAR SOMENTE OS COMPONENTES DE TELA QUE PERTENCEM A ELE;
            7- OPERAÇÕES QUE AFETAM OUTRO WebUserControl OU A PÁGINA QUE CHAMOU ESTE WebUserControl DEVEM SER TRATADOS NA PÁGINA QUE CONTÉM ESTE WebUserControl;
            8- AS MANUTENÇÕES E NOVAS IMPLEMENTAÇÕES NÃO DEVEM REMOVER O CARATER GENÉRICO DA FUNCIONALIDADE DESTE WebUserControl (DEVE CONTINUAR FAZENDO O QUE SE PROPÔS NA SUA CRIAÇÃO);
            9- ESTE WebUserControl DEVERÁ SE ENCAIXAR FACILMENTE EM QUALQUER TELA QUE NECESSITE DAS SUAS FUNCIONALIDADES (SAÍDAS);
            10-REMOVER AS SESSÕES DO DESTE USER CONTROL QUANDO ELAS NÃO FOREM MAIS UTILIZADAS (SIM, DE NOVO!);        
         */


        #region Propriedades de configuração

        public delegate bool ValidaInfDeclaracao();

        public ValidaInfDeclaracao DelegateValidaInfDeclaracao;

        #endregion

        //Dados de fora do domínio do UserControl. Deve ser usado para passar parâmetros para o UserControl
        #region Propriedades de entrada

        public int ModuloDeclaracao { get; set; }


        #endregion

        //Resultods obtidos pelo processamento do UserControl
        #region Propriedades de saída

        private int _iAnoDigitado;

        public int iAnoDigitado
        {
            get { return _iAnoDigitado; }
            set { _iAnoDigitado = value; }
        }

        public int iMesDigitado
        {
            get
            {
                return (ddlMesCompetencia.SelectedIndex + 1);
            }
            set
            {
                ddlMesCompetencia.SelectedIndex = (value-1);
            }
        }
        #endregion
        private int _iTipoDeclaracao;

        public int iTipoDeclaracao
        {
            get { return (_iTipoDeclaracao); }
            set { _iTipoDeclaracao = (value); }
        }

        private string _sNroDeclaracaoDigitado;

        public string sNroDeclaracaoDigitado
        {
            get { return _sNroDeclaracaoDigitado; }
            set { _sNroDeclaracaoDigitado = value; }
        }

        //Funções públicas fornecidas pelo UserControl
        #region Métodos públicos


        #endregion

        //Funções usadas somente dentro do UserControl
        #region Métodos privados





        #endregion

        //Métodos da página (Init, Load, Click, etc...)
        #region Página

        protected void Page_Load(object sender, EventArgs e)
        {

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
            if (string.IsNullOrEmpty(tbAnoCompetencia.Text))
                iAnoDigitado = 0;
            else
                iAnoDigitado = int.Parse(tbAnoCompetencia.Text);
            iMesDigitado    = (ddlMesCompetencia.SelectedIndex + 1);
            iTipoDeclaracao = (ddlTipoDeclaracao.SelectedIndex+1);
            sNroDeclaracaoDigitado = tbNumDeclAnterior.Text;
        }

        #endregion

        #region Geração das saídas (respostas) do UserControl

        public void GeraSaidas()
        {
            throw new NotImplementedException();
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
        }

        #endregion

        
    }
}