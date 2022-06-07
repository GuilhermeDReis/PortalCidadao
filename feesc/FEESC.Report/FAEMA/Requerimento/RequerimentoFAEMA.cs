using System;
using System.Text;
using System.Drawing;
using FEESC.Framework;
using System.Collections;
using System.ComponentModel;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;
using System.Linq;


namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class RequerimentoFAEMA : DevExpress.XtraReports.UI.XtraReport
    {
        public CaPorteCDL pPorte { get; set; }

        public RequerimentoFAEMA()
        {
            InitializeComponent();
        }

        private void RequerimentoFAEMA_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Parameters["idProcesso"].Value.ToString()));
            FmComplementacaoProcessoCDL complementacao = Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(processo.Id);
            if (complementacao != null)
            {
                xrTipoEmpreendimento.Text = complementacao.TipoSolicitacao.Descricao;
                xrDescricaoAtividade.Text = complementacao.DescAtivRealizada;
            }

            lblNumProcesso.Text =
                Singleton<ProcessoBLL>.Instance.GetNumeroExercicioFormattedByProcesso(processo.IdProcessoSiatu, '/', true);
            if (complementacao.Modalidade != null)
            {
                lblModalidade.Text = complementacao.Modalidade.Descricao;
            }
            else
            {
                lblModalidade.Text = "Não informada";
            }
            xrNomeRequerente.Text = processo.Pessoa.Nome;
            xrCnpjCpfRequerente.Text = processo.Pessoa.CpfCnpj;
            xrTelefoneRequerente.Text = processo.Pessoa.Telefone;
            if (processo.Pessoa.EnderecoFisico != null)
            {
                string enderecoRequerente = processo.Pessoa.LogradouroFisico;
                if (string.IsNullOrEmpty(processo.Pessoa.NumFisico))
                {
                    enderecoRequerente += ", S/N";
                }
                else
                {
                    enderecoRequerente += ", " + processo.Pessoa.NumFisico;
                }
                if (!string.IsNullOrEmpty(processo.Pessoa.ComplFisico))
                {
                    enderecoRequerente += ", " + processo.Pessoa.ComplFisico;
                }
                xrEnderecoRequerente.Text = enderecoRequerente;
            }
            if (processo.Pessoa.CepFisico != null)
                xrCepRequerente.Text = processo.Pessoa.CepFisico.Substring(0, 5) + "-" + processo.Pessoa.CepFisico.Substring(5, 3);
            if (processo.Pessoa.BairroFisico != null)
                xrBairroRequerente.Text = processo.Pessoa.BairroFisico;
            if (processo.Pessoa.MunicipioFisico != null)
                xrMunicipioRequerente.Text = processo.Pessoa.MunicipioFisico;
            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.GetImovelLicencaFAEMA(processo.Id);

            if (imovel != null)
            {
                string enderecoImovel = imovel.LogradouroImovel;
                if (string.IsNullOrEmpty(imovel.NumeroImovel))
                {
                    enderecoImovel += ", S/N";
                }
                else
                {
                    enderecoImovel += ", " + imovel.NumeroImovel;
                }
                if (!string.IsNullOrEmpty(imovel.ComplementoImovel))
                {
                    enderecoImovel += ", " + imovel.ComplementoImovel;
                }
                xrEnderecoImovel.Text = enderecoImovel +
                    (string.IsNullOrEmpty(complementacao.ComplementoAdicional) ?
                    string.Empty : " - " + complementacao.ComplementoAdicional);

                xrCepImovel.Text = imovel.CepImovel.Substring(0, 5) + "-" + imovel.CepImovel.Substring(5, 3);
                xrBairroImovel.Text = imovel.BairroImovel;

                xrInscricaoCadastral.Text = "Inscrição cadastral: " + imovel.InscricaoCadastral.ToString();
            }
            else if (complementacao != null && complementacao.Endereco != null)
            {
                xrInscricaoCadastral.Text = string.Empty;
                xrInscricaoCadastral.Text = "Matrícula/INCRA: ";
                xrEnderecoImovel.Text = complementacao.Endereco.DescLogradouro;
                xrBairroImovel.Text = complementacao.Endereco.DescBairro;
                xrInscricaoCadastral.Text = string.IsNullOrEmpty(complementacao.MatriculaImovel) ?
                    "Não informada/" : complementacao.MatriculaImovel + "/";
                xrInscricaoCadastral.Text += string.IsNullOrEmpty(complementacao.NumeroINCRA) ?
                    "Não informado" : complementacao.NumeroINCRA;
                xrCepImovel.Text = "Não informado";
            }

            switch (processo.DataInclusao.Month)
            {
                case 1: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de janeiro de " + processo.DataInclusao.Year; break;
                case 2: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de fevereiro de " + processo.DataInclusao.Year; break;
                case 3: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de março de " + processo.DataInclusao.Year; break;
                case 4: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de abril de " + processo.DataInclusao.Year; break;
                case 5: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de maio de " + processo.DataInclusao.Year; break;
                case 6: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de junho de " + processo.DataInclusao.Year; break;
                case 7: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de julho de " + processo.DataInclusao.Year; break;
                case 8: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de agosto de " + processo.DataInclusao.Year; break;
                case 9: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de setembro de " + processo.DataInclusao.Year; break;
                case 10: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de outubro de " + processo.DataInclusao.Year; break;
                case 11: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de novembro de " + processo.DataInclusao.Year; break;
                case 12: xrData.Text = "Blumenau, " + processo.DataInclusao.Day + " de dezembro de " + processo.DataInclusao.Year; break;
            }
        }

        private void xrPorte_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Parameters["idProcesso"].Value.ToString()));
            FmComplementacaoProcessoCDL comp =
                Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(processo.Id);

            xrPorte.Text = "Porte: Porte não encontrado";
            if (comp != null)
            {
                if (comp.Porte != null)
                {
                    CaPorteCDL P = Singleton<CaPorteBLL>.Instance.RetornaPortePelaSiglaIgual(comp.Porte);
                    xrPorte.Text = P != null ? "Porte: " + P.Descricao : comp.Porte;
                }
                else
                {

                    if (processo.Consulta > 0)
                    {
                        xrPorte.Text = "Porte: Porte não encontrado";
                        CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(processo.Consulta);
                        if (consulta.AtividadesFaema != null && consulta.AtividadesFaema.Count > 0)
                        {
                            string idsConsemas =
                                string.Join(",", consulta.AtividadesFaema.Where(x => x.Consema != null).Select(x => x.Consema.Id));
                            Dictionary<string, string> respostas = new Dictionary<string, string>();
                            foreach (CaConsultaAtivFaemaCDL atividade in consulta.AtividadesFaema)
                            {
                                if (atividade.Campo != null && !respostas.ContainsKey(atividade.Campo.Id.ToString()))
                                {
                                    respostas.Add(atividade.Campo.Id.ToString(), atividade.ValorInformado.ToString());
                                }
                            }
                            CaPorteCDL porte = Singleton<CaPorteBLL>.Instance.GetMaiorPorteConsemas(idsConsemas, respostas, consulta.Id);
                            if (porte == null)
                            {
                                porte = Singleton<CaPorteBLL>.Instance.RetornaPortePelaSiglaIgual("P");
                            }
                            xrPorte.Text = porte != null ? "Porte: " + porte.Descricao : "Porte: Porte não encontrado";
                            pPorte = porte;
                        }
                    }
                }
            }
        }

        private void xrPotencialPoluidor_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            FmComplementacaoProcessoCDL comp = Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(int.Parse(Parameters["idProcesso"].Value.ToString()));
            xrPotencialPoluidor.Text = "Potencial não encontrado";
            if (comp != null)
            {
                if (comp.Potencial != null)
                {
                    CaPorteCDL P = Singleton<CaPorteBLL>.Instance.RetornaPortePelaSiglaIgual(comp.Potencial);
                    xrPotencialPoluidor.Text = P != null ? P.Descricao : comp.Potencial;
                }
                else
                {
                    GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Parameters["idProcesso"].Value.ToString()));
                    if (processo.Consulta > 0)
                    {
                        CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(processo.Consulta);
                        if (consulta.AtividadesFaema != null)
                        {
                            string idsConsemas = string.Join(",", consulta.AtividadesFaema.Where(x => x.Consema != null).Select(x => x.Consema.Id));
                            CaPorteCDL pPorteAtiv;
                            FmPotPoluidorConsemaCDL potencial = null;
                            if (!string.IsNullOrEmpty(idsConsemas))
                            {
                                potencial = Singleton<FmPotPoluidorConsemaBLL>.Instance.
                                    retornaPotencialPoluidorConsulta(pPorte.Id, idsConsemas, out pPorteAtiv);

                            }
                            xrPotencialPoluidor.Text =
                                potencial != null ? potencial.PorteAtividade.Descricao : "Potencial não avaliado";
                        }
                    }
                }
            }
        }

        private void xrSubParametro_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Parameters["idProcesso"].Value.ToString()));

            //if (processo.Consulta > 0)
            //{
            //    CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(processo.Consulta);
            //    IList<CaConsultaCampoCDL> listaConsultaCampo = Singleton<CaConsultaCampoBLL>.Instance.getCamposFaemaConsulta(consulta.Id, 5);
            //    RequerimentoFAEMAParametroTecnico rel = new RequerimentoFAEMAParametroTecnico();
            //    rel.Campos = listaConsultaCampo;
            //    rel.GerarRelatorio();
            //    xrSubParametro.ReportSource = rel;
            //}
            //else
            //{
            IList<FmCampoLicenciamentoCDL> campos = Singleton<FmCampoLicenciamentoBLL>.Instance.GetCamposProcesso(processo.Id);
            RequerimentoFAEMAParamentroLicenciamento rel = new RequerimentoFAEMAParamentroLicenciamento();
            rel.Campos = campos;
            rel.GerarRelatorio();
            xrSubParametro.ReportSource = rel;
            //}
        }

        private void xrSubEnquadramento_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Parameters["idProcesso"].Value.ToString()));
            //if (processo.Consulta > 0)
            //{
            //    CaConsultaCDL consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(processo.Consulta);
            //    RequerimentoFAEMAEnquadramento rel = new RequerimentoFAEMAEnquadramento();
            //    List<CaConsultaAtivFaemaCDL> consemas = new List<CaConsultaAtivFaemaCDL>(consulta.AtividadesFaema);
            //    consemas = consemas.FindAll(x => x.Consema != null);

            //    rel.ConsultaAtiv = consemas;
            //    rel.GerarRelatorio();
            //    xrSubEnquadramento.ReportSource = rel;
            //}
            //else
            //{
            IList<FmConsemaCDL> consemas = Singleton<GnAtivProcessoBLL>.Instance.listaConsemaDeAtividadesFAEMA(processo);
            RequerimentoFAEMAEnquadramentoConsema rel = new RequerimentoFAEMAEnquadramentoConsema();
            rel.Campos = consemas;
            rel.GerarRelatorio();
            xrSubEnquadramento.ReportSource = rel;
            //}
        }

        private void xrTipoLicenca_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Parameters["idProcesso"].Value.ToString()));
            string licencaEquivalente = string.Empty;
            xrTipoLicenca.Text = processo.TipoProcesso.AssuntoErp.Assunto;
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
                xrTipoLicenca.Text += " / " + licencaEquivalente;
            }
        }
    }
}
