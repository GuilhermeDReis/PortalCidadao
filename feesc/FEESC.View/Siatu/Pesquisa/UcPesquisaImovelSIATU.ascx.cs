using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.DynamicFactory.Mensagens;
using DevExpress.Web;

namespace FEESC.View.Siatu.Pesquisa
{
    public partial class UcPesquisaImovelSIATU : System.Web.UI.UserControl
    {
        public ViImovelCDL SessionImovel
        {
            get { return Session["OBJ_IMOVEL"] == null ? null : (ViImovelCDL)Session["OBJ_IMOVEL"]; }
            set { Session["OBJ_IMOVEL"] = value; }
        }
        public ViLoteCDL SessionLote
        {
            get { return Session["OBJ_LOTE"] == null ? null : (ViLoteCDL)Session["OBJ_LOTE"]; }
            set { Session["OBJ_LOTE"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            CarregarComboBairro();
            if (cbBairro.Value != null)
            {
                CarregarComboLogradouro();
            }

            if (gvProcessos.IsCallback)
            {
                PesquisaImovel();
            }
        }

        private void CarregarComboBairro()
        {
            IList<BairroCDL> listaBairro = Singleton<BairroBLL>.Instance.SelectDropDownList();
            cbBairro.DataSource = listaBairro;
            cbBairro.DataBind();
        }

        private void CarregarComboLogradouro()
        {
            IList<ViLogradouroBairroCDL> listaLogr = Singleton<ViLogradouroBairroBLL>.Instance.SelectLogradourosBairro(int.Parse(cbBairro.Value.ToString()));
            cbLogradouro.DataSource = listaLogr;
            cbLogradouro.DataBind();
        }

        public delegate void MostrarAvisoPopupCallbackHandler(string msg, ASPxWebControl control);
        public event MostrarAvisoPopupCallbackHandler OnMostrarPopupAvisoCallback = null;

        private void PesquisaImovel()
        {
            string descBairro = string.Empty;
            string descLogr = string.Empty;

            gvProcessos.Visible = false;

            if (cbBairro.SelectedIndex > 0)
                descBairro = cbBairro.SelectedItem.Text;
            if (cbLogradouro.SelectedItem != null)
            {
                if (cbLogradouro.SelectedItem.Text != "Selecione")
                    descLogr = cbLogradouro.SelectedItem.Text;
            }
            if (string.IsNullOrEmpty(txtNumeroCadastro.Text.Trim()) &&
                string.IsNullOrEmpty(txtInscricaoCadastral.Text.Trim()) &&
                cbBairro.Value == null && cbLogradouro.Value == null &&
                string.IsNullOrEmpty(txtNumeroInicial.Text.Trim()) &&
                string.IsNullOrEmpty(txtNumeroFinal.Text) && string.IsNullOrEmpty(txtCEP.Text.Trim()))
            {
                if (OnMostrarPopupAvisoCallback != null)
                {
                    OnMostrarPopupAvisoCallback("Informe ao menos um critério de pesquisa", gvProcessos);
                }

            }
            else
            {
                IList<ViImovelCDL> imoveis = Singleton<ViImovelBLL>.Instance.PesquisaImovel(
                    "", txtNumeroCadastro.Text.Trim(), txtInscricaoCadastral.Text.Trim(), cbBairro.Text,
                    cbLogradouro.Text, txtNumeroInicial.Text.Trim(), txtNumeroFinal.Text.Trim(), txtCEP.Text.Trim(),
                    chkSomenteTerreno.Checked);

                if (imoveis.Count == 0)
                {
                    if (OnMostrarPopupAvisoCallback != null)
                    {
                        OnMostrarPopupAvisoCallback("Nenhum imóvel encontrado com os dados informados", gvProcessos);
                    }
                }
                else
                {
                    gvProcessos.Visible = true;
                    gvProcessos.DataSource = imoveis;
                    gvProcessos.DataBind();
                    if (gvProcessos.VisibleRowCount == 1)
                    {
                        gvProcessos.Selection.BeginSelection();
                        gvProcessos.Selection.SelectRow(0);
                        gvProcessos_SelectionChanged(gvProcessos, new EventArgs());
                        gvProcessos.Selection.EndSelection();
                    }
                }
            }
        }

        protected void gvProcessos_PageIndexChanged(object sender, EventArgs e)
        {
            PesquisaImovel();
        }

        protected void gvProcessos_SelectionChanged(object sender, EventArgs e)
        {
            SessionImovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(gvProcessos.GetSelectedFieldValues("Id")[0].ToString());
            if (SessionImovel == null)
            {
                if (OnMostrarPopupAvisoCallback != null)
                {
                    OnMostrarPopupAvisoCallback("Erro ao buscar dados do Imóvel", (ASPxWebControl)sender);
                }
            }
            else
                SessionLote = Singleton<ViLoteBLL>.Instance.SelectByKey(SessionImovel.IdLote);
        }
    }
}