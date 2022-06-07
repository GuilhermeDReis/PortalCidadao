using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL;

namespace FEESC.View.Visa.Selecao
{
    public partial class UcSelecaoAtos : System.Web.UI.UserControl
    {
        #region Configurações

        private const string NOME_VIEW_STATE_SELECIONADO = "vs_AtoSelecionado";

        private const string NOME_VIEW_STATE_SELECIONADOS = "vs_atosselecinados";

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

        public string Titulo { get; set; }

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

        public void SelecionarItens(List<int> itens)
        {
            foreach (var item in itens)
            {
                gvSelecao.Selection.SelectRowByKey(item);
            }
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

        public List<AtoCDL> SelecionadosObject
        {
            get
            {
                List<AtoCDL> lista = new List<AtoCDL>();

                for (int i = 0; i < ListaEntrada.Count; i++)
                {
                    if (gvSelecao.Selection.IsRowSelected(i))
                        lista.Add(ListaEntrada[i]);
                }

                return lista;
            }
        }

        #endregion

        #region Página (PageLoad, OnClick, etc)

        protected void Page_Load(object sender, EventArgs e)
        {
            gvSelecao.Columns[0].Visible = !_somenteLeitura;
            gvSelecao.SettingsBehavior.AllowSelectSingleRowOnly = !_multiSelecao;

            gvSelecao_SelectionChanged(gvSelecao, e);

            if (!string.IsNullOrEmpty(Titulo))
            {
                gvSelecao.SettingsText.Title = Titulo;
                gvSelecao.Settings.ShowTitlePanel = true;
            }
        }

        protected void gvSelecao_SelectionChanged(object sender, EventArgs e)
        {
            //preenchimento da seleção
            Selecionados.Clear();
            Selecionado = 0;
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

        protected void gvSelecao_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "DescricaoValor")
            {
                double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
                int idAto = (int)e.GetListSourceFieldValue("Id");
                AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(idAto);
                //e.Value = ato.Descricao + " (" + String.Format("R$ {0:C}", Math.Round(u * ato.Valor, 2).ToString()) + ")";
                e.Value = String.Format("{0:C}", Math.Round(u * ato.Valor, 2));
            }
            else if (e.Column.FieldName == "DescricaoAto")
            {
                int idAto = (int)e.GetListSourceFieldValue("Id");
                AtoCDL ato = Singleton<AtoBLL>.Instance.SelectByKey(idAto);

                string strAto = ato.Descricao;
                if (ato.Exclusivo)
                {
                    strAto += " (Exclusivo)";
                }

                e.Value = strAto;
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

        public void LimparSelecao()
        {
            gvSelecao.Selection.UnselectAll();
            if (MultiSelecao)
                Selecionados.Clear();
            else
                Selecionado = 0;
        }

        #endregion
    }
}