using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Integracao;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;

namespace FEESC.View.Cartografia.Integração
{
    public partial class UcOpcaoIntegracaoSecretariasConstruir : System.Web.UI.UserControl
    {

        #region Configurações

        public enum itensConfiguracao { 
            atividadeNaoSeEnquadra = 0,
            atividadeNaoDefinida = 1
        }

        #endregion

        #region Delegates

        public delegate void OnChecked();
        private OnChecked _delegateChecked;

        public OnChecked DelegateChecked
        {
            get { return _delegateChecked; }
            set { _delegateChecked = value; }
        }        

        #endregion

        #region Propriedades de entrada

        private bool _atividadeNaoSeEnquadra;
        public bool AtividadeNaoSeEnquadra
        {
            get { return _atividadeNaoSeEnquadra; }
            set { _atividadeNaoSeEnquadra = value; }
        }

        private bool _atividadeNaoDefinida;
        public bool AtividadeNaoDefinida
        {
            get { return _atividadeNaoDefinida; }
            set { _atividadeNaoDefinida = value; }
        }                

        #endregion

        #region Propriedades de saída

        public IList<itensConfiguracao> saidaListaOpcaoIntegracao
        {
            get
            {
                if (ViewState["listaOpcaoIntegracaoSelecionada"] == null)
                    ViewState["listaOpcaoIntegracaoSelecionada"] = new List<itensConfiguracao>();
                return (IList<itensConfiguracao>)ViewState["listaOpcaoIntegracaoSelecionada"];
            }
            set { ViewState["listaOpcaoIntegracaoSelecionada"] = value; }
        }

        #endregion

        #region Página (PageLoad, OnClick, etc)        

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void chklistIntegracao_SelectedIndexChanged(object sender, EventArgs e)
        {
            saidaListaOpcaoIntegracao.Clear();
            foreach (ListItem item in chklistIntegracao.Items) {
                if (item.Selected) {
                    saidaListaOpcaoIntegracao.Add((itensConfiguracao)int.Parse(item.Value));
                }
            }

            if (_delegateChecked != null)
                _delegateChecked.Invoke();
        }

        #endregion

        #region Processamento

        public void Processamento()
        {
            chklistIntegracao.Items.Clear();
            if(_atividadeNaoSeEnquadra){
                ListItem itemNaoSeEnquadra = new ListItem("As atividades acima não se enquadram", "0");
                chklistIntegracao.Items.Add(itemNaoSeEnquadra);
            }
            if (_atividadeNaoDefinida) {
                ListItem itemNaoDefinida = new ListItem("Atividade ainda não foi definida", "1");
                chklistIntegracao.Items.Add(itemNaoDefinida);
            }                                            
        }
        #endregion

        #region RecuperaDados

        public void carregaDados() {
            if (chklistIntegracao.Items != null) {
                if (chklistIntegracao.Items.Count > 0) {
                    foreach (ListItem i in chklistIntegracao.Items) {
                        foreach (itensConfiguracao c in saidaListaOpcaoIntegracao)
                        { 
                            if (i.Value == ((int)c).ToString())
                                i.Selected = _atividadeNaoSeEnquadra;                            
                        }                                                                            
                    }
                }
            }
        }
        #endregion

        public bool dadosPreenchidos() {
            return saidaListaOpcaoIntegracao.Count > 0;
        }
    }
}