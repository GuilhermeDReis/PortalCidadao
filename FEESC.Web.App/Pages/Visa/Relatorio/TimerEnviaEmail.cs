using FEESC.Framework;
using FEESC.Framework.DAL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using System.Web;
using FEESC.Web.App.WsEmail;

namespace FEESC.Web.App.Pages.Visa.Relatorio
{
    public sealed class TimerEnviaEmail
    {
        private Timer _timer;
        private object _lock = new object();

        private static TimerEnviaEmail _instance;

        public static TimerEnviaEmail Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new TimerEnviaEmail();
                return _instance;
            }
        }

        private TimerEnviaEmail()
        { }

        public void Iniciar()
        {
            if (_timer != null)
                return;

            _timer = new Timer(600000);
            //_timer = new Timer(60);
            _timer.Elapsed += new ElapsedEventHandler(_timer_Elapsed);
            _timer.Start();
        }

        void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            lock (_lock)
            {
                //Enviar email somente em ambiente oficial!
                if (System.Configuration.ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString.Contains("ORABLU"))
                {
                    if (DateTime.Now.Hour == 4)
                    {
                        var lista = CarregarListaEmail();
                        var reenvios = CarregaProcessosComAnalisesRepSemReenvio();
                        var naoPagos = DateTime.Now.Day == 10 || DateTime.Now.Day == 20 ? CarregarListaProcessosNaoPagosAguardandoEmissao() : new List<ProcessoCDL>();
                        var multasNaoPagas = CarregaMultasPendentes();
                        EnviaEmails((List<ProcessoCDL>)lista, (List<ProcessoCDL>)reenvios, (List<ProcessoCDL>)naoPagos, (List<Hashtable>)multasNaoPagas);
                    }
                }
            }
        }

        private IList<Hashtable> CarregaMultasPendentes()
        {
            return Singleton<ProcessoBLL>.Instance.RetornaMultasPendentesSession();
        }

        private IList<ProcessoCDL> CarregaProcessosComAnalisesRepSemReenvio()
        {
            return Singleton<ProcessoBLL>.Instance.RetornaProcessosIndeferidosNaoReenviados();
        }

        private IList<ProcessoCDL> CarregarListaEmail()
        {
            return Singleton<ProcessoBLL>.Instance.RetornarProcessoSemEnvioDeDocNaDataSession(DateTime.Now.AddDays(-10));
        }

        private IList<ProcessoCDL> CarregarListaProcessosNaoPagosAguardandoEmissao()
        {
            return Singleton<ProcessoBLL>.Instance.RetornaProcessosNaoPagosAguardandoEmissaoSession();
        }

        public string retornaEmail(int idPessoa)
        {
            string email;
            var pessoa = Singleton<PessoaBLL>.Instance.RetornarPessoaSession(idPessoa);
            switch (pessoa.PessoaTipo)
            {
                case 1: email = Singleton<PessoaPfBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                case 2: email = Singleton<PessoaPjBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                case 3: email = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                case 4: email = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
                default: email = Singleton<ViPessoaTodasBLL>.Instance.RetornarPessoaSession(pessoa.Id).Email;
                    break;
            }

            return email;
        }

        public void EnviaEmails(List<ProcessoCDL> lista, List<ProcessoCDL> listaProcAguardandoReenvio, List<ProcessoCDL> listaProcAguardandoEmissaoNaoPago, List<Hashtable> listaMultaNaoPaga)
        {
            ParametroEnvioEmail parametroEmail = new ParametroEnvioEmail();

            try
            {
                #region Processos nunca enviados
                foreach (var item in lista)
                {
                    ArrayOfString destinoComCont = new ArrayOfString();
                    ArrayOfString destinoSemCont = new ArrayOfString();
                    var pessoa = Singleton<PessoaBLL>.Instance.RetornarPessoaSession(item.IdPessoa);
                    destinoComCont.Add(retornaEmail(pessoa.Id));
                    destinoSemCont.Add(retornaEmail(pessoa.Id));
                    var tpProc = Singleton<TipoProcessoBLL>.Instance.RetornarTipoProcessoSession(item.Numero, item.Exercicio);
                    if (tpProc == null)
                        continue;
                    string tipoProcMenu = "";
                    switch (tpProc.Id)
                    {
                        case 123: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 2: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 3: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 42: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 7: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 10: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 61: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 29: tipoProcMenu = "Licença de Transporte";
                            break;
                        case 12: tipoProcMenu = "Licença de Transporte";
                            break;
                        case 21: tipoProcMenu = "Licença de Transporte";
                            break;
                        case 102: tipoProcMenu = "Licença de Transporte";
                            break;
                    }
                    string[] semanaTeste = new string[2];
                    semanaTeste[0] = "tuane@feesc.org.br";
                    semanaTeste[1] = "lucas@feesc.org.br";
                    switch (pessoa.PessoaTipo)
                    {
                        case 3: var pesPfCon = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                            if (!String.IsNullOrEmpty(pesPfCon.CmcContador))
                            {
                                destinoComCont.Add(retornaEmail(Singleton<PessoaBLL>.Instance.RetornarPessoaPorCmcSession(Convert.ToInt32(pesPfCon.CmcContador)).Id));
                            }
                            break;
                        case 4: var pesPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                            if (pesPjCont.IdPessoaContador != null && pesPjCont.IdPessoaContador > 0)
                            {
                                destinoComCont.Add(retornaEmail(Convert.ToInt32(pesPjCont.IdPessoaContador)));
                            }
                            break;
                    }
                    //Validação se tem email
                    if (destinoComCont.Any())
                    {
                        //Se not any então nao tem email, ignorar esse envio
                        if (!destinoComCont.Where(e => !string.IsNullOrEmpty(e)).Any())
                            return;
                    }
                    else
                        return;

                    parametroEmail = new ParametroEnvioEmail
                    {
                        Assunto = "O processo de " + tpProc.Nome + " " + item.Numero + "/" + item.Exercicio + " - " + pessoa.Nome + " está aguardando o envio da documentação.",
                        Mensagem = @"
	                            <div style='font-family:Arial'>
		                            <strong>O processo de " + tpProc.Nome + " " + item.Numero + "/" + item.Exercicio + " - " + pessoa.Nome + @" está aguardando o envio da documentação</strong>
		                            <br/>
		                            <p>Este é um e­-mail automático, por favor não responda.</p>
		                            <strong>O processo abaixo foi aberto há 10 dias e está aguardando o envio da documentação necessária para que possa ser analisado. </strong>
		                            <a>Caso já tenha enviado a documentação, certifique-se de que você solicitou análise da documentação (ver passo 8 das orientações abaixo).</a>
		                            <br />
		                            <p>Abaixo estão as informações sobre o processo, e os passos necessários para anexar a documentação ao processo e solicitar análise.</p>
		                            <table align='center' border='1' style='text-align: justify;border-color: black;border-spacing: 0;'>
			                            <tr>
				                            <td width='170px'>
					                            <a>Número: </a>
				                            </td>
				                            <td width='350px'>
					                            <strong> " + item.Numero + "/" + item.Exercicio + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Requerente: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Nome + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Assunto: </a>
				                            </td>
				                            <td>
					                            <strong> " + tpProc.Nome + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Data de abertura: </a>
				                            </td>
				                            <td>
					                            <strong> " + string.Format("{0:dd/MM/yyyy}", item.DataAbertura) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CPF/CNPJ: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.CpfCnpj + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CMC: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Cmc + @" </strong>
				                            </td>
			                            </tr>
		                            </table>
		                            <br/>
		                            <p>Para dar continuidade ao processo é necessário que a documentação solicitada seja anexada ao processo e seja solicitada análise da documentação. Caso a documentação não seja anexada em até 90 dias a partir da data da abertura do processo, este será cancelado.</p>
		                            <p>Veja abaixo os passos para anexar a documentação necessária:</p>
			                            <p>1. Acesse o portal do cidadão em <a href='http://www.blumenau.sc.gov.br/cidadao'>www.blumenau.sc.gov.br/cidadao</a>.</p>
			                            <p>2. Informe o seu usuário e senha.</p>
                                        <p>3. Se você estiver logado como contador, informe o CNPJ, CPF ou CMC para o qual deseja efetuar o envio de arquivos.</p>
			                            <p>4. Clique no menu lateral <b>" + tipoProcMenu + @".</b></p>
			                            <p>5. Localize o seu processo na lista, e clique na seta localizada do lado esquerdo da lista para visualizar mais opções para o processo.</p>
			                            <p>6. Clique na opção <b>enviar arquivos</b>, você será então redirecionado para uma página que mostra a documentação solicitada para o processo.</p>
			                            <p>7. Ao lado do documento a ser enviado clique no link <b>enviar arquivos</b>, localize o arquivo que deseja anexar ao processo e em seguida clique em enviar.</p>
			                            <p>8. Após anexar toda a documentação, clique no botão <b>solicitar análise de documentação</b> localizado abaixo da lista de documentos.</p>
		                            <br/>
		                            <a>Atenciosamente,</a>
		                            <br/>
		                            <strong>Vigilância Sanitária</strong>
	                            </div>",
                        Remetente = "egoverno@blumenau.sc.gov.br",
                        Destinatarios = String.IsNullOrEmpty(destinoComCont[1]) ? destinoSemCont : destinoComCont,
                        Anexos = null
                    };

                    EnviarEmail(parametroEmail);

                }
                #endregion
                #region Processos aguardando reenvio
                foreach (var itemReenvio in listaProcAguardandoReenvio)
                {
                    ArrayOfString destinoComCont = new ArrayOfString();
                    ArrayOfString destinoSemCont = new ArrayOfString();
                    var pessoa = Singleton<PessoaBLL>.Instance.RetornarPessoaSession(itemReenvio.IdPessoa);
                    destinoComCont.Add(retornaEmail(pessoa.Id));
                    destinoSemCont.Add(retornaEmail(pessoa.Id));
                    var tpProc = Singleton<TipoProcessoBLL>.Instance.RetornarTipoProcessoSession(itemReenvio.Numero, itemReenvio.Exercicio);
                    if (tpProc == null)
                        continue;
                    string tipoProcMenu = "";
                    switch (tpProc.Id)
                    {
                        case 123: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 2: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 3: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 42: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 7: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 10: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 61: tipoProcMenu = "Alvará Sanitário";
                            break;
                        case 29: tipoProcMenu = "Licença de Transporte";
                            break;
                        case 12: tipoProcMenu = "Licença de Transporte";
                            break;
                        case 21: tipoProcMenu = "Licença de Transporte";
                            break;
                        case 102: tipoProcMenu = "Licença de Transporte";
                            break;
                    }
                    string[] semanaTeste = new string[2];
                    semanaTeste[0] = "tuane@feesc.org.br";
                    semanaTeste[1] = "lucas@feesc.org.br";
                    switch (pessoa.PessoaTipo)
                    {
                        case 3: var pesPfCon = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                            if (!String.IsNullOrEmpty(pesPfCon.CmcContador))
                            {
                                destinoComCont.Add(retornaEmail(Singleton<PessoaBLL>.Instance.RetornarPessoaPorCmcSession(Convert.ToInt32(pesPfCon.CmcContador)).Id));
                            }
                            break;
                        case 4: var pesPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                            if (pesPjCont.IdPessoaContador != null && pesPjCont.IdPessoaContador > 0)
                            {
                                destinoComCont.Add(retornaEmail(Convert.ToInt32(pesPjCont.IdPessoaContador)));
                            }
                            break;
                    }

                    //Validação se tem email
                    if (destinoComCont.Any())
                    {
                        //Se not any então nao tem email, ignorar esse envio
                        if (!destinoComCont.Where(e => !string.IsNullOrEmpty(e)).Any())
                            return;
                    }
                    else
                        return;

                    parametroEmail = new ParametroEnvioEmail
                    {
                        Assunto = "O processo de " + tpProc.Nome + " " + itemReenvio.Numero + "/" + itemReenvio.Exercicio + " - " + pessoa.Nome + " está aguardando o envio da documentação.",
                        Mensagem = @"
	                            <div style='font-family:Arial'>
		                            <strong>O processo de " + tpProc.Nome + " " + itemReenvio.Numero + "/" + itemReenvio.Exercicio + " - " + pessoa.Nome + @" está aguardando o envio da documentação</strong>
		                            <br/>
		                            <p>Este é um e­-mail automático, por favor não responda.</p>
		                            <strong>Um ou mais documentos do processo abaixo foram reprovados e/ou foram solicitados novos documentos. A solicitação foi feita há 10 dias e está aguardando o reenvio da documentação necessária para que possa ser analisado novamente. </strong>
		                            <a>Caso já tenha enviado a documentação, certifique-se de que você solicitou análise da documentação (ver passo 8 das orientações abaixo).</a>
		                            <br />
		                            <p>Abaixo estão as informações sobre o processo, e os passos necessários para anexar a documentação ao processo e solicitar análise.</p>
		                            <table align='center' border='1' style='text-align: justify;border-color: black;border-spacing: 0;'>
			                            <tr>
				                            <td width='170px'>
					                            <a>Número: </a>
				                            </td>
				                            <td width='350px'>
					                            <strong> " + itemReenvio.Numero + "/" + itemReenvio.Exercicio + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Requerente: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Nome + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Assunto: </a>
				                            </td>
				                            <td>
					                            <strong> " + tpProc.Nome + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Data de abertura: </a>
				                            </td>
				                            <td>
					                            <strong> " + string.Format("{0:dd/MM/yyyy}", itemReenvio.DataAbertura) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CPF/CNPJ: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.CpfCnpj + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CMC: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Cmc + @" </strong>
				                            </td>
			                            </tr>
		                            </table>
		                            <br/>
		                            <p>Para dar continuidade ao processo é necessário que a documentação solicitada seja anexada ao processo e seja solicitada análise da documentação. Caso a documentação não seja anexada em até 90 dias a partir da data da abertura do processo, este será cancelado.</p>
		                            <p>Veja abaixo os passos para anexar a documentação necessária:</p>
			                            <p>1. Acesse o portal do cidadão em <a href='http://www.blumenau.sc.gov.br/cidadao'>www.blumenau.sc.gov.br/cidadao</a>.</p>
			                            <p>2. Informe o seu usuário e senha.</p>
                                        <p>3. Se você estiver logado como contador, informe o CNPJ, CPF ou CMC para o qual deseja efetuar o envio de arquivos.</p>
			                            <p>4. Clique no menu lateral <b>" + tipoProcMenu + @".</b></p>
			                            <p>5. Localize o seu processo na lista, e clique na seta localizada do lado esquerdo da lista para visualizar mais opções para o processo.</p>
			                            <p>6. Clique na opção <b>enviar arquivos</b>, você será então redirecionado para uma página que mostra a documentação solicitada para o processo.</p>
			                            <p>7. Ao lado do documento a ser enviado clique no link <b>enviar arquivos</b>, localize o arquivo que deseja anexar ao processo e em seguida clique em enviar.</p>
			                            <p>8. Após anexar toda a documentação, clique no botão <b>solicitar análise de documentação</b> localizado abaixo da lista de documentos.</p>
		                            <br/>
		                            <a>Atenciosamente,</a>
		                            <br/>
		                            <strong>Vigilância Sanitária</strong>
	                            </div>",
                        Remetente = "egoverno@blumenau.sc.gov.br",
                        Destinatarios = String.IsNullOrEmpty(destinoComCont[1]) ? destinoSemCont : destinoComCont,
                        Anexos = null
                    };

                    EnviarEmail(parametroEmail);

                    GravarHistorioEnvioEmail(parametroEmail, itemReenvio.Id, null);

                }
                #endregion
                #region Processos aguardando pagamento para emissão
                foreach (var itemReenvio in listaProcAguardandoEmissaoNaoPago)
                {
                    ArrayOfString destinoComCont = new ArrayOfString();
                    ArrayOfString destinoSemCont = new ArrayOfString();
                    var pessoa = Singleton<PessoaBLL>.Instance.RetornarPessoaSession(itemReenvio.IdPessoa);
                    destinoComCont.Add(retornaEmail(pessoa.Id));
                    destinoSemCont.Add(retornaEmail(pessoa.Id));
                    var tpProc = Singleton<TipoProcessoBLL>.Instance.RetornarTipoProcessoSession(itemReenvio.Numero, itemReenvio.Exercicio);
                    if (tpProc == null)
                        continue;
                    string[] semanaTeste = new string[2];
                    semanaTeste[0] = "tuane@feesc.org.br";
                    semanaTeste[1] = "lucas@feesc.org.br";
                    switch (pessoa.PessoaTipo)
                    {
                        case 3: var pesPfCon = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                            if (!String.IsNullOrEmpty(pesPfCon.CmcContador))
                            {
                                destinoComCont.Add(retornaEmail(Singleton<PessoaBLL>.Instance.RetornarPessoaPorCmcSession(Convert.ToInt32(pesPfCon.CmcContador)).Id));
                            }
                            break;
                        case 4: var pesPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                            if (pesPjCont.IdPessoaContador != null && pesPjCont.IdPessoaContador > 0)
                            {
                                destinoComCont.Add(retornaEmail(Convert.ToInt32(pesPjCont.IdPessoaContador)));
                            }
                            break;
                    }

                    //Validação se tem email
                    if (destinoComCont.Any())
                    {
                        //Se not any então nao tem email, ignorar esse envio
                        if (!destinoComCont.Where(e => !string.IsNullOrEmpty(e)).Any())
                            return;
                    }
                    else
                        return;

                    parametroEmail = new ParametroEnvioEmail
                   {
                       Assunto = "O processo de " + tpProc.Nome + " " + itemReenvio.Numero + "/" + itemReenvio.Exercicio + " - " + pessoa.Nome + " ainda contém taxas pendentes.",
                       Mensagem = @"
	                            <div style='font-family:Arial'>
		                            <strong>O processo de " + tpProc.Nome + " " + itemReenvio.Numero + "/" + itemReenvio.Exercicio + " - " + pessoa.Nome + @" ainda contém taxas pendentes</strong>
		                            <br/>
		                            <p>Este é um e­-mail automático, por favor não responda.</p>
		                            <strong>Uma ou mais taxas do processo abaixo ainda estão pendentes aguardando pagamento. Favor retirar os Boletos através do Portal do Cidadão e executar o pagamento, para o processo seguir em frente. </strong>
		                            <a>Caso já tenha executado o pagamento das taxas, certifique-se de que não existem novas taxas (ver as orientações abaixo).</a>
		                            <br />
		                            <p>Abaixo estão as informações sobre o processo.</p>
		                            <table align='center' border='1' style='text-align: justify;border-color: black;border-spacing: 0;'>
			                            <tr>
				                            <td width='170px'>
					                            <a>Número: </a>
				                            </td>
				                            <td width='350px'>
					                            <strong> " + itemReenvio.Numero + "/" + itemReenvio.Exercicio + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Requerente: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Nome + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Assunto: </a>
				                            </td>
				                            <td>
					                            <strong> " + tpProc.Nome + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Data de abertura: </a>
				                            </td>
				                            <td>
					                            <strong> " + string.Format("{0:dd/MM/yyyy}", itemReenvio.DataAbertura) + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CPF/CNPJ: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.CpfCnpj + @" </strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>CMC: </a>
				                            </td>
				                            <td>
					                            <strong> " + pessoa.Cmc + @" </strong>
				                            </td>
			                            </tr>
		                            </table>
		                            <br/>
		                            <p>Veja abaixo os passos para anexar a documentação necessária:</p>
			                            <p>1. Acesse o portal do cidadão em <a href='http://www.blumenau.sc.gov.br/cidadao'>www.blumenau.sc.gov.br/cidadao</a>.</p>
			                            <p>2. Informe o seu usuário e senha.</p>
                                        <p>3. Se você estiver logado como contador, informe o CNPJ, CPF ou CMC para o qual deseja efetuar o envio de arquivos.</p>
			                            <p>4. Na secção Vigilância Sanitária, no menu lateral clique em <b>taxas.</b></p>
			                            <p>5. Localize a(as) taxas refetentes ao seu processo na lista, e clique no icone localizado ao lado direito de cada item da lista para imprimir o boleto.</p>
		                            <br/>
		                            <a>Atenciosamente,</a>
		                            <br/>
		                            <strong>Vigilância Sanitária</strong>
	                            </div>",
                       Remetente = "egoverno@blumenau.sc.gov.br",
                       Destinatarios = String.IsNullOrEmpty(destinoComCont[1]) ? destinoSemCont : destinoComCont,
                       Anexos = null
                   };

                    EnviarEmail(parametroEmail);

                    GravarHistorioEnvioEmail(parametroEmail, itemReenvio.Id, null);
                }
                #endregion
                #region Multas não pagas
                foreach (var multa in listaMultaNaoPaga)
                {
                    ArrayOfString destinoComCont = new ArrayOfString();
                    ArrayOfString destinoSemCont = new ArrayOfString();
                    var pessoa = Singleton<PessoaBLL>.Instance.RetornarPessoaSession(Convert.ToInt32(multa["ID_PESSOA"]));
                    destinoComCont.Add(retornaEmail(pessoa.Id));
                    destinoSemCont.Add(retornaEmail(pessoa.Id));
                    string[] semanaTeste = new string[2];
                    semanaTeste[0] = "tuane@feesc.org.br";
                    semanaTeste[1] = "lucas@feesc.org.br";
                    switch (pessoa.PessoaTipo)
                    {
                        case 3: var pesPfCon = Singleton<PessoaPfContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                            if (!String.IsNullOrEmpty(pesPfCon.CmcContador))
                            {
                                destinoComCont.Add(retornaEmail(Singleton<PessoaBLL>.Instance.RetornarPessoaPorCmcSession(Convert.ToInt32(pesPfCon.CmcContador)).Id));
                            }
                            break;
                        case 4: var pesPjCont = Singleton<PessoaPjContribuinteBLL>.Instance.RetornarPessoaSession(pessoa.Id);
                            if (pesPjCont.IdPessoaContador != null && pesPjCont.IdPessoaContador > 0)
                            {
                                destinoComCont.Add(retornaEmail(Convert.ToInt32(pesPjCont.IdPessoaContador)));
                            }
                            break;
                    }

                    //Validação se tem email
                    if (destinoComCont.Any())
                    {
                        //Se not any então nao tem email, ignorar esse envio
                        if (!destinoComCont.Where(e => !string.IsNullOrEmpty(e)).Any())
                            return;
                    }
                    else
                        return;

                    parametroEmail = new ParametroEnvioEmail
                   {
                       Assunto = "Pendência de pagamento de multa na Vigilância Sanitária de Blumenau",
                       Mensagem = @"
	                            <div style='font-family:Arial'>
		                            <strong>Verificamos em nossos registros atraso no pagamento da(s) operação(ões) abaixo listadas.</strong>
		                            <br/>
		                            <br />
		                            <table align='center' border='1' style='text-align: justify;border-color: black;border-spacing: 0;'>
			                            <tr>
				                            <td width='170px'>
					                            <a>Número: </a>
				                            </td>
				                            <td width='350px'>
					                            <strong> " + multa["PROCESSO"] + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Data de vencimento: </a>
				                            </td>
				                            <td>
					                            <strong> " + Convert.ToDateTime(multa["DATA_VENCIMENTO"]) + @"</strong>
				                            </td>
			                            </tr>
			                            <tr>
				                            <td>
					                            <a>Valor: </a>
				                            </td>
				                            <td>
					                            <strong> " + Convert.ToDouble(multa["VALOR"]) + @" </strong>
				                            </td>
			                            </tr>
		                            </table>
		                            <br/>
		                            <p>Solicitamos a regularização da pendência.</p>
                                    <p>O não pagamento da infração resultará sanções legais, onde estaremos encaminhando a pendência para dívida ativa de controle do município.</p>
                                    <br/>
                                    <br/>
                                    <strong>Este é um e­-mail automático, por favor não responda.</strong>
		                            <br/>
		                            <a>Atenciosamente,</a>
		                            <br/>
		                            <strong>Vigilância Sanitária</strong>
	                            </div>",
                       Remetente = "egoverno@blumenau.sc.gov.br",
                       Destinatarios = String.IsNullOrEmpty(destinoComCont[1]) ? destinoSemCont : destinoComCont,
                       Anexos = null
                   };

                    EnviarEmail(parametroEmail);

                    GravarHistorioEnvioEmail(parametroEmail, Convert.ToInt32(multa["ID_MULTA"]), null);
                }
                #endregion
            }
            catch (Exception ex)
            {
                string msg = "Erro no envio automático de email do portal." + Newtonsoft.Json.JsonConvert.SerializeObject(parametroEmail);
                var token = Global.Log(msg.Count() > 1000 ? msg.Substring(0, 999) : msg, ex);
            }
        }


        private const string SU = "Feesc";
        private const string SP = "Yr7prDj=B3jwhuLWVR+C";

        private static void EnviarEmail(ParametroEnvioEmail parametroEmail)
        {
            bool emailsValidos = false;

            #region Validação dos emails dos destinatarios
            foreach (var destinatario in parametroEmail.Destinatarios)
            {
                emailsValidos = ValidarStringEmail(destinatario);
            }

            if (parametroEmail.DestinatariosCC != null)
                foreach (var destinatariosCC in parametroEmail.DestinatariosCC)
                {
                    emailsValidos = ValidarStringEmail(destinatariosCC);
                }

            if (parametroEmail.DestinatariosCCO != null)
                foreach (var destinatariosCCO in parametroEmail.DestinatariosCCO)
                {
                    emailsValidos = ValidarStringEmail(destinatariosCCO);
                }
            #endregion

            if (emailsValidos)
            {
                var array = new WsEmailLocal.ArrayOfString();
                array.AddRange(parametroEmail.Destinatarios.ToList());
                WsEmailLocal.ParametroEnvioEmail parametros = new WsEmailLocal.ParametroEnvioEmail()
                {
                    Assunto = parametroEmail.Assunto,
                    Mensagem = parametroEmail.Mensagem,
                    Remetente = parametroEmail.Remetente,
                    Destinatarios = array,
                    Anexos = null

                };


                //Chamado 4635 - Enviar somente em ambiente oficial
                if (System.Configuration.ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString.Contains("ORABLU"))
                {
                    try
                    {
                        Console.WriteLine(new WsEmailLocal.ServiceEnviarEmailSoapClient().EnviarEmail(SU, SP, parametros).Token.Token.ToString());
                    }
                    catch (Exception ex)
                    {
                        Global.Log("Erro email." + parametroEmail.Destinatarios.ToString(), ex);

                    }
                }
                //FEESC.Framework.BLL.EmailService.Enviar(parametroEmail);
            }
            else
                throw new Exception("Destinario(s) invalidos(s)");

        }

        private static bool ValidarStringEmail(string email)
        {
            try
            {
                //Verifica se nao tem caracteres estranhos
                System.Text.RegularExpressions.Regex rg = new System.Text.RegularExpressions.Regex(@"^[A-Za-z0-9](([_\.\-]?[a-zA-Z0-9]+)*)@([A-Za-z0-9]+)(([\.\-]?[a-zA-Z0-9]+)*)\.([A-Za-z]{2,})$");

                if (rg.IsMatch(email))
                {
                    //Caso MailAddress nao for valido gera um exception
                    var addr = new System.Net.Mail.MailAddress(email);
                    return addr.Address == email;
                }
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

        public void GravarHistorioEnvioEmail(ParametroEnvioEmail email, int idProcesso, int? idUsuarioLogado)
        {
            using (var session = ConnectionFactory.Instance().Session.OpenSession())
            {
                if (email.Destinatarios == null)
                    email.Destinatarios = new ArrayOfString();

                if (email.DestinatariosCC == null)
                    email.DestinatariosCC = new ArrayOfString();

                if (email.DestinatariosCCO == null)
                    email.DestinatariosCCO = new ArrayOfString();

                var historicoEnvioEmail = new VsHistoricoEnvioEmailCDL()
                {
                    Assunto = email.Assunto,
                    DataEnvio = DateTime.Now,
                    Destinatarios = String.Join(";", email.Destinatarios),
                    DestinatariosCc = String.Join(";", email.DestinatariosCC),
                    DestinatariosCco = String.Join(";", email.DestinatariosCCO),
                    IdProcesso = idProcesso,
                    IdUsuario = idUsuarioLogado,
                    Mensagem = email.Mensagem,
                    Remetente = email.Remetente
                };

                session.SaveOrUpdate(historicoEnvioEmail);
                if (email.Anexos != null)
                    foreach (var anexo in email.Anexos)
                    {
                        session.SaveOrUpdate(
                            new VsHistoricoEnvioEmailAnexoCDL()
                            {
                                Arquivo = anexo.Arquivo,
                                Nome = anexo.Nome,
                                IdHistoricoEnvioEmail = historicoEnvioEmail.Id
                            });
                    }
            }
        }
    }
}