using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia;
using System.Text;
using FEESC.Model.BLL.Faema;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Faema
{
    public partial class subConsemas : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subConsemas()
        {
            InitializeComponent();
        }

        public void CarregarDados()
        {
            try
            {
                IList<CaConsultaAtivFaemaCDL> listaConsultaFaema = _consultaViabilidade.AtividadesFaema;
                IList<CaConsultaAtivFaemaCDL> listaAux = new List<CaConsultaAtivFaemaCDL>();

                foreach (CaConsultaAtivFaemaCDL consulta in listaConsultaFaema)
                    if (consulta.Consema != null || consulta.Porte.Id == (int)CartografiaConstantes.EnumPorte.FaemaDispensa)
                        listaAux.Add(consulta);

                bsLicenciamento.DataSource = listaAux;
            }
            catch (Exception ex)
            {
                throw new Exception(" erro consemas " + ex.Message);
            }
        }

        private void txtCampo_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaAtivFaemaCDL obj = (CaConsultaAtivFaemaCDL)GetCurrentRow();
            if (obj != null)
            {
                Singleton<CaConsultaAtivFaemaBLL>.Instance.CurrentSession.Refresh(obj);
                if (obj != null)
                    if (obj.Campo != null)
                        txtCampo.Text = obj.Campo.Descricao + " - " + obj.Campo.Detalhamento;
            }
            else
                txtCampo.Text = string.Empty;
        }

        private void xrLabel16_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaAtivFaemaCDL ativ = (CaConsultaAtivFaemaCDL)GetCurrentRow();
            if (ativ.ObjAdequacao != null)
            {
                if (ativ.ObjAdequacao.CompetenciaMunicipal)
                    lblCompetencia.Text = "FAEMA";
                else
                    lblCompetencia.Text = "FATMA";
            }
        }

        private void lbLicenciamentoDescricao_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            CaConsultaAtivFaemaCDL ativ = (CaConsultaAtivFaemaCDL)GetCurrentRow();
            if (ativ != null)
            {
                if (ativ.ObjAdequacao != null)
                {
                    int idResolucaoConsema = Singleton<FmResolucaoConsemaBLL>.Instance.retornaIdResolucaoConsemaVigente();
                    ResultadoAvaliacaoFaema a = new ResultadoAvaliacaoFaema();
                    a.id_adequacao_ativ_zona = ativ.ObjAdequacao.Id;
                    a.valor_informado = ativ.ValorInformado;
                    if (ativ.ObjAdequacao.Porte.Id == (int)CartografiaConstantes.EnumPorte.FaemaNaoLicenciavel)
                        lbLicenciamentoDescricao.Text = "Não licenciável";
                    else
                        if (ativ.ObjAdequacao.Porte.Id == (int)CartografiaConstantes.EnumPorte.FaemaDispensa)
                        {
                            CaAdequacaoAtivZonaCDL adequacao = Singleton<CaAdequacaoAtivZonaBLL>.Instance.SelectByKey(ativ.ObjAdequacao.Id);
                            lbLicenciamentoDescricao.Text = adequacao.TiposProcesso[0].DescricaoAssunto;
                            lbCodigoConsema.Text = "Atividade marcada como Somente Escritório passível de licenciamento.";
                            lbVlinfo.Text = "Não se aplica";
                            lbunidade.Text = "Não se aplica";
                        }
                        else
                            lbLicenciamentoDescricao.Text = Singleton<CaAdequacaoAtivZonaBLL>.Instance.retornaLicencasAdequacaoTipoConsultaPorResolucaoConsema(CartografiaConstantes.ConsultaEstabelecer, idResolucaoConsema, a);
                }
            }
        }

        private void srPotencialPoluidor_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaAtivFaemaCDL ativ = (CaConsultaAtivFaemaCDL)this.GetCurrentRow();
            if (ativ != null)
            {
                if (ativ.Consema != null)
                {
                    e.Cancel = false;
                    subPotencialPoluidor potencialPoluidor = new subPotencialPoluidor();
                    potencialPoluidor.AtivFaema = ativ;
                    potencialPoluidor.CarregarDados();
                    srPotencialPoluidor.ReportSource = potencialPoluidor;
                }
                else
                    e.Cancel = true;
            }
            else
                e.Cancel = true;
        }

        private void lbCodigoConsema_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CaConsultaAtivFaemaCDL ativ = (CaConsultaAtivFaemaCDL)GetCurrentRow();
            if (ativ.ObjAdequacao.Porte.Id == (int)CartografiaConstantes.EnumPorte.FaemaDispensa) {
                lbCodigoConsema.Text = "Somente escritório";                
            }
        }

        private void txtPorteConsema_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //Conforme Fabiane, Classificação de portes mínimos e locais deve ser considerados como P.
            CaConsultaAtivFaemaCDL ativ = (CaConsultaAtivFaemaCDL)GetCurrentRow();
            if ((ativ.Porte.Id == (int)CartografiaConstantes.EnumPorte.FaemaMinimo) || (ativ.Porte.Id == (int)CartografiaConstantes.EnumPorte.FaemaLocal))
                txtPorteConsema.Text = "Pequeno";
            else
                txtPorteConsema.Text = ativ.Porte.Descricao;
        }

    }
}
