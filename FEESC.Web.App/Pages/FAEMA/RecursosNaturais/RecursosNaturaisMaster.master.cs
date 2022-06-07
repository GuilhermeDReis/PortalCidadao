using DevExpress.Web;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.FAEMA.RecursosNaturais
{
    public partial class RecursosNaturaisMaster : System.Web.UI.MasterPage
    {
        public bool DisableButtonCancelarProcesso { get; set; }

        private EtapasRecursosNaturais PrimeiraEtapa
        {
            get { return (EtapasRecursosNaturais)Session["PrimeiraEtapaRecursosNaturais"]; }
            set { Session["PrimeiraEtapaRecursosNaturais"] = value; }
        }
        private EtapasRecursosNaturais UltimaEtapa
        {
            get { return (EtapasRecursosNaturais)Session["UltimaEtapaRecursosNaturais"]; }
            set { Session["UltimaEtapaRecursosNaturais"] = value; }
        }

        private const string CONFIGURACAO_PROCESSO = "__ABERTURA_PROCESSO_RECURSOS_NATURAIS";
        public ConfiguracaoProcesso AberturaProcesso
        {
            get { return Session[CONFIGURACAO_PROCESSO] == null ? null : (ConfiguracaoProcesso)Session[CONFIGURACAO_PROCESSO]; }
            set { Session[CONFIGURACAO_PROCESSO] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            btnCancelarBottom.ClientVisible = !DisableButtonCancelarProcesso;
            if (AberturaProcesso == null)
            {
                AberturaProcesso = new ConfiguracaoProcesso();
            }
        }

        public void MostrarAviso(string msg)
        {
            Master.MostrarAviso(msg);
        }

        public void MostrarAvisoCallback(string msg, ASPxWebControl control)
        {
            Master.MostrarAvisoCallback(msg, control);
        }

        public void RetirarEtapasPosteriores(System.Web.UI.Page pagina)
        {
            EtapasRecursosNaturais etapaAux = UltimaEtapa;
            EtapasRecursosNaturais etapaAux2;
            while (etapaAux != null)
            {
                etapaAux2 = etapaAux;
                if (etapaAux2.PaginaEtapa.AppRelativeVirtualPath.Equals(pagina.AppRelativeVirtualPath))
                {
                    break;
                }
                etapaAux = etapaAux2.EtapaAnterior;
                RetirarEtapa(etapaAux2.PaginaEtapa);
            }
        }

        public EtapasRecursosNaturais NovaEtapa(string nomeEtapa, System.Web.UI.Page paginaEtapa)
        {
            return new EtapasRecursosNaturais
            {
                EtapaAnterior = null,
                NomeEtapa = nomeEtapa,
                PaginaEtapa = paginaEtapa,
                ProximaEtapa = null
            };
        }

        public bool ExisteEtapa(System.Web.UI.Page pagina)
        {
            EtapasRecursosNaturais etapaAux = PrimeiraEtapa;
            while (etapaAux != null)
            {
                if (etapaAux.PaginaEtapa.AppRelativeVirtualPath.Equals(pagina.AppRelativeVirtualPath))
                {
                    return true;
                }
                etapaAux = etapaAux.ProximaEtapa;
            }
            return false;
        }

        public string PathEtapaAnterior(System.Web.UI.Page pagina)
        {
            EtapasRecursosNaturais etapaAux = PrimeiraEtapa;
            while (etapaAux != null)
            {
                if (etapaAux.PaginaEtapa.AppRelativeVirtualPath.Equals(pagina.AppRelativeVirtualPath))
                {
                    break;
                }
                etapaAux = etapaAux.ProximaEtapa;
            }

            return etapaAux.EtapaAnterior.PaginaEtapa.AppRelativeVirtualPath;
        }

        public void InserirEtapa(EtapasRecursosNaturais etapa)
        {
            etapa.ProximaEtapa = null;
            etapa.EtapaAnterior = UltimaEtapa;
            if (PrimeiraEtapa == null)
            {
                PrimeiraEtapa = etapa;
            }
            else
            {
                UltimaEtapa.ProximaEtapa = etapa;
            }
            UltimaEtapa = etapa;
        }

        public void RetirarEtapa(System.Web.UI.Page pagina)
        {
            EtapasRecursosNaturais etapaAux = PrimeiraEtapa;
            while (etapaAux != null)
            {
                if (etapaAux.PaginaEtapa.AppRelativeVirtualPath.Equals(pagina.AppRelativeVirtualPath))
                {
                    break;
                }
                etapaAux = etapaAux.ProximaEtapa;
            }

            if (etapaAux != null)
            {
                if (etapaAux.PaginaEtapa.AppRelativeVirtualPath.Equals(PrimeiraEtapa.PaginaEtapa.AppRelativeVirtualPath))
                {
                    PrimeiraEtapa = PrimeiraEtapa.ProximaEtapa;
                    if (PrimeiraEtapa != null)
                    {
                        PrimeiraEtapa.EtapaAnterior = null;
                    }
                }
                else if (etapaAux.PaginaEtapa.AppRelativeVirtualPath.Equals(UltimaEtapa.PaginaEtapa.AppRelativeVirtualPath))
                {
                    UltimaEtapa = UltimaEtapa.EtapaAnterior;
                    UltimaEtapa.ProximaEtapa = null;
                }
                else
                {
                    etapaAux.EtapaAnterior.ProximaEtapa = etapaAux.ProximaEtapa;
                    etapaAux.ProximaEtapa.EtapaAnterior = etapaAux.EtapaAnterior;
                }
                etapaAux = null;
            }
        }

        public void ResetarEtapas()
        {
            EtapasRecursosNaturais etapaAux = PrimeiraEtapa;
            while (PrimeiraEtapa != null)
            {
                etapaAux = PrimeiraEtapa;
                PrimeiraEtapa = etapaAux.ProximaEtapa;
                etapaAux = null;
            }
            Session.Remove("UltimaEtapaRecursosNaturais");
            Session.Remove("PrimeiraEtapaRecursosNaturais");
        }

        public void AtualizarEtapas()
        {
            HtmlGenericControl divEtapas = new HtmlGenericControl("div");
            divEtapas.Style.Add("padding", "10px");
            divEtapas.ID = "divEtapas";
            EtapasRecursosNaturais etapaAux = PrimeiraEtapa;
            string etapasStr = "Etapas realizadas:<br />";
            while (etapaAux != null)
            {
                if (etapaAux != UltimaEtapa)
                {
                    int startIndex = etapaAux.PaginaEtapa.AppRelativeVirtualPath.LastIndexOf("/") + 1;
                    int count = etapaAux.PaginaEtapa.AppRelativeVirtualPath.Length - startIndex;
                    etapasStr += string.Format("<a href=\"{0}\">{1}</a>",
                                                etapaAux.PaginaEtapa.AppRelativeVirtualPath.Substring(startIndex, count),
                                                etapaAux.NomeEtapa);
                }
                else
                {
                    etapasStr += etapaAux.NomeEtapa;
                }

                if (etapaAux.ProximaEtapa != null)
                {
                    etapasStr += " > ";
                }
                etapaAux = etapaAux.ProximaEtapa;
            }
            divEtapas.InnerHtml = etapasStr;
            ContentPlaceHolder1.Controls.AddAt(0, divEtapas);
        }

        protected void btnCancelarBottom_Click(object sender, EventArgs e)
        {
            CancelarAbertura();
            Response.Redirect("SelecaoTipoProcesso.aspx");
        }

        public void CancelarAbertura()
        {
            ResetarEtapas();
            //Session.RemoveAll();
            Session.Remove(CONFIGURACAO_PROCESSO);
        }

    }

    public class ConfiguracaoProcesso
    {
        public TipoArea TipoArea { get; set; }
        public ViImovelCDL Imovel { get; set; }
        public ViLoteCDL Lote { get; set; }
        public string LogradouroRural { get; set; }
        public string ComplementoRural { get; set; }
        public string BairroRural { get; set; }
        public string NumeroINCRA { get; set; }
        public string NumeroMatricula { get; set; }
        public int? QuantidadeArvores { get; set; }
        public int IdRequerente { get; set; }
        public string InformacaoAdicional { get; set; }
        public int? NumeroCadastroIBAMA { get; set; }
        public double AreaTotalLote { get; set; }
        public double AreaUtilizada { get; set; }
        public double AreaHectare { get; set; }
        public GnClassificacaoCDL Classificacao { get; set; }
        public bool? HaveraReutilizacaoMadeira { get; set; }
        public bool? IsPequenoProdutor { get; set; }
        public string DescricaoFinalidadeOutros { get; set; }
        public IList<GnFinalidadeCDL> Finalidades { get; set; }
        public SwFiscTipoProcessoCDL TipoProcesso { get; set; }
    }

    public enum TipoArea
    {
        Rural = 1,
        Urbana = 2,
    }

    public class EtapasRecursosNaturais
    {
        public EtapasRecursosNaturais EtapaAnterior { get; set; }
        public string NomeEtapa { get; set; }
        public System.Web.UI.Page PaginaEtapa { get; set; }
        public EtapasRecursosNaturais ProximaEtapa { get; set; }
    }
}