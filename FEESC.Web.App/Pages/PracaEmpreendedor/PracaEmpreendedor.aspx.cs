using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.BLL.WSEmail;
using FEESC.Model;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Regin;
using FEESC.Model.BLL.Regin.Retorno;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Regin;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.Enums;
using FEESC.Web.App.Pages.PracaEmpreendedor.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace FEESC.Web.App.Pages.PracaEmpreendedor
{
    public partial class PracaEmpreendedor : System.Web.UI.Page
    {
        public string PaginaName = "PracaEmpreendedor";

        private string numeroConsulta = "";

        //public RetornoUsuario RetornoUsuarioMensagem { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            //Se tem algum parametro de url com id de um boletim, é por que é para ser carregado um boletim para rascunho
            //Também é verificado se a ViewState está nula, se estiver é por que nenhum boletim foir carregado ainda
            //se a ViewState não estiver nula, estão é por que ja foi carregado um boletim, então o mesmo não pode ser carregado novamente
            if (Request.Params["idbl"] != null && ViewState["PRACA_EMP_ID_BOLETIM_RASCUNHO_CARREGADO"] == null)
            {
                var idBoletim = Convert.ToInt32(Request.Params["idbl"]);
                var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);
                CarregarBoletimRascunho(boletim);

                if (boletim.Consulta != null)
                    numeroConsulta = boletim.Consulta.NumeroConsulta;

                //btSalvarComoRascunho.Text = "Salvar rascunho";

                ViewState["PRACA_EMP_ID_BOLETIM_RASCUNHO_CARREGADO"] = idBoletim;
            }
            else if (Request.Params["idbl"] == null && ViewState["PRACA_EMP_ID_BOLETIM_RASCUNHO_CARREGADO"] == null)
            {
                numeroConsulta = UCPracaEmpNrConsultaViabilidade.RetornarNumeroConsulta();
            }


            if (Singleton<PessoaLogada>.Instance.GetPessoaLogada() == null && Session["Contador"] == null)
                Response.Redirect("~/Default.aspx");
        }

        public string RetornarNumeroConsultaViabilidade()
        {
            return UCPracaEmpNrConsultaViabilidade.RetornarNumeroConsulta();
        }

        public int RetornaTipoServico()
        {
            return UCPracaEmpNrConsultaViabilidade.RetornaTipoServico();
        }

        public string RetornaCmcInformado()
        {
            return UCPracaEmpCadastroInfoBasico.RetornaCmcInformado();
        }

        protected void callbackGravar_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var transaction = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();
            int idGerado = 0;
            var cnpjUsado = "";
            try
            {
                var boletim = new BcBoletimInformacaoBLL.GravarBoletimParam();

                //#### ambiente de Publicacao
                boletim.AmbienteDePublicacao = boletim.VerificaAmbienteDePublicacao();

                boletim.NumeroConsulta = UCPracaEmpNrConsultaViabilidade.RetornarNumeroConsulta();
                var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

                if (pessoaLogada != null)
                    boletim.IdPessoaCadastro = pessoaLogada.Id;
                else if (Session["Contador"] != null)
                    boletim.IdPessoaCadastro = (Session["Contador"] as ViPessoaTodasCDL).Id;

                UCPracaEmpCadastroInfoBasico.RetornarInformacoes(boletim);

                cnpjUsado = boletim.CpfCnpj;

                var contrib = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPjPorCpfCnpj(boletim.CpfCnpj);

                if ((boletim.TipoServico != (int)BcBoletimTipoServico.Inclusao) && (boletim.TipoServico != (int)BcBoletimTipoServico.Reativacao))
                    boletim.Cmc = contrib.Cmc;

                if (boletim.TipoServico == 1 && contrib != null)
                    throw new PracaEmpreendedorException("Este estabelecimento (" + UCPracaEmpCadastroInfoBasico.RetornaCpfCnpjInformado() + ") já está inscrito na Prefeitura Municipal de Blumenau sob o CMC " + contrib.Cmc.Trim() + ".");

                UCPracaEmpEndereco.RetornarInformacoes(boletim, true);
                UCPracaEmpContador.RetornarInformacoes(boletim, true);
                UCPracaEmpCNAEs.RetornarInformacoes(boletim);
                UCPracaEmpSocios.RetornarInformacoes(boletim, true);
                UCPracaEmpEnderecoCorrespondencia.RetornaInformacoes(boletim);

                if (boletim.Email.Equals(boletim.Contador.Email) && !boletim.CpfCnpj.Equals(boletim.Contador.CnpjCpf))
                    throw new PracaEmpreendedorException("O e-mail da empresa não pode ser igual ao do contador");

                if (boletim.TipoServico == 1 && Singleton<BcBoletimInformacaoBLL>.Instance.VerificaSeJaTemUmBoletimInscInicialAbertoParaCnpjInformado(boletim.CpfCnpj))
                    throw new PracaEmpreendedorException("Já existe um boletim de inclusão em aberto para este CNPJ.");

                if (boletim.TipoServico == 9 && !UCPracaEmpEndereco.VerificarSeEnderecoDaConsultaEPessoaSaoIguais(boletim, contrib))
                    throw new PracaEmpreendedorException("O endereço da empresa está diferente da consulta de viabilidade. Caso deseje alterar o endereço, utilizar o serviço de Alteração de Endereço e Atividade do BICIM.");

                if (RetornaTipoServico() != 9)
                {
                    var sociosValidos = UCPracaEmpSocios.VerificarSeDadosDosSociosEstaoPreenchidos();

                    if (!sociosValidos.Equals(""))
                        throw new PracaEmpreendedorException(sociosValidos);
                }

                idGerado = Singleton<BcBoletimInformacaoBLL>.Instance.GravarBoletim(boletim, transaction, false);
                transaction.Commit();

                //Enviar email para o contador e para o requerente
                //lembrar configuração no webConfig (ambiente_de_teste) em produção deve estar 'false';
                if (idGerado != 0 && transaction.WasCommitted)
                {
                    if (boletim.AmbienteDePublicacao == AmbienteDePublicacao.Orablu)
                    {
                        var emailPracaEmp = new EmailPracaEmpreendedor(Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idGerado));
                        emailPracaEmp.EnviaEmailAoGravarBoletim();
                    }
                }

                if (boletim.TipoServico != 1)
                    ASPxWebControl.RedirectOnCallback("PracaEmpreendedorDocumentos.aspx?b=" + new ClassUCrypt().Encrypt(idGerado + ""));
                else
                    e.Result = "id|" + new ClassUCrypt().Encrypt(idGerado + "");
            }
            catch (PracaEmpreendedorException ex)
            {
                if (!transaction.WasCommitted)
                    transaction.Rollback();

                e.Result = ex.Message;
            }
            catch (Exception ex)
            {
                var mensagem = "Erro ao tentar gravar boletim!!! Consulta usada: " + RetornarNumeroConsultaViabilidade() + ", CMC usado: " + RetornaCmcInformado() + ", tipo de serviço: " + RetornaTipoServico() + ", CNPJ: " + cnpjUsado;

                var token = Global.Log(mensagem, ex);

                if (!transaction.WasCommitted)
                    transaction.Rollback();

                //var mensagemRetorno = Notification.BICIM_Erro_Generico;

                e.Result = string.Format("{0} {1}", (Notification.BICIM_Erro_Generico).Mensagem, token.Token); //"Ops! Desculpe, algo inesperado aconteceu, tente novamente ou informe a Praça do Empreendedor. Código: " + token.Token;
            }
        }



        protected void cpTudo_Callback(object sender, CallbackEventArgsBase e)
        {
            try
            {
                if (e.Parameter.Equals("limpar_campos"))
                {
                    UCPracaEmpCadastroInfoBasico.LimparCampos();
                    UCPracaEmpContador.LimparCampos();
                    UCPracaEmpEndereco.LimparCampos();
                    Session[PaginaName + "SociosCadastrar"] = null;
                }
                else
                {
                    ViPessoaTodasCDL pessoa = null;
                    var protocoloRegin = UCPracaEmpCadastroInfoBasico.RetornaProtocoloViabilidadeInformado();
                    var cmc = Convert.ToInt32(UCPracaEmpCadastroInfoBasico.RetornaCmcInformado());
                    var cnpj = UCPracaEmpCadastroInfoBasico.RetornaCpfCnpjInformado().Replace("-", "").Replace(".", "").Replace("/", "").Trim();
                    var tipoServico = UCPracaEmpNrConsultaViabilidade.RetornaTipoServico();
                    var preencherPorCmc = Convert.ToBoolean(e.Parameter);
                    //var consulta = Singleton<CaConsultaBLL>.Instance.SelectByKey(numeroConsulta);


                    var legalizacaoRegin = string.IsNullOrEmpty(numeroConsulta) ?
                        Singleton<LegalizacaoReginBLL>.Instance.RetornarPorNumeroProtocolo(protocoloRegin) :
                        Singleton<LegalizacaoReginBLL>.Instance.RetornarPorConsultadeViabilidade(numeroConsulta);

                    var legalizacaoContadorRegin = legalizacaoRegin == null ?
                        Singleton<LegalizacaoReginContadorBLL>.Instance.RetornarPorConsultadeViabilidade(numeroConsulta) :
                        Singleton<LegalizacaoReginContadorBLL>.Instance.RetornarPorIdLegalizacao(legalizacaoRegin.Id);

                    var legalizacaoSociosRegin = legalizacaoRegin == null ?
                        Singleton<LegalizacaoReginSocioBLL>.Instance.RetornarPorConsultadeViabilidade(numeroConsulta) :
                        Singleton<LegalizacaoReginSocioBLL>.Instance.RetornarPorIdLegalizacao(legalizacaoRegin.Id);

                    var pedidoViabilidadeRegin = string.IsNullOrEmpty(numeroConsulta) ?
                        Singleton<PedidoViabilidadeReginBLL>.Instance.RetornarPorNumeroProtocolo(protocoloRegin) :
                        Singleton<PedidoViabilidadeReginBLL>.Instance.RetornarPorConsultadeViabilidade(numeroConsulta);



                    var protocoloReginTxt = pedidoViabilidadeRegin != null ? Singleton<ProtocoloReginBLL>.Instance.SelectByKey(pedidoViabilidadeRegin.IdProtocoloRegin) : null;
                    var protocoloLegalizacao = legalizacaoRegin != null ? Singleton<ProtocoloReginBLL>.Instance.SelectByKey(legalizacaoRegin.ProtocoloRegin.Id).Numero : "";

                    UCPracaEmpCadastroInfoBasico.DefineTextoProtocoloLegalizacao(protocoloLegalizacao);
                    UCPracaEmpCadastroInfoBasico.DefineTextoProtocoloViabilidade(protocoloReginTxt != null ? protocoloReginTxt.Numero : string.Empty);

                    
                    pessoa = legalizacaoRegin != null ? Singleton<ViPessoaTodasBLL>.Instance.SelectAtivo(legalizacaoRegin.CpfCnpj).FirstOrDefault() : null;

                    //REGIN se o tipo serviço for de alteração retorna cmc pelo cpfCnpj informado na legalização regin
                    if (legalizacaoRegin != null && (tipoServico == 4 || tipoServico == 5))
                    {
                        cmc = Convert.ToInt32(Singleton<ViPessoaTodasBLL>.Instance.SelectAtivo(legalizacaoRegin.CpfCnpj).FirstOrDefault().Cmc);
                    }

                    //Se o tipo de serviço for "Reativação", a variável cmc recebe 0 para que os dados não sejam preenchidos com o CMC
                    if (tipoServico == 6)
                        cmc = 0;



                    if (cmc != 0)
                    {
                        pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByCMC(cmc.ToString());

                        cmc = cmc == 0 ? Convert.ToInt32(pessoa.Cmc) : cmc;

                        if (pessoa == null)
                        {
                            Master.MostrarAvisoCallback("Não foi encontrado nenhuma pessoa com o CMC " + cmc, cpTudo);
                            btGravar.ClientEnabled = false;
                            //btSalvarComoRascunho.ClientEnabled = false;
                            return;
                        }

                        var pessoaPjContrib = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(pessoa.Id);

                        if (pessoaPjContrib == null)
                        {
                            Master.MostrarAvisoCallback("Esta pessoa não é uma jurídica contribuinte", cpTudo);
                            btGravar.ClientEnabled = false;
                            return;
                        }

                        if (pessoaPjContrib.IdPessoaSituacaoAlvara == 8)
                        {
                            Master.MostrarAvisoCallback("Este contribuinte está inativado, favor escolher a opção 'REATIVAÇÂO'.", cpTudo);
                            btGravar.ClientEnabled = false;
                            UCPracaEmpCadastroInfoBasico.LimparCampos();
                            UCPracaEmpContador.LimparCampos();
                            UCPracaEmpEndereco.LimparCampos();
                            Session[PaginaName + "SociosCadastrar"] = null;
                            return;
                        }

                        if (String.IsNullOrEmpty(pessoaPjContrib.CpfCnpj))
                        {
                            Master.MostrarAvisoCallback("Não existe um CNPJ cadastrado para este CMC, favor entrar em contato com a Praça do Empreendedor. Tel: (47) 3381-7981", cpTudo);
                            btGravar.ClientEnabled = false;
                            return;
                        }

                        var idsDosSociosComErros = Singleton<PessoaPjContSocioBLL>.Instance.VerificaSeHaInconsistenciasNosSociosPorCmcContribuinte(cmc);

                        if (idsDosSociosComErros.Count > 0)
                        {
                            string nomesSocios = "";
                            //var nomesDosSociosComErros = String.Join(", ", Singleton<PessoaBLL>.Instance.InstanciaListaPorId(idsDosSociosComErros).Select(item => item.Nome));

                            for (int i = 0; i < idsDosSociosComErros.Count; i++)
                            {
                                nomesSocios += (i + 1) + " - " + Singleton<PessoaBLL>.Instance.SelectByKey(idsDosSociosComErros[i]).Nome.ToUpper() + "<br/>";
                            }

                            Master.MostrarAvisoCallback("Há sócios sem CPF/CNPJ, para abrir um BICIM para o CMC " + cmc + ", é necessário atualizar os dados do(s) seguinte(s) sócio(s):<br/><br/>" + nomesSocios + "<br/>Entre em contato com a Praça do Empreendedor pelo telefone (47) 3381-7981 ou pelo e-mail pracadoempreendedor@blumenau.sc.gov.br para verificar o(s) cadastro(s).", cpTudo);
                            btGravar.ClientEnabled = false;
                            return;
                        }

                        if (preencherPorCmc)
                            UCPracaEmpCadastroInfoBasico.CarregarInformacoesBasicasPorCmc(legalizacaoRegin, pessoaPjContrib, tipoServico, numeroConsulta);
                    }

                    if (!preencherPorCmc)
                        UCPracaEmpCadastroInfoBasico.CarregarInformacoesBasicasPorConsulta(numeroConsulta);
                    var cnpjLegalizacao = legalizacaoContadorRegin != null ? legalizacaoContadorRegin.CpfCnpj : cnpj;

                    UCPracaEmpContador.PreencherContador(cmc, preencherPorCmc, cnpjLegalizacao);
                    UCPracaEmpEndereco.CarregarEndereco(numeroConsulta, cmc, preencherPorCmc, tipoServico);
                    UCPracaEmpCNAEs.PreencherGridCnaes();

                    if (legalizacaoSociosRegin != null && legalizacaoSociosRegin.Count > 0)
                    {
                        UCPracaEmpSocios.PreencherSocios(legalizacaoSociosRegin);
                    }
                    else
                    {
                        UCPracaEmpSocios.PreencherSocios(cmc);
                    }

                    btGravar.ClientEnabled = true;
                    //btSalvarComoRascunho.ClientEnabled = true;
                }
            }
            catch (Exception ex)
            {
                var mensagem = ex.Message;

                var token = Global.Log(mensagem, ex);

                Master.FPopupMensagem1.ApresentarMensagemCallback(string.Format(ex.Message + "Token de erro: {0}", token), cpTudo);

            }

        }

        /// <summary>
        /// Retirado rascunho - 4656
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        protected void callbackSalvarComoRascunho_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            //Verificar se os dados mínimos dos sócios estão preenchidos
            //if (!UCPracaEmpSocios.VerificaSeCpfDosSociosEstaoPreenchidos())
            //{
            //    e.Result = "Ops! Desculpe mas você precisa preencher o CPF de todos os sócios para gravar um boletim como rascunho.";
            //    return;
            //}

            //var transaction = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();
            //int idGerado = 0;
            //var cnpjUsado = "";
            //try
            //{
            //    var boletim = new BcBoletimInformacaoBLL.GravarBoletimParam();
            //    boletim.NumeroConsulta = UCPracaEmpNrConsultaViabilidade.RetornarNumeroConsulta();
            //    var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            //    if (pessoaLogada != null)
            //        boletim.IdPessoaCadastro = pessoaLogada.Id;
            //    else if (Session["Contador"] != null)
            //        boletim.IdPessoaCadastro = (Session["Contador"] as ViPessoaTodasCDL).Id;

            //    UCPracaEmpCadastroInfoBasico.RetornarInformacoes(boletim);
            //    UCPracaEmpEndereco.RetornarInformacoes(boletim, false);
            //    UCPracaEmpContador.RetornarInformacoes(boletim, false);
            //    UCPracaEmpCNAEs.RetornarInformacoes(boletim);
            //    UCPracaEmpSocios.RetornarInformacoes(boletim, false);
            //    UCPracaEmpEnderecoCorrespondencia.RetornaInformacoes(boletim);

            //    cnpjUsado = boletim.CpfCnpj;

            //    idGerado = Singleton<BcBoletimInformacaoBLL>.Instance.GravarBoletim(boletim, transaction, true);

            //    //Se foi carregado um boletim, então deleta este rascunho para gravar o novo, isto seria a mesma coisa que salvar o rascunho novamente
            //    if (ViewState["PRACA_EMP_ID_BOLETIM_RASCUNHO_CARREGADO"] != null)
            //    {
            //        Singleton<BcBoletimInformacaoBLL>.Instance.DeletarBoletim(Convert.ToInt32(ViewState["PRACA_EMP_ID_BOLETIM_RASCUNHO_CARREGADO"]), transaction);
            //    }

            //    transaction.Commit();
            //}
            //catch (PracaEmpreendedorException ex)
            //{
            //    if (!transaction.WasCommitted)
            //        transaction.Rollback();

            //    e.Result = ex.Message;
            //}
            //catch (Exception ex)
            //{
            //    var mensagem = "Erro ao tentar gravar boletim como rascunho!!! Consulta usada: " + RetornarNumeroConsultaViabilidade() + ", CMC usado: " + RetornaCmcInformado() + ", tipo de serviço: " + RetornaTipoServico() + ", CNPJ: " + cnpjUsado;

            //    var token = Global.Log(mensagem, ex);

            //    if (!transaction.WasCommitted)
            //        transaction.Rollback();

            //    //var testeerro = Notification.BICIM_Erro_Generico;
            //    //e.Result = "Ops! Desculpe, algo inesperado aconteceu, tente novamente ou informe a Praça do Empreendedor. Código: " + token.Token;

            //    e.Result = string.Format("{0} {1}", (Notification.BICIM_Erro_Generico).Mensagem, token.Token);
            //}

            Master.MostrarAvisoCallback("Não é mais possivel gravar rascunhos.", source as ASPxWebControl);
        }

        private void CarregarBoletimRascunho(BcBoletimInformacaoCDL boletim)
        {
            UCPracaEmpNrConsultaViabilidade.PreencherCamposComBoletimRascunho(boletim);
            UCPracaEmpCadastroInfoBasico.CarregarInformacoesBasicasBoletimRascunho(boletim);
            UCPracaEmpEndereco.CarregarEnderecoBoletimRascunho(boletim);
            UCPracaEmpEnderecoCorrespondencia.CarregarEnderecoCorrespBoletimRascunho(boletim);
            UCPracaEmpContador.CarregarContadorBoletimRascunho(boletim);
            UCPracaEmpCNAEs.PreencherGridCnaes();
            UCPracaEmpSocios.CarregarSociosBoletimRascunho(boletim);
        }
    }
}