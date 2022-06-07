using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Faema;
using System.Text;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;

namespace FEESC.Web.App.WebUserControls
{
    public partial class DetalhesProcesso : System.Web.UI.UserControl
    {
        //tipo processo
        public string TipoProcesso
        {
            get { return lblTipoProcesso.Text; }
            set { lblTipoProcesso.Text = value; }
        }

        //classificação
        public GnClassificacaoCDL Classificacao
        {
            set { Session["DetalhesProcesso_Classificacao"] = value; }
            get { return (GnClassificacaoCDL)Session["DetalhesProcesso_Classificacao"]; }
        }

        //consulta
        public CaConsultaCDL Consulta
        {
            set { Session["DetalhesProcesso_Consulta"] = value; }
            get { return (CaConsultaCDL)Session["DetalhesProcesso_Consulta"]; }
        }

        //requerente
        public ViPessoaPfPjSiatuCDL Requerente
        {
            set { Session["DetalhesProcesso_Requerente"] = value; }
            get { return (ViPessoaPfPjSiatuCDL)Session["DetalhesProcesso_Requerente"]; }
        }

        //imovel
        public ViImovelCDL Imovel
        {
            set { Session["DetalhesProcesso_Imovel"] = value; }
            get { return (ViImovelCDL)Session["DetalhesProcesso_Imovel"]; }
        }

        //unidades
        public IList<ViImovelUnidadeCDL> Unidades
        {
            set { Session["DetalhesProcesso_Unidades"] = value; }
            get
            {
                if (Session["DetalhesProcesso_Unidades"] == null)
                    Session["DetalhesProcesso_Unidades"] = new List<ViImovelUnidadeCDL>();

                return (IList<ViImovelUnidadeCDL>)Session["DetalhesProcesso_Unidades"];
            }
        }

        //finalidades
        public IList<GnFinalidadeCDL> Finalidades
        {
            set { Session["DetalhesProcesso_Finalidades"] = value; }
            get
            {
                if (Session["DetalhesProcesso_Finalidades"] == null)
                    Session["DetalhesProcesso_Finalidades"] = new List<GnFinalidadeCDL>();

                return (IList<GnFinalidadeCDL>)Session["DetalhesProcesso_Finalidades"];
            }
        }

        //área urbana/rural
        public string AreaUrbana
        {
            set { Session["DetalhesProcesso_AreaUrbana"] = value; }
            get
            {
                if (Session["DetalhesProcesso_AreaUrbana"] != null)
                    return Session["DetalhesProcesso_AreaUrbana"].ToString();
                else
                    return "";
            }
        }

        //área total do imóvel
        public string AreaTotalImovel
        {
            set { Session["DetalhesProcesso_AreaTotalImovel"] = value; }
            get
            {
                if (Session["DetalhesProcesso_AreaTotalImovel"] != null)
                    return Session["DetalhesProcesso_AreaTotalImovel"].ToString();
                else
                    return "";
            }
        }

        //taxa
        public string Taxa
        {
            set { Session["DetalhesProcesso_Taxa"] = value; }
            get
            {
                if (Session["DetalhesProcesso_Taxa"] != null)
                    return Session["DetalhesProcesso_Taxa"].ToString();
                else
                    return "";
            }
        }

        //detalhes do processo
        public string Detalhes
        {
            set { Session["DetalhesProcesso_Detalhes"] = value; }
            get
            {
                if (Session["DetalhesProcesso_Detalhes"] != null)
                    return Session["DetalhesProcesso_Detalhes"].ToString();
                else
                    return "";
            }
        }

        //detalhes do processo
        public GnProcessoCDL Processo
        {
            set { Session["DetalhesProcesso_Processo"] = value; }
            get
            {
                if (Session["DetalhesProcesso_Processo"] != null)
                    return (GnProcessoCDL)Session["DetalhesProcesso_Processo"];
                else
                    return new GnProcessoCDL();
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //limpeza as propriedades
                //TipoProcesso = null;
                Classificacao = null;
                Consulta = null;
                Requerente = null;
                Imovel = null;
                Unidades = null;
                Finalidades = null;
                AreaUrbana = null;
                AreaTotalImovel = null;
                Taxa = null;
                Detalhes = null;
                Processo = null;
            }
            else
            {
                preencherTabelaDetalhes();
            }
        }

        public void preencherTabelaDetalhes()
        {
            Dictionary<string, string> detalhes = new Dictionary<string, string>();

            TableRow row;
            TableCell cellChave;
            TableCell cellValor;
            ASPxLabel lblChave;
            ASPxLabel lblValor;

            Table1.Rows.Clear();

            //processo
            if (Processo.Id != 0)
            {
                row = new TableRow();
                cellChave = new TableCell();
                cellValor = new TableCell();

                lblChave = new ASPxLabel();
                lblChave.Text = "Processo:";
                cellChave.Controls.Add(lblChave);

                lblValor = new ASPxLabel();
                ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(Processo.IdProcessoSiatu);
                lblValor.Text = proc.Numero + "/" + proc.Exercicio;
                cellValor.Controls.Add(lblValor);

                row.Cells.Add(cellChave);
                row.Cells.Add(cellValor);

                Table1.Rows.Add(row);
            }

            //consulta
            if (Consulta != null)
            {
                row = new TableRow();
                cellChave = new TableCell();
                cellValor = new TableCell();

                lblChave = new ASPxLabel();
                lblChave.Text = "Consulta:";
                cellChave.Controls.Add(lblChave);

                lblValor = new ASPxLabel();
                if (Consulta.Sefaz != null)
                    lblValor.Text = Consulta.Sefaz.NumeroConsulta != null ? Consulta.Sefaz.NumeroConsulta.ToString() : "";
                else lblValor.Text = Consulta.NumeroConsulta != null ? Consulta.NumeroConsulta.ToString() : "";
                cellValor.Controls.Add(lblValor);

                row.Cells.Add(cellChave);
                row.Cells.Add(cellValor);

                Table1.Rows.Add(row);
            }

            row = new TableRow();
            cellChave = new TableCell();
            cellValor = new TableCell();

            //inserir o imóvel e as unidades
            if (Imovel != null)
            {
                string localizacao =
                    Imovel.LogradouroImovel + ", " +
                    Imovel.NumeroImovel + ", " +
                    "Bairro: " + Imovel.BairroImovel + ", " +
                    "Cep: " + Imovel.CepImovel;

                lblChave = new ASPxLabel();
                lblChave.Text = "Localização:";
                cellChave.Controls.Add(lblChave);

                lblValor = new ASPxLabel();
                lblValor.Text = localizacao;
                cellValor.Controls.Add(lblValor);

                row.Cells.Add(cellChave);
                row.Cells.Add(cellValor);

                Table1.Rows.Add(row);
            }
            else
            {
                string localizacao = getEnderecoProcesso(Processo);
                lblChave = new ASPxLabel();
                lblChave.Text = "Localização:";
                cellChave.Controls.Add(lblChave);

                lblValor = new ASPxLabel();
                lblValor.Text = localizacao;
                cellValor.Controls.Add(lblValor);

                row.Cells.Add(cellChave);
                row.Cells.Add(cellValor);

                Table1.Rows.Add(row);
            }

            //unidades
            if (Unidades.Count > 0)
            {
                bool imprimiuTitulo = false;
                foreach (ViImovelUnidadeCDL unidade in Unidades)
                {
                    row = new TableRow();
                    cellChave = new TableCell();
                    cellValor = new TableCell();

                    lblChave = new ASPxLabel();
                    lblChave.Text = !imprimiuTitulo ? "Unidades:" : "";
                    cellChave.Controls.Add(lblChave);

                    imprimiuTitulo = true;

                    lblValor = new ASPxLabel();
                    lblValor.Text = unidade.UnidadeAvaliacao.ToString() + " - " + unidade.TipoUso;

                    cellValor.Controls.Add(lblValor);

                    row.Cells.Add(cellChave);
                    row.Cells.Add(cellValor);

                    Table1.Rows.Add(row);
                }
            }

            //classificação
            if (Classificacao != null)
                detalhes.Add("Classificação:", Classificacao.Nome);

            //finalidades
            if (Finalidades.Count > 0)
            {
                bool imprimiuTitulo = false;
                foreach (GnFinalidadeCDL finalidade in Finalidades)
                {
                    row = new TableRow();
                    cellChave = new TableCell();
                    cellValor = new TableCell();

                    lblChave = new ASPxLabel();
                    lblChave.Text = !imprimiuTitulo ? "Finalidades:" : "";
                    cellChave.Controls.Add(lblChave);

                    imprimiuTitulo = true;

                    lblValor = new ASPxLabel();
                    lblValor.Text = finalidade.Descricao;

                    cellValor.Controls.Add(lblValor);

                    row.Cells.Add(cellChave);
                    row.Cells.Add(cellValor);

                    Table1.Rows.Add(row);
                }
            }

            //requerente
            if (Requerente != null)
            {
                StringBuilder req = new StringBuilder();
                req.AppendLine(Requerente.Nome.ToUpper());
                req.Append(string.Concat("Endereço: ", Requerente.EnderecoFisico));
                detalhes.Add("Requerente:", req.ToString());
            }
            //área urbana/rural
            if (AreaUrbana != "")
                detalhes.Add("Área urbana/rural:", AreaUrbana);

            //área total do imóvel
            if (AreaTotalImovel != "")
                detalhes.Add("Área utilizada:", AreaTotalImovel);

            //taxa
            if (Taxa != "")
                detalhes.Add("Taxa:", Taxa);

            //detalhes do processo
            //if (Detalhes != "")
            //   detalhes.Add("Detalhes:", Detalhes);

            foreach (KeyValuePair<string, string> detalhe in detalhes)
            {
                row = new TableRow();
                cellChave = new TableCell();
                cellValor = new TableCell();

                lblChave = new ASPxLabel();
                lblValor = new ASPxLabel();

                lblChave.Text = detalhe.Key;
                cellChave.Controls.Add(lblChave);
                cellChave.Width = 130;
                row.Cells.Add(cellChave);

                lblValor.Text = detalhe.Value;
                cellValor.Controls.Add(lblValor);
                row.Cells.Add(cellValor);

                row.VerticalAlign = VerticalAlign.Top;
                Table1.Rows.Add(row);
            }
        }

        private string getEnderecoProcesso(GnProcessoCDL processo)
        {
            string enderecoRet = string.Empty;
            FmComplementacaoProcessoCDL compl = Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(processo.Id);
            if (compl != null && compl.Endereco != null)
            {
                enderecoRet += compl.Endereco.DescLogradouro;
                if (!string.IsNullOrEmpty(compl.Endereco.Complemento))
                {
                    enderecoRet += ", " + compl.Endereco.Complemento;
                }
                enderecoRet += " - " + compl.Endereco.DescBairro;
            }
            return enderecoRet;
        }
        public void preencherSemConsulta(int idImovel, int idRequerente)
        {
            if (idRequerente > 0)
                Requerente = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idRequerente);

            Imovel = Singleton<ViImovelBLL>.Instance.SelectByKey(idImovel);

            Unidades = Imovel.ImovelUnidade;

            AreaTotalImovel = Imovel.AreaTerreno;

            preencherTabelaDetalhes();
        }

        public void preencherUsandoconsulta(CaConsultaCDL consulta, int idReqProjeto)
        {
            if (consulta != null)
                Consulta = consulta;
            if (consulta.TipoConsultaImob.Id == 2)
            {
                if (idReqProjeto > 0)
                    Requerente = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idReqProjeto);
                IList<CaConsultaImovelUnidadeCDL> ciu = Singleton<CaConsultaImovelUnidadeBLL>.Instance.GetConsultaImovelInidade(consulta.Localizacao.Id);
                Imovel = ciu[0].ImovelUnidade.Imovel;
                foreach (CaConsultaImovelUnidadeCDL imovel in ciu)
                    Unidades.Add(imovel.ImovelUnidade);
                if (Consulta.Sefaz.AreaUtilizada > 0)
                    AreaTotalImovel = consulta.Sefaz.AreaUtilizada.ToString() + "m²";
            }
            else
            {
                Requerente = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(Consulta.PessoaConsulta);
                //imovel
                IList<ViImovelCDL> ListaImovelConstruir;
                ListaImovelConstruir = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaImoveisConsulta(Consulta.Id);
                Imovel = ListaImovelConstruir[0];
                Unidades.Clear();
                AreaTotalImovel = Imovel.AreaTerreno.ToString() + "m²";
            }
            //área urbana/rural
            //if (AreaTotalImovel != "")
            //    detalhes.Add("Área total do imóvel:", AreaTotalImovel);

            //taxa
            //if (Taxa != "")
            //    detalhes.Add("Taxa:", Taxa);

            preencherTabelaDetalhes();
        }

        public void preencherUsandoProcesso(GnProcessoCDL processo)
        {
            Processo = processo;
            //tipo processo
            TipoProcesso = processo.TipoProcesso.AssuntoErp.Assunto.ToUpper();
            string licencaEquivalente = string.Empty;
            if (!string.IsNullOrEmpty(processo.EquivaleLI) && processo.EquivaleLI.Equals("S"))
            {
                licencaEquivalente += "Licença de Instalação - LI";
            }
            if (!string.IsNullOrEmpty(processo.EquivaleLP) && processo.EquivaleLP.ToUpper().Equals("S"))
            {
                if (!string.IsNullOrEmpty(licencaEquivalente))
                {
                    licencaEquivalente += " / ";
                }
                licencaEquivalente += "Licença Prévia - LP";
            }
            if (!string.IsNullOrEmpty(licencaEquivalente))
            {
                TipoProcesso += " / " + licencaEquivalente.ToUpper();
            }
            //classificação
            if (processo.Classificacao != null)
                Classificacao = processo.Classificacao;

            //consulta
            if (processo.Consulta != 0)
            {
                Consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(processo.Consulta);
                if (Consulta.TipoConsultaImob.Id == 2)
                {
                    if (Consulta.Sefaz.AreaUtilizada > 0)
                        AreaTotalImovel = Consulta.Sefaz.AreaUtilizada.ToString() + "m²";
                }
                else
                    AreaTotalImovel = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaImoveisConsulta(Consulta.Id)[0].AreaTerreno + "m²";
            }

            //requerente
            Requerente = processo.Pessoa;
            //imovel
            processo.Imoveis = Singleton<GnProcessoBLL>.Instance.getImoveisProcesso(processo.Id);
            if (processo.Imoveis != null)
            {
                Imovel = processo.Imoveis[0].Imovel;
                //unidades
                Unidades.Clear();
                Singleton<GnProcessoImovelBLL>.Instance.CurrentSession.Refresh(processo.Imoveis[0]);
                foreach (GnProcessoImovelUnidadeCDL unidade in processo.Imoveis[0].Unidades)
                {
                    Unidades.Add(unidade.ImovelUnidade);
                }
            }

            //finalidades
            Finalidades.Clear();
            if (processo.Finalidades != null)
            {
                foreach (GnFinalidadeProcessoCDL finalidade in processo.Finalidades)
                    Finalidades.Add(finalidade.Finalidade);
            }

            //área urbana/rural

            //área total do imóvel

            //taxa

            //detalhes do processo
            Detalhes = processo.Descricao;

            preencherTabelaDetalhes();

        }
    }
}