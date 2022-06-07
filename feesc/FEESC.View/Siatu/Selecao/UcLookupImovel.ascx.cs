using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Siatu;
using System.Text;

namespace FEESC.View.Siatu.Selecao
{
    public partial class UcLookupImovel : System.Web.UI.UserControl
    {

        #region Configurações

        private const string NOME_VIEW_STATE_SELECIONADO = "selImovel";

        private const string NOME_VIEW_STATE_SELECIONADOS = "selImoveis";

        private const string CAMPO_DESCRICAO = "InscricaoCadastral";

        private bool _multiSelecao;

        public bool MultiSelecao
        {
            get { return _multiSelecao; }
            set { _multiSelecao = value; }
        }

        private bool _somenteLeitura;

        public bool SomenteLeitura
        {
            get { return _somenteLeitura; }
            set { _somenteLeitura = value; }
        }

        #endregion

        #region Delegates

        public delegate void OnNeedData();

        private OnNeedData _delegateNeedData;

        public OnNeedData DelegateNeedData
        {
            get { return _delegateNeedData; }
            set { _delegateNeedData = value; }
        }

        #endregion

        #region Propriedades de entrada

        private IList<ViImovelCDL> _listaEntrada;

        public IList<ViImovelCDL> ListaEntrada
        {
            get
            {
                if (_listaEntrada == null)
                    _listaEntrada = new List<ViImovelCDL>();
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

        #region Recupera valores

        private void carregaDados()
        {
            if (gvSelecao.VisibleRowCount > 0)
            {
                if (Selecionados.Count > 0)
                {
                    gvSelecao.Selection.BeginSelection();
                    foreach (int id in Selecionados)
                        gvSelecao.Selection.SelectRowByKey(id);
                    gvSelecao.Selection.EndSelection();
                    gvSelecao.DataBind();
                    atualizaLabelApresentacao();
                }
            }
        }

        #endregion

        #region Página (PageLoad, OnClick, etc)

        protected void Page_Load(object sender, EventArgs e)
        {
            gvSelecao.Columns[0].Visible = !_somenteLeitura;
            gvSelecao.SettingsBehavior.AllowSelectSingleRowOnly = !_multiSelecao;
            //execução dos delegates
            if (_delegateNeedData != null)
            {
                _delegateNeedData.Invoke();
                if (_listaEntrada != null)
                {
                    gvSelecao.DataSource = _listaEntrada;
                    gvSelecao.DataBind();
                }
            }
            else
            {
                gvSelecao.DataSource = _listaEntrada;
                gvSelecao.DataBind();
            }

            if (!IsPostBack)
                carregaDados();

        }

        protected void gvSelecao_SelectionChanged(object sender, EventArgs e)
        {
            //preenchimento da seleção
            Selecionados.Clear();
            List<object> listaSelecionados = gvSelecao.GetSelectedFieldValues("Id");

            if (_multiSelecao)
            {
                if (listaSelecionados.Count > 0)
                {
                    foreach (var item in listaSelecionados)
                    {
                        Selecionados.Add(int.Parse(item.ToString()));
                    }
                }
            }
            else
            {
                if (listaSelecionados.Count > 0)
                {
                    Selecionado = int.Parse(listaSelecionados[0].ToString());
                }
                else
                    Selecionado = 0;
            }
        }

        #endregion

        #region Comandos

        protected void btSelecionar_Click(object sender, EventArgs e)
        {
            popup.ShowOnPageLoad = false;
            IList<object> campos = gvSelecao.GetSelectedFieldValues(CAMPO_DESCRICAO);
            if (campos.Count > 0)
            {
                atualizaLabelApresentacao();
            }
            else
                link.Text = "Selecionar";
        }

        private void atualizaLabelApresentacao()
        {
            IList<object> campos = gvSelecao.GetSelectedFieldValues(CAMPO_DESCRICAO);
            StringBuilder sb = new StringBuilder();
            foreach (object o in campos)
                sb.Append(o.ToString() + ", ");
            if (!string.IsNullOrEmpty(sb.ToString()))
                sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);
            link.Text = sb.ToString();
        }

        protected void link_Click(object sender, EventArgs e)
        {
            popup.ShowOnPageLoad = true;
        }

        protected void btLimpar_Click(object sender, EventArgs e)
        {
            popup.ShowOnPageLoad = false;
            Selecionado = 0;
            Selecionados.Clear();
            link.Text = "Selecionar";
        }
        #endregion
    }
}