using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model;
using FEESC.Model.BLL;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Regin;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControls
{
    public partial class UCPracaEmpSocios : System.Web.UI.UserControl
    {
        public RetornoUsuario RetornoUsuario { get; set; }

        private PracaEmpreendedor Pagina { get { return Page as PracaEmpreendedor; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Pagina.RetornaTipoServico() == 9)
                DesabilitarGridSocios();
        }

        public void CarregarSociosBoletimRascunho(BcBoletimInformacaoCDL boletim)
        {
            var listSocio = new List<UCPracaEmpSocios.Socio>();

            var sociosBoletim = Singleton<BcSocioBLL>.Instance.RetornarSociosBoletim(boletim.Id);

            foreach (var socioBoletim in sociosBoletim)
            {
                var socio = new UCPracaEmpSocios.Socio();

                socio.ApenasAdministrador = socioBoletim.ApenasAdministrador;
                socio.CEP = socioBoletim.Cep;
                socio.Complemento = socioBoletim.Complemento;
                socio.CPF = socioBoletim.Cpf;
                socio.DataNascimento = socioBoletim.DataNascimento;
                socio.DescBairro = socioBoletim.DescBairro;
                socio.DescLogradouro = socioBoletim.DescLogradouro;
                socio.Email = socioBoletim.Email;
                socio.Expedidor = socioBoletim.OrgaoExpedidor;
                socio.Nome = socioBoletim.Nome;
                socio.NomeMae = socioBoletim.NomeMae;
                socio.Numero = socioBoletim.Numero;
                socio.Participacao = socioBoletim.Participacao;
                socio.ResideEmBnu = socioBoletim.IdMunicipio.HasValue && Singleton<MunicipioBLL>.Instance.SelectByKey(socioBoletim.IdMunicipio.Value).Codigo.Equals("4202404");
                socio.RG = socioBoletim.Rg;
                socio.SocioAdministrador = socioBoletim.SocioAdministrador;
                socio.TelResidencial = socioBoletim.Telefone;

                if (socioBoletim.IdQualificacao.HasValue)
                    socio.IdPessoaQualificacao = socioBoletim.IdQualificacao.Value;

                if (socioBoletim.IdBairro.HasValue)
                    socio.IdBairro = socioBoletim.IdBairro.Value;

                if (socioBoletim.IdEstado.HasValue)
                    socio.IdEstado = socioBoletim.IdEstado.Value;

                if (socioBoletim.IdLogradouro.HasValue)
                    socio.IdLogradouro = socioBoletim.IdLogradouro.Value;

                if (socioBoletim.IdMunicipio.HasValue)
                    socio.IdMunicipio = socioBoletim.IdMunicipio.Value;

                listSocio.Add(socio);
            }

            Session[Pagina.PaginaName + "SociosCadastrar"] = listSocio;

            gvSocios.DataBind();
        }

        public void PreencherSocios(int cmc)
        {
            try
            {
                RetornoUsuario = new RetornoUsuario();

                Session[Pagina.PaginaName + "SociosCadastrar"] = null;

                var listSocio = new List<UCPracaEmpSocios.Socio>();

                var listPessoaSocio = Singleton<PessoaPjContSocioBLL>.Instance.RetornaPjContSocioPorCmcDoPjContribuinte(cmc.ToString());

                foreach (var pjContSocio in listPessoaSocio)
                {
                    if (pjContSocio.Pessoa == null)
                    {
                        RetornoUsuario.AdicionaNotificacoes(Notification.BICIM_Erro_Socios);
                        throw new Exception(Notification.BICIM_Erro_Socios.ToString());
                    }

                    var socio = new UCPracaEmpSocios.Socio();

                    if (pjContSocio.PessoaQualificacao.HasValue)
                        socio.IdPessoaQualificacao = pjContSocio.PessoaQualificacao.Value;

                    socio.Participacao = pjContSocio.Participacao;

                    socio.SocioAdministrador = Singleton<PessoaPjContResponsavelBLL>.Instance.EhSocioAdministrador(pjContSocio.PessoaPjContribuinte.Id, pjContSocio.Pessoa.Id);

                    //É assim mesmo, ele busca a pessoa pra ter os dados que precisa da PessoaCDl, por que o pjContSocio.Pessoa é um ViPessoaPfPjSiatuCDL
                    var pessoaSocio = Singleton<PessoaBLL>.Instance.SelectByKey(pjContSocio.Pessoa.Id);

                    if (pessoaSocio.EnderecoFisico != null)
                    {
                        socio.CEP = pessoaSocio.EnderecoFisico.Cep;
                        socio.Complemento = pessoaSocio.EnderecoFisico.Complemento;
                        socio.DescBairro = pessoaSocio.EnderecoFisico.DescBairro;
                        socio.DescLogradouro = pessoaSocio.EnderecoFisico.DescLogradouro;
                        socio.Numero = pessoaSocio.EnderecoFisico.Numero;

                        if (pessoaSocio.EnderecoFisico.Bairro != null)
                        {
                            socio.IdBairro = pessoaSocio.EnderecoFisico.Bairro.Id;
                            socio.DescBairro = pessoaSocio.EnderecoFisico.Bairro.Descricao;
                        }

                        if (pessoaSocio.EnderecoFisico.Estado != null)
                            socio.IdEstado = pessoaSocio.EnderecoFisico.Estado.Id;

                        if (pessoaSocio.EnderecoFisico.Logradouro != null)
                            socio.IdLogradouro = pessoaSocio.EnderecoFisico.Logradouro.Id;

                        if (pessoaSocio.EnderecoFisico.Municipio != null)
                            socio.IdMunicipio = pessoaSocio.EnderecoFisico.Municipio.Id;
                    }

                    socio.CPF = pessoaSocio.CpfCnpj;
                    socio.Nome = pessoaSocio.Nome.ToUpper();
                    socio.NomeMae = pessoaSocio.NomeMae;

                    switch (pessoaSocio.PessoaTipo)
                    {
                        case 1:
                            {
                                var pessoaPf = Singleton<PessoaPfBLL>.Instance.SelectByKey(pessoaSocio.Id);
                                socio.Email = pessoaPf.Email;
                                socio.Expedidor = pessoaPf.OrgaoExpedidor;
                                socio.RG = pessoaPf.Rg;
                                socio.TelResidencial = pessoaPf.Telefone;
                                socio.DataNascimento = pessoaPf.DataNascimento;
                                break;
                            }
                        case 2:
                            {
                                var pessoaPj = Singleton<PessoaPjBLL>.Instance.SelectByKey(pessoaSocio.Id);
                                socio.Email = pessoaPj.Email;
                                socio.TelResidencial = pessoaPj.Telefone;

                                break;
                            }
                        case 3:
                            {
                                var pessoaPfContrib = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(pessoaSocio.Id);
                                socio.Email = pessoaPfContrib.Email;
                                socio.RG = pessoaPfContrib.Rg;
                                socio.TelResidencial = pessoaPfContrib.Telefone;
                                break;
                            }
                        case 4:
                            {
                                var pessoaPjContrib = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(pessoaSocio.Id);
                                socio.Email = pessoaPjContrib.Email;
                                socio.TelResidencial = pessoaPjContrib.Telefone;
                                break;
                            }
                    }

                    listSocio.Add(socio);
                }

                Session[Pagina.PaginaName + "SociosCadastrar"] = listSocio;

                gvSocios.DataBind();

            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("Erro ao preencher sócio {0}.", ex.Message));
            }

        }

        public void PreencherSocios(IList<LegalizacaoReginSocioCDL> ListaDeSociosREGIN)
        {
            try
            {
                RetornoUsuario = new RetornoUsuario();

                Session[Pagina.PaginaName + "SociosCadastrar"] = null;

                var listSocio = new List<UCPracaEmpSocios.Socio>();

                foreach (var pjContSocio in ListaDeSociosREGIN)
                {
                    var socio = new UCPracaEmpSocios.Socio();

                    if (pjContSocio.Qualificacao != null)
                    {
                        var qualificacao = Singleton<PessoaQualificacaoBLL>.Instance.RetornarPorCodigoRegin((int)pjContSocio.Qualificacao);
                        socio.IdPessoaQualificacao = Convert.ToInt32(qualificacao["ID_PESSOA_QUALIFICACAO"].ToString());
                    }

                    socio.Participacao = pjContSocio.PercentualParticipacao;

                    socio.SocioAdministrador = socio.IdPessoaQualificacao != null ? (int)pjContSocio.Qualificacao == 49 : pjContSocio.SocioAdministrador.Equals("1");

                    ////É assim mesmo, ele busca a pessoa pra ter os dados que precisa da PessoaCDl, por que o pjContSocio.Pessoa é um ViPessoaPfPjSiatuCDL
                    var pessoaSocio = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(pjContSocio.CpfCnpj);

                    socio.CEP = pjContSocio.Cep;
                    socio.Complemento = pjContSocio.Complemento;
                    socio.DescBairro = pjContSocio.Bairro;
                    socio.DescLogradouro = pjContSocio.Logradouro;
                    socio.Numero = pjContSocio.Numero;

                    socio.CPF = pjContSocio.CpfCnpj;
                    socio.Nome = pjContSocio.Nome;
                    socio.NomeMae = pjContSocio.NomeMae;
                    socio.DataNascimento = pjContSocio.DataNascimento;
                    socio.RG = pjContSocio.Rg;
                    socio.Expedidor = pjContSocio.OrgaoExpedidor;
                    socio.TelResidencial = pjContSocio.Telefone.Replace("(", "").Replace(")", "").Replace(" ", "");
                    socio.Email = pjContSocio.Email;
                    socio.Complemento = pjContSocio.Complemento;

                    var bairro = Singleton<BairroBLL>.Instance.RetornaBairroPorDescricao(pjContSocio.Bairro);
                    if (bairro != null)
                    {
                        socio.IdBairro = bairro.Id;
                        socio.DescBairro = bairro.Descricao;
                    }
                    else
                        if (pessoaSocio != null && pessoaSocio.EnderecoFisico.Bairro != null)
                        {
                            socio.IdBairro = pessoaSocio.EnderecoFisico.Bairro.Id;
                            socio.DescBairro = pessoaSocio.EnderecoFisico.Bairro.Descricao;
                        }

                    var estado = Singleton<EstadoBLL>.Instance.RetornaEstadoPorSigla(pjContSocio.Estado);
                    if (estado != null)
                    {
                        socio.IdEstado = estado.Id;
                    }
                    else
                        if (pessoaSocio != null && pessoaSocio.EnderecoFisico.Estado != null)
                        {
                            socio.IdEstado = pessoaSocio.EnderecoFisico.Estado.Id;
                        }

                    var logradouro = Singleton<LogradouroBLL>.Instance.RetornaLogradouroPorDescricao(pjContSocio.Logradouro);
                    if (logradouro != null)
                    {
                        socio.IdLogradouro = logradouro.Id;
                    }
                    else
                        if (pessoaSocio != null && pessoaSocio.EnderecoFisico.Logradouro != null)
                        {
                            socio.IdLogradouro = pessoaSocio.EnderecoFisico.Logradouro.Id;

                        }

                    //VERIFICAR ESTE CODIGO QUE VEM DO REGIN
                    var municipio = Singleton<MunicipioBLL>.Instance.RetornaMunicipioPorCodigoSEFSC(pjContSocio.Municipio);
                    if (municipio != null)
                    {
                        socio.IdMunicipio = municipio.Id;
                    }
                    else
                        if (pessoaSocio != null && pessoaSocio.EnderecoFisico.Municipio != null)
                        {
                            socio.IdLogradouro = pessoaSocio.EnderecoFisico.Municipio.Id;

                        }

                    listSocio.Add(socio);
                }

                Session[Pagina.PaginaName + "SociosCadastrar"] = listSocio;

                gvSocios.DataBind();

            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("Erro ao preencher sócio {0}.", ex.Message));
            }

        }

        public void DesabilitarGridSocios()
        {
            gvSocios.Enabled = false;
        }

        private bool PropriedadeEhNula(string propriedade, bool temNula)
        {
            return !temNula ? String.IsNullOrEmpty(propriedade) || propriedade.Equals("0") : true;
        }

        /// <summary>
        /// Verifica se todos os sócios estão válidos, retorna "" se estiverem todos válidos ou retorna uma mensagem dizendo quais estão inválidos
        /// </summary>
        /// <returns></returns>
        public string VerificarSeDadosDosSociosEstaoPreenchidos()
        {
            if (Session[Pagina.PaginaName + "SociosCadastrar"] == null)
                return "";

            var socios = Session[Pagina.PaginaName + "SociosCadastrar"] as List<Socio>;

            var nomesSociosInvalidos = new List<string>();

            foreach (var socio in socios)
            {
                var temNula = false;
                temNula = PropriedadeEhNula(socio.CEP, temNula);

                if (String.IsNullOrEmpty(socio.Complemento))
                    temNula = true;
                else if (!socio.Complemento.Equals("0"))
                    temNula = PropriedadeEhNula(socio.Complemento, temNula);

                temNula = PropriedadeEhNula(socio.CPF, temNula);
                temNula = PropriedadeEhNula(socio.Email, temNula);
                temNula = PropriedadeEhNula(socio.IdEstado.ToString(), temNula);
                temNula = PropriedadeEhNula(socio.IdMunicipio.ToString(), temNula);
                temNula = PropriedadeEhNula(socio.IdPessoaQualificacao.ToString(), temNula);
                temNula = PropriedadeEhNula(socio.Nome, temNula);
                temNula = PropriedadeEhNula(socio.Numero, temNula);
                temNula = PropriedadeEhNula(socio.TelResidencial, temNula);

                if (socio.CPF.Length == 11)
                {
                    temNula = PropriedadeEhNula(socio.NomeMae, temNula);
                    temNula = PropriedadeEhNula(socio.RG, temNula);
                    temNula = PropriedadeEhNula(socio.Expedidor, temNula);
                    temNula = PropriedadeEhNula((socio.DataNascimento == new DateTime() ? "" : " "), temNula);
                }

                if (socio.ResideEmBnu)
                {
                    temNula = PropriedadeEhNula(socio.IdLogradouro.ToString(), temNula);
                    temNula = PropriedadeEhNula(socio.IdBairro.ToString(), temNula);
                }
                else
                {
                    temNula = PropriedadeEhNula(socio.DescBairro, temNula);
                    temNula = PropriedadeEhNula(socio.DescLogradouro, temNula);
                }

                if (temNula)
                    nomesSociosInvalidos.Add(socio.Nome);
            }

            if (nomesSociosInvalidos.Count > 0)
            {
                if (nomesSociosInvalidos.Count == 1)
                    return "O sócio " + String.Join(", ", nomesSociosInvalidos) + " está com dados incompletos, favor preencher todos os dados.";
                else
                    return "Os sócios " + String.Join(", ", nomesSociosInvalidos) + " estão com dados incompletos, favor preencher todos os dados.";
            }

            return "";
        }

        protected void callbackPanelLocalizar_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            LimparFormulario();

            var cpfCnpjLocalizar = Regex.Replace(tbxCpfLocalizar.Text, @"\D", "");

            var pessoaLocalizada = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(cpfCnpjLocalizar);

            callbackPanelLocalizar.JSProperties.Add("cpEncontrouPessoa", pessoaLocalizada != null ? "ok" : "nok");

            tbxNome.ReadOnly = pessoaLocalizada != null;
            tbxCpf.ReadOnly = pessoaLocalizada != null;

            if (pessoaLocalizada == null)
                return;

            tbxCpf.Text = tbxCpfLocalizar.Text;

            if (pessoaLocalizada.PessoaTipo == 1)
            {
                var pessoaPf = Singleton<PessoaPfBLL>.Instance.SelectByKey(pessoaLocalizada.Id);

                tbxNome.Text = pessoaLocalizada.Nome;
                tbxNomeMae.Text = pessoaPf.NomeMae;
                dtNascimento.Value = pessoaPf.DataNascimento;
                tbxRG.Text = pessoaPf.Rg;
                tbxExpedidor.Text = pessoaPf.OrgaoExpedidor;
                if (!string.IsNullOrEmpty(pessoaPf.Telefone))
                    tbxTelRes.Text = Regex.Replace(pessoaPf.Telefone, @"\D", "");
                tbxEmail.Text = pessoaPf.Email;
            }
            else if (pessoaLocalizada.PessoaTipo == 2)
            {
                var pessoaPj = Singleton<PessoaPjBLL>.Instance.SelectByKey(pessoaLocalizada.Id);

                tbxNome.Text = pessoaPj.Nome;
                if (!string.IsNullOrEmpty(pessoaPj.Telefone))
                    tbxTelRes.Text = Regex.Replace(pessoaPj.Telefone, @"\D", "");
                tbxEmail.Text = pessoaPj.Email;
            }
            else if (pessoaLocalizada.PessoaTipo == 3)
            {
                var pessoaPf = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(pessoaLocalizada.Id);

                tbxNome.Text = pessoaPf.Nome;
                tbxNomeMae.Text = pessoaLocalizada.NomeMae;
                tbxRG.Text = pessoaPf.Rg;
                if (!string.IsNullOrEmpty(pessoaPf.Telefone))
                    tbxTelRes.Text = Regex.Replace(pessoaPf.Telefone, @"\D", "");
                tbxEmail.Text = pessoaPf.Email;
            }
            else
            {
                var pessoaPj = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(pessoaLocalizada.Id);

                tbxNome.Text = pessoaLocalizada.Nome;
                if (!string.IsNullOrEmpty(pessoaPj.Telefone))
                    tbxTelRes.Text = Regex.Replace(pessoaPj.Telefone, @"\D", "");
                tbxEmail.Text = pessoaPj.Email;
            }

            var isPf = pessoaLocalizada.PessoaTipo == 1 || pessoaLocalizada.PessoaTipo == 3;
            tbxNomeMae.ClientVisible = isPf;
            dtNascimento.ClientVisible = isPf;
            tbxRG.ClientVisible = isPf;
            tbxExpedidor.ClientVisible = isPf;
            labelNomeMae.ClientVisible = isPf;
            labelRG.ClientVisible = isPf;
            labelExpedidor.ClientVisible = isPf;
            labelDtNascimento.ClientVisible = isPf;

            var pessoacdl = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(cpfCnpjLocalizar);
            if (pessoacdl != null && pessoacdl.EnderecoFisico != null)
            {
                if (!string.IsNullOrEmpty(pessoacdl.EnderecoFisico.Complemento))
                    tbxComplementoEndereco.Text = pessoacdl.EnderecoFisico.Complemento;

                if (!string.IsNullOrEmpty(pessoacdl.EnderecoFisico.Numero))
                    tbxNumeroEndereco.Text = pessoacdl.EnderecoFisico.Numero;

                if (pessoacdl.EnderecoFisico.Logradouro != null)
                    glLogradouro.Value = pessoacdl.EnderecoFisico.Logradouro.Id;

                glBairro.DataBind();

                if (pessoacdl.EnderecoFisico.Bairro != null)
                    glBairro.Value = pessoacdl.EnderecoFisico.Bairro.Id;
                else if (glBairro.GridView.VisibleRowCount == 1)
                    glBairro.Value = glBairro.GridView.GetRowValues(0, "Id");

                if (pessoacdl.EnderecoFisico.Municipio != null)
                    glCidade.Value = pessoacdl.EnderecoFisico.Municipio.Id;

                if (pessoacdl.EnderecoFisico.Estado != null)
                    glEstado.Value = pessoacdl.EnderecoFisico.Estado.Id;

                if (!string.IsNullOrEmpty(pessoacdl.EnderecoFisico.Cep))
                    tbxCepEndereco.Text = pessoacdl.EnderecoFisico.Cep;
            }
        }

        private void LimparFormulario()
        {
            tbxNome.Text = "";
            tbxNomeMae.Text = "";
            dtNascimento.Value = null;
            tbxRG.Text = "";
            tbxExpedidor.Text = "";
            tbxCpf.Text = "";
            tbxTelRes.Text = "";
            tbxEmail.Text = "";
            glBairro.Value = null;
            glLogradouro.Value = null;
            glCidade.Value = 4345;
            glEstado.Value = 18;
            rblResideBnu.SelectedIndex = 0;
            tbxCepEndereco.Text = "";
            tbxComplementoEndereco.Text = "";
            tbxNumeroEndereco.Text = "";
            tbxLogradouro.Text = "";
            tbxBairro.Text = "";
        }

        protected void glLogradouro_Init(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = new Unit(500, UnitType.Pixel);
        }

        protected void glCidade_Init(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = new Unit(500, UnitType.Pixel);
        }

        protected void glEstado_Init(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = new Unit(200, UnitType.Pixel);
        }

        protected void glBairro_Init(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = new Unit(500, UnitType.Pixel);
        }

        protected void callbackCadastrarSocio_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var listaSocios = new List<Socio>();

            if (Session[Pagina.PaginaName + "SociosCadastrar"] != null)
                listaSocios = Session[Pagina.PaginaName + "SociosCadastrar"] as List<Socio>;

            //FOR feito para atualizar os sócios na session, caso possam ter sido editados no grid
            for (int i = 0; i < gvSocios.VisibleRowCount; i++)
            {
                var cpf = gvSocios.GetRowValues(i, "CPF").ToString().Replace(".", "").Replace("-", "").Replace("/", "");

                var socioEncontrado = listaSocios.Where(item => item.CPF.Equals(cpf)).ToList()[0];

                var tbxParticipacao = gvSocios.FindRowCellTemplateControl(i, gvSocios.Columns["PARTIC_SPIN"] as GridViewDataColumn, "ASPxTextBox1") as ASPxTextBox;

                var checkBoxSocioAdm = gvSocios.FindRowCellTemplateControl(i, gvSocios.Columns["SOCIO_ADM_CHECK"] as GridViewDataColumn, "cbxSocioAdmColunaGrid") as ASPxCheckBox;

                var checkBoxSocioApenasAdm = gvSocios.FindRowCellTemplateControl(i, gvSocios.Columns["SOCIO_APENAS_ADM"] as GridViewDataColumn, "cbxSocioApenasAdmColunaGrid") as ASPxCheckBox;

                socioEncontrado.Participacao = Convert.ToDouble(tbxParticipacao.Text.Replace(".", ","));
                socioEncontrado.SocioAdministrador = checkBoxSocioAdm.Checked;
                socioEncontrado.ApenasAdministrador = checkBoxSocioApenasAdm.Checked;
            }

            var socio = new Socio();
            socio.CPF = tbxCpf.Text.Replace(".", "").Replace("-", "").Replace("/", "");//

            if (!Util.CPFCNPJValido(socio.CPF, false))
            {
                throw new PracaEmpreendedorException("Favor informar um CNPJ/CPF válido para o sócio!");
            }

            if (listaSocios.Exists(item => item.CPF.Equals(socio.CPF)))
            {
                Pagina.Master.MostrarAvisoCallback("Este sócio já está adicionado na lista de sócios", callbackCadastrarSocio);
                e.Result = "erro";
                return;
            }

            socio.Nome = tbxNome.Text.ToUpper();
            socio.NomeMae = tbxNomeMae.Text;
            socio.DataNascimento = dtNascimento.Date;
            socio.TelResidencial = Regex.Replace(tbxTelRes.Text, @"\D", "");
            socio.RG = tbxRG.Text;
            socio.Expedidor = tbxExpedidor.Text;
            socio.Participacao = Convert.ToDouble(spinPorcenParticipacao.Text);
            socio.SocioAdministrador = cbxSocioAdministrador.Checked;
            socio.ApenasAdministrador = cbxApenasAdministrador.Checked;
            socio.IdPessoaQualificacao = Convert.ToInt32(cbxQualificacao.Value);

            if (socio.ApenasAdministrador && socio.CPF.Length == 14)
            {
                Pagina.Master.MostrarAvisoCallback("Um sócio que será apenas administrador deve ser pessoa física.", callbackCadastrarSocio);
                e.Result = "erro";
                return;
            }

            if (rblResideBnu.SelectedIndex == 0)
            {
                socio.IdBairro = Convert.ToInt32(glBairro.Value);
                socio.IdLogradouro = Convert.ToInt32(glLogradouro.Value);
            }
            else
            {
                socio.DescBairro = tbxBairro.Text;
                socio.DescLogradouro = tbxLogradouro.Text;
            }

            #region Validações grid lookup's

            if (rblResideBnu.SelectedIndex == 0)
            {
                var logradouroEhValido = true;

                if (glLogradouro.Value != null)
                {
                    int idLogradouro = 0;

                    if (int.TryParse(glLogradouro.Value.ToString(), out idLogradouro))
                        logradouroEhValido = Singleton<LogradouroBLL>.Instance.SelectByKey(idLogradouro) != null;
                    else
                        logradouroEhValido = false;

                }
                else
                {
                    logradouroEhValido = false;
                }

                if (!logradouroEhValido)
                {
                    Pagina.Master.MostrarAvisoCallback("Selecione um logradouro que exista na lista.", callbackCadastrarSocio);
                    e.Result = "erro";
                    return;
                }

                var bairroEhValido = true;

                if (glBairro.Value != null)
                {
                    int idBairro = 0;

                    if (int.TryParse(glBairro.Value.ToString(), out idBairro))
                        bairroEhValido = Singleton<BairroBLL>.Instance.SelectByKey(idBairro) != null;
                    else
                        bairroEhValido = false;

                }
                else
                {
                    bairroEhValido = false;
                }

                if (!bairroEhValido)
                {
                    Pagina.Master.MostrarAvisoCallback("Selecione um bairro que exista na lista.", callbackCadastrarSocio);
                    e.Result = "erro";
                    return;
                }
            }

            var cidadeEhValida = true;

            if (glCidade.Value != null)
            {
                int idCidade = 0;

                if (int.TryParse(glCidade.Value.ToString(), out idCidade))
                    cidadeEhValida = Singleton<MunicipioBLL>.Instance.SelectByKey(idCidade) != null;
                else
                    cidadeEhValida = false;

            }
            else
            {
                cidadeEhValida = false;
            }

            if (!cidadeEhValida)
            {
                Pagina.Master.MostrarAvisoCallback("Selecione uma cidade que exista na lista.", callbackCadastrarSocio);
                e.Result = "erro";
                return;
            }

            var estadoEhValido = true;

            if (glEstado.Value != null)
            {
                int idEstado = 0;

                if (int.TryParse(glEstado.Value.ToString(), out idEstado))
                    estadoEhValido = Singleton<MunicipioBLL>.Instance.SelectByKey(idEstado) != null;
                else
                    estadoEhValido = false;

            }
            else
            {
                estadoEhValido = false;
            }

            if (!estadoEhValido)
            {
                Pagina.Master.MostrarAvisoCallback("Selecione um estado que exista na lista.", callbackCadastrarSocio);
                e.Result = "erro";
                return;
            }

            #endregion Validações grid lookup's

            socio.IdMunicipio = (int)glCidade.Value;
            socio.IdEstado = (int)glEstado.Value;
            socio.Numero = tbxNumeroEndereco.Text;
            socio.Complemento = tbxComplementoEndereco.Text;
            socio.CEP = tbxCepEndereco.Text.Replace("-", "");
            socio.Email = tbxEmail.Text;
            socio.ResideEmBnu = rblResideBnu.SelectedIndex == 0;

            listaSocios.Add(socio);

            Session[Pagina.PaginaName + "SociosCadastrar"] = listaSocios;
        }

        protected void gvSocios_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvSocios.DataBind();
        }

        public void RetornarInformacoes(BcBoletimInformacaoBLL.GravarBoletimParam boletim, bool fazerVerificacoes)
        {
            if (fazerVerificacoes && gvSocios.VisibleRowCount == 0)
                throw new PracaEmpreendedorException("É obrigatório informar os sócios!");

            var listaSocio = new List<Socio>();

            var listaDaSession = (Session[Pagina.PaginaName + "SociosCadastrar"] as List<Socio>);

            for (int i = 0; i < gvSocios.VisibleRowCount; i++)
            {
                var socio = listaDaSession[i];
                var tbxParticipacao = gvSocios.FindRowCellTemplateControl(i, gvSocios.Columns["PARTIC_SPIN"] as GridViewDataColumn, "ASPxTextBox1") as ASPxTextBox;
                socio.Participacao = Convert.ToDouble(tbxParticipacao.Text.Replace(".", ","));
                var cbxSocioAdm = gvSocios.FindRowCellTemplateControl(i, gvSocios.Columns["SOCIO_ADM_CHECK"] as GridViewDataColumn, "cbxSocioAdmColunaGrid") as ASPxCheckBox;
                socio.SocioAdministrador = cbxSocioAdm.Checked;
                var cbxSocioApenasAdm = gvSocios.FindRowCellTemplateControl(i, gvSocios.Columns["SOCIO_APENAS_ADM"] as GridViewDataColumn, "cbxSocioApenasAdmColunaGrid") as ASPxCheckBox;
                socio.ApenasAdministrador = cbxSocioApenasAdm.Checked;
                listaSocio.Add(socio);
            }

            var totalPercentualSocios = listaSocio.Select(item => item.Participacao).Sum();

            if (fazerVerificacoes && Math.Round(totalPercentualSocios, 5) != 100)
                throw new PracaEmpreendedorException("O total do percentual dos sócios deve ser de 100%");

            var listSocioAdm = listaSocio.Where(item => item.SocioAdministrador).ToList();
            var listaSocioApenasAdm = listaSocio.Where(item => item.ApenasAdministrador).ToList();

            //Esta variável armazena um booleano para ver se tem algum sócio que é apenas administrador e tem porcentagem > 0
            var temApenasAdmComPorcentagem = listaSocio.Where(item => item.ApenasAdministrador).Where(item => item.Participacao > 0).ToList().Count > 0;

            //Esta variável armazena um booleano para ver se tem algum sócio que é apenas administrador e é pessoa jurídica
            var temApenasAdmQueEhPessoaJuridica = listaSocio.Where(item => item.ApenasAdministrador).Where(item => item.CPF.Length == 14).ToList().Count > 0;

            if (fazerVerificacoes && listSocioAdm.Count == 0 && listaSocioApenasAdm.Count == 0)
            {
                throw new PracaEmpreendedorException("Obrigatório informar pelo menos um sócio como administrador e este deve ser pessoa física");
            }
            /*else if (listSocioAdm.Count > 1)
            {
                throw new PracaEmpreendedorException("Somente um sócio deve ser administrador!");
            }*/
            else if (fazerVerificacoes && temApenasAdmComPorcentagem)
            {
                throw new PracaEmpreendedorException("Sócios que são apenas administradores devem ter participação zero (0%)");
            }
            else if (fazerVerificacoes && temApenasAdmQueEhPessoaJuridica)
            {
                throw new PracaEmpreendedorException("Sócios que são apenas administradores devem ser pessoas jurídicas");
            }
            else if (fazerVerificacoes && listSocioAdm.Any(item => item.CPF.Length > 11))
            {
                throw new PracaEmpreendedorException("Sócios administradores devem ser pessoas físicas");
            }

            boletim.Socios = listaSocio.Select(socio => new BcBoletimInformacaoBLL.SocioGravarBoletim
            {
                Nome = socio.Nome,
                NomeMae = socio.NomeMae,
                DataNascimento = socio.DataNascimento,
                CPF = socio.CPF,
                RG = socio.RG,
                Expedidor = socio.Expedidor,
                Email = socio.Email,
                TelResidencial = socio.TelResidencial,
                IdLogradouro = socio.IdLogradouro,
                IdBairro = socio.IdBairro,
                IdMunicipio = socio.IdMunicipio,
                IdEstado = socio.IdEstado,
                DescBairro = socio.DescBairro,
                DescLogradouro = socio.DescLogradouro,
                Numero = socio.Numero,
                Complemento = socio.Complemento,
                CEP = socio.CEP,
                Participacao = socio.Participacao,
                SocioAdministrador = socio.SocioAdministrador,
                IdPessoaQualificacao = socio.IdPessoaQualificacao,
                ApenasAdministrador = socio.ApenasAdministrador
            }).ToList();
        }

        public class Socio
        {
            public string Nome { get; set; }
            public string NomeMae { get; set; }
            public DateTime DataNascimento { get; set; }
            public string CPF { get; set; }
            public string RG { get; set; }
            public string Expedidor { get; set; }
            public string Email { get; set; }
            public string TelResidencial { get; set; }
            public double Participacao { get; set; }
            public bool SocioAdministrador { get; set; }
            public bool ApenasAdministrador { get; set; }
            public int IdPessoaQualificacao { get; set; }

            public bool ResideEmBnu { get; set; }
            public int IdLogradouro { get; set; }
            public string DescLogradouro { get; set; }
            public int IdBairro { get; set; }
            public string DescBairro { get; set; }
            public string Numero { get; set; }
            public string Complemento { get; set; }
            public int IdMunicipio { get; set; }
            public int IdEstado { get; set; }
            public string CEP { get; set; }

            public string CpfCnpjFormatado
            {
                get
                {
                    if (string.IsNullOrEmpty(CPF))
                        return "";
                    string mask = CPF.Length == 11 ? @"000\.000\.000\-00" : @"00\.000\.000\/0000\-00";
                    return Convert.ToDouble(CPF).ToString(mask);
                }
            }
        }

        protected void callbackPanelBairros_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            glBairro.DataBind();
        }

        protected void gvSocios_DataBinding(object sender, EventArgs e)
        {
            gvSocios.DataSource = Session[Pagina.PaginaName + "SociosCadastrar"];
        }

        protected void gridLkpLogradouroEdicaoSocio_Init(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = new Unit(500, UnitType.Pixel);
        }

        protected void callbackPanelBairrosEdicaoSocio_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            gridLkpBairroEdicaoSocio.DataBind();
            if (gridLkpBairroEdicaoSocio.GridView.VisibleRowCount == 1)
                gridLkpBairroEdicaoSocio.Value = gridLkpBairroEdicaoSocio.GridView.GetRowValues(0, "Id");
        }

        protected void gridLkpBairroEdicaoSocio_Init(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = new Unit(500, UnitType.Pixel);
        }

        protected void odsBairroEdicaoSocio_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idLogradouro"] = Convert.ToInt32(gridLkpLogradouroEdicaoSocio.Value);
        }

        protected void gridLkpCidadeEdicaoSocio_Init(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = new Unit(500, UnitType.Pixel);
        }

        protected void gridLkpEstadoEdicaoSocio_Init(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = new Unit(200, UnitType.Pixel);
        }

        protected void callbackEdicaoSocio_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            var cpfCnpj = e.Parameter;

            var pessoaFisica = false;

            if (cpfCnpj.Length == 11)
                pessoaFisica = true;

            rbListTipoPessoaEdicaoSocio.Items[0].Selected = pessoaFisica;
            rbListTipoPessoaEdicaoSocio.Items[1].Selected = !pessoaFisica;

            var socio = (Session[Pagina.PaginaName + "SociosCadastrar"] as List<Socio>).Where(item => item.CPF.Equals(cpfCnpj)).ToList()[0];

            var pessoaLocalizada = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(socio.CPF);

            tbxNomeEdicaoSocio.ReadOnly = pessoaLocalizada != null;
            tbxCpfCnpjEdicaoSocio.ReadOnly = pessoaLocalizada != null;

            tbxBairroEdicaoSocio.Text = socio.DescBairro;
            tbxCepEdicaoSocio.Text = socio.CEP;
            tbxCompEnderecoEdicaoSocio.Text = socio.Complemento;
            tbxCpfCnpjEdicaoSocio.Text = socio.CpfCnpjFormatado;
            tbxEmailEdicaoSocio.Text = socio.Email;
            tbxExpedidorEdicaoSocio.Text = socio.Expedidor;
            tbxLogradouroEdicaoSocio.Text = socio.DescLogradouro;
            tbxNomeEdicaoSocio.Text = socio.Nome;
            tbxNomeMaeEdicaoSocio.Text = socio.NomeMae;
            tbxNumEnderecoEdicaoSocio.Text = socio.Numero;
            tbxRgEdicaoSocio.Text = socio.RG;
            tbxTelefoneEdicaoSocio.Text = socio.TelResidencial;
            gridLkpLogradouroEdicaoSocio.Value = socio.IdLogradouro;
            gridLkpBairroEdicaoSocio.Value = socio.IdBairro;

            rbListResideBnuEdicaoSocio.Items[0].Selected = socio.ResideEmBnu;
            rbListResideBnuEdicaoSocio.Items[1].Selected = !socio.ResideEmBnu;

            gridLkpCidadeEdicaoSocio.Value = socio.IdMunicipio;
            gridLkpEstadoEdicaoSocio.Value = socio.IdEstado;
            dtNascimentoEdicaoSocio.Date = socio.DataNascimento;
            cbxQualificacaoEdicaoSocio.Value = socio.IdPessoaQualificacao;

            //Joga para o roundpanel de edição, os valores de participação e sócio administrador que estão no grid, pois podem ter sido editados
            var index = gvSocios.FindVisibleIndexByKeyValue(cpfCnpj);
            var tbxParticipacao = gvSocios.FindRowCellTemplateControl(index, gvSocios.Columns["PARTIC_SPIN"] as GridViewDataColumn, "ASPxTextBox1") as ASPxTextBox;
            var checkBoxSocioAdm = gvSocios.FindRowCellTemplateControl(index, gvSocios.Columns["SOCIO_ADM_CHECK"] as GridViewDataColumn, "cbxSocioAdmColunaGrid") as ASPxCheckBox;
            var checkBoxSocioApenasAdm = gvSocios.FindRowCellTemplateControl(index, gvSocios.Columns["SOCIO_APENAS_ADM"] as GridViewDataColumn, "cbxSocioApenasAdmColunaGrid") as ASPxCheckBox;
            spinPorcenParticipacaoEdicaoSocio.Number = Convert.ToDecimal(tbxParticipacao.Text.Replace(".", ","));
            cbxSocioAdministradorEdicaoSocio.Checked = checkBoxSocioAdm.Checked;
            cbxApenasAdministradorEdicaoSocio.Checked = checkBoxSocioApenasAdm.Checked;

            if (cbxApenasAdministradorEdicaoSocio.Checked)
            {
                cbxSocioAdministradorEdicaoSocio.Checked = false;
                spinPorcenParticipacaoEdicaoSocio.Text = "0";
                cbxApenasAdministradorEdicaoSocio.Enabled = false;
                spinPorcenParticipacaoEdicaoSocio.Enabled = false;
                ASPxLabel20.Enabled = false;
            }

        }

        protected void callbackAtualizarSocio_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (!hfEdicaoSocio.Contains("cpf"))
            {
                e.Result = "erro";
                return;
            }

            var cpfCnpj = hfEdicaoSocio.Get("cpf").ToString();

            var listSociosSession = Session[Pagina.PaginaName + "SociosCadastrar"] as List<Socio>;

            var socio = listSociosSession.Where(item => item.CPF.Equals(cpfCnpj)).ToList()[0];

            socio.DescBairro = tbxBairroEdicaoSocio.Text;
            socio.CEP = tbxCepEdicaoSocio.Text.Replace("-", "");
            socio.Complemento = tbxCompEnderecoEdicaoSocio.Text;
            socio.CPF = tbxCpfCnpjEdicaoSocio.Text.Replace("-", "").Replace(".", "").Replace("/", "");
            socio.Email = tbxEmailEdicaoSocio.Text;
            socio.Expedidor = tbxExpedidorEdicaoSocio.Text;
            socio.DescLogradouro = tbxLogradouroEdicaoSocio.Text;
            socio.Nome = tbxNomeEdicaoSocio.Text.ToUpper();
            socio.NomeMae = tbxNomeMaeEdicaoSocio.Text;
            socio.Numero = tbxNumEnderecoEdicaoSocio.Text;
            socio.RG = tbxRgEdicaoSocio.Text;
            socio.TelResidencial = Regex.Replace(tbxTelefoneEdicaoSocio.Text, @"\D", ""); ;
            socio.IdBairro = gridLkpBairroEdicaoSocio.Value != null ? Convert.ToInt32(gridLkpBairroEdicaoSocio.Value) : 0;

            #region Validações grid lookup's

            if (rbListResideBnuEdicaoSocio.SelectedIndex == 0)
            {
                var logradouroEhValido = true;

                if (gridLkpLogradouroEdicaoSocio.Value != null)
                {
                    int idLogradouro = 0;

                    if (int.TryParse(gridLkpLogradouroEdicaoSocio.Value.ToString(), out idLogradouro))
                        logradouroEhValido = Singleton<LogradouroBLL>.Instance.SelectByKey(idLogradouro) != null;
                    else
                        logradouroEhValido = false;

                }
                else
                {
                    logradouroEhValido = false;
                }

                if (!logradouroEhValido)
                {
                    Pagina.Master.MostrarAvisoCallback("Selecione um logradouro que exista na lista.", callbackCadastrarSocio);
                    e.Result = "erro";
                    return;
                }

                var bairroEhValido = true;

                if (gridLkpBairroEdicaoSocio.Value != null)
                {
                    int idBairro = 0;

                    if (int.TryParse(gridLkpBairroEdicaoSocio.Value.ToString(), out idBairro))
                        bairroEhValido = Singleton<BairroBLL>.Instance.SelectByKey(idBairro) != null;
                    else
                        bairroEhValido = false;

                }
                else
                {
                    bairroEhValido = false;
                }

                if (!bairroEhValido)
                {
                    Pagina.Master.MostrarAvisoCallback("Selecione um bairro que exista na lista.", callbackCadastrarSocio);
                    e.Result = "erro";
                    return;
                }
            }

            var cidadeEhValida = true;

            if (gridLkpCidadeEdicaoSocio.Value != null)
            {
                int idCidade = 0;

                if (int.TryParse(gridLkpCidadeEdicaoSocio.Value.ToString(), out idCidade))
                    cidadeEhValida = Singleton<MunicipioBLL>.Instance.SelectByKey(idCidade) != null;
                else
                    cidadeEhValida = false;

            }
            else
            {
                cidadeEhValida = false;
            }

            if (!cidadeEhValida)
            {
                Pagina.Master.MostrarAvisoCallback("Selecione uma cidade que exista na lista.", callbackCadastrarSocio);
                e.Result = "erro";
                return;
            }

            var estadoEhValido = true;

            if (gridLkpEstadoEdicaoSocio.Value != null)
            {
                int idEstado = 0;

                if (int.TryParse(gridLkpEstadoEdicaoSocio.Value.ToString(), out idEstado))
                    estadoEhValido = Singleton<MunicipioBLL>.Instance.SelectByKey(idEstado) != null;
                else
                    estadoEhValido = false;

            }
            else
            {
                estadoEhValido = false;
            }

            if (!estadoEhValido)
            {
                Pagina.Master.MostrarAvisoCallback("Selecione um estado que exista na lista.", callbackCadastrarSocio);
                e.Result = "erro";
                return;
            }

            #endregion Validações grid lookup's

            socio.IdMunicipio = gridLkpCidadeEdicaoSocio.Value != null ? Convert.ToInt32(gridLkpCidadeEdicaoSocio.Value) : 0;
            socio.IdEstado = gridLkpEstadoEdicaoSocio.Value != null ? Convert.ToInt32(gridLkpEstadoEdicaoSocio.Value) : 0;

            socio.IdLogradouro = gridLkpLogradouroEdicaoSocio.Value != null ? Convert.ToInt32(gridLkpLogradouroEdicaoSocio.Value) : 0;
            socio.Participacao = Convert.ToDouble(spinPorcenParticipacaoEdicaoSocio.Number);
            socio.SocioAdministrador = cbxSocioAdministradorEdicaoSocio.Checked;
            socio.ApenasAdministrador = cbxApenasAdministradorEdicaoSocio.Checked;
            socio.DataNascimento = dtNascimentoEdicaoSocio.Date;
            socio.IdPessoaQualificacao = Convert.ToInt32(cbxQualificacaoEdicaoSocio.Value);
            socio.ResideEmBnu = rbListResideBnuEdicaoSocio.SelectedIndex == 0;

            if (socio.ApenasAdministrador && socio.CPF.Length == 14)
            {
                Pagina.Master.MostrarAvisoCallback("Um sócio que será apenas administrador deve ser pessoa física.", callbackAtualizarSocio);
                e.Result = "erro";
                return;
            }

            var novaListSocioParaSession = new List<Socio>();

            foreach (var socioSession in listSociosSession)
            {
                if (socioSession.CPF.Equals(cpfCnpj))
                    novaListSocioParaSession.Add(socio);
                else
                    novaListSocioParaSession.Add(socioSession);
            }

            //FOR feito para atualizar os sócios na session, caso possam ter sido editados no grid (não edita na session o sócio que está sendo editado atualmente)
            for (int i = 0; i < gvSocios.VisibleRowCount; i++)
            {
                var cpf = gvSocios.GetRowValues(i, "CPF").ToString().Replace(".", "").Replace("-", "").Replace("/", "");

                if (!cpf.Equals(cpfCnpj))
                {
                    var socioEncontrado = novaListSocioParaSession.Where(item => item.CPF.Equals(cpf)).ToList()[0];

                    var tbxParticipacao = gvSocios.FindRowCellTemplateControl(i, gvSocios.Columns["PARTIC_SPIN"] as GridViewDataColumn, "ASPxTextBox1") as ASPxTextBox;

                    var checkBoxSocioAdm = gvSocios.FindRowCellTemplateControl(i, gvSocios.Columns["SOCIO_ADM_CHECK"] as GridViewDataColumn, "cbxSocioAdmColunaGrid") as ASPxCheckBox;

                    var checkBoxSocioApenasAdm = gvSocios.FindRowCellTemplateControl(i, gvSocios.Columns["SOCIO_APENAS_ADM"] as GridViewDataColumn, "cbxSocioApenasAdmColunaGrid") as ASPxCheckBox;

                    socioEncontrado.Participacao = Convert.ToDouble(tbxParticipacao.Text.Replace(".", ","));
                    socioEncontrado.SocioAdministrador = checkBoxSocioAdm.Checked;
                    socioEncontrado.ApenasAdministrador = checkBoxSocioApenasAdm.Checked;
                }
            }

            Session[Pagina.PaginaName + "SociosCadastrar"] = novaListSocioParaSession;
        }

        protected void callbackExcluirSocio_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var cpf = e.Parameter.Replace("-", "").Replace(".", "");

            var listSociosSession = Session[Pagina.PaginaName + "SociosCadastrar"] as List<Socio>;

            var socio = listSociosSession.Where(item => item.CPF.Equals(cpf)).ToList()[0];

            listSociosSession.Remove(socio);

            Session[Pagina.PaginaName + "SociosCadastrar"] = listSociosSession;
        }

        protected void cbVerifDadosSocios_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            e.Result = VerificarSeDadosDosSociosEstaoPreenchidos();
        }

        protected void glBairro_DataBinding(object sender, EventArgs e)
        {
            if (glLogradouro.Value != null)
            {
                var listBairros = Singleton<BairroBLL>.Instance.getBairroLogradouros(Convert.ToInt32(glLogradouro.Value));

                if (listBairros != null && listBairros.Count > 0)
                    glBairro.DataSource = listBairros;
                else
                    glBairro.DataSource = Singleton<BairroBLL>.Instance.Select("Descricao");
            };
        }

        protected void gridLkpBairroEdicaoSocio_DataBinding(object sender, EventArgs e)
        {
            if (gridLkpLogradouroEdicaoSocio.Value != null)
            {
                var listBairros = Singleton<BairroBLL>.Instance.getBairroLogradouros(Convert.ToInt32(gridLkpLogradouroEdicaoSocio.Value));

                if (listBairros != null && listBairros.Count > 0)
                    gridLkpBairroEdicaoSocio.DataSource = listBairros;
                else
                    gridLkpBairroEdicaoSocio.DataSource = Singleton<BairroBLL>.Instance.Select("Descricao");
            };
        }

        public bool VerificaSeCpfDosSociosEstaoPreenchidos()
        {
            for (int i = 0; i < gvSocios.VisibleRowCount; i++)
            {
                var cpf = gvSocios.GetRowValues(i, "CPF");
                if (cpf == null || cpf.ToString().Equals(""))
                    return false;
            }

            return true;
        }
    }
}