using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using System.Text;
using DevExpress.Web;

using System.Runtime.InteropServices;
using System.ComponentModel;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework;
using System.Collections;

namespace FEESC.Web.App.WebUserControls.Fomularios.Generico
{

    public class ComponenteDinamico
    {
        private BaseCampo _campo;
        private Control _componente;

        public Control Componente
        {
            get { return _componente; }
            set { _componente = value; }
        }

        public BaseCampo Campo
        {
            get { return _campo; }
            set { _campo = value; }
        }

        public ComponenteDinamico(BaseCampo pCampo, Control pComponente)
        {
            _campo = pCampo;
            _componente = pComponente;
        }

    }

    public enum EnumTipoFormulario
    {
        Questionario = 0
    }

    public partial class FormFactory : System.Web.UI.UserControl
    {
        /*
            MANDAMENTOS (LEIA):
         
            1- REMOVER AS SESSÕES DO DESTE USER CONTROL QUANDO ELAS NÃO FOREM MAIS UTILIZADAS!
            2- SÓ É PERMITIDO USAR SESSÕES QUANDO ELAS FOREM REFERENCIADAS NAS PROPRIEDADES DE ENTRADA;
            3- TRATAR SOMENTE DA REGRA DE NEGÓCIO ESPECÍFICA NA QUAL SE DESTINA O USER CONTROL;
            4- REALIZAR A PERSISTENCIA DOS DADOS SOMENTE NA BLL;
            5- NUNCA CRIAR PROPRIEDADES QUE REFERENCIAM PÁGINAS E OUTROS WebUserControls;
            6- ESTE WebUserControl DEVE TRATAR SOMENTE OS COMPONENTES DE TELA QUE PERTENCEM A ELE;
            7- OPERAÇÕES QUE AFETAM OUTRO WebUserControl OU A PÁGINA QUE CHAMOU ESTE WebUserControl DEVEM SER TRATADOS NA PÁGINA QUE CONTÉM ESTE WebUserControl;
            8- AS MANUTENÇÕES E NOVAS IMPLEMENTAÇÕES NÃO DEVEM REMOVER O CARATER GENÉRICO DA FUNCIONALIDADE DESTE WebUserControl (DEVE CONTINUAR FAZENDO O QUE SE PROPÔS NA SUA CRIAÇÃO);
            9- ESTE WebUserControl DEVERÁ SE ENCAIXAR FACILMENTE EM QUALQUER TELA QUE NECESSITE DAS SUAS FUNCIONALIDADES (SAÍDAS);
            10-REMOVER AS SESSÕES DO DESTE USER CONTROL QUANDO ELAS NÃO FOREM MAIS UTILIZADAS (SIM, DE NOVO!);        
         */


        #region Propriedades de configuração

        private EnumTipoFormulario _configTipoFormulario;
        public EnumTipoFormulario ConfigTipoFormulario
        {
            get { return _configTipoFormulario; }
            set { _configTipoFormulario = value; }
        }

        private bool _configCarregaValoresEntrada;
        public bool ConfigCarregaValoresEntrada
        {
            get { return _configCarregaValoresEntrada; }
            set { _configCarregaValoresEntrada = value; }
        }

        #endregion

        #region Propriedades privadas

        private int interOrndenacao = 0;
        private IList<ComponenteDinamico> _interListaComponentes;

        #endregion

        //Dados de fora do domínio do UserControl. Deve ser usado para passar parâmetros para o UserControl
        #region Propriedades de entrada

        private IList<BaseCampo> _eCampos;
        public IList<BaseCampo> eCampos
        {
            get { return _eCampos; }
            set { _eCampos = value; }
        }

        private IList<BaseCampoValorPadrao> _eValoresEntradaCampo;
        public IList<BaseCampoValorPadrao> eValoresEntradaCampo
        {
            get { return _eValoresEntradaCampo; }
            set { _eValoresEntradaCampo = value; }
        }


        #endregion

        //Resultods obtidos pelo processamento do UserControl
        #region Propriedades de saída


        Dictionary<String, String> _sFormulario;

        /// <summary>
        /// Padrão: Dictionary(Id do objeto que originou a questão, id da resposta da questão)
        /// </summary>
        public Dictionary<String, String> sFormulario
        {
            get { return _sFormulario; }
            set { _sFormulario = value; }
        }

        #endregion

        //Funções públicas fornecidas pelo UserControl
        #region Métodos públicos

        public bool CamposValidos(out string pMsgRetorno)
        {
            bool valido = true;
            StringBuilder sb = new StringBuilder("As seguintes informações devem ser preenchidas: ");

            _sFormulario = new Dictionary<string, string>();

            foreach (var c in _interListaComponentes)
            {
                if (c.Componente is ASPxTextBox)
                {
                    ASPxTextBox txt = (ASPxTextBox)c.Componente;
                    if (c.Campo.Obrigatorio)
                        if (string.IsNullOrEmpty(txt.Text))
                        {
                            valido = false;
                            sb.AppendLine(c.Campo.Descricao + " \n");
                            continue;
                        }

                    decimal valor;

                    if (c.Campo.Obrigatorio)
                    {
                        if (decimal.TryParse(txt.Text, out valor))
                        {
                            if (valor == 0)
                            {
                                valido = false;
                                sb.AppendLine(c.Campo.Descricao + " \n ");
                                continue;
                            }
                        }
                    }

                    _sFormulario.Add(c.Campo.IdRegistroOrigem.ToString(), txt.Text);
                    continue;
                }

                if (c.Componente is RadioButtonList)
                {
                    RadioButtonList chklist = (RadioButtonList)c.Componente;
                    if (c.Campo.Obrigatorio)
                    {
                        if (chklist.SelectedItem == null)
                        {
                            valido = false;
                            sb.AppendLine(c.Campo.Descricao + " \n ");
                            continue;
                        }
                    }
                    if (chklist.SelectedItem == null)
                        _sFormulario.Add(chklist.ID, "0");
                    else
                        _sFormulario.Add(c.Campo.IdRegistroOrigem.ToString(), chklist.SelectedItem.Value.ToString());

                    continue;
                }

                if (c.Componente is CheckBoxList)
                {
                    CheckBoxList chklist = (CheckBoxList)c.Componente;
                    if (c.Campo.Obrigatorio)
                    {
                        if (chklist.SelectedItem == null)
                        {
                            valido = false;
                            sb.AppendLine(c.Campo.Descricao + " \n ");
                            continue;
                        }
                    }
                    if (chklist.SelectedItem == null)
                        _sFormulario.Add(chklist.ID, "0");
                    else
                    {
                        StringBuilder sbItens = new StringBuilder();
                        foreach (ListItem i in chklist.Items)
                        {
                            if (i.Selected)
                            {
                                sbItens.Append(i.Value);
                                sbItens.Append(",");
                            }
                        }
                        if (sbItens.Length > 0)
                            sbItens.Remove(sbItens.ToString().LastIndexOf(','), 1);

                        _sFormulario.Add(c.Campo.IdRegistroOrigem.ToString(), sbItens.ToString());
                    }

                    continue;
                }
            }
            pMsgRetorno = sb.ToString();
            return valido;
        }



        #endregion

        //Funções usadas somente dentro do UserControl
        #region Métodos privados

        #region Camada 1 - Validação dos campos

        private bool ValidaCamposFormulario()
        {
            if (eCampos != null)
            {
                if (eCampos.Count > 0)
                {
                    foreach (var campo in eCampos)
                    {
                        if (campo.TipoDado == null)
                        {
                            FEESC.Framework.DynamicFactory.Mensagens.DevExpressMessage.ShowMessage( MSG_CAMPO_SEM_TIPO);
                            return false;
                        }
                        if (string.IsNullOrEmpty(campo.Descricao))
                        {
                            FEESC.Framework.DynamicFactory.Mensagens.DevExpressMessage.ShowMessage( MSG_CAMPO_SEM_DESCRICAO);
                            return false;
                        }
                        if (campo.IdRegistroOrigem <= 0)
                        {
                            FEESC.Framework.DynamicFactory.Mensagens.DevExpressMessage.ShowMessage( MSG_CAMPO_SEM_ID_ORIGEM);
                            return false;
                        }
                    }
                }
                else
                {
                    //FEESC.Framework.DynamicFactory.Mensagens.DevExpressMessage.ShowMessage( MSG_SEM_CAMPO_CONFIGURADO);
                    return false;
                }
            }
            else
            {
                FEESC.Framework.DynamicFactory.Mensagens.DevExpressMessage.ShowMessage( MSG_SEM_CAMPO_CONFIGURADO);
                return false;
            }
            return true;
        }

        #endregion

        #region Camada 2 - Geração dos componentes

        #region Criação de componentes

        private string GeraIdComponenteDinamico(string pId, string pPrefixoId)
        {
            StringBuilder sbId = new StringBuilder();
            if (!string.IsNullOrEmpty(pPrefixoId))
                sbId.Append(pPrefixoId + "_");
            sbId.Append("id=" + pId.ToString());
            return sbId.ToString();
        }

        private Label CriaLabel(string pId, string pPrefixoId, string pValor)
        {

            Label lb = new Label();
            lb.ID = GeraIdComponenteDinamico(pId, pPrefixoId);
            lb.Text = pValor;
            return lb;
        }

        private ASPxTextBox CriaTextBox(string pId, string pPrefixoId, string pValor, string pMascara)
        {
            ASPxTextBox txt = new ASPxTextBox();
            txt.ID = GeraIdComponenteDinamico(pId, pPrefixoId);
            txt.Width = 150;

            if (!string.IsNullOrEmpty(pMascara))
            {
                txt.MaskSettings.Mask = pMascara;
            }
            return txt;
        }

        private RadioButtonList CriaRadioButonList(string pId, string pPrefixoId, IList<Object> pDataSource, string pDsNome, string pDsValor)
        {
            RadioButtonList rbList = new RadioButtonList();
            rbList.ID = GeraIdComponenteDinamico(pId, pPrefixoId);
            rbList.EnableViewState = true;
            rbList.DataTextField = pDsNome;
            rbList.DataValueField = pDsValor;
            rbList.DataSource = pDataSource;
            rbList.DataBind();
            return rbList;
        }

        private RadioButtonList CriaRadioButonList(string pId, string pPrefixoId, System.Web.UI.WebControls.ListItem[] pListaItens)
        {
            RadioButtonList rbList = new RadioButtonList();
            rbList.EnableViewState = true;
            rbList.RepeatDirection = RepeatDirection.Horizontal;
            rbList.ID = GeraIdComponenteDinamico(pId, pPrefixoId);
            rbList.Items.AddRange(pListaItens);
            rbList.DataBind();
            return rbList;
        }

        private CheckBoxList CriaCheckBoxList(string pId, string pPrefixoId, System.Web.UI.WebControls.ListItem[] pListaItens)
        {
            CheckBoxList rbList = new CheckBoxList();
            rbList.EnableViewState = true;
            rbList.RepeatDirection = RepeatDirection.Horizontal;
            rbList.ID = GeraIdComponenteDinamico(pId, pPrefixoId);
            rbList.Items.AddRange(pListaItens);
            rbList.DataBind();
            return rbList;
        }

        #endregion

        #region Montagem da estrutura do formulário

        private void AdicionaComponente(Control pComponente, BaseCampo pCampo)
        {
            if (_interListaComponentes == null)
                _interListaComponentes = new List<ComponenteDinamico>();

            _interListaComponentes.Add(new ComponenteDinamico(pCampo, pComponente));
            interOrndenacao++;
        }

        private void CriaComponenteRespostaConformeTipo(BaseCampo pCampo)
        {
            switch (pCampo.TipoDado.TipoCampo.Descricao)
            {
                case CaTipoDadosCDL.TIPO_STRING:
                    ASPxTextBox txt = CriaTextBox(pCampo.IdRegistroOrigem.ToString(), "txt_" + pCampo.ClasseOrigem, string.Empty, pCampo.TipoDado.Mascara);
                    AdicionaComponente(txt, pCampo);
                    break;

                case CaTipoDadosCDL.TIPO_DECIMAL:
                    ASPxTextBox txtDecimal = CriaTextBox(pCampo.IdRegistroOrigem.ToString(), "txt_" + pCampo.ClasseOrigem, string.Empty, pCampo.TipoDado.Mascara);
                    AdicionaComponente(txtDecimal, pCampo);
                    break;

                case CaTipoDadosCDL.TIPO_INTEIRO:
                    ASPxTextBox txtInt = CriaTextBox(pCampo.IdRegistroOrigem.ToString(), "txt_" + pCampo.ClasseOrigem, string.Empty, pCampo.TipoDado.Mascara);
                    AdicionaComponente(txtInt, pCampo);
                    break;
                case CaTipoDadosCDL.TIPO_BOOLEANO:
                    RadioButtonList rbList = null;

                    System.Web.UI.WebControls.ListItem[] itens = new ListItem[2];
                    itens[0] = new ListItem("Sim", "1");
                    itens[1] = new ListItem("Não", "0");

                    rbList = CriaRadioButonList(pCampo.IdRegistroOrigem.ToString(), "txt_" + pCampo.ClasseOrigem, itens);
                    AdicionaComponente(rbList, pCampo);
                    break;

                case CaTipoDadosCDL.TIPO_ITENS:
                    ListControl rbListItens = null;

                    if (pCampo.TipoDado.Valor is IList)
                    {
                        System.Web.UI.WebControls.ListItem[] itensResposta = new ListItem[((IList)pCampo.TipoDado.Valor).Count];
                        int i = 0;
                        foreach (var v in (IList)pCampo.TipoDado.Valor)
                        {
                            string descricao = v.GetType().GetProperty(pCampo.TipoDado.DetalheValor[0]).GetValue(v, null).ToString();
                            string valor = v.GetType().GetProperty(pCampo.TipoDado.DetalheValor[1]).GetValue(v, null).ToString();

                            itensResposta[i] = new ListItem(descricao, valor);
                            i++;
                        }

                        if (pCampo.MultiSelecao)
                            rbListItens = CriaCheckBoxList(pCampo.IdRegistroOrigem.ToString(), "txt_" + pCampo.ClasseOrigem, itensResposta);
                        else
                            rbListItens = CriaRadioButonList(pCampo.IdRegistroOrigem.ToString(), "txt_" + pCampo.ClasseOrigem, itensResposta);
                        AdicionaComponente(rbListItens, pCampo);
                    }
                    break;
            }
        }

        private void MontaFormulario()
        {
            foreach (var campo in _eCampos)
            {
                Label lb = CriaLabel(campo.IdRegistroOrigem.ToString(), "lb_" + campo.ClasseOrigem.Name, campo.Descricao);
                AdicionaComponente(lb, null);
                if (!string.IsNullOrEmpty(campo.Tooltip))
                    AdicionaTooltip(campo.Tooltip);
                CriaComponenteRespostaConformeTipo(campo);
            }
        }

        private void AdicionaTooltip(string p)
        {
            Label lb = new Label();
            lb.Text = "(" + p + ")";
            lb.Font.Italic = true;
            AdicionaComponente(lb, null);
        }

        #endregion

        #endregion

        #region Camada 3 - Layout

        #region Layout do formulário

        private Control AbreDiv()
        {
            return new LiteralControl("<div>");
        }

        private Control FechaDiv()
        {
            return new LiteralControl("</div>");
        }

        private Control DesenhaLinha()
        {
            return new LiteralControl("<hr>");
        }

        private Control AdicionaLinha()
        {
            return new LiteralControl("<br />");
        }

        private void DesenhaFormularioBasico()
        {
            foreach (var obj in _interListaComponentes)
            {
                if (obj.Componente is Label)
                {
                    phForm.Controls.Add(AbreDiv());
                    phForm.Controls.Add(obj.Componente);
                }
                else
                {
                    phForm.Controls.Add(obj.Componente);
                    phForm.Controls.Add(FechaDiv());
                    phForm.Controls.Add(AdicionaLinha());
                }
            }
        }

        #endregion

        #endregion

        #region Camada 4 - Aplicação dos valores padrões nos campos criados

        /// <summary>
        /// Retorna o indice do campo na lista de componentes criados dinamicamente        
        /// </summary>
        /// <param name="pIdOrigemCampo"></param>
        /// <returns></returns>
        private int RetornaBaseCampoFormulario(int pIdOrigemCampo)
        {
            if (_interListaComponentes != null)
            {
                foreach (var obj in _interListaComponentes)
                {
                    if (obj.Campo != null)
                    {
                        if (obj.Campo.IdRegistroOrigem == pIdOrigemCampo)
                        {
                            return _interListaComponentes.IndexOf(obj);
                        }
                    }
                }
            }
            return -1;
        }

        private void AplicaValoresPadroes()
        {
            if (eValoresEntradaCampo != null)
            {
                foreach (var valor in eValoresEntradaCampo)
                {
                    if (valor.Valor == null)
                        continue;

                    if (valor.Valor.Count == 0)
                        continue;

                    int indexCampo = RetornaBaseCampoFormulario(valor.IdRegistroOrigemCampo);
                    if (indexCampo >= 0)
                    {
                        Type tipo = _interListaComponentes[indexCampo].Componente.GetType();
                        Control componente = _interListaComponentes[indexCampo].Componente;
                        switch (tipo.Name)
                        {
                            case "ASPxTextBox":
                                ASPxTextBox txt = (ASPxTextBox)componente;
                                txt.Text = valor.Valor[0].ToString();
                                break;

                            case "RadioButtonList":
                                RadioButtonList rbList = (RadioButtonList)componente;
                                rbList.SelectedValue = valor.Valor[0].ToString();
                                break;
                        }
                    }
                }
            }
        }

        #endregion

        #endregion

        //Métodos da página (Init, Load, Click, etc...)
        #region Página

        protected void Page_Load(object sender, EventArgs e)
        {
        }


        #endregion

        #region Inicialização

        public void InicializaPropriedadeEntrada()
        {
            AplicaValoresPadroes();
        }

        public void AplicaCamposCalculados()
        {
            AplicaValoresPadroes();
        }


        #endregion

        #region Processamento dos dados

        //Processamento principal do user control
        public void Processamento()
        {
            switch (_configTipoFormulario)
            {
                case EnumTipoFormulario.Questionario:
                    if (ValidaCamposFormulario())
                    {
                        MontaFormulario();
                        DesenhaFormularioBasico();
                    }
                    break;
            }
        }

        #endregion

        #region Geração das saídas (respostas) do UserControl

        public void GeraSaidas()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Persistencia na base de dados
        public void Gravacao(bool gravar)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Mensagens para o usuário

        public void ProcessaMensagem()
        {
            throw new NotImplementedException();
        }

        private const string MSG_SEM_CAMPO_CONFIGURADO = "Não há campos configurados para o formulário!";
        private const string MSG_CAMPO_SEM_TIPO = "Existem campos sem configuração de tipo!";
        private const string MSG_CAMPO_SEM_DESCRICAO = "Existem campos sem Descrição!";
        private const string MSG_CAMPO_SEM_ID_ORIGEM = "Existem campos sem id de origem!";

        #endregion

        #region Preenchimentos dos dados para geração de relatório

        public void PreencheRelatorio()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Métodos para limpar a sessão deste UserControl

        public void LimpaSessao()
        {
        }

        #endregion
    }
}