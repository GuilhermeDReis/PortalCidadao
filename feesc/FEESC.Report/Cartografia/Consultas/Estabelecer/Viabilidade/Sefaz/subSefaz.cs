using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.Secretaria;
using System.Collections.Generic;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Cartografia.Secretaria;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.BLL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.BLL.Cartografia.Consultas;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Sefaz
{
    public partial class subSefaz : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subSefaz()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                System.Text.Encoding enc = System.Text.Encoding.ASCII;
                CaSefazCDL sefaz = _consultaViabilidade.Sefaz;

                lblParecer.Text = (string.IsNullOrEmpty(sefaz.Parecer) ? string.Empty : sefaz.Parecer);
                lblParecer.Visible = (string.IsNullOrEmpty(sefaz.Parecer) ? false : true);
                labelParecer.Visible = (string.IsNullOrEmpty(sefaz.Parecer) ? false : true);

                lblResponsavelParecer.Text = string.IsNullOrEmpty(sefaz.Usuario_Parecer) ? string.Empty : sefaz.Usuario_Parecer;
                lblResponsavelParecer.Visible = !string.IsNullOrEmpty(sefaz.Usuario_Parecer);
                labelResponsavelParecer.Visible = !string.IsNullOrEmpty(sefaz.Usuario_Parecer);

                lblDescricaoAtividade.Text = (sefaz.DescricaoAtividade != null ? sefaz.DescricaoAtividade : string.Empty);
                lblTipoVeiculos.Text = (sefaz.TipoVeiculo != null ? sefaz.TipoVeiculo : string.Empty);
                lblObjetoSocial.Text = (sefaz.ObjetoSocial != null ? sefaz.ObjetoSocial : string.Empty);
                lblTipoMaquinas.Text = (sefaz.TipoMaquina != null ? sefaz.TipoMaquina : string.Empty);

                lblQuantidadeVeiculos.Text = sefaz.QtdVeiculo.ToString();
                lblQuantidadeMaquinas.Text = sefaz.QtdMaquina.ToString();
                lblNumeroFuncionarios.Text = sefaz.NumeroFuncionarios.ToString();
                lblQuantidadDiasTrabalhadosMes.Text = sefaz.DiasTrabalhadosNoMes.ToString();
                
                IList<CaSefazCnaeSelecionadoCDL> listaCnaesSecundarios = new List<CaSefazCnaeSelecionadoCDL>();
                IList<AtividadeCnaeAuxiliarCDL> listaAtividadesAuxiliares = new List<AtividadeCnaeAuxiliarCDL>();
                Singleton<CaSefazCnaeSelecionadoBLL>.Instance.CurrentSession.Refresh(sefaz);
                foreach (CaSefazCnaeSelecionadoCDL cnaeprimario in sefaz.CnaeSelecionados)
                {
                    if (cnaeprimario.Primario)
                    {                        
                        lblCodigo.Text = cnaeprimario.CnaeCodigo;
                        lblDescricao.Text = cnaeprimario.CnaeDesc;
                        lbAtividadeMei.Visible = cnaeprimario.Mei != null;
                        if (cnaeprimario.Mei != null)
                            txtAtividadeMEI.Text = cnaeprimario.Mei.Descricao;
                        Singleton<CaSefazBLL>.Instance.CurrentSession.Refresh(cnaeprimario);
                        foreach (AtividadeCnaeAuxiliarCDL ativAuxiliar in cnaeprimario.AtividadesAuxiliares)
                            listaAtividadesAuxiliares.Add(ativAuxiliar);
                    }
                    else
                        listaCnaesSecundarios.Add(cnaeprimario);
                }
 
                //Cnaes Secundarios
                if (listaCnaesSecundarios.Count > 0)
                {
                    subCnaesSecundarios cnaeSecundario = new subCnaesSecundarios();
                    cnaeSecundario.CnaeSecundarios = listaCnaesSecundarios;
                    cnaeSecundario.CarregaDados();
                    srCnaesSecundarios.ReportSource = cnaeSecundario;
                }
                else
                    srCnaesSecundarios.Visible = false;

                //Atividades Auxiliares            
                if (listaAtividadesAuxiliares.Count > 0)
                {
                    subAtividadesAuxiliares AtividadesAuxiliares = new subAtividadesAuxiliares();
                    AtividadesAuxiliares.ListaAtividadesAuxiliares = listaAtividadesAuxiliares;
                    AtividadesAuxiliares.CarregaDados();
                }
                else
                    srAtividadesAuxiliares.Visible = false;

                //Cnaes alto risco
                if (_consultaViabilidade.CnaesAltoRisco != null)
                {
                    if (_consultaViabilidade.CnaesAltoRisco.Count > 0)
                    {
                        subCnaesAltoRisco cnaesAltoRisco = new subCnaesAltoRisco();
                        cnaesAltoRisco.ConsultaViabilidade = _consultaViabilidade;
                        cnaesAltoRisco.CarregarDados();
                        srCnaesAltoRisco.ReportSource = cnaesAltoRisco;
                    }
                    else
                        srCnaesAltoRisco.Visible = false;
                }
                else
                    srCnaesAltoRisco.Visible = false;

                

            }
            catch (Exception ex)
            {
                throw new Exception(" sefaz " + ex.Message);
            }
        }

        private void txtAtividadeMEI_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaSefazCnaeSelecionadoCDL ativ = (CaSefazCnaeSelecionadoCDL)this.GetCurrentRow();
            if (ativ != null)
            {
                if (ativ.Mei != null)
                {
                    lbAtividadeMei.Visible = true;
                    txtAtividadeMEI.Text = ativ.Mei.Descricao;
                }
            }
            else
            {
                lbAtividadeMei.Visible = false;
                txtAtividadeMEI.Text = string.Empty;
            }
        }

        private void srObservacoesGerais_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //Observações gerais do CNAE
            IList<CaCnaeObservacaoCDL> listaCnaes = Singleton<CaCnaeObservacaoBLL>.Instance.RetornaListaObservacoesPorSecretaria(8, _consultaViabilidade.Sefaz.CnaeSelecionados);
            if (listaCnaes != null)
            {
                subObservacoesCnaeSefaz obsCnae = new subObservacoesCnaeSefaz();
                obsCnae.ListaObsCnae = listaCnaes;
                obsCnae.CarregarDados();
                srObservacoesGerais.ReportSource = obsCnae;
                e.Cancel = false;
            }
            else
                e.Cancel = true;
        }

        private void txtSomenteEscritorio_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            List<CaSefazCnaeSelecionadoCDL> cp = ConsultaViabilidade.Sefaz.CnaeSelecionados.Where(x => x.Primario).ToList<CaSefazCnaeSelecionadoCDL>();
            if (cp != null) {
                if (cp.Count > 0) {
                    if (cp[0].CnaeSomenteEscritorio)
                        txtSomenteEscritorio.Text = "Somente escritório";
                }
            }
        }
    }
}
