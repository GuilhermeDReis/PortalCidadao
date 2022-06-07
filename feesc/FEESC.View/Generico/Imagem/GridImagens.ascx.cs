using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System.IO;

namespace FEESC.View.Generico.Imagem
{
    public partial class GridImagens : System.Web.UI.UserControl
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

        public delegate void RemoverArquivo(int idArquivo);

        public RemoverArquivo delegateRemoverArquivo;

        #endregion

        //Dados de fora do domínio do UserControl. Deve ser usado para passar parâmetros para o UserControl
        #region Propriedades de entrada

        private IList<ArquivoCDL> _imagens;

        public IList<ArquivoCDL> Imagens
        {
            set
            {
                _imagens = value;
            }
            get
            {
                if (_imagens == null)
                    _imagens = new List<ArquivoCDL>();
                return _imagens;
            }
        }

        #endregion

        //Resultods obtidos pelo processamento do UserControl
        #region Propriedades de saída


        #endregion

        //Funções públicas fornecidas pelo UserControl
        #region Métodos públicos

        public byte[] GetThumbnail(object image)
        {
            byte[] array = image as byte[];
            MemoryStream imageStream = new MemoryStream(array);
            System.Drawing.Image img = System.Drawing.Image.FromStream(imageStream);

            double altura = 0, largura = 0;
            calculaTamanhoImagem(img.Height, img.Width, out altura, out largura);
            img = img.GetThumbnailImage(Convert.ToInt32(largura), Convert.ToInt32(altura), new System.Drawing.Image.GetThumbnailImageAbort(ThumbnailCallback), IntPtr.Zero);

            MemoryStream thumbnailStream = new MemoryStream();
            img.Save(thumbnailStream, System.Drawing.Imaging.ImageFormat.Png);

            return thumbnailStream.ToArray();
        }

        public bool ThumbnailCallback()
        {
            return true;
        }

        #endregion

        //Funções usadas somente dentro do UserControl
        #region Métodos privados

        private void calculaTamanhoImagem(int alturaAtual, int larguraAtual, out double novaAltura, out double novaLargura)
        {
            if (alturaAtual > larguraAtual)
            {
                novaAltura = 300;
                novaLargura = larguraAtual * ((100 * 300) / alturaAtual) / 100;
            }
            else
            {
                novaLargura = 300;
                novaAltura = alturaAtual * ((100 * 300) / larguraAtual) / 100;
            }
        }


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
            List<ArquivoCDL> arquivo = new List<ArquivoCDL>();

            if (Imagens.Count > 0)
                foreach (var i in Imagens)
                    arquivo.Add(Singleton<ArquivoBLL>.Instance.SelectByKey(i));

            DataView.DataSource = arquivo;
            DataView.DataBind();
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

        protected void DataView_ItemCommand(object source, DevExpress.Web.DataViewItemCommandEventArgs e)
        {
            if (e.CommandName == "Remover")
            {
                if (delegateRemoverArquivo != null)
                {
                    int id = int.Parse(e.CommandArgument.ToString());
                    delegateRemoverArquivo(id);
                }
            }
        }
    }
}