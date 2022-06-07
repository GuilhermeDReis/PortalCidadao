using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Cartografia.Consultas;

namespace FEESC.View.Cartografia.Selecao.Interferencia
{
    public partial class UcSelecaoInterferenciaConsulta : System.Web.UI.UserControl
    {

        #region Configurações

        private const string VS_INTER_SELECIONADO = "vsInterSelecionado";

        private const string VS_INTER_SELECIONADOS = "vsInterSelecionados";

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

        private IList<CaConsultaInterferenciasCDL> _listaEntrada;

        public IList<CaConsultaInterferenciasCDL> ListaEntrada
        {
            get
            {
                if (_listaEntrada == null)
                    _listaEntrada = new List<CaConsultaInterferenciasCDL>();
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
                ViewState[VS_INTER_SELECIONADO] = value;
            }
            get
            {
                if (ViewState[VS_INTER_SELECIONADO] == null)
                    ViewState[VS_INTER_SELECIONADO] = 0;
                return (int)ViewState[VS_INTER_SELECIONADO];
            }
        }

        public IList<int> Selecionados
        {
            set
            {
                ViewState[VS_INTER_SELECIONADOS] = value;
            }
            get
            {
                if (ViewState[VS_INTER_SELECIONADOS] == null)
                    ViewState[VS_INTER_SELECIONADOS] = new List<int>();
                return (IList<int>)ViewState[VS_INTER_SELECIONADOS];
            }
        }

        #endregion

        #region Página (PageLoad, OnClick, etc)

        protected void Page_Load(object sender, EventArgs e)
        {
            gvSelecao.Columns[0].Visible = !_somenteLeitura;
            gvSelecao.SettingsBehavior.AllowSelectSingleRowOnly = !_multiSelecao;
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
            }

            //execução dos delegates
            if (_delegateIndexChange != null)
            {
                _delegateIndexChange.Invoke();
            }
        }

        #endregion

        #region Processamento

        public void Processamento()
        {
            if (_listaEntrada != null)
            {
                gvSelecao.DataSource = _listaEntrada;
                gvSelecao.DataBind();
            }
        }

        #endregion
    }
}