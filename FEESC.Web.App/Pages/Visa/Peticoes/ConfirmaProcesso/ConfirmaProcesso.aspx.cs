using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Report.Visa;
using DevExpress.Web;

namespace FEESC.Web.App.Pages.Visa.Peticoes.ConfirmaProcesso
{
    public partial class ConfirmaProcesso : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var codigo = Convert.ToString(Request.Params["codigo"]);
            if (String.IsNullOrEmpty(tbCodigoProc.Text) && !String.IsNullOrEmpty(codigo))
                tbCodigoProc.Text = codigo;
        }

        protected void cbValidaProcesso_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (!cCodigo.IsValid)
            {
                e.Result = "O código da imagem não é igual ao código digitado. Favor inserir o código da imagem corretamente.";
                return;
            }

            if (!Singleton<HashVisa>.Instance.VerificaHashExistente(tbCodigoProc.Text.ToUpper()))
            {
                e.Result = "Não existe nenhum processo com o código informado.";
                return;
            }

            var processo = Singleton<ProcessoBLL>.Instance.RetornaProcessoPorHashVisa(tbCodigoProc.Text.ToUpper());
            var tpProc = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero,processo.Exercicio);

            MultItensImpressao listItens = new MultItensImpressao();
            listItens.ListaBaixaRt = new List<int>();
            listItens.ListaAlvaraIncRt = new List<int>();
            listItens.ListaAlvaraBaixa = new List<int>();
            listItens.ListaAlvara = new List<int>();
            listItens.ListaLicen = new List<int>();
            listItens.ListaAlvaraBaixaRtAntiga = new List<int>();

            switch (tpProc.Id)
            {
                case 2:
                case 3:
                case 7: var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                    if (tpProc.Id.Equals(7))
                        listItens.ListaAlvaraBaixa.Add(alv.Id);
                    else
                        listItens.ListaAlvara.Add(alv.Id);
                    break;
                case 10: var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(processo.Id);
                    if (inclusao != null)
                    {
                        if (inclusao.AlvaraSanitario.DataEmissao == null)
                            listItens.ListaAlvaraIncRt.Add(inclusao.AlvaraSanitario.AlvaraSanitarioAnterior.Id);
                        else
                            listItens.ListaAlvaraIncRt.Add(inclusao.AlvaraSanitario.Id);
                    }
                    else
                    {
                        var alvaraIncRt = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                        listItens.ListaAlvara.Add(alvaraIncRt.Id);
                    }
                    break;
                case 12:
                case 21:
                case 29:
                    var lic = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id);
                    listItens.ListaLicen.Add(lic.Id);
                    break;
                case 42: var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(processo.Id);
                    if (baixa != null)
                        listItens.ListaBaixaRt.Add(baixa.Id);
                    else
                    {
                        var alvaraBaixaRt = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                        listItens.ListaAlvaraBaixaRtAntiga.Add(alvaraBaixaRt.Id);
                    }
                    break;
                case 61: var inclusaoAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(processo.Id);
                    if (inclusaoAtiv != null)
                    {
                        var alvaraIncAtiv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(inclusaoAtiv.ProcessoOriginal.Id);
                        listItens.ListaAlvara.Add(alvaraIncAtiv.Id);
                    }
                    else
                    {
                        var alvIncAtiv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                        listItens.ListaAlvara.Add(alvIncAtiv.Id);
                    }
                    break;
                case 123:
                    var solicitacao = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(processo.Id);
                    var alva = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(solicitacao.ProcessoOriginal.Id);
                    if (tpProc.Id.Equals(7))
                        listItens.ListaAlvaraBaixa.Add(alva.Id);
                    else
                        listItens.ListaAlvara.Add(alva.Id);
                    break;
            }

            Session["listaMult"] = listItens;
            ASPxWebControl.RedirectOnCallback("~/Pages/Visa/Peticoes/ConfirmaProcesso/MultImpressaoItens.aspx");
        }
    }
}