using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;

namespace FEESC.View.Siatu.Selecao
{
    public partial class SelecaoArquivos : System.Web.UI.UserControl
    {

        #region Configurações

        private const string NOME_VIEW_STATE_SELECIONADO = "selecao_arquivo";

        private const string NOME_VIEW_STATE_SELECIONADOS = "selecao_arquivos";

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

        private IList<ArquivoCDL> _listaEntrada;

        public IList<ArquivoCDL> ListaEntrada
        {
            get
            {
                if (_listaEntrada == null)
                    _listaEntrada = new List<ArquivoCDL>();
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
        }

        protected void gvSelecao_SelectionChanged(object sender, EventArgs e)
        {
            //preenchimento da seleção
            List<object> listaSelecionados = gvSelecao.GetSelectedFieldValues("Id");

            if (_multiSelecao)
            {
                Selecionados.Clear();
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
                Selecionado = 0;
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

        protected void gvSelecao_RowCommand(object sender, DevExpress.Web.ASPxGridViewRowCommandEventArgs e)
        {
            if (e.CommandArgs.CommandName == "download")
            {
                ArquivoCDL arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(int.Parse(e.CommandArgs.CommandArgument.ToString()));
                Response.Clear();
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("Content-Disposition", "attachment; filename=\"" + arquivo.Descricao + "\"");
                Response.AddHeader("Content-Length", arquivo.Arquivo.Length.ToString());
                Response.Flush();
                Response.BinaryWrite(arquivo.Arquivo);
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