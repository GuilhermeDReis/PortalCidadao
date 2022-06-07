using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.View.Cartografia.Selecao.Historico
{
    public partial class UcSelecaoOcorrenciaAvaliacaoInter : System.Web.UI.UserControl
    {

        #region Configurações

        private const string NOME_VIEW_STATE_SELECIONADO = "ocorrencia";

        private const string NOME_VIEW_STATE_SELECIONADOS = "ocorrencias";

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

        public delegate void onPageIndexChange();
        private onPageIndexChange _delMudaPagina;
        public onPageIndexChange DelMudaPagina
        {
            get { return _delMudaPagina; }
            set { _delMudaPagina = value; }
        }

        public delegate String RegistraPessoa();
        private RegistraPessoa _delRegistraPessoa;
        public RegistraPessoa DelRegistraPessoa
        {
            get { return _delRegistraPessoa; }
            set { _delRegistraPessoa = value; }
        }

        public delegate CaConsultaInterferenciasCDL RegistraConsultaInter();
        private RegistraConsultaInter _delRegistraConsultaInter;
        public RegistraConsultaInter DelRegistraConsultaInter
        {
            get { return _delRegistraConsultaInter; }
            set { _delRegistraConsultaInter = value; }
        }

        public delegate ConsultaCDL RegistraConsulta();
        private RegistraConsulta _delRegistraConsulta;
        public RegistraConsulta DelRegistraConsulta
        {
            get { return _delRegistraConsulta; }
            set { _delRegistraConsulta = value; }
        }


        public delegate void OnIndexChange();
        private OnIndexChange _delegateIndexChange;
        public OnIndexChange DelegateIndexChange
        {
            get { return _delegateIndexChange; }
            set { _delegateIndexChange = value; }
        }

        public delegate void onBtClick();
        private onBtClick _delCliqueBotao;
        public onBtClick DelCliqueBotao
        {
            get { return _delCliqueBotao; }
            set { _delCliqueBotao = value; }
        }

        #endregion

        #region Propriedades de entrada

        private IList<CaOcorrenciaAnaliseCDL> _listaEntrada;

        public IList<CaOcorrenciaAnaliseCDL> ListaEntrada
        {
            get
            {
                if (_listaEntrada == null)
                    _listaEntrada = new List<CaOcorrenciaAnaliseCDL>();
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
                ViewState[NOME_VIEW_STATE_SELECIONADO + this.ID] = value;
            }
            get
            {
                if (ViewState[NOME_VIEW_STATE_SELECIONADO + this.ID] == null)
                    ViewState[NOME_VIEW_STATE_SELECIONADO + this.ID] = 0;
                return (int)ViewState[NOME_VIEW_STATE_SELECIONADO + this.ID];
            }
        }

        public IList<int> Selecionados
        {
            set
            {
                ViewState[NOME_VIEW_STATE_SELECIONADOS + this.ID] = value;
            }
            get
            {
                if (ViewState[NOME_VIEW_STATE_SELECIONADOS + this.ID] == null)
                    ViewState[NOME_VIEW_STATE_SELECIONADOS + this.ID] = new List<int>();
                return (IList<int>)ViewState[NOME_VIEW_STATE_SELECIONADOS + this.ID];
            }
        }

        #endregion

        #region Página (PageLoad, OnClick, etc)

        protected void Page_Load(object sender, EventArgs e)
        {
            gvSelecao.Columns[0].Visible = !_somenteLeitura;
            memoOcorrencia.Visible = !_somenteLeitura;
            lbOco.Visible = !_somenteLeitura;
            btRegistraOcorrencia.Visible = !_somenteLeitura;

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
            else
            {
                gvSelecao.DataSource = new List<CaOcorrenciaAnaliseCDL>();
                gvSelecao.DataBind();
            }

        }

        public void LimpaCampoMensagem()
        {
            memoOcorrencia.Text = string.Empty;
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

        protected void btRegistraOcorrencia_Click(object sender, EventArgs e)
        {
            if (_delRegistraConsultaInter != null)
            {
                String nome = string.Empty;
                CaConsultaInterferenciasCDL inter = _delRegistraConsultaInter.Invoke();
                if (_delRegistraPessoa != null)
                    nome = _delRegistraPessoa.Invoke();
                Singleton<CaOcorrenciaAnaliseBLL>.Instance.insereOcorrencia(memoOcorrencia.Text, inter, nome);
            }
            else
            {
                if (_delRegistraConsulta != null)
                {
                    String nome = string.Empty;
                    ConsultaCDL c = _delRegistraConsulta.Invoke();
                    if (_delRegistraPessoa != null)
                        nome = _delRegistraPessoa.Invoke();
                    Singleton<CaOcorrenciaAnaliseBLL>.Instance.insereOcorrencia(memoOcorrencia.Text, c, nome);
                }
            }
            if (_delCliqueBotao != null)
                _delCliqueBotao.Invoke();

            memoOcorrencia.Text = string.Empty;
        }

        protected void gvSelecao_PageIndexChanged(object sender, EventArgs e)
        {
            if (_delMudaPagina != null)
            {
                _delMudaPagina.Invoke();
            }
        }
    }
}