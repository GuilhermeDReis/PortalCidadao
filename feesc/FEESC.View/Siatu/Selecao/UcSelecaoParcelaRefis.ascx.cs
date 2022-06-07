using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;

namespace FEESC.View.Siatu.Selecao
{
    public partial class UcSelecaoParcelaRefis : System.Web.UI.UserControl
    {

        #region Configurações

        private const string NOME_VIEW_STATE_SELECIONADO = "SELECIONADO_PARCELA";

        private const string NOME_VIEW_STATE_SELECIONADOS = "SELECIONADOS_PARCELAS";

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

        public delegate void OnIndexChange();

        private OnIndexChange _delegateIndexChange;

        public OnIndexChange DelegateIndexChange
        {
            get { return _delegateIndexChange; }
            set { _delegateIndexChange = value; }
        }

        #endregion

        #region Propriedades de entrada

        private IList<ViParcelaAbertaRefisCDL> _listaEntrada;

        public IList<ViParcelaAbertaRefisCDL> ListaEntrada
        {
            get
            {
                if (_listaEntrada == null)
                    _listaEntrada = new List<ViParcelaAbertaRefisCDL>();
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
            Processamento();
        }

        protected void gvSelecao_SelectionChanged(object sender, EventArgs e)
        {
            //preenchimento da seleção
            VerificaSelicMes();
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

            //execução dos delegates
            if (_delegateIndexChange != null)
            {
                _delegateIndexChange.Invoke();
            }
        }

        #endregion

        #region Processamento

        public void GridSelectAll()
        {
            gvSelecao.Selection.SelectAll();
        }

        public void GridUnSelectAll()
        {
            gvSelecao.Selection.UnselectAll();
        }

        public void Processamento()
        {
            if (_listaEntrada != null)
            {
                gvSelecao.DataSource = _listaEntrada;
                gvSelecao.DataBind();
            }
        }

        #endregion


        protected void gvSelecao_PageIndexChanged(object sender, EventArgs e)
        {
            Processamento();
        }

        protected void gvSelecao_HtmlRowCreated(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (e.VisibleIndex >= 0)
            {
                if (gvSelecao.GetRowValues(e.VisibleIndex, "SelicMes") != null)
                    if (double.Parse(gvSelecao.GetRowValues(e.VisibleIndex, "SelicMes").ToString()) == 0)
                        e.Row.Enabled = false;
            }
        }

        public void VerificaSelicMes()
        {
            double selic = 0.0;
            foreach (double x in gvSelecao.GetSelectedFieldValues("SelicMes"))
            {
                selic = x;
            }

            if (selic == 0)
                gvSelecao.Selection.UnselectAll();

        }
    }
}