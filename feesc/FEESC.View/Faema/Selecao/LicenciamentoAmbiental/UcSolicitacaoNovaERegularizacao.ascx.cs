using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Faema.ProcessoLicenciamento;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia;

namespace FEESC.View.Faema.Selecao.LicenciamentoAmbiental
{
    public partial class UcNovaSolicitacao : System.Web.UI.UserControl
    {

        #region Configurações

        private const string NOME_VIEW_STATE_SELECIONADO = "selGabarito";

        private const string NOME_VIEW_STATE_SELECIONADOS = "selsGabarito";        

        private bool _somenteLeitura;

        public bool SomenteLeitura
        {
            get { return _somenteLeitura; }
            set { _somenteLeitura = value; }
        }

        #endregion

        #region Delegates

        public delegate void OnIndexChange();

        private OnIndexChange _delegateIndexChange;

        public OnIndexChange DelegateIndexChange
        {
            get { return _delegateIndexChange; }
            set { _delegateIndexChange = value; }
        }

        #endregion

        #region Propriedades de entrada

        private IList<FmEmpreendimentoLicencaCDL> _listaEntrada;
        public IList<FmEmpreendimentoLicencaCDL> ListaEntrada
        {
            get
            {
                if (_listaEntrada == null)
                    _listaEntrada = new List<FmEmpreendimentoLicencaCDL>();
                return _listaEntrada;
            }
            set { _listaEntrada = value; }
        }

        #endregion

        #region Propriedades de saída

        public int Selecionado
        {
            set
            {
                ViewState[NOME_VIEW_STATE_SELECIONADO] = value;
            }
            get
            {
                if (ViewState[NOME_VIEW_STATE_SELECIONADO] == null)
                    ViewState[NOME_VIEW_STATE_SELECIONADO] = 0;
                return (int)ViewState[NOME_VIEW_STATE_SELECIONADO];
            }
        }

        public IList<int> Selecionados
        {
            set
            {
                ViewState[NOME_VIEW_STATE_SELECIONADOS] = value;
            }
            get
            {
                if (ViewState[NOME_VIEW_STATE_SELECIONADOS] == null)
                    ViewState[NOME_VIEW_STATE_SELECIONADOS] = new List<int>();
                return (IList<int>)ViewState[NOME_VIEW_STATE_SELECIONADOS];
            }
        }

        #endregion

        public FmEmpreendimentoLicencaCDL SessionSolicitacao
        {
            get { return Session["OBJ_SOLICITACAO"] == null ? null : (FmEmpreendimentoLicencaCDL)Session["OBJ_SOLICITACAO"]; }
            set { Session["OBJ_SOLICITACAO"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            rbtlTipoSolicitacao.Enabled = !_somenteLeitura;            

            rbtlTipoSolicitacao.TextField = "Descricao";
            rbtlTipoSolicitacao.ValueField = "Id";
            rbtlTipoSolicitacao.DataSource = ListaEntrada;
            rbtlTipoSolicitacao.DataBind();
        }

        protected void rbtlTipoSolicitacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = (int)rbtlTipoSolicitacao.SelectedItem.Value;
            Selecionado = id;

            FmEmpreendimentoLicencaCDL licenca = Singleton<FmEmpreendimentoLicencaBLL>.Instance.SelectByKey(id);
            
            if (licenca.TipoConsulta.Id == CartografiaConstantes.ConsultaConstruir ) //Para consulta construir.
            {
                linkSolicitacao.Text = "Realizar consulta de construção";
            }
            else if (licenca.TipoConsulta.Id == CartografiaConstantes.ConsultaEstabelecer) //Para consulta estabelecer.
            {
                linkSolicitacao.Text = "Realizar consulta de estabelecimento";
            }

            if (DelegateIndexChange != null) {
                DelegateIndexChange.Invoke();
            }
        }

        protected void linkSolicitacao_Click(object sender, EventArgs e)
        {
            if (rbtlTipoSolicitacao.ValueField == "0") //Consulta construir.
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Consultas", "window.open('http://www.blumenau.sc.gov.br:8787/cartografiaweb/Consultas/ConstruirProvisorio/Construir.aspx');", true);
            }
            else //Consulta estabelecer.
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Consultas", "window.open('http://www.blumenau.sc.gov.br:8787/cartografiaweb/ConsultaEstabelecer.aspx');", true);
            }
        }
    }
}