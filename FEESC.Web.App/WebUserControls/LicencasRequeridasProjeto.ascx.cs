using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Fluxo;
using FEESC.Framework.CooliteTool.MessageFactory;
using DevExpress.Web;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using UCrypt.vb.ClassUCrypt;


namespace FEESC.Web.App.WebUserControls
{
    public partial class LicencasRequeridasProjeto : System.Web.UI.UserControl
    {
        const string LICENCAS_REQUERIDAS = "LicencasRequeridasProjeto_licencasRequeridas";

        const int TIPO_PROCESSO_AUA = 227;//dev=162;

        bool _necessitaUploadLicenca = false;
        bool _processosDeLicenciamentoEmAndamento = false;
        bool _permitirAberturaNovosProcessos = true;

        //public bool PermitirAberturaNovosProcessos
        //{
        //    get
        //    {
        //        if (Session["LicencasRequeridasProjeto_PermitirAberturaNovosProcessos"] == null)
        //            Session["LicencasRequeridasProjeto_PermitirAberturaNovosProcessos"] = true;
        //        return (bool)Session["LicencasRequeridasProjeto_PermitirAberturaNovosProcessos"];
        //    }
        //    set { Session["LicencasRequeridasProjeto_PermitirAberturaNovosProcessos"] = value; }
        //}
        Dictionary<int, int> _licencasEncontradas = new Dictionary<int, int>();

        public int Consulta
        {
            set
            {
                Session["LicencasRequeridasProjeto_Consulta"] = value;
            }

            get
            {
                if (Session["LicencasRequeridasProjeto_Consulta"] != null)
                    return int.Parse(Session["LicencasRequeridasProjeto_Consulta"].ToString());
                else
                    return 0;
            }
        }

        public bool ListarLPLILO
        {
            set
            {
                Session["LicencasRequeridasProjeto_ListarLPLILO"] = value;
            }

            get
            {
                if (Session["LicencasRequeridasProjeto_ListarLPLILO"] != null)
                    return Convert.ToBoolean(Session["LicencasRequeridasProjeto_ListarLPLILO"]);
                else
                    return false;
            }
        }

        public List<SwFiscTipoProcessoCDL> licencasNaoEncontradas
        {
            get
            {
                if (Session["LicencasRequeridasProjeto_LicencasNaoEncontradas"] == null)
                    Session["LicencasRequeridasProjeto_LicencasNaoEncontradas"] = new List<SwFiscTipoProcessoCDL>();

                return (List<SwFiscTipoProcessoCDL>)Session["LicencasRequeridasProjeto_LicencasNaoEncontradas"];
            }
        }

        public bool NecessitaUploadLicenca
        {
            get { return _necessitaUploadLicenca; }
        }

        public bool ProcessosDeLicenciamentoEmAndamento
        {
            get { return _processosDeLicenciamentoEmAndamento; }
        }

        public Dictionary<int, int> licencasEncontradas
        {
            set
            {
                if (Session[LICENCAS_REQUERIDAS] == null)
                    Session[LICENCAS_REQUERIDAS] = value;
                else
                    (Session[LICENCAS_REQUERIDAS] as Dictionary<int, int>).Union(value);
            }
            get
            {
                if (Session[LICENCAS_REQUERIDAS] == null)
                    Session[LICENCAS_REQUERIDAS] = new Dictionary<int, int>();

                return (Dictionary<int, int>)Session[LICENCAS_REQUERIDAS];
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Consulta != 0)
                    listaLicencasRequeridas();
            }
        }

        public void listaLicencasRequeridas()
        {
            CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(Consulta);

            Dictionary<string, SwFiscTipoProcessoCDL> confLicencas = Singleton<FmConfiguracoesLicencaBLL>.Instance.listaLicencasAmbientais();
            //limpa a session
            licencasEncontradas.Clear();
            licencasNaoEncontradas.Clear();
            tableLicencasRequeridas.Rows.Clear();
            try
            {
                IList<SwFiscTipoProcessoCDL> licencasObrigatorias = null;
                licencasObrigatorias = Singleton<GnProcessoBLL>.Instance.licencasRequeridasConsulta(consulta, ListarLPLILO);

                if (licencasObrigatorias != null)
                {
                    foreach (SwFiscTipoProcessoCDL licenca in licencasObrigatorias)
                    {
                        TableRow row = new TableRow();
                        TableCell cellDescricao = new TableCell();
                        TableCell cellLink = new TableCell();
                        HyperLink link = new HyperLink();
                        ASPxLabel lblProcessoNaoEncontrado = new ASPxLabel();
                        ASPxLabel lblDescricao = new ASPxLabel();

                        lblDescricao.Text = licenca.AssuntoErp.Assunto;
                        cellDescricao.Controls.Add(lblDescricao);
                        //ALVARA SAINTARIO INICIAL
                        if (licenca.Equals(Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(249)))
                        {
                            AlvaraSanitarioCDL alvara = null;
                            //TODO: APOS CRIADA PESSOA ATRAVES DA INTERGRAÇÃO COM REGIM PEGAR O ID DA PESSOA CRIADA PARA ABRIR O PRC ALV SANITARIO
                            if (consulta.TipoConsultaImob.Id == 1)//construir
                            {
                                CaConsultaConstruirCDL construir = Singleton<CaConsultaConstruirBLL>.Instance.SelectByKey(consulta.Id);
                                alvara = Singleton<AlvaraSanitarioBLL>.Instance.GetAlvaraInicialPessoa(construir.IdPessoa);
                            }
                            else if (consulta.TipoConsultaImob.Id == 2)//estabelecer
                                alvara = Singleton<AlvaraSanitarioBLL>.Instance.GetAlvaraInicialPessoa(consulta.Sefaz.IdRequerente);

                            if (alvara != null)
                            {
                                if (alvara.DataEmissao != null)
                                {
                                    link.Text = string.Concat("Processo de Alvará: ", alvara.Processo);
                                }
                                else
                                    link.Text = string.Concat("Processo de Alvará não concluído: ", alvara.Processo);
                                //link.NavigateUrl = "~/Pages/Visa/Peticoes/Alvara.aspx";
                                link.NavigateUrl = "http://www.blumenau.sc.gov.br/visa/";
                                link.Target = "_blank";
                                cellLink.Controls.Add(link);
                            }
                            else
                            {
                                link.Text = "Abrir processo de Alvará Sanitário Inicial";
                                //link.NavigateUrl = "~/Pages/Visa/Peticoes/Alvara.aspx";
                                link.NavigateUrl = "http://www.blumenau.sc.gov.br/visa/";
                                link.Target = "_blank";
                                cellLink.Controls.Add(link);
                            }
                        }
                        else
                        {
                            GnProcessoCDL processo = Singleton<FmConfiguracoesLicencaBLL>.Instance.processoPossuiLicenca(consulta.Id, licenca);
                            if (processo != null)
                            {
                                ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(processo.IdProcessoSiatu);
                                if (processo.DataConclusao != null)
                                {
                                    if (processo.Numero == 0)
                                        link.Text = "Processo encontrado: LICENÇA NÃO EMITIDA";
                                    else
                                        link.Text = "Processo encontrado: " + proc;
                                    licencasEncontradas.Add(licenca.Id, processo.Id);
                                }
                                else
                                {
                                    link.Text = "Processo encontrado (mas ainda não concluído): " + proc;
                                    _processosDeLicenciamentoEmAndamento = true;
                                }

                                string idProcessoCript = Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
                                link.NavigateUrl = "~/Pages/FAEMA/dadosLicenca.aspx?idProcesso=" + idProcessoCript;

                                cellLink.Controls.Add(link);
                            }
                            else
                            {
                                //if (!PermitirAberturaNovosProcessos)
                                //     lblProcessoNaoEncontrado.Text = "Processo de licenciamento não encontrado";
                                //else

                                //RETIRADA FUNCIONALIDADE PARA CABRIR ALVARÁ POR ELSTE LINK CHAMADO - 2296.
                                // FOI SUBSTITUIDO POR AVISO QUE O PROCESSO NAO FOI ENCONTRADO.
                                //link.Text = "Abrir processo de licenciamento";

                                link.Text = "Processo não encontrado.";

                                //Se for licença ambiental
                                List<SwFiscTipoProcessoCDL> licencasAmbientais = new List<SwFiscTipoProcessoCDL>();
                                licencasAmbientais.Add(confLicencas["LP"]);
                                licencasAmbientais.Add(confLicencas["LI"]);
                                licencasAmbientais.Add(confLicencas["LO"]);
                                licencasAmbientais.Add(confLicencas["LPLI"]);
                                licencasAmbientais.Add(confLicencas["LILO"]);
                                licencasAmbientais.Add(confLicencas["LPLILO"]);

                                //if (PermitirAberturaNovosProcessos)
                                //{

                                //comentado devido ao chamado 2296 
                                //if (licencasAmbientais.Contains(licenca))
                                //    link.NavigateUrl = "~/Pages/FAEMA/obterLicenciamentoAmbiental.aspx?idConsulta=" + Convert.ToString(consulta.Id) + "&TipoProcesso=" + Convert.ToString(licenca.Id);
                                ////se for AuA
                                //else if (licenca == confLicencas["Aua"])
                                //    link.NavigateUrl = "~/Pages/FAEMA/obterLicenciamento.aspx?idConsulta=" + Convert.ToString(consulta.Id) + "&TipoProcesso=" + Convert.ToString(licenca.Id);
                                ////se for licença comum
                                //else
                                //    link.NavigateUrl = "~/Pages/FAEMA/obterLicenciamento.aspx?idConsulta=" + Convert.ToString(consulta.Id) + "&TipoProcesso=" + Convert.ToString(licenca.Id);

                                //indicar que alguma licença não foi encontrada no sistema
                                _necessitaUploadLicenca = true;
                                //}

                                licencasNaoEncontradas.Add(licenca);

                                //if (!PermitirAberturaNovosProcessos)
                                //    cellLink.Controls.Add(lblProcessoNaoEncontrado);
                                //else


                                //chamado 2296 -  para desabilitar esta funcionalidade.
                                link.Enabled = false;

                            }
                        }
                        cellLink.Controls.Add(link);
                        row.Cells.Add(cellDescricao);
                        row.Cells.Add(cellLink);

                        tableLicencasRequeridas.Rows.Add(row);
                    }
                }
            }
            catch (Exception e)
            {
                CooliteMsg.ShowMessageErro(e.Message);
            }

            if (tableLicencasRequeridas.Rows.Count == 0)
            {
                TableRow row = new TableRow();
                TableCell cell = new TableCell();

                cell.Text = "Nenhuma licença adicional é requerida para este projeto.";
                row.Cells.Add(cell);
                tableLicencasRequeridas.Rows.Add(row);

                _necessitaUploadLicenca = false;
                _processosDeLicenciamentoEmAndamento = false;
            }
        }
    }
}