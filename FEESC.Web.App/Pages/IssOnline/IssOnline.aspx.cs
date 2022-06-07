using DevExpress.Office.Utils;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Iss;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Iss;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu;
using FEESC.Web.App.Pages.Siatu;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.IssOnline
{
    public partial class IssOnline : System.Web.UI.Page
    {
        // 1% ao mes
        public const double ConstanteTaxaJuros = 0.01;

        public new Page Master
        {
            get
            {
                return ((Page)(base.Master));
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");

            if (!IsPostBack)
            {
                cbAno.Items.Add(DateTime.Now.Year.ToString(), DateTime.Now.Year);
                cbAno.Items.Add(((DateTime.Now.Year) - 1).ToString(), (DateTime.Now.Year - 1));
                cbAno.Items[0].Selected = true;
                Session["ListaDadosContribuinteViewModel"] = null;
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            PessoaCDL pessoa = null;
            string cmcCnpj = textCnpj.Text.Replace(".", "").Replace("/", "").Replace("-", "");
            if (!string.IsNullOrEmpty(cmcCnpj))
            {
                if ((cmcCnpj.Length == 14) || (cmcCnpj.Length == 11))
                {
                    pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(cmcCnpj);

                }
                else
                {
                    pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaPorCMC(int.Parse(cmcCnpj));
                }
            }

            if (pessoa == null)
            {
                Master.MostrarAviso("Contribuinte não encontrado");
                return;
            }

            textNomeContribuinte.Text = pessoa.Nome;
            textEnderecoContribuinte.Text = pessoa.EnderecoFisico.RetornaEnderecoCompleto();
            Session["IdPessoa"] = pessoa.Id;
            btnEmitirGuia.Enabled = true;
            btnVersaoPrestador.Enabled = rbImposto.SelectedItem.Index == 1 ? true : false;
        }

        protected void rbImposto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rbImposto.SelectedItem.Index == 1)
            {
                rbAliquota.Enabled = false;
                textValorImposto.Enabled = false;

                textCnpjPrestado.Enabled = true;
                textValorImpostoPrestado.Enabled = true;
                btnAdicionar.Enabled = true;
                btnVersaoPrestador.Enabled = true;
            }
            else
            {
                rbAliquota.Enabled = true;
                textValorImposto.Enabled = true;

                textCnpjPrestado.Enabled = false;
                textValorImpostoPrestado.Enabled = false;
                btnAdicionar.Enabled = false;
                btnVersaoPrestador.Enabled = false;
            }
        }

        /// <summary>
        /// Retorna Turple com uma lista double (valor somente juros, total) e a data de vencimento (Se vencida, proximo dia util, se nao dia 10)
        /// </summary>
        /// <param name="dataVencimentoMesCompetencia">Dia 10 do mes de competencia ou caso nao for dia util pegar proximo util  do mes de competencia</param>
        /// <param name="dataVencimentoProximoUtil">Proximo dia util do siatu</param>
        /// <param name="valor">Valor total declarado, sem aliquota</param>
        /// <param name="aliquota">Valor da aliquota selecionado</param>
        /// <returns></returns>
        private Tuple<List<double>, DateTime> CalculaJuros(DateTime dataVencimentoMesCompetencia , double valor, double aliquota)
        {
            if (aliquota != 0)
                valor = valor * (aliquota / 100); // 5/100: 0.05; 2/100: 0.02

           
            DateTime dataAtual = Convert.ToDateTime(DateTime.Now.ToShortDateString());

            //Data atual - Vencimento da competencia (Sempre dia 10 do mes)
            int quantidadeDias = int.Parse((dataAtual.Subtract(dataVencimentoMesCompetencia).TotalDays.ToString()));
            double valorJuros = 0;
            
            DateTime dataVencimentoGuia = DateTime.Now;
            
            if (quantidadeDias > 30)
            {
                //1° - Aplicar correção monetaria
                valor += Singleton<Correcao>.Instance.GetCorrecao(dataVencimentoGuia, dataVencimentoMesCompetencia, valor);

                //2° - Pegar numero de meses que esta vencido
                double quantidadeMeses = quantidadeDias / 30;

                //3° - Aplicar juros de 1% ao MES
                valorJuros = valor * (quantidadeMeses * ConstanteTaxaJuros);

                //4° - Aplicar vencimento para proximo dia util
                dataVencimentoGuia = Singleton<DocArrecadacaoBLL>.Instance.NextDiaUtilSiatu(DateTime.Now.AddDays(1));
            }
            else
                dataVencimentoGuia = RetornaProximoDiaUtilIssOnline(dataVencimentoMesCompetencia);

            List<double> listaRetorno = new List<double>();
            listaRetorno.Add(valorJuros);
            listaRetorno.Add(valor + valorJuros);


            return new Tuple<List<double>, DateTime>(listaRetorno, dataVencimentoGuia);
        }

        /// <summary>
        /// Metódo para verficiar se o dia 10 da data irá cair em finais de semana
        /// </summary>
        /// <param name="dataReferencia">Data de vencimento do mes de competencia</param>
        /// <returns></returns>
        private DateTime RetornaProximoDiaUtilIssOnline(DateTime dataReferencia)
        {
            // Vencimento do ISS é sempre dia 10
            // Verifica se dia 10 nao irá cair em finais de semana

            if (dataReferencia.DayOfWeek == DayOfWeek.Saturday)
                return Convert.ToDateTime("12/" + cbMes.Value.ToString() + "/" + cbAno.Value.ToString());
            else if (dataReferencia.DayOfWeek == DayOfWeek.Sunday)
                return Convert.ToDateTime("11/" + cbMes.Value.ToString() + "/" + cbAno.Value.ToString());
            else
                return dataReferencia;
        }

        //Emissão da guia para Imposto Proprio
        protected void btnEmitirGuia_Click(object sender, EventArgs e)
        {
            #region Calcula valor do imposto e verificação
            double valorTotal = 0.00;
            double valorJuros = 0.00;
            int aliquota = 0;

            #region Datas

            DateTime dataVencimentoMesCompetencia = RetornaProximoDiaUtilIssOnline(Convert.ToDateTime("10/" + cbMes.Value.ToString() + "/" + cbAno.Value.ToString()));
            DateTime dataVencimentoGuia = DateTime.Now;


            if (dataVencimentoMesCompetencia < Convert.ToDateTime("01/01/2019"))
            {
                Master.MostrarAviso("Valor de competencia inválido");
                return;
            }

            #endregion

            string idPessoa = Session["IdPessoa"].ToString();
            if (string.IsNullOrEmpty(idPessoa))
            {
                Master.MostrarAviso("Informe um CMC/CNPJ");
                return;
            }

            if (rbImposto.SelectedIndex == 0)
            {
                if (string.IsNullOrEmpty(textValorImposto.Text))
                {
                    Master.MostrarAviso("Valor Total Receita inválido.");
                    return;
                }
                valorTotal = Convert.ToDouble(textValorImposto.Text.ToString());
                int.TryParse(rbAliquota.SelectedItem.Value.ToString(), out aliquota);
            }
            else
            {
                List<DadosContribuinteViewModel> lista = (List<DadosContribuinteViewModel>)Session["ListaDadosContribuinteViewModel"];
                if ((lista == null) || (lista.Count < 1))
                {
                    Master.MostrarAviso("Não foram adicionados prestadores");
                    return;
                }
                valorTotal = lista.Sum(x => Convert.ToDouble(x.Valor));
            }


            Tuple<List<double>, DateTime> listaRetorno = CalculaJuros(dataVencimentoMesCompetencia, valorTotal, aliquota);
            valorJuros = listaRetorno.Item1[0];
            valorTotal = listaRetorno.Item1[1];
            dataVencimentoGuia = listaRetorno.Item2;

            if (valorTotal < 10)
            {
                Master.MostrarAviso("CONFORME REGULAMENTO DO NOVO CODIGO TRIBUTARIO MUNICIPAL - DECRETO 8664/2008 - ART. 87, FICA ESTIPULADO VALOR MÍNIMO DE R$ 10,00 (DEZ REAIS) PARA EMISSÃO DE GUIA DE RECOLHIMENTO DE ISSQN");
                return;
            }

            #endregion

            #region Geração da docArrecadacao
            DocDfmsCDL doc = new DocDfmsCDL();
            try
            {
                doc = GeraDocArrecadacaoIssOnline(
                    Singleton<PessoaBLL>.Instance.SelectByKey(Session["IdPessoa"]),
                    dataVencimentoMesCompetencia.Month,
                    dataVencimentoMesCompetencia.Year,
                    Singleton<UfirBLL>.Instance.ConverteRealParaUfir(valorTotal, DateTime.Now.Year),
                    int.Parse(rbAliquota.SelectedItem.Value.ToString()),
                    dataVencimentoGuia,
                    rbImposto.SelectedItem.Index == 1 ? false : true
                    );
            }
            catch (Exception exeption)
            {
                Global.Log("Erro ao gerar doc ISS", exeption);
                Master.MostrarAviso("Ocorreu um erro ao tentar emitir a guia:" + exeption);
            }

            #endregion

            #region Geração do relatorio de download

            PessoaCDL Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(int.Parse(Session["IdPessoa"].ToString()));


            List<ParcelaParametroMaxicredito> parcelaUnica = new List<ParcelaParametroMaxicredito>();
            parcelaUnica.Add(new ParcelaParametroMaxicredito()
                    {
                        NumeroParcela = dataVencimentoMesCompetencia.Month + "/" + dataVencimentoMesCompetencia.Year,
                        Vencimento = doc.DataVencimento,
                        //Valor total é somado com juros anteriormente para emitir a doc na pk
                        PrincipalAtualizado = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(valorTotal - valorJuros, doc.DataVencimento.Year),
                        Juros = valorJuros,
                        Multa = 0.00,
                        SubTotal = doc.ValorDocumento,
                        Desconto = 0.00,
                        Total = doc.ValorDocumento
                    });

            byte[] rel = null;

            try
            {
                rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
             {
                 CpfCnpj = Pessoa.CpfCnpj,
                 IdPessoa = Pessoa.Id,
                 IdTributo = Singleton<TributoBLL>.Instance.SelectByKey(999).Id,
                 DocDfms = doc,
                 Parcelas = parcelaUnica,
                 ValorEstaEmUfir = true
             }, ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.GerarGuiaPadrao);
            }
            catch (Exception exeptition)
            {
                Global.Log("Erro ao gerar guia iss", exeptition);
                Master.MostrarAviso("Ocorreu um erro ao gerar a guia. Erro:" + exeptition.Message.ToString());
            }
            if (rel == null)
            {
                Master.MostrarAviso("Ocorreu um erro ao gerar a guia");
                return;
            }

            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", ("attachment; filename=Boleto.pdf"));

            Response.BinaryWrite(rel);

            Response.Flush();
            Response.End();
            #endregion

        }

        /// <summary>
        /// Metodo que irá chamar a PK para geração da DocDfms
        /// </summary>
        /// <param name="pessoa"></param>
        /// <param name="mesCompetencia"></param>
        /// <param name="anoCompetencia"></param>
        /// <param name="totalReceita"></param>
        /// <param name="porcentagemAliquita"></param>
        /// <param name="dataVencimento"></param>
        /// <param name="retencao"></param>
        /// <returns></returns>
        public DocDfmsCDL GeraDocArrecadacaoIssOnline(PessoaCDL pessoa, int mesCompetencia, int anoCompetencia, double totalReceita, int porcentagemAliquita, DateTime dataVencimento, bool retencao)
        {
            DocDfmsCDL doc = new DocDfmsCDL();
            doc.IdPessoa = pessoa.Id;
            doc.IdUsuario = null;
            doc.ValorDocumento = totalReceita;
            doc.DataEmissao = DateTime.Now;
            doc.DataVencimento = dataVencimento;
            doc.AnoReferencia = anoCompetencia.ToString();
            doc.MesReferencia = mesCompetencia.ToString();
            return Singleton<DocDfmsBLL>.Instance.GerarDocDfms(doc);
        }

        #region Metodos referente a imposto de Retenção
        
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            double valorImposto = double.Parse(textValorImpostoPrestado.Text);
            string cnpj = textCnpjPrestado.Text;

            List<DadosContribuinteViewModel> lista = (List<DadosContribuinteViewModel>)Session["ListaDadosContribuinteViewModel"];
            if (lista == null)
                lista = new List<DadosContribuinteViewModel>();

            lista.Add(new DadosContribuinteViewModel() { Cnpj = cnpj, Valor = valorImposto.ToString() });

            textTotalPrestador.Text = lista.Sum(x => Convert.ToDouble(x.Valor)).ToString();

            Session["ListaDadosContribuinteViewModel"] = lista;
            gridPrestadores.DataSource = lista;
            gridPrestadores.DataBind();

        }
        
        public class DadosContribuinteViewModel
        {
            public string Cnpj { get; set; }
            public string Valor { get; set; }
        }

        protected void btnVersaoPrestador_Click(object sender, EventArgs e)
        {
            #region Geração do relatorio de download

            PessoaCDL Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(int.Parse(Session["IdPessoa"].ToString()));

            List<DadosContribuinteViewModel> lista = (List<DadosContribuinteViewModel>)Session["ListaDadosContribuinteViewModel"];
            List<ParcelaParametroMaxicredito> parcelasCnpj = new List<ParcelaParametroMaxicredito>();

            foreach (var item in lista)
            {
                parcelasCnpj.Add(new ParcelaParametroMaxicredito()
                {
                    NumeroParcela = item.Cnpj,
                    Total = double.Parse(item.Valor)
                });
            }

            byte[] rel = null;

            try
            {
                rel = ApiSiatuDocumentos.Instance.RetornaRelatorio(new ParametrosGuiaPadraoMaxicredito()
                {
                    CpfCnpj = Pessoa.CpfCnpj,
                    IdPessoa = Pessoa.Id,
                    IdTributo = Singleton<TributoBLL>.Instance.SelectByKey(999).Id,
                    Parcelas = parcelasCnpj,
                    ValorEstaEmUfir = true
                },
                ApiSiatuDocumentos.EnumMetodosApiSiatuDocumentos.RetornaInformacoesPrestadoresIss);
            }
            catch (Exception exeptition)
            {
                Global.Log("Erro ao gerar guia iss", exeptition);
                Master.MostrarAviso("Ocorreu um erro ao gerar a guia. Erro:" + exeptition.Message.ToString());
            }
            if (rel == null)
            {
                Master.MostrarAviso("Ocorreu um erro ao gerar a guia");
                return;
            }

            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

            Response.BinaryWrite(rel);

            Response.Flush();
            Response.End();
            #endregion
        }

        protected void gridPrestadores_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            List<DadosContribuinteViewModel> lista = (List<DadosContribuinteViewModel>)Session["ListaDadosContribuinteViewModel"];
            string cnpj = e.Keys[0].ToString();
            DadosContribuinteViewModel objeto = lista.Where(x => x.Cnpj == cnpj).FirstOrDefault();

            lista.Remove(objeto);
            textTotalPrestador.Text = lista.Sum(x => Convert.ToDouble(x.Valor)).ToString();

            Session["ListaDadosContribuinteViewModel"] = lista;
            gridPrestadores.DataSource = lista;
            gridPrestadores.DataBind();
            e.Cancel = true;
        }

        #endregion

    }
}