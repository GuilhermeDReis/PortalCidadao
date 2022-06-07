using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System.Windows.Forms;
using NHibernate;
using NHibernate.Criterion;
using NHibernate.Mapping;
using FEESC.Framework.DAL;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.CooliteTool.MessageFactory;

namespace FEESC.Web.App.Pages
{
    public partial class AlteracaoEndereco : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ICriteria criteria = Singleton<BairroBLL>.Instance.CreateCriteria();
                criteria.AddOrder(Order.Asc("Descricao"));
                IList<BairroCDL> list = criteria.List<BairroCDL>();

                comboBairro.DataSource = list;
                comboBairro.DataBind();

                Singleton<ViPessoaPfPjSiatuBLL>.Instance.CurrentSession.Clear();
                ViPessoaTodasCDL pessoa2 = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(pessoa2.Id);

                lblNomeUsuario.Text = pessoa.Nome;

                EnderecoCDL endereco = Singleton<EnderecoBLL>.Instance.SelectByKey(pessoa.IdEnderecoCorrespondencia);

                lblAtual_Logradouro.Text = endereco.Logradouro != null ? endereco.Logradouro.Descricao : endereco.DescLogradouro; ;
                lblAtual_Numero.Text = endereco.Numero;
                lblAtual_Bairro.Text = endereco.Bairro != null ? endereco.Bairro.Descricao : endereco.DescBairro;
                lblAtual_Complemento.Text = endereco.Complemento;
                lblAtual_Cidade.Text = endereco.Municipio != null ? endereco.Municipio.Descricao : endereco.DescMunicipio;
                lblAtual_Estado.Text = endereco.Estado != null ? endereco.Estado.Descricao : endereco.Uf;
                lblAtual_CEP.Text = endereco.Cep;

                txtEmail.Text = pessoa.Email;
                txtTelefone.Text = pessoa.Telefone;

                Singleton<ViPessoaPfPjSiatuBLL>.Instance.CurrentSession.Evict(pessoa2);
                Singleton<EnderecoBLL>.Instance.CurrentSession.Evict(endereco);
            }
        }

        private void listaLogradourosBairro()
        {
            string bairro = comboBairro.SelectedItem.Value.ToString();

            String SQLquery = @" SELECT DISTINCT L.*
                                    FROM SIATUBLU.LOGRADOURO L
                                    INNER JOIN SIATUBLU.ENDERECO E
                                          ON E.ID_LOGRADOURO = L.ID_LOGRADOURO
                                    WHERE E.ID_BAIRRO = " + bairro +
                                    " ORDER BY DESCRICAO";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(LogradouroCDL));

            IList<LogradouroCDL> listLogradouros = query.List<LogradouroCDL>();
            comboLogradouro.DataSource = listLogradouros;
            comboLogradouro.DataBind();
        }

        protected void rbBlumenau_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBlumenau.Checked)
                mvCidade.SetActiveView(viewBlumenau);
        }

        protected void rbOutros_CheckedChanged(object sender, EventArgs e)
        {
            if (rbOutros.Checked)
                mvCidade.SetActiveView(viewOutra);
        }

        protected void comboBairro_SelectedIndexChanged(object sender, EventArgs e)
        {
            listaLogradourosBairro();
        }

        protected void btAlterarEndereco_Click(object sender, EventArgs e)
        {
            ITransaction trans = Singleton<PessoaBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                Singleton<PessoaBLL>.Instance.gravaLogPessoa_PessoaPF_PessoaPJ(
                        Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id,
                        comboLogradouro.SelectedItem != null ? (int)comboLogradouro.SelectedItem.Value : 0,
                        txtLogradouro.Text,
                        comboBairro.SelectedItem != null ? (int)comboBairro.SelectedItem.Value : 0,
                        txtBairro.Text,
                        rbBlumenau.Checked ? txtNumero.Text : txtOutra_numero.Text,
                        rbBlumenau.Checked ? txtComplemento.Text : txtOutraComplemento.Text,
                        rbBlumenau.Checked ? txtCEP.Value.ToString() : txtOutra_CEP.Value.ToString(),
                        txtOutra_Municipio.Text,
                        txtOutra_UF.Text,
                        txtEmail.Text,
                        txtTelefone.Text);

                trans.Commit();
                Response.Redirect("~/Pages/AlteracaoEndereco.aspx");
            }
            catch (Exception ex)
            {
                if (trans.IsActive)
                    trans.Rollback();
                CooliteMsg.ShowMessageAviso("Ocorreu um erro ao gravar os dados: " + ex.Message);
            }
        }
    }
}
