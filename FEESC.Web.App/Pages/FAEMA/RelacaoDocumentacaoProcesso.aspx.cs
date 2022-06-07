using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Visa;
using FEESC.Report.FAEMA.Documentacao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.FAEMA
{
    public partial class RelacaoDocumentacaoProcesso : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cbpRelacaoDocumentacao.ClientVisible = false;
                pnlFiltro.ClientVisible = true;
            }
            if (gdvDocumentos.IsCallback)
            {
                cbpRelacaoDocumentacao_Callback(cbpRelacaoDocumentacao, new DevExpress.Web.CallbackEventArgsBase(null));
            }
        }

        protected void cbxModalidade_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            CarregarComboModalidade();
        }

        void CarregarComboModalidade()
        {
            if (cbxSolicitacao.SelectedItem != null)
            {
                cbxModalidade.DataSource = Singleton<FmModalidadeProcessoBLL>.Instance.Select();
                cbxModalidade.DataBindItems();
            }
        }

        void CarregarComboTipoProcesso()
        {
            IList<SwFiscTipoProcessoCDL> tiposProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.GetPrincipaisProcessosFAEMA();
            if (cbxSolicitacao.SelectedItem != null)
            {
                if (!cbxSolicitacao.SelectedItem.Value.Equals(1) && //Renovação ou regularização
                    (cbxModalidade.Value != null && !cbxModalidade.Value.Equals(7))) //Não for acústica
                {
                    tiposProcesso = tiposProcesso.Where(x => x.Id == 156).ToList(); //Licenca de Operação - LO
                }
                else if (cbxSolicitacao.Value.Equals(1) && (cbxModalidade.Value != null && cbxModalidade.Value.Equals(7)))
                {
                    //tiposProcesso = tiposProcesso.Where(x => x.Id.Equals(553) || x.Id.Equals(554)).ToList();
                    tiposProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.RetornaTipoProcessoPorIds(new List<int>() { 553, 554 });
                }
                else if (cbxModalidade.Value != null && cbxModalidade.Value.Equals(7))
                {
                    tiposProcesso = new List<SwFiscTipoProcessoCDL>();
                }
                else
                {
                    tiposProcesso = tiposProcesso.Where(x => !x.Id.Equals(553) && !x.Id.Equals(554)).ToList();
                }
            }
            cbxTipoProcesso.DataSource = tiposProcesso;
            cbxTipoProcesso.DataBindItems();
        }

        protected void cbxTipoProcesso_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            CarregarComboTipoProcesso();
        }

        IList<DocumentoCDL> Documentos { get; set; }
        protected void cbpRelacaoDocumentacao_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {

            if (cbxSolicitacao.Value != null)
            {
                int idSolicitacao = (int)cbxSolicitacao.Value;
                if (idSolicitacao.Equals(1) && cbxTipoProcesso.Value != null && cbxTipoProcesso.Value.Equals(156))
                {
                    if (cbxModalidade.Value != null)
                    {
                        Documentos =
                                Singleton<DocumentoBLL>.Instance.GetDocumentacaoRequerida((int)cbxTipoProcesso.Value,
                                cbxModalidade.Value.ToString(), idSolicitacao.ToString(), 1, idSolicitacao.ToString(), false, false);
                    }
                }
                else if (idSolicitacao.Equals(3))//Renovação
                {
                    if (cbxTipoProcesso.Value != null)
                    {
                        int processoConjunto = 1;
                        if (rbLINao.Checked)
                        {
                            processoConjunto++;
                        }
                        if (rbLPNao.Checked)
                        {
                            processoConjunto++;
                        }
                        if (cbxModalidade.Value != null)
                        {
                            Documentos =
                                Singleton<DocumentoBLL>.Instance.GetDocumentacaoRequerida((int)cbxTipoProcesso.Value,
                                cbxModalidade.Value.ToString(), idSolicitacao.ToString(), processoConjunto,
                                idSolicitacao.ToString(), rbLPNao.Checked, rbLINao.Checked);
                        }
                    }
                }
                else
                {
                    if (cbxModalidade.Value != null)
                    {
                        int idModalidade = (int)cbxModalidade.Value;
                        if (cbxTipoProcesso.Value != null)
                        {
                            int processoConjunto = 1;
                            if (rbLINao.Checked)
                            {
                                processoConjunto++;
                            }
                            if (rbLPNao.Checked)
                            {
                                processoConjunto++;
                            }
                            Documentos =
                                Singleton<DocumentoBLL>.Instance.GetDocumentacaoRequerida((int)cbxTipoProcesso.Value, idModalidade.ToString(), idSolicitacao.ToString(), processoConjunto, idSolicitacao.ToString(), rbLPNao.Checked, rbLINao.Checked);
                        }
                    }
                }
                MontarRelatorio();
            }
            gdvDocumentos.DataSource = Documentos;
            gdvDocumentos.DataBind();
        }

        protected void cbpRelacaoDocumentacao_CustomJSProperties(object sender, DevExpress.Web.CustomJSPropertiesEventArgs e)
        {
            e.Properties["cpRowCount"] = gdvDocumentos.VisibleRowCount;
        }

        void MontarRelatorio()
        {
            if (cbxSolicitacao.Value != null)
            {
                if (!cbxSolicitacao.Value.Equals(3))
                {
                    CarregarComboModalidade();
                }
            }
            CarregarComboTipoProcesso();

            RelacaoDocumentosProcesso relatorio = new RelacaoDocumentosProcesso();
            DevExpress.XtraReports.Parameters.ParameterCollection param =
                new DevExpress.XtraReports.Parameters.ParameterCollection();
            Documentos = Documentos.Where(x => x.Id != 484).ToList();
            param.Add(GetParametroRelatorio(RelacaoDocumentosProcesso.DOCUMENTOS, Documentos));

            param.Add(GetParametroRelatorio(RelacaoDocumentosProcesso.SOLICITACAO,
                cbxSolicitacao.Items.FindByValue(cbxSolicitacao.Value).Text));

            if (cbxModalidade.Value != null)
            {
                param.Add(GetParametroRelatorio(RelacaoDocumentosProcesso.MODALIDADE,
                    cbxModalidade.Items.FindByValue(cbxModalidade.Value).Text));
            }
            else
            {
                param.Add(GetParametroRelatorio(RelacaoDocumentosProcesso.MODALIDADE, "Não informado"));
            }

            param.Add(GetParametroRelatorio(RelacaoDocumentosProcesso.TIPO_PROCESSO,
                cbxTipoProcesso.Items.FindByValue(cbxTipoProcesso.Value).Text));

            param.Add(GetParametroRelatorio(RelacaoDocumentosProcesso.ID_TIPO_PROCESSO,
                int.Parse(cbxTipoProcesso.Value.ToString())));

            param.Add(GetParametroRelatorio(RelacaoDocumentosProcesso.EQUIVALE_LI,
                rbLINao.Checked));
            param.Add(GetParametroRelatorio(RelacaoDocumentosProcesso.EQUIVALE_LP,
                rbLPNao.Checked));

            relatorio.Parameters.AddRange(param.ToArray<DevExpress.XtraReports.Parameters.Parameter>());

            Session.Remove(ViewArquivoPDF.RELATORIO);
            Session[ViewArquivoPDF.RELATORIO] = relatorio;
        }

        DevExpress.XtraReports.Parameters.Parameter GetParametroRelatorio(string nome, object valor)
        {
            return new DevExpress.XtraReports.Parameters.Parameter
            {
                Name = nome,
                Value = valor
            };
        }

        protected void gdvDocumentos_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("Obrigatorio"))
            {
                DocumentoCDL doc = (DocumentoCDL)gdvDocumentos.GetRow(e.ListSourceRowIndex);
                SwFiscDocTipoProcessoCDL docTipoProcesso = Singleton<SwFiscDocTipoProcessoBLL>.Instance.GetFiscTipoDocumentoTipoProcesso(doc.Id, int.Parse(cbxTipoProcesso.Value.ToString()), false, false);
                if (docTipoProcesso == null)
                {
                    if (rbLINao.Checked)
                    {
                        docTipoProcesso = Singleton<SwFiscDocTipoProcessoBLL>.Instance.GetFiscTipoDocumentoTipoProcesso(doc.Id, 161, false, false);
                    }
                    if (docTipoProcesso != null)
                    {
                        e.Value = docTipoProcesso.Obrigatorio == 'S' ? "Sim" : "Não";
                    }
                    else if (rbLPNao.Checked)
                    {
                        docTipoProcesso = Singleton<SwFiscDocTipoProcessoBLL>.Instance.GetFiscTipoDocumentoTipoProcesso(doc.Id, 229, false, false);
                    }
                    if (docTipoProcesso != null)
                    {
                        e.Value = docTipoProcesso.Obrigatorio == 'S' ? "Sim" : "Não";
                    }
                }
                else
                {
                    e.Value = docTipoProcesso.Obrigatorio == 'S' ? "Sim" : "Não";
                }
            }
        }

        protected void cbxSolicitacao_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

    }
}