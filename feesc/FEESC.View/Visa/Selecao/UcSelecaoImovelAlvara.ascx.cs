using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using DevExpress.Web;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;

namespace FEESC.View.Visa.Selecao
{
    public partial class UcSelecaoImovelAlvara : System.Web.UI.UserControl
    {

        #region Configurações

        private const string NOME_VIEW_STATE_SELECIONADO = "uc_selecao_imovel_alvara";

        private const string NOME_VIEW_STATE_SELECIONADOS = "uc_selecao_imoveis_alvara";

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
        public delegate int OnDetailImovel();

        private OnIndexChange _delegateIndexChange;
        public OnIndexChange DelegateIndexChange
        {
            get { return _delegateIndexChange; }
            set { _delegateIndexChange = value; }
        }

        private OnDetailImovel _delegateDetailImovel;
        public OnDetailImovel DelegateDetailImovel
        {
            get { return _delegateDetailImovel; }
            set { _delegateDetailImovel = value; }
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

        public List<int> UnidadeImovelSelecionado
        {
            get
            {
                if (Selecionado == 0)
                    return null;

                int index = -1;
                for (int i = 0; i < ListaEntrada.Count; i++)
                {
                    if (gvSelecao.Selection.IsRowSelected(i))
                    {
                        index = i;
                        break;
                    }
                }

                if (index == -1)
                    return null;

                ASPxGridView gridView = gvSelecao.FindDetailRowTemplateControl(index, "gvUnidadeMovel") as ASPxGridView;

                var dataSource = gridView.DataSource as List<ViImovelUnidadeCDL>;
                
                if (dataSource != null && dataSource.Count > 0)
                {
                    var selecionados = new List<int>();
                    for (int i = 0; i < dataSource.Count; i++)
                    {
                        if (gridView.Selection.IsRowSelected(i))
                        {
                            selecionados.Add(dataSource[i].Id);
                        }
                    }
                    return selecionados.Count > 0 ? selecionados : null;
                }

                return null;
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

                if (ListaEntrada.Count > 0)
                {
                    gvSelecao.DetailRows.ExpandRow(0);
                    gvSelecao.Selection.SelectRow(0);
                }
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

        public void SelecionarImovel(int idImovel)
        {
            var imovel = _listaEntrada.FirstOrDefault(item => item.Id == idImovel);
            if (imovel != null)
            {
                int index = _listaEntrada.IndexOf(imovel);

                gvSelecao.Selection.SelectRow(index);
                gvSelecao.DetailRows.CollapseAllRows();
                gvSelecao.DetailRows.ExpandRow(index);
            }
        }

        #endregion

        protected void ASPxGridView1_BeforePerformDataSelect(object sender, EventArgs e)
        {
            try
            {
                var id = Convert.ToInt32((sender as ASPxGridView).GetMasterRowKeyValue());
                (sender as ASPxGridView).DataSource = Singleton<ViImovelUnidadeBLL>.Instance.SelectByImovel(id);
            }
            catch { }
        }

        protected void gvUnidadeMovel_DataBound(object sender, EventArgs e)
        {
            if (_delegateDetailImovel != null)
            {
                var idUnidadeImovel = _delegateDetailImovel();
                var datasource = (sender as ASPxGridView).DataSource as IList<ViImovelUnidadeCDL>;
                if (datasource != null && idUnidadeImovel > 0)
                {
                    var unidade = datasource.FirstOrDefault(item => item.Id == idUnidadeImovel);
                    if (unidade != null)
                    {
                        (sender as ASPxGridView).Selection.SelectRow(datasource.IndexOf(unidade));
                    }
                }
            }
        }
    }
}