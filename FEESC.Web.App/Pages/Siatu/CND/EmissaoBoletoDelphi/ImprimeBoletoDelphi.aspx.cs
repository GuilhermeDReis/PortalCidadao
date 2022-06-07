using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Siatu.Boleto.DividasAtivas;
using FEESC.Web.App.WSParcelamento;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.Siatu.EmissaoBoletoDelphi
{
    public partial class ImprimeBoletoDelphi : System.Web.UI.Page
    {
        //Tela para impressão dos termos e boletos de parcelamentos de Dívida Ativa gerados pelo siatu(Delphi).
        //Quando gerado um parcelamento via delphi, chama a pagina web que gera o arquivo de parcelamento e salva no banco.
        //Colocado na pasta de CND pois esta não precisa de autenticação para acessa-la.
        private int IdParcelamento
        {
            get
            {
                var id = 0;
                if (string.IsNullOrEmpty(Request.Params["p"]))
                    return id;

                 return Convert.ToInt32(new ClassUCrypt().Decrypt(Request.Params["p"]));
                //return Convert.ToInt32((Request.Params["p"]));

            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            imprimeBoletoDA(IdParcelamento);

        }

        public DaParcelamentoCDL parcelamento;
        public IList<DaParcLancCDL> lista_da_parc_lanc;
        public String exercicios;
        public List<LancamentoCDL> lancamentos;
        public List<DaParcelamentoCDL.Parcela> parcelas;
        public ViPessoaTodasCDL pessoa;
        public TributoCDL tributo;
        public int idImovel;
        public int idPessoa;
        public String cadastro;
      //  public EnderecoCDL endereco;
        public int idTributo;
        public decimal multaLanc;
        public decimal totalLanc;
        public decimal descontoLanc;
        public IList<DocArrecadacaoCDL> ListaDocArrecadacao;
        public List<DocArrecadacaoCDL> listaDoc;
        public List<ParcelaCDL> Parcelas_da;
        public IList<ParcelaCDL> parcs;

        public void imprimeBoletoDA(int id_parcelamento)
        {
            parcelamento = Singleton<DaParcelamentoBLL>.Instance.SelectByKey(id_parcelamento);
            lista_da_parc_lanc = new List<DaParcLancCDL>();
            lista_da_parc_lanc = Singleton<DaParcLancBLL>.Instance.GetDaParcLanc(id_parcelamento);

            lancamentos = new List<LancamentoCDL>();


            foreach (var da_parc_lanc in lista_da_parc_lanc)
            {
                
              /*  if (lista_da_parc_lanc.Count > 1)
                {
                    if (lista_da_parc_lanc.IndexOf(da_parc_lanc) != lista_da_parc_lanc.Count)
                    {
                        exercicios += da_parc_lanc.Lancamento.Exercicio.ToString() +",";
                    }
                    else
                    {
                        exercicios = exercicios + "e" + da_parc_lanc.Lancamento.Exercicio.ToString();
                    }
                }
                else
                {
                    exercicios = da_parc_lanc.Lancamento.Exercicio.ToString();
                }*/

                lancamentos.Add(Singleton<LancamentoBLL>.Instance.SelectByKey(da_parc_lanc.Lancamento.Id));
            }

            foreach (var lancamento in lancamentos)
            {
                if (lancamento.Pessoa != null)
                {
                    pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamento.Pessoa.Id);
                    cadastro = lancamento.Pessoa.Cmc;
                    idPessoa = lancamento.Pessoa.IdPessoa;
                }
                else
                {
                    pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamento.Imovel.IdPessoaProprietDireito);
                    cadastro = lancamento.Imovel.NumeroCadastro.ToString();
                    idImovel = lancamento.Imovel.IdImovel;
                    idPessoa = pessoa.Id;
                }

                tributo = Singleton<TributoBLL>.Instance.SelectByKey(lancamento.IdTributo);
                break;
            }

            idTributo = tributo.Id;
           /* endereco = Singleton<EnderecoBLL>.Instance.SelectByKey(pessoa.EnderecoFisico.Id);
            if (endereco == null)
            {
                endereco = Singleton<EnderecoBLL>.Instance.SelectByKey(pessoa.EnderecoCorrespondencia.Id);
            }

           
            string descExerc = "Exercício", descDataInsc = "Dt. Inscrição";
            switch (idTributo)
            {
                case 6:
                    {
                        descExerc = "Nro. Notif.";
                        descDataInsc = "Dt. Notif.";
                        break;
                    }
                //CID_TRIB_MULTA_FAEMA_DA, CID_TRIB_MULTA_OBRAS_POSTURAS_DA, CID_TRIB_MULTA_PROCON_DA
                case 169:
                case 167:
                case 171:
                    {
                        descExerc = "Nro. Multa/Ano";
                        descDataInsc = "Dt. Notif.";
                        break;
                    }
            }

             var identificacao_da = new DaParcelamentoCDL.IdentificacaoRelatorioParcelamentoDA
            {
                Exercicios = exercicios.ToString(),
                CEP = endereco.Cep,
                Bairro = endereco.Bairro.Descricao,
                Municipio = endereco.Municipio.Descricao,
                Logradouro = endereco.Logradouro.Descricao,
                CpfCnpjCmc = pessoa.CpfCnpjFormatado,
                Nome = pessoa.Nome,
                Cadastro = cadastro,
                DescricaoDataExercicio = descDataInsc,
                DescricaoExercicio = descExerc
            };*/

            var lancamentos_da = new List<DaParcelamentoCDL.Lancamento>();
            foreach (var lancamento in lancamentos)
            {
                RetornaValoresDA valoresDa = new RetornaValoresDA();
                valoresDa.CarregaValoresDaPorLancamento(lancamento.Id, idTributo, parcelamento.DataGeracao.ToString("dd/MM/yyyy"));
                var lanc = new DaParcelamentoCDL.Lancamento();
                lanc.IdLancamento = lancamento.Id;
                lanc.Exercicio = lancamento.Exercicio;
                lanc.PrincAtualizado = Convert.ToDecimal(lancamento.ValorAtualizado);
                lanc.Juros = Convert.ToDecimal(valoresDa.Juros);
                lanc.Multa = Convert.ToDecimal(valoresDa.Multa);
                lanc.Total = Convert.ToDecimal(lancamento.ValorAtualizado + valoresDa.Juros + valoresDa.Multa);
                lanc.Data = Convert.ToDateTime(valoresDa.DataEmissao);

                lancamentos_da.Add(lanc);
                multaLanc += lanc.Multa;
                totalLanc += lanc.Total;
                descontoLanc = Convert.ToDecimal(valoresDa.Desconto);
            }

            Parcela[] parcelasGeradas = null;

            var servico = new ParcelamentoService();
            servico.Url = WebConfigurationManager.AppSettings["url_wsparcelamento"];
            parcelasGeradas = PagamentoParcelado(Convert.ToDecimal(parcelamento.VlrTotal), parcelamento.QtdParcelas, servico);
            parcelas = new List<DaParcelamentoCDL.Parcela>();

            foreach (var parcela in parcelasGeradas)
            {
                var parcelaDA = new DaParcelamentoCDL.Parcela();
                parcelaDA.Valor = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(Convert.ToDouble(parcela.Valor), parcelamento.DataGeracao));
                parcelaDA.DataPagamento = Convert.ToDateTime(parcela.DataPagamento);
                parcelaDA.SaldoDevedor = parcela.SaldoDevedor;
                parcelaDA.Juros = parcela.Juros;
                parcelaDA.Numero = parcela.Numero;
                parcelas.Add(parcelaDA);

            }

            decimal pValorReducaoMulta = (decimal)Singleton<DocArrecadacaoBLL>.Instance.GetReducaoJurosMulta(parcelamento.QtdParcelas, idTributo) * multaLanc;
            var total = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(parcelamento.VlrTotal, parcelamento.DataGeracao));
            //(totalLanc + descontoLanc) - pValorReducaoMulta;

            ListaDocArrecadacao = new List<DocArrecadacaoCDL>();
            ListaDocArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.RetornaDocArrecadacaoParcDA(parcelamento.Id);

            listaDoc = new List<DocArrecadacaoCDL>();
            foreach (var doc in ListaDocArrecadacao)
            {
                listaDoc.Add(Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(doc.Id));
            }

            parcs = new List<ParcelaCDL>();
            parcs = Singleton<ParcelaBLL>.Instance.GetParcelasDaParcelamento(parcelamento.Id);

            Parcelas_da = new List<ParcelaCDL>();
            foreach (var parc in parcs)
            {
                Parcelas_da.Add(Singleton<ParcelaBLL>.Instance.SelectByKey(parc.Id));
            }

            

            var relatorio = new GuiaRecolhimentoDA();
            relatorio.ParamsRelatorio_delphi = new GuiaRecolhimentoDA.Parametros_da_delphi
            {
                da_parcelamento = parcelamento,
                //Identificacao_da = identificacao_da,
                Identificacao_da = Singleton<DaParcelamentoBLL>.Instance.CarregarIdentificacaoRelatorioParcelamentoDA(idTributo, idPessoa, idImovel, lancamentos_da.Select(item => item.IdLancamento).ToList()),
                Lancamentos = lancamentos_da,
                Parcelas = parcelas,
                ValorTotal = total,
                ValorReducaoMulta = pValorReducaoMulta,
                Cadastros = cadastro,
                BoletoImagem = RetornaLogoBoleto(),
                DocsArrecadacao = listaDoc,
                ParcelasGeradas = Parcelas_da,
                Atendente = Singleton<UsuarioBLL>.Instance.SelectByKey(parcelamento.IdUsuario)
            };

            MemoryStream streamRelatorio = new MemoryStream();
            relatorio.ExportToPdf(streamRelatorio);

            byte[] bytes = streamRelatorio.GetBuffer();

            Session["da_tipo_relatorio"] = "parcelamentoDA";
            Session["da_relatorio"] = bytes;

            //   ASPxWebControl.RedirectOnCallback("DividasDaDownload.aspx");
            /*     MemoryStream mem = new MemoryStream();
                relatorio.ExportToPdf(mem);
                byte[] rel = mem.ToArray();
                mem.Flush();
                mem.Close();
             Response.Clear();
                Response.AddHeader("Content-Disposition", "inline; filename=Boleto.pdf");
                Response.AddHeader("Content-Length", rel.Length.ToString());
                Response.ContentType = "application/pdf";
                Response.BinaryWrite(rel);
                Response.End();*/

            DaParcConfissaoCDL termo = Singleton<DaParcConfissaoBLL>.Instance.GetParcConfissaoParcelamento(parcelamento.Id);
            if (bytes.Length > 0)
            {
                ArquivoCDL arquivo = new ArquivoCDL();
                arquivo.Arquivo = bytes;
                arquivo.DataInclusao = DateTime.Now;
                arquivo.Descricao = "Termo_" + termo.Numero + "_" + termo.DataEmissao.ToString("dd/MM/yyyy") + ".pdf";
                arquivo.Formato = "PDF";
                Singleton<ArquivoBLL>.Instance.Insert(arquivo);

                ArquivoParcelamentoCDL arquivo_parcelamento = new ArquivoParcelamentoCDL();
                arquivo_parcelamento.idArquivo = arquivo.Id;
                arquivo_parcelamento.idTipoParcelamento = parcelamento.IdTipoParcelamento;
                arquivo_parcelamento.idParcelamento = parcelamento.Id;
                Singleton<ArquivoParcelamentoBLL>.Instance.Insert(arquivo_parcelamento);

            }

        }

        private Parcela[] PagamentoParcelado(decimal total, int qtParcelas, ParcelamentoService servico)
        {
            var parcelasGeradas = servico.ParcelarLancamento(total, new RegrasParcelamento
            {
                QuantidadeParcelas = qtParcelas,
                DataPrimeiraParcela = parcelamento.DataVenc1aParcela,
                Juros = 0.01m,
                ValorMinimo = 10m
            });
            return parcelasGeradas;
        }

        private byte[] RetornaLogoBoleto()
        {
            var paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(Singleton<TributoBLL>.Instance.SelectByKey(idTributo), DateTime.Now.Year);
            var lg = paransBanco.Banco.Sigla + ".JPG";
            var s = Server.MapPath("~\\Images\\" + lg);

            var fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
            var sr = new BinaryReader(fs);
            var logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));
            return logo;
        }
    }
}