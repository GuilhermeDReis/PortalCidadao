using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Faema;
using NHibernate;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using NHibernate.Criterion;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using DevExpress.Web;
using System.Drawing;
using FEESC.Model.BLL.Siatu;
using UCrypt.vb.ClassUCrypt;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class ListaLicenciamentos : System.Web.UI.Page
    {

        private const int TIPO_PROCESSO_AVERBACAO_RES_LEGAL = 226;
        private const int TIPO_PROCESSO_TERRAPLANAGEM = 224;
        private const int TIPO_PROCESSO_CORTE_VEGETACAO = 168;
        private const int TIPO_PROCESSO_CERTIDAO_DIVERSA = 235;

        private const int TIPO_PROCESSO_ALVARA_INST_LOC = 221;
        private const int TIPO_PROCESSO_ALVARA_CONSTRUCAO = 354;
        private const int TIPO_ASSUNTO_ESTABELECER = 492;
        private const int TIPO_LO = 156;
        private const int TIPO_LI = 161;
        private const int TIPO_LP = 229;
        private const int CCA = 624;
        private const int DANC = 625;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null)
                Response.Redirect("~/Default.aspx");

            if (!IsPostBack)
            {
                bool somenteAlvaras = false;
                if (Request.QueryString["tipo"] != null)
                {
                    if (Request.QueryString["tipo"] == "alvara")
                        somenteAlvaras = true;
                    else if (Request.QueryString["tipo"] == "FAEMA")
                        preencherTabelaLicencas(false, "FAEMA");
                }
                preencherTabelaLicencas(somenteAlvaras, null);
            }
        }

        private void preencherTabelaLicencas(bool somenteAlvaras, string Secretaria)
        {
            bool linhaSim = true;
            int idLoteAtual = 0;
            List<int> listaAlvaras = new List<int>();
            if (Secretaria == "FAEMA")
            {
                listaAlvaras.Add(TIPO_LO);
                listaAlvaras.Add(TIPO_LI);
                listaAlvaras.Add(TIPO_LP);
            }
            else
            {
                listaAlvaras.Add(TIPO_PROCESSO_ALVARA_INST_LOC);
                listaAlvaras.Add(TIPO_PROCESSO_ALVARA_CONSTRUCAO);
                listaAlvaras.Add(TIPO_ASSUNTO_ESTABELECER);
            }
            IList<GnProcessoCDL> list;
            IList<GnProcessoCDL> listSemImovel = new List<GnProcessoCDL>();
            IList<GnProcessoCDL> listProcessosEspeciais = new List<GnProcessoCDL>();
            ViPessoaTodasCDL pessoaTodas = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            list = Singleton<GnProcessoBLL>.Instance.listaProcessosUsuario_ProcessosComPermissao(pessoaTodas.Id);
            if (list != null)
            {
                if (list.Count > 0)
                    tableLicencas.Rows.Clear();

                foreach (GnProcessoCDL processo in list)
                {
                    bool imprime = true;
                    if (Secretaria == "FAEMA")
                        imprime = false;
                    else
                    {
                        if (somenteAlvaras)
                            if (listaAlvaras.Contains(processo.TipoProcesso.Id))
                                imprime = true;
                            else
                                imprime = false;
                        else
                            if (listaAlvaras.Contains(processo.TipoProcesso.Id))
                                imprime = false;
                    }
                    if (imprime)
                    {
                        //processo.Imoveis = Singleton<GnProcessoBLL>.Instance.getImoveisProcesso(processo.Id);
                        //if (processo.Imoveis[0].Imovel.IdLote != idLoteAtual)
                        if (processo.IdimovelSiatu != null)
                        {
                            ViImovelCDL imv = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(processo.IdimovelSiatu.Value.ToString());
                            if (imv.IdLote != idLoteAtual)
                            {//Novo Endereço
                                idLoteAtual = imv.IdLote;
                                //ViImovelCDL imv = Singleton<ViImovelBLL>.Instance.SelectImovelByIdImovel(processo.IdimovelSiatu);
                                string endereco = imv.SiglaLogradouroTipo + " " +
                                    imv.LogradouroImovel + ", " +
                                    (String.IsNullOrEmpty(imv.NumeroImovel) ? "" : imv.NumeroImovel + ", ") +
                                    "Bairro: " + imv.BairroImovel + ", " +
                                    "Cep: " + String.Format("{0:00000-000}", imv.CepImovel);

                                inserirLinhaEndereco(linhaSim, endereco);
                                linhaSim = false;
                            }
                        }
                        else
                        {
                            if (processo.TipoProcesso.Id == 228
                                || processo.TipoProcesso.Id == 233)
                            {
                                listProcessosEspeciais.Add(processo);
                            }
                            else
                            {
                                listSemImovel.Add(processo);
                            }
                        }

                        linhaSim = inserirProcessoTabela(linhaSim, processo);
                    }
                }
            }
            if (listSemImovel != null)
            {
                if (listSemImovel.Count > 0)
                {
                    linhaSim = inserirLinhaEnderecoSemConsulta(linhaSim, "Imóveis em área rural");
                    foreach (GnProcessoCDL processo in listSemImovel)
                    {
                        inserirProcessoRuralTabela(linhaSim, processo);
                        linhaSim = !linhaSim;
                    }
                }
            }

            if (listProcessosEspeciais != null)
            {
                if (listProcessosEspeciais.Count > 0)
                {
                    linhaSim = inserirLinhaEndereco(linhaSim, "Outros processos");

                    foreach (GnProcessoCDL processo in listProcessosEspeciais)
                    {
                        inserirProcessoTabela(linhaSim, processo);
                        linhaSim = !linhaSim;
                    }
                }
            }
        }

        private bool inserirLinhaEndereco(bool linhaSim, string endereco)
        {

            
            TableRow row;
            TableCell cellDetalhes;
            TableCell cellNumero;
            TableCell cellTipoLicenca;
            TableCell cellNumeroConsulta;
            TableCell cellDataInclusao;
            TableCell cellStatus;
            TableCell cellEndereco;
            TableCell cellDeferido;

            cellEndereco = new TableCell();
            cellEndereco.Text = endereco;
            cellEndereco.ColumnSpan = 6;

            row = new TableRow();
            row.CssClass = "linhaEndereco";
            cellEndereco.CssClass = "linhaEndereco";
            row.Cells.Add(cellEndereco);
            tableLicencas.Rows.Add(row);
            linhaSim = true;

            row = new TableRow();
            cellDetalhes = new TableCell();
            cellNumero = new TableCell();
            cellTipoLicenca = new TableCell();
            cellNumeroConsulta = new TableCell();
            cellDataInclusao = new TableCell();
            cellStatus = new TableCell();
            cellDeferido = new TableCell();

            cellNumero.Text = "Processo";
            cellTipoLicenca.Text = "Licença";
            cellNumeroConsulta.Text = "Consulta";
            cellDataInclusao.Text = "Inclusão";
            cellStatus.Text = "Situação";
            cellDeferido.Text = "Status";
            
            

            cellNumero.CssClass = "linhaCabecalho";
            cellTipoLicenca.CssClass = "linhaCabecalho";
            cellNumeroConsulta.CssClass = "linhaCabecalho";
            cellDataInclusao.CssClass = "linhaCabecalho";
            cellStatus.CssClass = "linhaCabecalho";
            cellDeferido.CssClass = "linhaCabecalho";

            row.Cells.Add(cellDetalhes);
            row.Cells.Add(cellNumero);
            row.Cells.Add(cellTipoLicenca);
            row.Cells.Add(cellNumeroConsulta);
            row.Cells.Add(cellDataInclusao);
            row.Cells.Add(cellStatus);
            row.Cells.Add(cellDeferido);

            tableLicencas.Rows.Add(row);
            return linhaSim;
        }

        private bool inserirLinhaEnderecoSemConsulta(bool linhaSim, string endereco)
        {
            TableRow row;
            TableCell cellDetalhes;
            TableCell cellNumero;
            TableCell cellTipoLicenca;
            TableCell cellNumeroConsulta;
            TableCell cellDataInclusao;
            TableCell cellStatus;
            TableCell cellEndereco;
            TableCell cellDeferido;

            cellEndereco = new TableCell();
            cellEndereco.Text = endereco;
            cellEndereco.ColumnSpan = 6;

            row = new TableRow();
            row.CssClass = "linhaEndereco";
            cellEndereco.CssClass = "linhaEndereco";
            row.Cells.Add(cellEndereco);
            tableLicencas.Rows.Add(row);
            linhaSim = true;

            row = new TableRow();
            cellDetalhes = new TableCell();
            cellNumero = new TableCell();
            cellTipoLicenca = new TableCell();
            cellNumeroConsulta = new TableCell();
            cellDataInclusao = new TableCell();
            cellStatus = new TableCell();
            cellDeferido = new TableCell();

            cellNumero.Text = "Processo";
            cellTipoLicenca.Text = "Licença";
            cellNumeroConsulta.Text = "Localização";
            cellDataInclusao.Text = "Inclusão";
            cellStatus.Text = "Status";
            cellDeferido.Text = "Deferido";
            

            cellNumero.CssClass = "linhaCabecalho";
            cellTipoLicenca.CssClass = "linhaCabecalho";
            cellNumeroConsulta.CssClass = "linhaCabecalho";
            cellDataInclusao.CssClass = "linhaCabecalho";
            cellStatus.CssClass = "linhaCabecalho";
            cellDeferido.CssClass = "linhaCabecalho";

            row.Cells.Add(cellDetalhes);
            row.Cells.Add(cellNumero);
            row.Cells.Add(cellTipoLicenca);
            row.Cells.Add(cellNumeroConsulta);
            row.Cells.Add(cellDataInclusao);
            row.Cells.Add(cellStatus);
            row.Cells.Add(cellDeferido);

            tableLicencas.Rows.Add(row);
            return linhaSim;
        }

        private bool inserirProcessoTabela(bool linhaSim, GnProcessoCDL processo)
        {
            TableRow row;
            TableCell cellDetalhes;
            TableCell cellNumero;
            TableCell cellTipoLicenca;
            TableCell cellNumeroConsulta;
            TableCell cellDataInclusao;
            TableCell cellStatus;
            TableCell cellDeferido;

            cellDetalhes = new TableCell();
            cellNumero = new TableCell();
            cellTipoLicenca = new TableCell();
            cellNumeroConsulta = new TableCell();
            cellDataInclusao = new TableCell();
            cellStatus = new TableCell();
            cellDeferido = new TableCell();

            ASPxHyperLink link = new ASPxHyperLink();
            string idProcesso = Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
            link.NavigateUrl = "~/Pages/FAEMA/dadosLicenca.aspx?idprocesso=" + idProcesso;
            link.Text = "Ver detalhes";
            cellDetalhes.Controls.Add(link);
            cellDetalhes.Width = 90;
            link.ClientSideEvents.Click = @"function(s, e) {
                                                     Callback.PerformCallback();
                                                     
                                                     }";
            cellDetalhes.CssClass = "celulaLinhaLicenca";

            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(processo.IdProcessoSiatu);
           
                FmComplementacaoProcessoCDL status = Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(processo.Id);
            cellNumero.Text = proc.ToString();
            cellNumero.CssClass = "celulaLinhaLicenca";

            cellTipoLicenca.Text = processo.TipoProcesso.AssuntoErp.Assunto;
            string licencaEquivalente = string.Empty;
            if (!string.IsNullOrEmpty(processo.EquivaleLI) && processo.EquivaleLI.Equals("S"))
            {
                licencaEquivalente = "Licença de Instalação - LI";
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
                cellTipoLicenca.Text += " / " + licencaEquivalente;
            }

            if (processo.Classificacao != null)
                cellTipoLicenca.Text += "/" + processo.Classificacao.Nome;
            cellTipoLicenca.CssClass = "celulaLinhaLicenca";

            if (processo.Consulta != 0)
            {
                CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(processo.Consulta);
               
                cellNumeroConsulta.Text = consulta.NumeroConsulta;
                cellNumeroConsulta.CssClass = "celulaLinhaLicenca";
            }
            else
            {
                cellNumeroConsulta.Text = "";
                cellNumeroConsulta.CssClass = "celulaLinhaLicenca";
            }

            cellDataInclusao.Text = processo.DataInclusao.ToShortDateString();
            cellDataInclusao.CssClass = "celulaLinhaLicenca";

            if (processo.StatusProcesso != null)
                cellStatus.Text = processo.StatusProcesso.Descricao;
            else
                cellStatus.Text = "Indefinido";
            cellStatus.CssClass = "celulaLinhaLicenca";
            if (status != null)
            {
                if (status.Deferido == "N" && processo.StatusProcesso.Descricao == "Arquivado" || processo.StatusProcesso.Descricao == "Aguardando arquivamento" && status.Deferido == "N")
                {
                    cellDeferido.Text = "<h2 style = 'color:red'>Indeferido</h2>";
                    cellDeferido.CssClass = "celulaLinhaLicenca";
                }
            }
           
            row = new TableRow();
            row.CssClass = "linhaLicenca";
            if (linhaSim)
                row.BackColor = Color.WhiteSmoke;
            else
                row.BackColor = Color.White;

            linhaSim = !linhaSim;

            row.Cells.Add(cellDetalhes);
            row.Cells.Add(cellNumero);
            row.Cells.Add(cellTipoLicenca);
            row.Cells.Add(cellNumeroConsulta);
            row.Cells.Add(cellDataInclusao);
            row.Cells.Add(cellStatus);
            row.Cells.Add(cellDeferido);

            tableLicencas.Rows.Add(row);
            return linhaSim;
        }

        private bool inserirProcessoRuralTabela(bool linhaSim, GnProcessoCDL processo)
        {
            TableRow row;
            TableCell cellDetalhes;
            TableCell cellNumero;
            TableCell cellTipoLicenca;
            TableCell cellNumeroConsulta;
            TableCell cellDataInclusao;
            TableCell cellStatus;

            cellDetalhes = new TableCell();
            cellNumero = new TableCell();
            cellTipoLicenca = new TableCell();
            cellNumeroConsulta = new TableCell();
            cellDataInclusao = new TableCell();
            cellStatus = new TableCell();

            ASPxHyperLink link = new ASPxHyperLink();
            string idProcesso = Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
            link.NavigateUrl = "~/Pages/FAEMA/dadosLicenca.aspx?idprocesso=" + idProcesso;
            link.Text = "Ver detalhes";
            link.ClientSideEvents.Click = @"function(s, e) {
                                                     Callback.PerformCallback();
                                                     
                                                     }";
            cellDetalhes.Controls.Add(link);
            cellDetalhes.Width = 90;

            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(processo.IdProcessoSiatu);
            FmComplementacaoProcessoCDL status = Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(processo.IdProcessoSiatu);
            cellNumero.Text = proc.ToString();
            cellNumero.CssClass = "celulaLinhaLicenca";

            cellTipoLicenca.Text = processo.TipoProcesso.AssuntoErp.Assunto;
            if (processo.Classificacao != null)
                cellTipoLicenca.Text += "/" + processo.Classificacao.Nome;
            cellTipoLicenca.CssClass = "celulaLinhaLicenca";

            string endereco = getEnderecoProcesso(processo);

            cellNumeroConsulta.Text = endereco;
            cellNumeroConsulta.CssClass = "celulaLinhaLicenca";

            cellDataInclusao.Text = processo.DataInclusao.ToShortDateString();
            cellDataInclusao.CssClass = "celulaLinhaLicenca";

            cellStatus.Text = processo.StatusProcesso.Descricao;
            cellStatus.CssClass = "celulaLinhaLicenca";

            

            row = new TableRow();
            row.CssClass = "linhaLicenca";
            if (linhaSim)
                row.BackColor = Color.WhiteSmoke;
            else
                row.BackColor = Color.White;

            linhaSim = !linhaSim;

            row.Cells.Add(cellDetalhes);
            row.Cells.Add(cellNumero);
            row.Cells.Add(cellTipoLicenca);
            row.Cells.Add(cellNumeroConsulta);
            row.Cells.Add(cellDataInclusao);
            row.Cells.Add(cellStatus);

            tableLicencas.Rows.Add(row);
            return linhaSim;
        }


        private bool inserirProcessoSemEndereco(bool linhaSim, GnProcessoCDL processo)
        {
            TableRow row;
            TableCell cellDetalhes;
            TableCell cellNumero;
            TableCell cellTipoLicenca;
            TableCell cellNumeroConsulta;
            TableCell cellDataInclusao;
            TableCell cellStatus;

            cellDetalhes = new TableCell();
            cellNumero = new TableCell();
            cellTipoLicenca = new TableCell();
            cellNumeroConsulta = new TableCell();
            cellDataInclusao = new TableCell();
            cellStatus = new TableCell();

            ASPxHyperLink link = new ASPxHyperLink();
            string idProcesso = Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
            link.NavigateUrl = "~/Pages/FAEMA/dadosLicenca.aspx?idprocesso=" + idProcesso;
            link.Text = "Ver detalhes";
            link.ClientSideEvents.Click = @"function(s, e) {
                                                     Callback.PerformCallback();
                                                     
                                                     }";
            cellDetalhes.Controls.Add(link);
            cellDetalhes.Width = 90;

            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(processo.IdProcessoSiatu);
            cellNumero.Text = proc.ToString();
            cellNumero.CssClass = "celulaLinhaLicenca";

            cellTipoLicenca.Text = processo.TipoProcesso.AssuntoErp.Assunto;
            if (processo.Classificacao != null)
                cellTipoLicenca.Text += "/" + processo.Classificacao.Nome;
            cellTipoLicenca.CssClass = "celulaLinhaLicenca";

            cellDataInclusao.Text = processo.DataInclusao.ToShortDateString();
            cellDataInclusao.CssClass = "celulaLinhaLicenca";

            cellStatus.Text = processo.StatusProcesso.Descricao;
            cellStatus.CssClass = "celulaLinhaLicenca";

            row = new TableRow();
            row.CssClass = "linhaLicenca";
            if (linhaSim)
                row.BackColor = Color.WhiteSmoke;
            else
                row.BackColor = Color.White;

            linhaSim = !linhaSim;

            row.Cells.Add(cellDetalhes);
            row.Cells.Add(cellNumero);
            row.Cells.Add(cellTipoLicenca);
            row.Cells.Add(cellNumeroConsulta);
            row.Cells.Add(cellDataInclusao);
            row.Cells.Add(cellStatus);

            tableLicencas.Rows.Add(row);
            return linhaSim;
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
    }
}
