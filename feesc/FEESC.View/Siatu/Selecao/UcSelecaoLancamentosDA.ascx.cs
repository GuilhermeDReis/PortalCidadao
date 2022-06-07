using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using DevExpress.Web;
using FEESC.Framework;
using NHibernate;
using FEESC.Framework.DynamicFactory.Mensagens;
using System.Collections;
using FEESC.Model;
using System.Data;
using FEESC.Model.BLL;

namespace FEESC.View.Siatu.Selecao
{
    public partial class UcSelecaoLancamentosDA : System.Web.UI.UserControl
    {

        #region Configurações

        private const string NOME_VIEW_STATE_TRIBUTO = "SELECIONADO_TRIBUTO";

        private const string NOME_VIEW_STATE_SELECIONADOS_AJUIZADO = "SELECIONADOS_AJUIZADOS";

        private const string NOME_VIEW_STATE_SELECIONADO_AJUIZADO = "SELECIONADOS_AJUIZADO";

        private const string NOME_VIEW_STATE_SELECIONADO = "SELECIONADO_LANCAMENTO";

        private const string NOME_VIEW_STATE_SELECIONADOS = "SELECIONADOS_LANCAMENTOS";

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

        private IList<ViLancamentoDaAbertoPessoaCDL> _listaEntrada;

        public IList<ViLancamentoDaAbertoPessoaCDL> ListaEntrada
        {
            get
            {
                if (_listaEntrada == null)
                    _listaEntrada = new List<ViLancamentoDaAbertoPessoaCDL>();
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

        public int SelecionadoAjuizado
        {
            set
            {
                ViewState[NOME_VIEW_STATE_SELECIONADO_AJUIZADO] = value;
            }
            get
            {
                if (ViewState[NOME_VIEW_STATE_SELECIONADO_AJUIZADO] == null)
                    ViewState[NOME_VIEW_STATE_SELECIONADO_AJUIZADO] = 0;
                return (int)ViewState[NOME_VIEW_STATE_SELECIONADO_AJUIZADO];
            }
        }

        public int Tributo
        {
            set
            {
                ViewState[NOME_VIEW_STATE_TRIBUTO] = value;
            }
            get
            {
                if (ViewState[NOME_VIEW_STATE_TRIBUTO] == null)
                    ViewState[NOME_VIEW_STATE_TRIBUTO] = 0;
                return (int)ViewState[NOME_VIEW_STATE_TRIBUTO];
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

        public IList<int> SelecionadosAjuizados
        {
            set
            {
                ViewState[NOME_VIEW_STATE_SELECIONADOS_AJUIZADO] = value;
            }
            get
            {
                if (ViewState[NOME_VIEW_STATE_SELECIONADOS_AJUIZADO] == null)
                    ViewState[NOME_VIEW_STATE_SELECIONADOS_AJUIZADO] = new List<int>();
                return (IList<int>)ViewState[NOME_VIEW_STATE_SELECIONADOS_AJUIZADO];
            }
        }

        #endregion

        #region Página (PageLoad, OnClick, etc)

        protected void Page_Load(object sender, EventArgs e)
        {
            //GetLancamentosComHonorarios();
            gvSelecao.Columns[0].Visible = !_somenteLeitura;
            gvSelecao.SettingsBehavior.AllowSelectSingleRowOnly = !_multiSelecao;
            Processamento(Tributo);
        }

        /* protected void gvSelecao_SelectionChanged(object sender, EventArgs e)
         {
             GetItensSelecionados();
         }*/

        public void GetItensSelecionados()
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
                else
                    listaSelecionados = null;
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

        public void Processamento()
        {
            if (_listaEntrada != null)
            {
                gvSelecao.DataSource = _listaEntrada;
                gvSelecao.DataBind();
            }
        }

        public void Processamento(int idTributo)
        {
            Tributo = idTributo;
            if (_listaEntrada != null)
            {
                gvSelecao.Columns[4].Visible = ((idTributo == 19) || (idTributo == 16) || (idTributo == 173));//correção
                gvSelecao.Columns[5].Visible = false;// ((idTributo == 19) || (idTributo == 16));//juros fiscais
                gvSelecao.Columns[8].Visible = ((idTributo == 19) || (idTributo == 16) || (idTributo == 173));//multa infração
                gvSelecao.Columns[10].Visible = ((idTributo != 19) && (idTributo != 16) && (idTributo != 173));//desconto
                gvSelecao.Columns[11].Visible = ((idTributo != 19) && (idTributo != 16) && (idTributo != 173));//total
                gvSelecao.Columns[12].Visible = ((idTributo == 19) || (idTributo == 16) || (idTributo == 173));//valor Pago
                gvSelecao.DataSource = _listaEntrada;
                gvSelecao.DataBind();
            }
        }

        public void GridUnSelectAll()
        {
            gvSelecao.Selection.UnselectAll();
            // GetLancamentoComHonorario();
        }

        public void GridSelectAll()
        {
            gvSelecao.Selection.SelectAll();
            // GetLancamentoComHonorario();
        }

        #endregion

        protected void gvSelecao_PageIndexChanged(object sender, EventArgs e)
        {
            Processamento(Tributo);
        }

        protected void gvSelecao_HtmlRowCreated(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (e.VisibleIndex >= 0)
            {
                e.Row.Cells[1].Enabled = false;
                e.Row.Cells[0].Enabled = true;
                if (gvSelecao.GetRowValues(e.VisibleIndex, "IdLancamentoSituacaoMotivo") != null)
                {
                    ASPxCheckBox chbx = gvSelecao.FindRowCellTemplateControl(e.VisibleIndex, (GridViewDataColumn)gvSelecao.Columns["H"], "cbxAjuizado") as ASPxCheckBox;
                    if (int.Parse(gvSelecao.GetRowValues(e.VisibleIndex, "IdLancamentoSituacaoMotivo").ToString()) != 3)
                    {
                        //e.Row.Enabled = false;
                        // e.Row.Cells[1].Visible = false;
                        chbx.Checked = false;
                        //chbx.Visible = false;
                        //e.Row.Cells[1].Enabled = false;
                    }
                    else
                    {
                        chbx.Checked = true;
                        //alterado conforme email do Cesar dia 19/04/2013
                        /* 
                         * código anterior
                         * 
                          if (JaParcelado(int.Parse(gvSelecao.GetRowValues(e.VisibleIndex, "Id").ToString())))
                            e.Row.Cells[1].Enabled = true;
                        else
                            e.Row.Cells[1].Enabled = false;
                         */
                        e.Row.Cells[1].Enabled = true;
                    }
                }
                //GetLancamentosComHonorarios();
            }
        }



        public void VerificaMarcados()
        {
            ASPxCheckBox cb = null;

            for (int rowIndex = 0; rowIndex < gvSelecao.VisibleRowCount; rowIndex++)
            {
                GridViewDataColumn column = (GridViewDataColumn)gvSelecao.Columns["H"];

                cb = (ASPxCheckBox)gvSelecao.FindRowCellTemplateControl(rowIndex, column, "cbxAjuizado");
                if (cb != null)
                {
                    if (cb.Checked == true)
                    {
                        if (!SelecionadosAjuizados.Contains(int.Parse(gvSelecao.GetRowValues(rowIndex, "Id").ToString())))
                            SelecionadosAjuizados.Add(int.Parse(gvSelecao.GetRowValues(rowIndex, "Id").ToString()));
                    }
                    else
                        if (SelecionadosAjuizados.Count > 0)
                            if (gvSelecao.GetRowValues(rowIndex, "Id") != null)
                                SelecionadosAjuizados.Remove(int.Parse(gvSelecao.GetRowValues(rowIndex, "Id").ToString()));
                }
            }
        }


        public bool JaParcelado(int idLancamento)
        {
            return Singleton<ViParcRefisAbertoPessoaBLL>.Instance.VerificaLancamentoJaParcelado(idLancamento); ;
        }

        public IList<int> GetLancamentosComHonorarios()
        {
            if (_listaEntrada.Count > 0)
            {
                foreach (var item in _listaEntrada)
                {
                    if (item.IdLancamentoSituacaoMotivo == 3)
                        SelecionadosAjuizados.Add(item.Id);
                }
            }
            else
                SelecionadosAjuizados.Clear();


            /*SelecionadosAjuizados.Clear();

            int start = gvSelecao.VisibleStartIndex;
            int fim = gvSelecao.VisibleRowCount;
            for (int i = start; i < fim; i++)
            {
                GridViewDataColumn gv = (GridViewDataColumn)gvSelecao.Columns["H"];
                ASPxCheckBox chbx = (ASPxCheckBox)gvSelecao.FindRowCellTemplateControl(i, gv, "cbxAjuizado");
                if (chbx != null)
                {
                    if (chbx.Checked)
                    {
                        //  if (int.Parse(gvSelecao.GetRowValues(i, "IdLancamentoSituacaoMotivo").ToString()) == 3)
                        //  {
                        SelecionadosAjuizados.Add(int.Parse(gvSelecao.GetRowValues(i, "Id").ToString()));
                        //  }
                    }
                }
            }*/

            /* for (int i = 0; i < gvSelecao.VisibleRowCount; i++)
             {
                 if (gvSelecao.Selection.IsRowSelected(i))
                 {
                     ASPxCheckBox chbx = gvSelecao.FindRowCellTemplateControl(i, (GridViewDataColumn)gvSelecao.Columns["H"], "cbxAjuizado") as ASPxCheckBox;

                     if (chbx != null)
                     {
                         if (chbx.Checked)
                         {
                             //  if (int.Parse(gvSelecao.GetRowValues(i, "IdLancamentoSituacaoMotivo").ToString()) == 3)
                             //  {
                             SelecionadosAjuizados.Add(int.Parse(gvSelecao.GetRowValues(i, "Id").ToString()));
                             //  }
                         }
                     }
                 }

             }*/
            return SelecionadosAjuizados;
        }

        public IList<int> GetListaAjuizadosAtualizado()
        {
            return SelecionadosAjuizados;
        }

        public void LimpaListaLancamentosAjuizados()
        {
            SelecionadosAjuizados.Clear();
        }
    }
}