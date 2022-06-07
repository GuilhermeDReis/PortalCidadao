using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Web.Security;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.BLL;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia;

namespace FEESC.Report.Utils
{
    /// <summary>
    /// Utilizado para funções e constantes genéricas
    /// </summary>
    public static class CartografiaUtils
    {

        public const string ESTILO = "~/App_Themes/Office2010Blue/{0}/styles.css";
        public const string AUTO_FORMAT = "Office2010Blue";

        public const string NaoEncontradoLoteDesenhado = "Não encontrado lote na cartografia";

        public enum TipoConsulta
        {
            Oficial = 1,
            Informativa = 2
        }

        public enum WUC_Sefaz_Abas
        {
            Principal =1,
            Secundario = 2,
            QuestaoCnae = 3,
            AtividadesAuxiliares = 4,
            Constituicao = 5,
            Descricao = 6
        }

      
        /// <summary>
        /// Identifica qual campo está sendo utilizado, usando quando é necessário fazer alguma consistência especifica
        /// </summary>
        public enum IdentificaCampo
        {
            AreaConstruida = 1,
            AreaUtilizada = 2,
            AreaEdificada = 3,
            EfluenteSanitario = 4,
            NumeroFuncionarios = 5,
            UsaVeiculo = 6,
            ResiduosSolidos = 7
        }

        /// <summary>
        ///Define qual tela está sendo executada 
        /// </summary>
        public enum Telas
        {
            Endereco = 0,
            ImovelComLote = 1,
            QuestoesPreliminares = 2,
            Sefaz = 3,            
            SefazComplemento = 4,
            Seplan = 5,
            FaemaConsemaIndustria = 6,
            FaemaTodosConsemas = 7,
            VisaCnae = 8,
            VisaAtos = 9,
            Sim = 10,
            ConclusaoConsulta = 11,
            Oficializacao = 12
        };

        
        /// <summary>
        ///Adiciona espaços entre os componentes 
        /// </summary>
        /// <param name="painel">Panel aonde será adicionao o espaço</param>
        /// <param name="numeroLinhas">O número de linhas para o espaço</param>
        public static void adicionarEspaco(Panel painel, int numeroLinhas)
        {
            for (int i = 0; i < numeroLinhas; i++)
                painel.Controls.Add(new LiteralControl("<br>"));
        }

        /***
         * Adiciona espaços entre os componentes
         * **/
        public static void adicionarEspaco(PlaceHolder painel, int numeroLinhas)
        {
            for (int i = 0; i < numeroLinhas; i++)
                painel.Controls.Add(new LiteralControl("<br>"));
        }

        private static string gerarSaltNumber()
        {
            string expressao = "";

            int dia = DateTime.Now.Day;
            int mes = DateTime.Now.Month;
            int ano = DateTime.Now.Year;
            int segundo = DateTime.Now.Second;
            int milesegundo = DateTime.Now.Millisecond;

            Int32 valorMinimo = dia * 15;
            Int32 valorMaximo = (dia * 30) + (segundo * 60) + (milesegundo * 60);

            Random rnd = new Random();
            Int32 numero = rnd.Next(valorMinimo, valorMaximo);

            string[] caracteres = {
               "$",  "S/",  "T%1",  "AA*~",  ":)¬Ws", ")",  "¬W",  "$U(y",  "gaº~w",  ":)",  
               "0",  "p!",  "2@V",  "((BB",  ":D:)d", "7",  "e§",  "AT%1",  "%W*~a",  ":(", 
               "B",  "|D",  "%Dç",  "V;Hª",  ":(:Da", "*",  "#l",  "¢ls£",  "AA:uw",  ":D", 
               
               "1",  "^A",  "2)E",  "A$h¬",  "¬¬:(q", "5",  "@x",  "TA*A",  "B¨8*~",  "=D", 
               "}",  "[G",  "*3k",  "¬¬Dr",  ":/¬¬t", "(",  "v!",  ":u1s",  "#X*~e",  "¬¬", 
               "a",  "b@",  "A]7",  "32ab",  "=D:/y", "2",  ")k",  "T:)D",  "+z*~w",  ":D",                
              };

            int randomico = rnd.Next(1, 5);
            int max = caracteres.Length - randomico;
            for (int i = randomico; i < max; i++)
            {
                expressao = expressao + caracteres[i].ToString();
            }

            return Convert.ToString(numero) + expressao;
        }

        public static string gerarHash(string chave)
        {
            string saltNumber = gerarSaltNumber();

            return FormsAuthentication.HashPasswordForStoringInConfigFile(chave + saltNumber, "sha1");
        }

  
        /// <summary>
        /// Retorna o titúlo da janela em execução na consulta estabelecer
        /// </summary>
        /// <param name="telaAtiva"></param>
        /// <returns></returns>
        public static string RetornaTituloJanelaConsultasEstabelecer(Telas telaAtiva)
        {
            try
            {
                CaParametroCDL parametro = null;

                switch (telaAtiva)
                {
                    case CartografiaUtils.Telas.Endereco:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerEndereco);
                        break;
                    case CartografiaUtils.Telas.ImovelComLote:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerImoveis);
                        break;                    
                    case CartografiaUtils.Telas.Sefaz:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerSefaz);
                        break;
                    case CartografiaUtils.Telas.SefazComplemento:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerSefazComplemento);
                        break;
                    case CartografiaUtils.Telas.Seplan:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerSeplan);
                        break;
                    case CartografiaUtils.Telas.FaemaConsemaIndustria:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerFaemaIndustria);
                        break;
                    case CartografiaUtils.Telas.FaemaTodosConsemas:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerFaemaTodosConsemas);
                        break;
                    case CartografiaUtils.Telas.VisaCnae:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerVisaCnaes);
                        break;
                    case CartografiaUtils.Telas.VisaAtos:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerVisaAtos);
                        break;
                    case CartografiaUtils.Telas.ConclusaoConsulta:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerFinalizarConsulta);
                        break;
                    case CartografiaUtils.Telas.Oficializacao:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloGravarConsulta);
                        break;
                    case CartografiaUtils.Telas.Sim:
                        parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.TituloEstabelecerSim);
                        break;
                }

                if (parametro == null) return string.Empty;

                return parametro.Valor;
            }
            catch (Exception ex)
            {
                throw (new Exception("Ao carregar o título das janelas da consulta estabelecer: " + ex.Message));
            }
        }

        
        /// <summary>
        /// Retorna o objeto situação a partir da situação.
        /// </summary>
        /// <param name="idSituacao"></param>
        /// <returns></returns>
        public static CaSituacaoCDL RetornaConsultaSituacao(CartografiaConstantes.SituacaoConsulta idSituacao)
        {
            try
            {   
                return Singleton<CaSituacaoBLL>.Instance.SelectByKey((int)idSituacao);
            }
            catch (Exception ex)
            {
                throw new Exception(" Erro ao recuperar a situação " + ex.Message);
            }
        }
    }
}
