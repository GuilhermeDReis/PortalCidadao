using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;

namespace FEESC.Report.FAEMA.Requerimento
{
    public partial class RequerimentoFAEMAAua : DevExpress.XtraReports.UI.XtraReport
    {
        public RequerimentoFAEMAAua()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GnProcessoCDL processo = Singleton<GnProcessoBLL>.Instance.SelectByKey(int.Parse(Parameters["idProcesso"].Value.ToString()));
            FmComplementacaoProcessoCDL complementacao = Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(processo.Id);
            if (complementacao != null)
            {
                xrTipoEmpreendimento.Text = complementacao.TipoSolicitacao.Descricao;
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
            if (processo.Pessoa.CepFisico != null)
                xrCepRequerente.Text = processo.Pessoa.CepFisico.Substring(0, 5) + "-" + processo.Pessoa.CepFisico.Substring(5, 3);
            if (processo.Pessoa.EnderecoFisico != null)
                xrEnderecoRequerente.Text = processo.Pessoa.EnderecoFisico;
            if (processo.Pessoa.BairroFisico != null)
                xrBairroRequerente.Text = processo.Pessoa.BairroFisico;
            if (processo.Pessoa.MunicipioFisico != null)
                xrMunicipioRequerente.Text = processo.Pessoa.MunicipioFisico;

            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.GetImovelLicencaFAEMA(processo.Id);

            xrEnderecoImovel.Text = imovel.LogradouroImovel;
            xrCepImovel.Text = imovel.CepImovel.Substring(0, 5) + "-" + imovel.CepImovel.Substring(5, 3);
            xrBairroImovel.Text = imovel.BairroImovel;

            xrInscricaoCadastral.Text = "Inscrição cadastral: " + imovel.InscricaoCadastral.ToString();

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
            FmComplementacaoProcessoCDL comp = Singleton<FmComplementacaoProcessoBLL>.Instance.selectComplementacaoProcesso(int.Parse(Parameters["idProcesso"].Value.ToString()));
            if (comp != null)
            {
                if (comp.Porte != null)
                {
                    CaPorteCDL P = Singleton<CaPorteBLL>.Instance.RetornaPortePelaSiglaIgual(comp.Porte);
                    if (P != null)
                        xrPorte.Text = string.Concat("Porte: ", P.Descricao);
                    else
                        xrPorte.Text = string.Concat("Porte: ", comp.Porte);
                }
                else xrPorte.Text = string.Concat("Porte: ", "Porte não encontrado");
            }
            else xrPorte.Text = string.Concat("Porte: ", "Porte não encontrado");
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

    }
}
