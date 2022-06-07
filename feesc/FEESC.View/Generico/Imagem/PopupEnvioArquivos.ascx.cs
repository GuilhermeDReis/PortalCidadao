using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;

namespace FEESC.View.Generico.Imagem
{ 
    public partial class PopupEnvioArquivos : System.Web.UI.UserControl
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

        public delegate void EnvioConcluido(UploadedFile[] arquivos);

        public EnvioConcluido DelegateEnvioConcluido;

        #endregion

        //Dados de fora do domínio do UserControl. Deve ser usado para passar parâmetros para o UserControl
        #region Propriedades de entrada

        /// <summary>
        /// Define as extensões de arquivos permitidas pelo controle.
        /// Ex.: new[] {.pdf, .jpeg}
        /// </summary>
        public string[] ExtensoesPermitidas { get; set; }

        #endregion

        //Resultods obtidos pelo processamento do UserControl
        #region Propriedades de saída


        #endregion

        //Funções públicas fornecidas pelo UserControl
        #region Métodos públicos

        public void FechaPopup()
        {
            PopupControl.ShowOnPageLoad = false;
        }

        #endregion

        //Funções usadas somente dentro do UserControl
        #region Métodos privados


        #endregion

        //Métodos da página (Init, Load, Click, etc...)
        #region Página

        protected void Page_Load(object sender, EventArgs e)
        {
            if (ExtensoesPermitidas != null && ExtensoesPermitidas.Length > 0)
            {
                UploadControl.ValidationSettings.AllowedFileExtensions = ExtensoesPermitidas;
                UploadControl.ValidationSettings.ShowErrors = true;
            }
        }

        protected void UploadControl_FilesUploadComplete(object sender, DevExpress.Web.FilesUploadCompleteEventArgs e)
        {
            if (UploadControl.UploadedFiles == null || !UploadControl.UploadedFiles[0].IsValid)
            {
                return;
            }
            if (DelegateEnvioConcluido != null)
                DelegateEnvioConcluido.Invoke(UploadControl.UploadedFiles);
            PopupControl.ShowOnPageLoad = false;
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
            PopupControl.ShowOnPageLoad = true;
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