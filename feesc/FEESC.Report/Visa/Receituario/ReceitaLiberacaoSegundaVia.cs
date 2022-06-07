using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Report.Visa.Receituario
{
    public partial class ReceitaLiberacaoSegundaVia : DevExpress.XtraReports.UI.XtraReport
    {
        public ReceitaLiberacaoSegundaVia(ReceitaLiberacaoCDL receita, ReceitaLiberacaoTipoCDL receitaLiberacao)
        {
            InitializeComponent();

            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraPorPessoaRequerenteOuTecnico(receita.MedicoDentista.PfPjSiatu.IdPessoa);

            lbNomeReq.Text = receita.NomeMedicoDentista;
            lbCpfCpnj.Text = receita.MedicoDentista.PfPjSiatu.CpfCnpj;
            lbEndereco.Text = alvara != null && alvara.ImovelUnidade != null ?
                Singleton<ViEnderecoBLL>.Instance.SelectByKey(alvara.ImovelUnidade.Imovel.IdEnderecoFisico).ToString() :
                (alvara.Pessoa.EnderecoFisico != null || alvara.Pessoa.EnderecoCorrespondencia != null ?
                (alvara.Pessoa.EnderecoFisico != null ? alvara.Pessoa.EnderecoFisico.ToString() : alvara.Pessoa.EnderecoCorrespondencia.ToString()) :
                (receita.MedicoDentista.PfPjSiatu.EnderecoFisico != null ?
                    receita.MedicoDentista.PfPjSiatu.EnderecoFisico :
                    receita.MedicoDentista.PfPjSiatu.EnderecoCorrespondencia));
            lbCrm.Text = receita.MedicoDentista.CrmCro;
            lbAutorizaNum.Text += receita.Id + "/" + receita.DataHoraLiberacao.Year;
            lbDadosReq.Text = "Pelo presente, autorizo o(a) Sr.(a) " + receita.PfPjSiatu.Nome + ",  CPF:" + receita.PfPjSiatu.CpfCnpj + ", residente a: " + (receita.PfPjSiatu.EnderecoFisico != null ?
                   receita.PfPjSiatu.EnderecoFisico :
                   receita.PfPjSiatu.EnderecoCorrespondencia) + " para retirar:";

            var listaTipos = Singleton<ReceitaLiberacaoBLL>.Instance.retornaTiposReceitaLiberacao(receita.Id);
            SubReportReceitaSegundaVia subReceita = new SubReportReceitaSegundaVia();
            subReceita.ListaReceitaLiberacao = listaTipos;
            subReceita.CarregarDados();
            subRepReceitas.ReportSource = subReceita;
            subRep2.ReportSource = subReceita;
            //lbTipoReceita.Text = receitaLiberacao.ReceitaTipo.Codigo == "A" ? receitaLiberacao.ReceitaTipo.Descricao + " - Receita já entregue pela VISA." : receitaLiberacao.ReceitaTipo.Descricao;
            //lbNumeroInicial.Text = receitaLiberacao.ReceitaTipo.Codigo == "A" ? receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoRegiao + "." + receitaLiberacao.NumInicio.ToString() : receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoRegiao + "." + receitaLiberacao.NumInicio.ToString() + "." + receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoMunicipio;
            //lbNumeroFinal.Text = receitaLiberacao.ReceitaTipo.Codigo == "A" ? receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoRegiao + "." + receitaLiberacao.NumFinal.ToString() : receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoRegiao + "." + receitaLiberacao.NumFinal.ToString() + "." + receitaLiberacao.ReceitaTipo.ReceitaParametro.CodigoMunicipio;
            lbDataAtual.Text = "Blumenau, " + receita.DataHoraLiberacao.ToString("dd 'de' MMMM 'de' yyyy");//+ receita.DataHoraLiberacao.Day + " de " + receita.DataHoraLiberacao.Month + " de " + receita.DataHoraLiberacao.Year + ".";
            lbEmissaoUsuarioLogado.Text = "Via 1 de 2. Emitido por: " + Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Nome + " " + DateTime.Now;
            lbNomeReq2.Text = lbNomeReq.Text;
            lbCpfCpnj2.Text = lbCpfCpnj.Text;
            lbEndereco2.Text = lbEndereco.Text;
            lbCrm2.Text = lbCrm.Text;
            lbAutorizaNum2.Text = lbAutorizaNum.Text;
            lbDadosReq2.Text = lbDadosReq.Text;
            //lbTipoReceita2.Text = lbTipoReceita.Text;
            //lbNumeroInicial2.Text = lbNumeroInicial.Text;
            //lbNumeroFinal2.Text = lbNumeroFinal.Text;
            lbDataAtual2.Text = lbDataAtual.Text;
            lbEmissaoUsuarioLogado2.Text = "Via 2 de 2. Emitido por: " + Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Nome + " " + DateTime.Now; ;
        }

    }
}
