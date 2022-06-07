using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.Drawing;

namespace FEESC.View.Visa.Selecao
{
    public partial class UcSelecaoAlvaraSanitario : System.Web.UI.UserControl
    {

        #region Configurações

        private const string NOME_VIEW_STATE_SELECIONADO = "vs_selecao_alvara_sanitario";

        private const string NOME_VIEW_STATE_SELECIONADOS = "vs_selecao_alvaras_sanitarios";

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

        private IList<AlvaraSanitarioCDL> _listaEntrada;

        public IList<AlvaraSanitarioCDL> ListaEntrada
        {
            get
            {
                if (_listaEntrada == null)
                    _listaEntrada = new List<AlvaraSanitarioCDL>();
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

        public void LimparSelecao()
        {
            gvSelecao.Selection.UnselectAll();
            if (MultiSelecao)
                Selecionados.Clear();
            else
                Selecionado = 0;
        }

        #endregion

        protected void gvSelecao_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            switch (e.Column.FieldName)
            {
                case "Tipo":
                    {
                        TipoProcessoCDL tipoProcesso = (TipoProcessoCDL)e.GetListSourceFieldValue("TipoProcesso");
                        e.Value = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(tipoProcesso.Nome.ToLower());
                        break;
                    }
                case "NumeroProcesso":
                    {
                        ProcessoCDL processo = (ProcessoCDL)e.GetListSourceFieldValue("Processo");
                        if (processo != null)
                            e.Value = processo.Numero + "/" + processo.Exercicio;
                        break;
                    }
                case "Situacao":
                    {
                        string msg = null;

                        ProcessoCDL processo = (ProcessoCDL)e.GetListSourceFieldValue("Processo");
                        if (processo == null)
                            break;
                        var situacao = Singleton<VsDocProcessoBLL>.Instance.SituacaoDocumento(processo.Id, out msg);

                        var row = gvSelecao.GetRow(e.ListSourceRowIndex);
                        if (row is AlvaraSanitarioCDL)
                        {
                            AlvaraSanitarioCDL alvara = row as AlvaraSanitarioCDL;
                            if (alvara.AlvaraVencido())
                            {
                                msg = "Vencido";
                                e.Column.CellStyle.ForeColor = Color.Red;
                            }
                            else if (alvara.AlvaraBaixado())
                            {
                                msg = "Baixado";
                                e.Column.CellStyle.ForeColor = Color.Brown;
                            }
                            else if (alvara.AlvaraEmAndamento())
                            {
                                if (alvara.TipoProcesso.Id == 125)
                                {
                                    msg = "Processo incompleto. Atualize";
                                    e.Column.CellStyle.ForeColor = Color.Red;
                                }
                                else if (!situacao)
                                {
                                    e.Column.CellStyle.ForeColor = Color.Red;
                                }
                                else
                                {
                                    msg = "Em Andamento";
                                    e.Column.CellStyle.ForeColor = Color.DarkBlue;
                                }
                            }
                            else if (alvara.AlvaraEmitido())
                            {
                                msg = "Emitido";
                                e.Column.CellStyle.ForeColor = Color.Green;
                            }
                            else if (!situacao)
                            {
                                e.Column.CellStyle.ForeColor = Color.Red;
                            }
                        }

                        e.Value = msg;
                        break;
                    }
            }
        }
    }
}