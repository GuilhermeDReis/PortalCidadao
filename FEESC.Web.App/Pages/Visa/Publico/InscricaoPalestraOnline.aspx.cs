using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Framework;
using System.Drawing;
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.ERP;
using NHibernate.Mapping;
using FEESC.Framework.Web.Report;
using Microsoft.Reporting.WebForms;
using FEESC.Framework.CDL;
using FEESC.Framework.Util;
using FEESC.Framework.BLL;
using FEESC.Framework.CooliteTool.MessageFactory;
using Coolite.Ext.Web;
using FEESC.Model.BLL;
using FEESC.Model.CDL;


namespace FEESC.Web.App.Pages
{
    public partial class InscricaoPalestraOnline : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack != true)
            {
                MultiView1.ActiveViewIndex = 0;
                HabilitaDadosEmpresa(false);
                txtCPFc.Focus();
            }
        }

        public ViPessoaPfPjSiatuCDL CpfCnpjPessoa
        {
            get { return Session["cpfcnpjPessoa"] == null ? null : (ViPessoaPfPjSiatuCDL)Session["cpfcnpjPessoa"]; }
            set { Session["cpfcnpjPessoa"] = value; }
        }

        public PessoaVisaCDL PessoaFisica
        {
            get { return Session["PessoaFisica"] == null ? null : (PessoaVisaCDL)Session["PessoaFisica"]; }
            set { Session["PessoaFisica"] = value; }
        }

        public IList<ViPessoaPfPjSiatuCDL> ListaEmpresa
        {
            get { return Session["ListaEmpresa"] == null ? null : (IList<ViPessoaPfPjSiatuCDL>)Session["ListaEmpresa"]; }
            set { Session["ListaEmpresa"] = value; }
        }

        protected void ValidaCPFPalestra()
        {
                if (FeescUtil.ValidaCPF(txtCPFc.Text.ToString().Trim()))
                {
                    if (Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByCPF(txtCPFc.Text.ToString()) != null)
                    {
                        btnCadPessFisica.Visible = false;
                    }
                    else
                    {
                        string msg = "CPF não está cadastrado. Para cadastrar seu CPF, clique no botão 'Cadastro de Pessoa Física'.";
                        CooliteMsg.ShowMessageAviso(msg);
                        btnCadPessFisica.Visible = true;
                        txtCPFc.Focus();
                    }
                }
                else
                {
                    btnCadPessFisica.Visible = false;
                    txtCPFc.Focus();
                    string msg = "CPF inválido.";
                    CooliteMsg.ShowMessageAviso(msg);
                }
        }

        protected void btnVerificarCPF_Click(object sender, EventArgs e)
        {
            ValidaCPFPalestra();
        }

        protected void btnCadPessFisica_Click(object sender, EventArgs e)
        {
            MultiView1.SetActiveView(ViewCadastroCPF);
            txtCPF.Focus();
            if (ViewCadastroCPF.Page.IsPostBack != true)
            {
                DropDownListDescLograd.AppendDataBoundItems = true;
                txtErroColor(false);
            }
            if (CpfCnpjPessoa != null)
                txtCPF.Text = CpfCnpjPessoa.CpfCnpjPesquisa;
            else
                txtCPF.Text = txtCPFc.Text;
        }

        protected void GvAgenda_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                PalestraAgendaCDL PaleAgenda = (PalestraAgendaCDL)e.Row.DataItem;
                int num = Singleton<PalestraAgendaBLL>.Instance.NumVagasAberto(PaleAgenda);
                e.Row.Cells[4].Text = num.ToString();

                if (num == 0)
                    e.Row.Visible = false;
            }
        }

        protected void btnCadPalestra_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectGridViewChecked())
                {
                    if (Singleton<PessoaVisaBLL>.Instance.VerificaPessoaVisa(Convert.ToInt32(GvCPF.SelectedValue.ToString())) == false & Singleton<PessoaVisaBLL>.Instance.VerificaPessoaVisa(int.Parse(GvAgenda.SelectedValue.ToString())) == false)
                    {
                        string msg = "Para inclusão da Agenda é necessário a seleção da mesma!";
                        CooliteMsg.ShowMessageAviso(msg);
                    }
                    else
                    {
                        Singleton<PalestraColaboradorBLL>.Instance.InserirPaletraColab(int.Parse(GvAgenda.SelectedValue.ToString()), int.Parse(GvCPF.SelectedValue.ToString()));
                        lbComparecer.Text = "COMPARECER NO DIA " + GvAgenda.SelectedRow.Cells[2].Text + " ÀS " + GvAgenda.SelectedRow.Cells[3].Text + 
                            " MUNIDO DE CANETA ESFEROGRÁFICA PRETA OU AZUL, DOCUMENTO DE IDENTIDADE E CPF.";
                        MultiView1.SetActiveView(ViewComprovante);
                    }
                }
            }
            catch (Exception w)
            {
                CooliteMsg.ShowMessageException(w);
            }
        }

        protected bool SelectGridViewChecked()
        {
            if (GvAgenda.SelectedValue != null)
            {
                if (GvCPF.SelectedValue != null)
                {
                    return true;
                }
                else
                {
                    string msg = "Favor selecionar seu CPF!";
                    CooliteMsg.ShowMessageAviso(msg);
                    return false;
                }
            }
            else
            {
                string msg = "Favor selecionar a Agenda!";
                CooliteMsg.ShowMessageAviso(msg);
                return false;
            }
        }

        protected void btnAvancarCPF_Click(object sender, EventArgs e)
        {
            if (GvCPF.SelectedValue != null && txtCPFc.Text.Length == 11)
            {
                if (rblAutonomoFuncionario.SelectedIndex == -1)
                    CooliteMsg.ShowMessageAviso("Selecione se você é Autônomo ou Funcionário.");
                else if (rblAutonomoFuncionario.SelectedValue == "F") {
                    if (GridViewCNPJ.SelectedValue != null && txtCNPJPalestra.Text.Length == 14)
                    {
                        txtCNPJC.Text = txtCNPJPalestra.Text;
                        txtCPFf.Text = txtCPFc.Text;
                        MultiView1.SetActiveView(ViewCadComplementoPessoal);
                    }
                    else
                        CooliteMsg.ShowMessageAviso("Informe um CNPJ válido e selecione sua Empresa para prosseguir.");
                }
                else if (rblAutonomoFuncionario.SelectedValue == "A")
                {
                    txtCNPJC.Text = "";
                    txtCPFf.Text = txtCPFc.Text;
                    MultiView1.SetActiveView(ViewCadComplementoPessoal);
                }
            }
            else
                CooliteMsg.ShowMessageAviso("Informe um CPF válido e selecione uma Pessoa para prosseguir.");
        }

        protected void btnAnte_Click(object sender, EventArgs e)
        {
            MultiView1.SetActiveView(ViewCadComplementoPessoal);
        }

        protected void btnVoltarCadPesFisica_Click(object sender, EventArgs e)
        {
            MultiView1.SetActiveView(ViewCPF);
            txtCPFc.Text = "";
            txtCPFc.Focus();
            GvCPF.SelectedIndex = -1;
            btnCadPessFisica.Visible = false;
        }

        protected void verificaCNPJ(object sender)
        {
            if (FeescUtil.ValidaCNPJ(txtCNPJPalestra.Text.ToString().Trim()))
            {
                if (sender == btnVerificarCNPJ && txtCNPJPalestra.Text.Length == 14)
                {
                    ListaEmpresa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByCPF(txtCNPJPalestra.Text);
                    if (ListaEmpresa == null)
                        CooliteMsg.ShowMessageAviso("CNPJ não está cadastrado.");
                }
            }
            else 
                CooliteMsg.ShowMessageAviso("CNPJ inválido.");
        }

        protected void btnVerificarCNPJ_Click(object sender, EventArgs e)
        {
            verificaCNPJ(sender);
        }

        protected void btnVoltarCNPJ_Click(object sender, EventArgs e)
        {
            txtCNPJPalestra.Text = "";
            txtCNPJPalestra.Enabled = true;
            MultiView1.SetActiveView(ViewCadComplementoPessoal);
        }

        protected void btnAvancarCNPJ_Click(object sender, EventArgs e)
        {
            MultiView1.SetActiveView(ViewAgenda);
        }

        protected void btnVoltaCCP_Click(object sender, EventArgs e)
        {
            MultiView1.SetActiveView(ViewCPF);
            btnCadPessFisica.Visible = false;
        }

        protected bool CamposObrigatoriosCadComplemento()
        {
            try
            {
                    if (txtCPFf.Text.Length.Equals(0))
                        throw new Exception("CPF não informado.");
                    //if (txtCNPJC.Text.Length.Equals(0))
                      //  throw new Exception("CNPJ não informado.");
                    if (DataViewLookup1.SelectedValue.Equals(""))
                        throw new Exception("Profissão não informada");
                    if (ddlPais.SelectedValue.Equals(""))
                        throw new Exception("País não informado.");
                    if (ddlEstado.SelectedValue.Equals(""))
                        throw new Exception("Estado não informado.");
                    if (ddlMunicipio.SelectedValue.Equals(""))
                        throw new Exception("Município não informado.");
                    if (DDLEscolaridade.SelectedValue == "99")
                        throw new Exception("Grau de escolaridade não informado.");
                    if (txtCelula.Text == "")
                        throw new Exception("Telefone não informado.");
                    if (rblTempoAtuacao.SelectedIndex == -1)
                        throw new Exception("Tempo de atuação na área da alimentação não informado.");
                    return true;
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageException(ex);
                return false;
            }
        }

        protected void btnSal_Click(object sender, EventArgs e)
        {
                if (CamposObrigatoriosCadComplemento())
                {
                    try
                    {
                        Singleton<PessoaVisaBLL>.Instance.SalvaCadComplemento(txtCPFf.Text, txtCNPJC.Text, int.Parse(DataViewLookup1.SelectedValue.ToString()),
                                                                                     int.Parse(ddlPais.SelectedValue.ToString()), int.Parse(ddlMunicipio.SelectedValue.ToString()),
                                                                                     int.Parse(ddlEstado.SelectedValue.ToString()), DDLEscolaridade.SelectedIndex, txtCelula.Text, DDLCursoArea.SelectedIndex, int.Parse(rblTempoAtuacao.SelectedValue),
                                                                                     DDLInformaNoticias.SelectedIndex, DDLOutraAtividade.SelectedIndex);
                        MultiView1.SetActiveView(ViewAgenda);
                    }
                    catch (Exception ex)
                    {
                        CooliteMsg.ShowMessageException(ex);
                    }
                }
        }

        protected void btnCan_Click(object sender, EventArgs e)
        {
            DataViewLookup1.Clear();
            DDLEscolaridade.ClearSelection();
            txtCelula.Text = "";
            rblTempoAtuacao.SelectedIndex = -1;
            DDLCursoArea.ClearSelection();
            DDLInformaNoticias.ClearSelection();
            DDLOutraAtividade.ClearSelection();
            lblEr.Text = "";
            AtribuiBlumenauPesquisa();
        }

        protected void DataViewLookupBairro_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        protected bool CamposObrigatorios()
        {
            try
            {
                if (txtCPF.Text.Length.Equals(0))
                    throw new Exception("CPF não informado.");
                if (txtRG.Text.Length.Equals(0))
                    throw new Exception("RG não informado.");
                if (txtNome.Text.Length.Equals(0))
                    throw new Exception("Nome não informado.");
                if (DataViewLookupEstado.SelectedValue.Equals(""))
                    throw new Exception("Estado não informado.");
                if (DataViewLookupMunicipio.SelectedValue.Equals(""))
                    throw new Exception("Município não informado.");
                if ((DataViewLookupMunicipio.SelectedValue.Equals("4345")) & (DataViewLookupBairro.SelectedValue.Equals("")))//BLUMENAU
                    throw new Exception("Bairro não informado.");
                if ((!(DataViewLookupMunicipio.SelectedValue.Equals("4345"))) & (txtDescBairro.Text.Length.Equals(0)))
                    throw new Exception("Descrição do Bairro não informada.");
                if ((DataViewLookupMunicipio.SelectedValue.Equals("4345")) & (DropDownListDescLograd.SelectedIndex.Equals(0)))//BLUMENAU
                    throw new Exception("Logradouro não informado.");
                if ((!(DataViewLookupMunicipio.SelectedValue.Equals("4345"))) & (txtDescLogradouro.Text.Length.Equals(0)))
                    throw new Exception("Descrição do Logradouro não informada.");
                if (txtNumero.Text.Length.Equals(0))
                    throw new Exception("Número da residência não informado.");
                if (txtCep.Text.Length.Equals(0))
                    throw new Exception("CEP não informado.");
                if (txtDataNasc.Text.Length.Equals(0))
                    throw new Exception("Data de nascimento não informada.");
                if (txtNomeMae.Text.Length.Equals(0))
                    throw new Exception("Nome da mãe não informado.");
                return true;
            }
            catch (Exception ex)
            {
                txtErroColor(true);
                lblErro.Text = ex.Message.ToString();
                return false;
            }
        }

        protected void btnSalva_Click(object sender, EventArgs e)
        {
            if (CamposObrigatorios())
            {
                try
                {
                    string Fretorno = null;
                    if (DataViewLookupMunicipio.SelectedValue != "4345")
                    {
                        DropDownListDescLograd.SelectedIndex = -1;
                        DataViewLookupBairro.SelectedValue = "0";
                    }
                    Singleton<ViPessoaFisicaSiatuBLL>.Instance.InseriPessoaSiatuPagina(
                        true,
                        0,
                        txtCPF.Text.ToString().Trim(),
                        txtNome.Text.ToString().Trim().ToUpper(),
                        int.Parse(DropDownListDescLograd.SelectedValue.ToString()),
                        txtDescLogradouro.Text.ToString().Trim().ToUpper(),
                        int.Parse(txtNumero.Text.ToString().Trim()),
                        txtComplemento.Text.ToString().Trim().ToUpper(),
                        int.Parse(DataViewLookupBairro.SelectedValue.ToString().ToUpper()),
                        int.Parse(DataViewLookupEstado.SelectedValue.ToString().ToUpper()),
                        int.Parse(DataViewLookupMunicipio.SelectedValue.ToString().ToUpper()),
                        txtFone.Text.ToString().Trim(),
                        txtEmail.Text.ToString().Trim(),
                        int.Parse(txtCep.Text.ToString().Trim()),
                        Convert.ToDateTime(txtDataNasc.Text.ToString().Trim()),
                        txtRG.Text.ToString().Trim(),
                        txtNomeMae.Text.ToString().Trim().ToUpper(),
                        txtDescBairro.Text.ToString().Trim().ToUpper(),
                        Fretorno);

                    txtErroColor(false);
                    LimaCampos();
                    lblErro.Text = "Pessoa incluída com sucesso.";
                    MultiView1.SetActiveView(ViewCadComplementoPessoal);
                }
                catch (Exception ex)
                {
                    txtErroColor(true);
                    lblErro.Text = ex.Message.ToString();
                }
            }
        }

        private void txtErroColor(bool Erro)
        {
            if (Erro)
                lblErro.ForeColor = System.Drawing.Color.Red;
            else
                lblErro.ForeColor = System.Drawing.Color.CornflowerBlue;
        }

        protected void btnCancela_Click(object sender, EventArgs e)
        {
            LimaCampos();
        }

        protected void RadioButtonList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RadioButtonList.SelectedValue.ToString().Equals("0"))
            {
                DataViewLookupBairro.Visible = false;
                txtDescBairro.Text = "";
                txtDescBairro.Visible = true;
                lblDescBairro.Text = "Denominação do Bairro:*";
                DropDownListDescLograd.Visible = false;
                lblDescLogradouro.Text = "Denominação do logradouro*:";
                txtDescLogradouro.Text = "";
                txtDescLogradouro.Visible = true;
                DataViewLookupEstado.Clear();
                DataViewLookupEstado.SelectedValue = Convert.ToString(18);//SC                
                DataViewLookupMunicipio.Clear();
            }
            else
            {
                DataViewLookupEstado.Clear();
                DataViewLookupEstado.SelectedValue = Convert.ToString(18);//SC
                DataViewLookupMunicipio.SelectedValue = Convert.ToString(4345);/*BLUMENAU*/
                DataViewLookupBairro.Visible = true;
                txtDescBairro.Visible = false;
                lblDescBairro.Text = "Selecione o Bairro*:";
                DropDownListDescLograd.Visible = true;
                lblDescLogradouro.Text = "Selecione o logradouro*:";
                txtDescLogradouro.Visible = false;
            }
        }

        protected void DataViewLookupEstado_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        protected void DataViewLookupMunicipio_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            ValidaCPF();
        }

        protected void ValidaCPF()
        {
            if (FeescUtil.ValidaCPF(txtCPF.Text.ToString().Trim()))
                try
                {
                    ViPessoaFisicaSiatuCDL Pessoa = Singleton<ViPessoaFisicaSiatuBLL>.Instance.SelectByCPF(txtCPF.Text.ToString().Trim());
                    if (Pessoa != null)
                    {
                        txtErroColor(true);
                        lblErro.Text = string.Concat("CPF já cadastrado em nome de: ", Pessoa.RazaoSocial);
                        txtCPF.Focus();
                    }
                    else
                    {
                        lblErro.Text = "";
                        txtRG.Focus();
                    }
                }
                catch (Exception ex)
                {
                    txtErroColor(true);
                    lblErro.Text = ex.Message.ToString();
                }
            else
            {
                txtErroColor(true);
                lblErro.Text = "CPF inválido";
            }
        }

        protected void txtCPF_TextChanged(object sender, EventArgs e)
        {
            ValidaCPF();
        }

        protected void LimaCampos()
        {
            txtCPF.Text = "";
            txtNome.Text = "";
            RadioButtonList.ClearSelection();
            DropDownListDescLograd.ClearSelection();
            txtDescLogradouro.Text = "";
            txtNumero.Text = "";
            txtComplemento.Text = "";
            DataViewLookupBairro.Clear();
            DataViewLookupEstado.Clear();
            DataViewLookupMunicipio.Clear();
            txtFone.Text = "";
            txtEmail.Text = "";
            txtCep.Text = "";
            txtDataNasc.Text = "";
            txtRG.Text = "";
            txtNomeMae.Text = "";
            txtDescBairro.Text = "";
            lblErro.Text = "";
        }

        protected void rblAutonomoFuncionario_SelectedIndexChanged(object sender, EventArgs e)
        {
            HabilitaDadosEmpresa(rblAutonomoFuncionario.SelectedValue == "F");
        }

        private void HabilitaDadosEmpresa(bool value)
        {
            lbInformeCNPJEmpresa.Enabled = value;
            txtCNPJPalestra.Enabled = value;
            btnVerificarCNPJ.Enabled = value;
            GridViewCNPJ.Enabled = value;
        }

        protected void ViewCadComplementoPessoal_Init(object sender, EventArgs e)
        {
            AtribuiBlumenauPesquisa();
        }

        private void AtribuiBlumenauPesquisa()
        {
            ddlEstado.SelectedValue = Convert.ToString(18);
            ddlMunicipio.SelectedValue = Convert.ToString(4345);
            ddlPais.SelectedValue = Convert.ToString(1);
        }

        protected void ViewAgenda_Activate(object sender, EventArgs e)
        {
            GvAgenda.DataBind();
        }

        protected void btImprimirComprovante_Click(object sender, EventArgs e)
        {
            ReportParameter[] par = new ReportParameter[2];
            par[0] = new ReportParameter("DataPalestra", GvAgenda.SelectedRow.Cells[2].Text);
            par[1] = new ReportParameter("HoraPalestra", GvAgenda.SelectedRow.Cells[3].Text);

            ResponseReport Relatorio = new ResponseReport("~/Reports/ComprovanteInscricaoPalestra.rdlc");
            Relatorio.Render(ResponseReport.ReportFormat.PDF, par);
        }

    }
}