using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System.Collections.Generic;
using FEESC.Framework.CooliteTool.MessageFactory;
using Coolite.Ext.Web;

namespace FEESC.Web.App.Pages.Siatu.ConsultaImovel {
    public partial class ConsultaImovel : System.Web.UI.Page {

        private ViImovelCDL SessionImovel {
            get { return Session["OBJ_IMOVEL"] == null ? null : (ViImovelCDL)Session["OBJ_IMOVEL"]; }
            set { Session["OBJ_IMOVEL"] = value; }
        }
        private ViLoteCDL SessionLote {
            get { return Session["OBJ_LOTE"] == null ? null : (ViLoteCDL)Session["OBJ_LOTE"]; }
            set { Session["OBJ_LOTE"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e) {
            if (!IsPostBack)
            {
                IList<BairroCDL> listaBairro = Singleton<BairroBLL>.Instance.SelectDropDownList();
                BairroCDL bairro = new BairroCDL();
                bairro.Id = -1;
                bairro.Descricao = "";
                listaBairro.Insert(0,bairro);
                DropDownListBairro.DataSource = listaBairro;
                DropDownListBairro.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e) {
            string descBairro = string.Empty;
            string descLogr = string.Empty;

            GridPanelProcessos.Visible = false;
            btnSelecionar.Visible = false;
            
            if (DropDownListBairro.SelectedIndex != 0)
                descBairro = DropDownListBairro.SelectedItem.Text;
            if (DropDownListDescLograd.SelectedItem != null)
                descLogr = DropDownListDescLograd.SelectedItem.Text;
            if ((txtNumeroCadastro.Text == string.Empty) && 
                (txtInscricaoCadastral.Text == string.Empty || txtInscricaoCadastral.Text == "_._.__.____.____.___") && 
                (descBairro == string.Empty) && (descLogr == string.Empty) &&
                (txtNumeroInicial.Text == string.Empty) && (txtNumeroFinal.Text == string.Empty) && 
                (txtCep.Text == string.Empty || txtCep.Text == "_____-___"))
                    CooliteMsg.ShowMessageAviso("Informe ao menos um critério de pesquisa");
            else if ((txtNumeroCadastro.Text == string.Empty) &&
                     (txtInscricaoCadastral.Text == string.Empty || txtInscricaoCadastral.Text == "_._.__.____.____.___") &&
                     (descBairro == string.Empty) && (descLogr == string.Empty) &&
                     (txtCep.Text == string.Empty || txtCep.Text == "_____-___") &&
                     (txtNumeroInicial.Text != string.Empty || txtNumeroFinal.Text != string.Empty))
                    CooliteMsg.ShowMessageAviso("Informe outro critério de pesquisa junto ao número");
            else {
                IList<ViImovelCDL> imoveis = Singleton<ViImovelBLL>.Instance.PesquisaImovel(
                    "", txtNumeroCadastro.Text, txtInscricaoCadastral.Text, descBairro, descLogr, txtNumeroInicial.Text, txtNumeroFinal.Text, txtCep.Text);
                if (imoveis.Count == 0)
                    CooliteMsg.ShowMessageAviso("Nenhum imóvel encontrado com os dados informados");
                else
                {
                    GridPanelProcessos.Visible = true;
                    btnSelecionar.Visible = true; 
                    StoreImoveis.DataSource = imoveis;
                    StoreImoveis.DataBind();       
                }
            }         
        }

        protected void DropDownListBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            IList<ViLogradouroBairroCDL> listaLogr = Singleton<ViLogradouroBairroBLL>.Instance.SelectLogradourosBairro(int.Parse(DropDownListBairro.SelectedValue));
            /*ViLogradouroBairroCDL logr = new ViLogradouroBairroCDL();
            logr.Id = -1;
            logr.DescricaoLogradouro = "";
            listaLogr.Insert(0, logr);*/
            DropDownListDescLograd.DataSource = listaLogr;
            DropDownListDescLograd.DataBind();
        }

        protected void btnSelecionar_Click(object sender, EventArgs e)
        {
            GridPanelProcessos.Visible = false;
            btnSelecionar.Visible = false;

            RowSelectionModel rsm = this.GridPanelProcessos.SelectionModel.Primary as RowSelectionModel;
            if (rsm.SelectedRows.Count == 0)
                CooliteMsg.ShowMessageAviso("Nenhum imóvel selecionado");
            else
            {
                SessionImovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(rsm.SelectedRows[0].RecordID.ToString());
                if (SessionImovel == null)
                    CooliteMsg.ShowMessageErro("Erro ao buscar dados do Imóvel");
                else
                {
                    SessionLote = Singleton<ViLoteBLL>.Instance.SelectByKey(SessionImovel.IdLote);
                    Response.Redirect("DadosImovel.aspx");
                }
            }
        }

    }
}
