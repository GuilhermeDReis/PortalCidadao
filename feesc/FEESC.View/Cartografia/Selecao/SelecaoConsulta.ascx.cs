using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using FEESC.Framework;
using FEESC.Framework.CDL;

namespace FEESC.View.Cartografia.Selecao
{
    public partial class SelecaoConsulta : System.Web.UI.UserControl
    {

        #region Propriedades de configuração

        private bool _atualizaGridMudancaPagina;

        public bool AtualizaGridMudancaPagina
        {
            get { return _atualizaGridMudancaPagina; }
            set { _atualizaGridMudancaPagina = value; }
        }

        public delegate void OnSelectionChanged();

        private OnSelectionChanged _onConsultaSelecionada;

        public OnSelectionChanged OnConsultaSelecionada
        {
            get { return _onConsultaSelecionada; }
            set { _onConsultaSelecionada = value; }
        }

        #endregion

        //Dados de fora do domínio do UserControl. Deve ser usado para passar parâmetros para o UserControl
        #region Propriedades de entrada

        public IList<int> eListaIdConsultas
        {
            get
            {
                if (ViewState["eListaIdConsultas"] == null)
                    ViewState["eListaIdConsultas"] = new List<int>();
                return (IList<int>)ViewState["eListaIdConsultas"];
            }

            set
            {
                ViewState["eListaIdConsultas"] = value;
            }
        }
        private IList<ConsultaCDL> _listaConsultas;

        public IList<ConsultaCDL> ListaConsultas
        {
            get
            {
                if (_listaConsultas == null)
                    _listaConsultas = new List<ConsultaCDL>();
                return _listaConsultas;
            }
            set { _listaConsultas = value; }
        }

        #endregion

        //Resultods obtidos pelo processamento do UserControl
        #region Propriedades de saída

        public int ConsultaSelecionada
        {
            get
            {
                if (ViewState["consultaSelecionada"] == null)
                    ViewState["consultaSelecionada"] = 0;
                return (int)ViewState["consultaSelecionada"];
            }
            set
            {
                ViewState["consultaSelecionada"] = value;
            }
        }

        public int _consultaSelecionada
        {
            set
            {
                ViewState["consultaSelecionada"] = value;
            }
        }

        #endregion

        public string retornaCampoGrid(string nomeCampo)
        {
            IList<object> o = gvConsulta.GetSelectedFieldValues(new string[] { nomeCampo });
            return o[0].ToString();
        }

        //Funções usadas somente dentro do UserControl
        #region Métodos privados

        private IList<ConsultaCDL> retornaConsulta()
        {
            if (eListaIdConsultas.Count > 0)
                return Singleton<ConsultaCDL>.Instance.retornaListaConsultaPorId(eListaIdConsultas);
            else
                return ListaConsultas;
        }

        #endregion

        //Métodos da página (Init, Load, Click, etc...)
        #region Página

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gvConsulta_SelectionChanged(object sender, EventArgs e)
        {
            List<object> ids = gvConsulta.GetSelectedFieldValues("Id");

            _consultaSelecionada = 0;
            if (ids != null)
                if (ids.Count > 0)
                    _consultaSelecionada = int.Parse(ids[0].ToString());

            if (_onConsultaSelecionada != null)
                _onConsultaSelecionada.Invoke();
        }

        protected void gvConsulta_PageIndexChanged(object sender, EventArgs e)
        {
            if (_atualizaGridMudancaPagina)
                Processamento();
        }

        #endregion

        #region Inicialização


        public void LimpaSelecao()
        {
            gvConsulta.Selection.BeginSelection();
            gvConsulta.Selection.UnselectAll();
            gvConsulta.Selection.EndSelection();
            _consultaSelecionada = -1;
        }

        public void InicializaPropriedadeEntrada()
        {
            throw new NotImplementedException();
        }



        #endregion

        #region Processamento dos dados

        //Processamento principal do user control
        public void Processamento()
        {            
            gvConsulta.DataSource = retornaConsulta();
            gvConsulta.DataBind();
        }

        #endregion

    }
}