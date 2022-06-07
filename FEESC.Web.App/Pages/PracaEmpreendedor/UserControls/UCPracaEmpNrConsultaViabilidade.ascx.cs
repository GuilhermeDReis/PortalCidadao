using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControls
{
    public partial class UCPracaEmpNrConsultaViabilidade : System.Web.UI.UserControl
    {
        private PracaEmpreendedor Pagina { get { return Page as PracaEmpreendedor; } }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void PreencherCamposComBoletimRascunho(BcBoletimInformacaoCDL boletim)
        {
            rblTipoServico.SelectedItem = rblTipoServico.Items.FindByValue((int)boletim.TipoServico);

            if (boletim.Consulta != null)
            {
                tbxNrConsulta.Text = boletim.Consulta.NumeroConsulta;
            }
        }

        protected void callbackVerificarNrConsulta_Callback(object source, DevExpress.Web.CallbackEventArgs e)
         {

            



            var numeroConsulta = tbxNrConsulta.Text;

            Session[Pagina.PaginaName + "SociosCadastrar"] = null;
            Session[Pagina.PaginaName + "IdContadorPesquisado"] = null;

            if (!Singleton<CaConsultaBLL>.Instance.VerificaSeConsultaEstaDentroDaValidadeParaBicim(numeroConsulta))
            {
                e.Result = "Esta consulta está com a validade expirada. Esta consulta tem validade de 06 (seis) meses a contar da data de oficialização.";
                return;
            }

            var consultaFoiLiberada = Singleton<BcConsultaLiberadaBLL>.Instance.VerificaSeConsultaJaFoiLiberada(numeroConsulta);

            if (consultaFoiLiberada)
            {
                e.Result = "ok";
                return;
            }

            if (Singleton<CaConsultaBLL>.Instance.RetornarConsultaPracaEmpreendedor(numeroConsulta) == null)
            {
                var consultaEstaAdequada = Singleton<CaConsultaBLL>.Instance.VerificaSeConsultaEstaAdequadaParaBicim(numeroConsulta);

                if (consultaEstaAdequada.HasValue)
                {
                    if (!consultaEstaAdequada.Value)
                    {
                        var situacaoConsulta = Singleton<CaConsultaBLL>.Instance.RetornaSituacaoConsulta(numeroConsulta);
                        e.Result = "<i>A consulta de viabilidade de número " + numeroConsulta + @" existe, mas sua situação não é ""Adequada"". <br/> A situação atual da consulta é " + situacaoConsulta + @". <br/> Note que após paga, deve-se aguardar 1 dia útil para que seja efetuada compensação do pagamento.</i>";
                        return;
                    }
                }
                else
                {
                    e.Result = "A consulta de viabilidade não foi localizada!";
                    return;
                }
            }

            e.Result = "ok";
        }

        public string RetornarNumeroConsulta()
        {
            return tbxNrConsulta.Text;
        }

        public int RetornaTipoServico()
        {
            if (rblTipoServico.SelectedItem != null)
                return (int)rblTipoServico.SelectedItem.Value;

            return 0;
        }
    }
}