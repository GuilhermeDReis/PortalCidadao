using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using DevExpress.Web;

namespace FEESC.View.Siatu.Selecao
{
    public partial class UcSelecaoLancamentoTaxaDiversas : System.Web.UI.UserControl
    {
        #region Configurações


        private const string NOME_VIEW_STATE_SELECIONADO = "SELECIONADO_LANCAMENTO";

        private const string NOME_VIEW_STATE_SELECIONADOS = "SELECIONADO_LANCAMENTOS";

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

        private string _titulo;

        public string Titulo
        {
            get
            {
                if (_titulo == null)
                    _titulo = "Lançamentos:";
                return _titulo;
            }
            set
            {
                _titulo = value;
            }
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

        private IList<ViLancamentoTaxaCDL> _listaEntrada;

        public IList<ViLancamentoTaxaCDL> ListaEntrada
        {
            get
            {
                if (_listaEntrada == null)
                    _listaEntrada = new List<ViLancamentoTaxaCDL>();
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
            //gvSelecao.Columns[0].Visible = !_somenteLeitura;
            gvSelecaoLancamento.SettingsBehavior.AllowSelectSingleRowOnly = !_multiSelecao;
            if (_titulo != null)
                lbTitulo.Text = _titulo;
            else
                lbTitulo.Text = "Lançamentos:";
        }       

        #endregion

        #region Processamento

        public void GridUnSelectAll()
        {
            gvSelecaoLancamento.Selection.UnselectAll();
        }

        public void Processamento()
        {
            if (_listaEntrada != null)
            {
                gvSelecaoLancamento.DataSource = _listaEntrada;
                gvSelecaoLancamento.DataBind();
            }
        }

        public void GridSelectAll()
        {
            gvSelecaoLancamento.Selection.SelectAll();
        }

        public void GridUnselectAll()
        {
            gvSelecaoLancamento.Selection.UnselectAll();
        }

        #endregion

        protected void gvSelecaoLancamento_PageIndexChanged(object sender, EventArgs e)
        {
            Processamento();
        }

        protected void gvSelecaoLancamento_SelectionChanged(object sender, EventArgs e)
        {
            Selecionados.Clear();
            List<object> listaSelecionados = gvSelecaoLancamento.GetSelectedFieldValues("Id");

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

            //execução dos delegates
            if (_delegateIndexChange != null)
            {
                _delegateIndexChange.Invoke();
            }
        }
    }
}