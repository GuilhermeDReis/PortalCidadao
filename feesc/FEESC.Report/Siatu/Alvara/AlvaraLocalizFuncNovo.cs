using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.SiatuWeb;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Drawing;
using System.Linq;
using System.Text;

namespace FEESC.Report.Siatu.Alvara
{
    public partial class AlvaraLocalizFuncNovo : DevExpress.XtraReports.UI.XtraReport
    {
        public int IdLancamento { get; set; }
        public ViPessoaPfPjSiatuCDL Pessoa { get; set; }
        private bool EhAlvaraProvisorio { get; set; }
        private int Exercicio;//Exercício passado no construtor padrão

        public AlvaraLocalizFuncNovo()
        {
            InitializeComponent();
        }

        public AlvaraLocalizFuncNovo(int exercicio)
        {
            InitializeComponent();
            Exercicio = exercicio;
            xrLexercicio.Text = exercicio.ToString();
        }

        public static string UcriptExercicio(string exercicio)
        {
            using (System.Security.Cryptography.MD5 md5Hash = System.Security.Cryptography.MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(exercicio));

                StringBuilder sBuilder = new StringBuilder();

                for (int i = 0; i < 2; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }

                return sBuilder.ToString();
            }
        }

        public static string UcriptPessoa(string codigo)
        {
            using (System.Security.Cryptography.MD5 md5Hash = System.Security.Cryptography.MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(codigo));

                StringBuilder sBuilder = new StringBuilder();

                for (int i = 0; i < 5; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }

                return sBuilder.ToString();
            }
        }

        private void Alvara_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Pessoa == null)
                Pessoa = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento).Pessoa;

            if (Pessoa != null)
            {
                ViPessoaTodasCDL pess = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Pessoa.IdPessoa);
                var atividades = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaInformacoesAlvaraAtividadeEconomicaPorContribuinte(Pessoa.Id);
                var atos = Singleton<AtoBLL>.Instance.retornaAtosPessoaJuridica(Pessoa.Id);
                string htmlAtvPrim = string.Empty;
                var htmlAtvSec = new StringBuilder();

                if (atos != null && atos.Any())
                    xrTituloFuncionamento.Visible = false;

                if (atividades != null)
                {
                    foreach (var item in atividades)
                    {
                        var codigoCnaeFormatado = string.Format("{0:0000-0/00}", Convert.ToInt32(item["CNAE_CODIGO"]));
                        var html = string.Format(@"<span style='font-size:8,25pt; font-family: arial'>CNAE: {0} - {1}, <b>{2}</b>",
                            codigoCnaeFormatado,
                            item["CNAE_DESCRICAO"],
                            item["ATIVIDADE_AUXILIAR_CODIGO"]);

                        if (item["CNAE_EXECUTA_ATIVIDADE_LOCAL"] != null && item["CNAE_EXECUTA_ATIVIDADE_LOCAL"].Equals("1"))
                            html += ", Executa atividade no cliente";

                        if (atos != null)
                            foreach (var ato in atos.Where(x => x.CnaeId == Convert.ToInt32(item["CNAE_ID"])))
                                html += string.Format("<br/>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp Ato: {0}", ato.CodigoDesc);

                        html += @"</span>";

                        if (item["PRIMARIO"].Equals("S"))
                        {
                            htmlAtvPrim = html;
                        }
                        else
                        {
                            if (htmlAtvSec.Length > 0)
                                htmlAtvSec.Append("<br/>");

                            htmlAtvSec.Append(html);
                        }
                    }
                }

                if (IdLancamento != 0)
                {
                    var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento);

                    if (String.IsNullOrEmpty(xrLexercicio.Text))
                        xrLexercicio.Text = lancamento.Exercicio.ToString();

                    if (EhAlvaraProvisorio)
                        xrLValidade.Text = DateTime.Now.AddDays(180).ToString("dd/MM/yyyy");
                    else
                    {
                        if (Exercicio != 0)
                        {
                            if (Exercicio == DateTime.Now.Year)
                            {
                                if (DateTime.Now.Day <= 30 && DateTime.Now.Month <= 4)
                                    xrLValidade.Text = "30/04/" + DateTime.Now.Year;
                                else
                                    xrLValidade.Text = "30/04/" + (DateTime.Now.Year + 1);
                            }
                            else
                                xrLValidade.Text = "30/04/" + (Exercicio + 1);
                        }
                        else
                            xrLValidade.Text = "30/04/" + (lancamento.Exercicio + 1).ToString();
                    }

                    //var parcela = Singleton<ViParcelaCarneBLL>.Instance.GetParcelaZeroOuUmPaga(lancamento.Id);
                    //xrDataPagamento.Text = parcela.DataPagamento.ToString("dd/MM/yyyy");

                    if (lancamento.Tributo.EhDividaAtiva)
                    {
                        var dataPagamento = Singleton<ArrecadacaoBLL>.Instance.GetDataPagamentoUltimaArrecadacaoGuiaPorLancamento(lancamento.Id);
                        if (!dataPagamento.HasValue)
                        {
                            dataPagamento = Singleton<ArrecadacaoBLL>.Instance.GetDataUltimaPagamentoArrecadacaoParcelaDAPorLancamento(lancamento.Id);
                        }
                        xrDataPagamento.Text = dataPagamento.Value.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        ViParcelaCarneCDL parc = Singleton<ViParcelaCarneBLL>.Instance.GetParcelaZeroOuUmPaga(lancamento.Id);
                        xrDataPagamento.Text = parc.DataPagamento.ToString("dd/MM/yyyy");
                    }
                }
                else
                {
                    if (String.IsNullOrEmpty(xrLexercicio.Text))
                        xrLexercicio.Text = DateTime.Now.Year.ToString();

                    if (EhAlvaraProvisorio)
                        xrLValidade.Text = DateTime.Now.AddDays(180).ToString("dd/MM/yyyy");
                    else
                    {
                        if (Exercicio != 0)
                        {
                            if (Exercicio == DateTime.Now.Year)
                            {
                                if (DateTime.Now.Day <= 30 && DateTime.Now.Month <= 4)
                                    xrLValidade.Text = "30/04/" + DateTime.Now.Year;
                                else
                                    xrLValidade.Text = "30/04/" + (DateTime.Now.Year + 1);
                            }
                            else
                                xrLValidade.Text = "30/04/" + (Exercicio + 1);
                        }
                        else
                            xrLValidade.Text = "30/04/" + (DateTime.Now.Year + 1).ToString();
                    }
                }

                xrAtvPrimaria.Html = htmlAtvPrim;
                xrAtvSecuntadarias.Html = htmlAtvSec.ToString();
                xrlConcedido.Text += Pessoa.Nome.ToUpper();
                xrlEndEstabelecimento.Text = Pessoa.EnderecoFisico;
                xrCMC.Text = Pessoa.Cmc;
                xrlCNPJ.Text = Pessoa.CpfCnpj;
                xrLInicioAtv.Text = Pessoa.DataAbertura.ToString("dd/MM/yyyy");

                var contribuinte = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(Pessoa.Id);
                if (contribuinte.IdNaturezaJuridica.HasValue)
                {
                    var naturezaJuridica = Singleton<PessoaNaturezaJuridicaBLL>.Instance.SelectByKey(contribuinte.IdNaturezaJuridica.Value);
                    xrNaturezaJuridica.Text = string.Format("{0} - {1}", naturezaJuridica.Codigo, naturezaJuridica.Descricao);
                }

                if (contribuinte.IdPessoaCaracteristica.HasValue)
                    xrTipoEmpresa.Text = Singleton<PessoaCaracteristicaBLL>.Instance.SelectByKey(contribuinte.IdPessoaCaracteristica.Value).Descricao;


                if (!string.IsNullOrWhiteSpace(contribuinte.EhMei) && contribuinte.EhMei.Equals("S"))
                    xrRegimeTributacao.Text += "MEI";

                if (!string.IsNullOrWhiteSpace(contribuinte.EhSimplesNacional) && contribuinte.EhSimplesNacional.Equals("S"))
                    if (xrRegimeTributacao.Text.Any())
                        xrRegimeTributacao.Text += " / Simples Nacional";
                    else
                        xrRegimeTributacao.Text += "Simples Nacional";

                if (!xrRegimeTributacao.Text.Any())
                    xrRegimeTributacao.Text = "Normal";
            }

            var codBanco = Singleton<PessoaLancamentoAlvaraBLL>.Instance.RetornaCodAlvara(Pessoa.IdPessoa);

            if (codBanco != "")
            {
                xrCodValida.Text = codBanco.ToString().ToUpper();
            }
            else
            {
                PessoaLancamentoAlvaraCDL par = new PessoaLancamentoAlvaraCDL();

                if (IdLancamento != 0)
                {
                    par.IdLancamento = IdLancamento;
                    LancamentoCDL l = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento);
                    par.Exercicio = l.Exercicio;
                }
                else
                {
                    par.IdLancamento = 0;
                    par.Exercicio = DateTime.Now.Year;
                }

                par.IdPessoa = Pessoa.IdPessoa;
                par.CodigoValidacao = UcriptPessoa(par.IdPessoa.ToString()) + UcriptExercicio(par.Exercicio.ToString());

                Singleton<PessoaLancamentoAlvaraBLL>.Instance.Insert(par);

                xrCodValida.Text = (UcriptPessoa(par.IdPessoa.ToString()) + UcriptExercicio(par.Exercicio.ToString())).ToUpper();
            }
        }

        public void CriarComoAlvaraProvisorio()
        {
            EhAlvaraProvisorio = true;
            var marca = this.Watermark;
            marca.Image = Properties.Resources.ImagemAlvaraProvisorio;
            marca.ImageAlign = ContentAlignment.TopCenter;
            marca.ImageTransparency = 90;
        }
    }
}