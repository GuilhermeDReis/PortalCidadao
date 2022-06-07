using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using System.Text;
using System.Configuration;
using System.Data;
using FEESC.Framework.BLL;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Model.BLL.ITBI;
using System.Drawing;

namespace FEESC.Web.App.Pages.ITBI
{
    public partial class ProcessosITBI : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Singleton<PessoaLogada>.Instance.UsuarioLogadoOficioImoveis())
                Response.Redirect("~/Pages/UsuarioNaoAutorizado.aspx");
            
            if (IsPostBack)
                pesquisaLicencas();
        }

        private void pesquisaLicencas()
        {
            if ((dataInicio.Value != null & dataFim.Value == null)
                || (dataInicio.Value == null & dataFim.Value != null))
            {
                lblErro.ForeColor = Color.Red;
                lblErro.Text = "Erro preencher as datas Inicio e Final.";
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(
                    @"select  
                     V.ID_ITBI,                   
                     V.NUMERO_CADASTRO, 
                     V.ADQUIRENTE,
                     V.DATA_INCLUSAO,
                     V.SITAUCAO_ITBI,                     
                     V.SITUACAO_LANCAMENTO,
                     V.VALOR_ITBI,
                     V.SALDO_LANCAMENTO,
                     V.QTDADE_PARCELA,
                     V.ATUALIZACAO,
                     V.ID_SITUACAO_ITBI,
                     V.id_lancamento_situacao,
                     V.ID_LANCAMENTO_SITUACAO_MOTIVO,
                     V.ID_PESSOA_OFICIO_IMV,
                     V.DATA_HORA_ATUALIZ_PROP, 
                     V.USUARIO_CART_ATUALIZ_PROP,   
                     V.ID_ITBI_LOG_PROP_IMV,
                     V.END_ADQUIRENTE_PRINC,
                     V.ADQUIRENTE_PRINC,
                     V.HABILITA_POR_INCLUSAO       
                     FROM SIATUBLU.VI_ITBI_OFICIO_IMOVEL V 
                     WHERE V.id_lancamento_situacao = 2 and V.ID_LANCAMENTO_SITUACAO_MOTIVO = 2 
                     AND V.DATA_INCLUSAO > '01/01/2013' ");
                sb.AppendLine(" AND V.ID_PESSOA_OFICIO_IMV = " + Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);  //754520
                if (txtItbi.Text.Length > 0)
                    sb.AppendLine(" AND V.ID_ITBI = " + txtItbi.Text.Trim().ToString());
                if (dataInicio.Value != null & dataFim.Value != null)
                    sb.AppendLine(" AND V.DATA_INCLUSAO BETWEEN '" + dataInicio.Text + "' AND '" + dataFim.Text + "'");
                sb.AppendLine(" order by V.ID_ITBI desc");

                ds.ConnectionString = ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString;
                ds.SelectCommand = sb.ToString();
                gridResultado.DataSource = (DataView)ds.Select(DataSourceSelectArguments.Empty);
                gridResultado.DataBind();
                upresultado.Focus();
                lblErro.Text = "";
            }
        }

        protected void gridResultado_BeforeColumnSortingGrouping(object sender, DevExpress.Web.ASPxGridViewBeforeColumnGroupingSortingEventArgs e)
        {
            pesquisaLicencas();
        }

        protected void gridResultado_PageIndexChanged(object sender, EventArgs e)
        {
            pesquisaLicencas();
        }

      
        protected void gridResultado_RowCommand(object sender, DevExpress.Web.ASPxGridViewRowCommandEventArgs e)
        {
            try
            {
                if (e.CommandArgs.CommandName == "UpadteImvProp")
                    if (Singleton<ITBIAdquirenteBLL>.Instance.AtualizaProprietarioImvSIATU(e.KeyValue.ToString(), Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id.ToString(), "123"))
                    {
                        pesquisaLicencas();
                        lblErro.ForeColor = Color.White;
                        lblErro.Text = "Atualização efetuda com sucesso.";
                    }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null)
                    msg = msg + " Erro:" + ex.InnerException;
                lblErro.ForeColor = Color.Red;
                lblErro.Text = "Erro:" + msg;
            }
        }
        
        protected void gridResultado_HtmlRowCreated(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (e.VisibleIndex >= 0)
            {
                if (gridResultado.GetRowValues(e.VisibleIndex, "HABILITA_POR_INCLUSAO").ToString().Equals("N"))
                    e.Row.Enabled = false;
                else e.Row.Enabled = true;
            }
        }
                        
      
        protected void btnAtualizar_Click(object sender, EventArgs e)
        {
            string mtr = "";
            if (cbMatricula.Checked && txtMtr.Text.Trim().Length == 0)
            {
                lblErro.ForeColor = Color.Red;
                lblErro.Text = "Aviso:" + "Informe a Matrícula do Imóvel";
            }
            else
            {
                if (!cbMatricula.Checked)
                    mtr = "";
                else
                    mtr = txtMtr.Text.Trim();
                try
                {
                    string idItbi = gridResultado.GetSelectedFieldValues("ID_ITBI")[0].ToString();
                    if (Singleton<ITBIAdquirenteBLL>.Instance.AtualizaProprietarioImvSIATU(idItbi,
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id.ToString(),
                       mtr))
                    {
                        pesquisaLicencas();
                        cbMatricula.Checked = false;
                        txtMtr.Text = "";
                        lblErro.ForeColor = Color.White;
                        lblErro.Text = "Atualização efetuda com sucesso.";
                    }
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                    if (ex.InnerException != null)
                        msg = msg + " Erro:" + ex.InnerException;                   
                    lblErro.ForeColor = Color.Red;
                    lblErro.Text = "Erro:" + msg;
                }
            }
        }
        protected void btPesquisar_Click(object sender, EventArgs e)
        {
            pesquisaLicencas();
        }

                                 

    }
}
