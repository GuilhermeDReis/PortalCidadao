using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Visa;

namespace FEESC.View.Visa.Selecao
{
    public partial class UcLookupAto : System.Web.UI.UserControl
    {

        #region Configurações

        private const string NOME_VIEW_STATE_SELECIONADO = "vs_AtoSelecionado";

        private const string NOME_VIEW_STATE_SELECIONADOS = "vs_AtosSelecionados";

        private const string CAMPO_DESCRICAO = "Descricao";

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

        private bool _mostrarLink;

        public bool MostrarLink
        {
            get { return _mostrarLink; }
            set { _mostrarLink = value; }
        }

        #endregion

        #region Delegates

        public delegate void OnSelecionar();

        private OnSelecionar _delegateOnSelecionar;

        public OnSelecionar DelegateOnSelecionar
        {
            get { return _delegateOnSelecionar; }
            set { _delegateOnSelecionar = value; }
        }

        #endregion

        #region Propriedades de entrada

        private IList<AtoCDL> _listaEntrada;

        public IList<AtoCDL> ListaEntrada
        {
            get
            {
                if (_listaEntrada == null)
                    _listaEntrada = new List<AtoCDL>();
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

        #region Página (PageLoad, OnClick, etc)

        protected void Page_Load(object sender, EventArgs e)
        {
            gvSelecao.Columns[0].Visible = !_somenteLeitura;
            gvSelecao.SettingsBehavior.AllowSelectSingleRowOnly = !_multiSelecao;
            link.Visible = _mostrarLink;

            if (_listaEntrada != null)
            {
                gvSelecao.DataSource = _listaEntrada;
                gvSelecao.DataBind();
                atualizaTextoLink();
            }
        }

        protected void gvSelecao_SelectionChanged(object sender, EventArgs e)
        {
        }

        private void atualizarSelecionados()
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
            atualizarSelecionados();

            popup.ShowOnPageLoad = false;
            atualizaTextoLink();

            if (_delegateOnSelecionar != null)
                _delegateOnSelecionar.Invoke();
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

        public void MostrarPopup()
        {
            popup.ShowOnPageLoad = true;
        }

        #endregion

        #region Outros

        private void atualizaTextoLink()
        {
            if ((MultiSelecao && Selecionados.Count > 0) || (!MultiSelecao && Selecionado > 0))
            {
                IList<object> campos = gvSelecao.GetSelectedFieldValues(CAMPO_DESCRICAO);
                if (campos.Count > 0)
                    link.Text = campos[0].ToString();
            }
            else
                link.Text = "Selecionar";
        }

        public void atualizarSelecao()
        {
            gvSelecao.Selection.UnselectAll();
            gvSelecao.Selection.BeginSelection();

            if (_multiSelecao)
                foreach (var i in Selecionados)
                    gvSelecao.Selection.SetSelectionByKey(i, true);
            else
                gvSelecao.Selection.SetSelectionByKey(Selecionado, true);

            gvSelecao.Selection.EndSelection();
        }

        #endregion
    }
}