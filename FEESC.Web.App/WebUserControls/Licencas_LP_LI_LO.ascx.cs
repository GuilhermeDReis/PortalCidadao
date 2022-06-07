using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Model.CDL.Faema;
using NHibernate.Mapping;
using DevExpress.Web;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.WebUserControls
{

    public partial class Licencas_LP_LI_LO : System.Web.UI.UserControl
    {
        const string LICENCAS_REQUERIDAS = "LicencasRequeridasLPLILO_licencasRequeridas";
        const string CONSULTA = "LicencasRequeridasLPLILO_Consulta";
        const string TIPO_PROCESSO = "LicencasRequeridasLPLILO_TipoProjeto";
        const string LICENCA_REQUERIDAS = "LicencasRequeridasLPLILO_LicencaRequeridas";

        bool LO = false;
        bool LI = false;
        bool LP = false;

        bool possuiLO = false;
        bool possuiLI = false;
        bool possuiLP = false;

        public int TipoProcesso
        {
            set { Session[TIPO_PROCESSO] = value; }
            get { return int.Parse(Session[TIPO_PROCESSO].ToString()); }
        }

        public int Consulta
        {
            set
            {
                Session[CONSULTA] = value;
                buscaConsulta();
            }
            get
            {
                if (Session[CONSULTA] != null)
                    return int.Parse(Session[CONSULTA].ToString());
                else
                    return 0;
            }
        }

        public Dictionary<int, int> licencasEncontradas
        {
            set
            {
                if (Session[LICENCAS_REQUERIDAS] == null)
                {
                    Session[LICENCAS_REQUERIDAS] = value;
                }
                else
                {
                    (Session[LICENCAS_REQUERIDAS] as Dictionary<int, int>).Union(value);
                }
            }
            get
            {
                if (Session[LICENCAS_REQUERIDAS] == null)
                {
                    Session[LICENCAS_REQUERIDAS] = new Dictionary<int, int>();
                }

                return (Dictionary<int, int>)Session[LICENCAS_REQUERIDAS];
            }
        }

        public Dictionary<string, SwFiscTipoProcessoCDL> LicencasRequeridas
        {
            get
            {
                if (Session[LICENCAS_REQUERIDAS] == null)
                    Session[LICENCAS_REQUERIDAS] = new Dictionary<string, SwFiscTipoProcessoCDL>();

                return (Dictionary<string, SwFiscTipoProcessoCDL>)Session[LICENCAS_REQUERIDAS];
            }
        }

        //public bool PossuiLicencaRequerida()
        //{
        //    switch (LicencaRequerida)
        //    {
        //        case "LP":
        //            return possuiLP;

        //        case "LI":
        //            return possuiLI;

        //        case "LO":
        //            return possuiLO;

        //        default:
        //            return false;
        //    }

        //}


        protected void Page_Load(object sender, EventArgs e)
        {


            //GnProcessoCDL processo;
            //processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(116);

            //if (!IsPostBack)
            //{
            //    buscaConsulta();
            //}
        }

        private void buscaConsulta()
        {
            string navigateURLObterLicenca = "~/Pages/FAEMA/obterLicenciamento.aspx?TipoProcesso=";
            Dictionary<string, SwFiscTipoProcessoCDL> listaLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();

            GnProcessoCDL processoLP = Singleton<FmConfiguracoesLicencaBLL>.Instance.processoPossuiLicenca(Consulta, Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasEquivalentes("LP"));
            GnProcessoCDL processoLI = Singleton<FmConfiguracoesLicencaBLL>.Instance.processoPossuiLicenca(Consulta, Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasEquivalentes("LI"));
            GnProcessoCDL processoLO = Singleton<FmConfiguracoesLicencaBLL>.Instance.processoPossuiLicenca(Consulta, Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasEquivalentes("LO"));

            possuiLO = (processoLO != null);
            possuiLI = (processoLI != null);
            possuiLP = (processoLP != null);

            //limpa o dicionário de retorno das licenças encontradas
            licencasEncontradas.Clear();

            if (possuiLO)
            {
                //preenche o dicionário de retorno das licenças encontradas
                licencasEncontradas.Add(listaLicencas["LO"].Id, processoLO.Id);

                //desabilita LPLILO
                linkObterLPLILO.Visible = false;
                //desabilita LILO
                linkObterLILO.Visible = false;
                //desabilita LO
                linkObterLO.Visible = false;
                //desabilita LP
                linkObterLP.Visible = false;
                //desabilita LPLI
                linkObterLPLI.Visible = false;
                //desabilita LI
                linkObterLI.Visible = false;

                linkLO.Text = processoLO.Numero + "/" + processoLO.Exercicio;
                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(processoLO.Id.ToString());
                linkLO.NavigateUrl = "~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript;

                lblObterLicencas.Visible = false;
                lblVazio.Visible = false;
            }
            else
            {
                linkLO.Text = "Processo não encontrado";
            }

            if (possuiLI)
            {

                //preenche o dicionário de retorno das licenças encontradas
                if (!licencasEncontradas.ContainsKey(processoLI.TipoProcesso.Id))
                    licencasEncontradas.Add(listaLicencas["LI"].Id, processoLI.Id);

                //desabilita LPLILO
                linkObterLPLILO.Visible = false;
                //desabilita LPLI
                linkObterLPLI.Visible = false;
                //desabilita LILO
                linkObterLILO.Visible = false;
                //desabilita LI
                linkObterLI.Visible = false;
                //desabilita LP
                linkObterLI.Visible = false;

                linkLI.Text = processoLI.Numero + "/" + processoLI.Exercicio;
                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(processoLI.Id.ToString());
                linkLO.NavigateUrl = "~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript;
            }
            else
            {
                if (possuiLO)
                    linkLI.Text = "Não há necessidade da licença";
                else
                    linkLI.Text = "Processo não encontrado";
            }

            if (possuiLP)
            {
                //preenche o dicionário de retorno das licenças encontradas
                if (!licencasEncontradas.ContainsKey(listaLicencas["LP"].Id))
                    licencasEncontradas.Add(processoLP.TipoProcesso.Id, processoLP.Id);


                //desabilita LPLILO
                linkObterLPLILO.Visible = false;
                //desabilita LPLI
                linkObterLPLI.Visible = false;
                //desabilita LP
                linkObterLP.Visible = false;


                linkLP.Text = processoLP.Numero + "/" + processoLP.Exercicio;
                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(processoLP.Id.ToString());
                linkLP.NavigateUrl = "~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript;
            }
            else
            {
                if (possuiLO || possuiLI)
                    linkLP.Text = "Não há necessidade da licença";
                else
                    linkLP.Text = "Processo não encontrado";
            }

            linkObterLP.NavigateUrl = navigateURLObterLicenca + listaLicencas["LP"].Id + "&idConsulta=" + Consulta;
            linkObterLI.NavigateUrl = navigateURLObterLicenca + listaLicencas["LI"].Id + "&idConsulta=" + Consulta;
            linkObterLO.NavigateUrl = navigateURLObterLicenca + listaLicencas["LO"].Id + "&idConsulta=" + Consulta;
            linkObterLPLI.NavigateUrl = navigateURLObterLicenca + listaLicencas["LPLI"].Id + "&idConsulta=" + Consulta;
            linkObterLILO.NavigateUrl = navigateURLObterLicenca + listaLicencas["LILO"].Id + "&idConsulta=" + Consulta;
            linkObterLPLILO.NavigateUrl = navigateURLObterLicenca + listaLicencas["LPLILO"].Id + "&idConsulta=" + Consulta;

            if (possuiLP && possuiLI && possuiLO)
            {
                lblObterLicencas.Visible = false;
                lblVazio.Visible = false;
            }
        }

        private void listaLicencas()
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();

            TableRow row;
            TableCell cellNomeLicenca;
            ASPxLabel lblNomeLicenca;
            HyperLink linkLicenca;

            if (LicencasRequeridas.ContainsKey("LP"))
            {
                row = new TableRow();
                cellNomeLicenca = new TableCell();
                
                lblNomeLicenca = new ASPxLabel();
                linkLicenca = new HyperLink();

                CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(Consulta);
                GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.pesquisaProjetoConsulta(consulta, confLicencas["LP"]);
                
                if (processo != null)
                {
                    linkLicenca.Text = "Licença não encontrada";
                }
                else
                {
                    linkLicenca.Text = processo.Numero + "/" + processo.Exercicio;
                    linkLicenca.NavigateUrl = "~/PAGES/FAEMA/Licencas/dadosLicenca.aspx?idProcesso=" + processo.Id;
                }

                lblNomeLicenca.Text = "Licença prévia:";
                cellNomeLicenca.Controls.Add(lblNomeLicenca);
                cellNomeLicenca.Controls.Add(linkLicenca);
                row.Cells.Add(cellNomeLicenca);
                tableLicencas.Rows.Add(row);


            }
        }

        protected void gridLicencas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            string licenca = (string)e.Row.DataItem;

            ASPxLabel lblNomeLicenca = (ASPxLabel)e.Row.FindControl("lblNomeLicenca");
            HyperLink link = (HyperLink)e.Row.FindControl("linkLicenca");
            ASPxRadioButton rbObterLicencaConjunta = (e.Row.FindControl("rbObterLicencaConjunta") as ASPxRadioButton);
            ASPxRadioButton rbAssinarTermoResponsabilidade = (e.Row.FindControl("rbAssinarTermoResponsabilidade") as ASPxRadioButton);
            HiddenField hfLicenca = (HiddenField)e.Row.FindControl("hfLicenca");
            lblNomeLicenca.Text = confLicencas[licenca].AssuntoErp.Assunto;
            hfLicenca.Value = licenca;

            //verificação se a licença já foi obtida
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(Consulta);
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.pesquisaProjetoConsulta(consulta, confLicencas[licenca]);
            if(processo != null)
            {
                link.Text = processo.Numero + "/" + processo.Exercicio;
                link.NavigateUrl = "~/Pages/FAEMA/Licencas/dadosLicenca.aspx?idProcesso=" + processo.Id;
                rbAssinarTermoResponsabilidade.Visible = false;
                rbObterLicencaConjunta.Visible = false;
            }
            else
            {
                link.Text = "Licença não encontrada";
                link.NavigateUrl="#";
                rbAssinarTermoResponsabilidade.Visible = true;
                rbObterLicencaConjunta.Visible = true;

                //configuração dos checkboxes
                if (licenca == "LO")
                {
                    rbObterLicencaConjunta.Visible = false;
                    rbAssinarTermoResponsabilidade.Visible = false;
                }
                else if (licenca == "LI")
                {
                    rbObterLicencaConjunta.Visible = (LicencasRequeridas.ContainsKey("LP") || LicencasRequeridas.ContainsKey("LO"));                        
                }
                else if (licenca == "LP")
                {
                    rbObterLicencaConjunta.Visible = (LicencasRequeridas.ContainsKey("LI"));
                }
            }

            
        }
    }
}