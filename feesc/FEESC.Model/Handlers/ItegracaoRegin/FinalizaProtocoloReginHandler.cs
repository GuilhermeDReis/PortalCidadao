using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Geologia;
using FEESC.Model.CDL.Cartografia.Geologia;
using FEESC.Model.Commands.Input;
using FEESC.Model.Commands.Input.IntegracaoRegin;
using FEESC.Model.Commands.Output;
using FEESC.Model.Interfaces.Commands;
using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Erp;
using System.Web.UI;
using System.Web;
using FEESC.Model.BLL.Visa;
//using FEESC.Model.Handlers.ItegracaoRegin;
using FEESC.Model.BLL.Regin;
using FEESC.Model.Utils;
using FEESC.Model.CDL.Regin;
using FEESC.Model.BLL.Regin.Retorno;
using FEESC.Model.CDL.Regin.Retorno;



namespace FEESC.Model.Handlers
{
    public class FinalizaProtocoloReginHandler : ICommandHandler<FinalizaProtocoloReginCommand>
    {
        public ProtocoloReginRespostaBLL _repositorio;

        public ProtocoloReginAnaliseBLL _analises;

        public PedidoViabilidadeReginBLL _pedido;

        public FinalizaProtocoloReginHandler()
        {
            _repositorio = Singleton<ProtocoloReginRespostaBLL>.Instance;
            _analises = Singleton<ProtocoloReginAnaliseBLL>.Instance;
            _pedido = Singleton<PedidoViabilidadeReginBLL>.Instance;
        }

        public ICommandResult Handle(FinalizaProtocoloReginCommand command)
        {
            if (command != null)
            {
                // ESTE FINALIZA TEM Q FAZER A VERIFICAÇÃO DE TODAS AS  ANALISES SE OS STATUS ESTAO OK PARA DAI FINALIZAR.........
                var pedidoViabilidade = _pedido.RetornaPorCodigo(command.CodigoCriacaoConsulta);

                var retornoValidar = Validar(pedidoViabilidade);

                if (retornoValidar.Valido)
                {
                    _repositorio.FinalizarProtocolo(command.CodigoCriacaoConsulta);
                }

                if (!retornoValidar.Valido)
                    return new RegistraAnaliseReginCommandResult(true, "", " - Não foram feitas todas as analises ainda.", null);

                //// o correto seria separar o metodo da BLL e deixar as validações para fazer aqui no handler
                //// e nao estourar uma exception e sim uma notificação de erro.
                return new RegistraAnaliseReginCommandResult(true, string.Empty, "Análise Registrada com sucesso.", null);
            }

            return new RegistraAnaliseReginCommandResult(false, string.Empty, string.Empty, null);

        }

        //public ICommandResult RepescagemHandle(FinalizaProtocoloReginCommand command)
        //{
        //    ITransaction transacao = Singleton<ProtocoloReginAnaliseBLL>.Instance.CurrentSession.BeginTransaction();

        //    try
        //    {
        //        var protocolo = e.Parameter.Trim();

        //        //pegar a consulta por protocolo
        //        var consulta = Singleton<CaConsultaBLL>.Instance.RetornaConsultaPorProtocolo(protocolo);
        //        if (consulta == null)
        //        {
        //            hfLink.Set("erro", string.Format("Consulta de viabilidade nao encontrada com este número de protocolo - {0}.", protocolo));
        //        }
        //        else
        //        {
        //            // pega a resposta regin por protocolo
        //            //
        //            var resposta = Singleton<ProtocoloReginRespostaBLL>.Instance.RetornarRespostaPorProtocolo(protocolo);

        //            if (resposta == null)
        //            {
        //                hfLink.Set("erro", string.Format("Resposta nao encontrada com este número de protocolo - {0}.", protocolo));
        //                return;
        //            }

        //            if (resposta.FinalizarProcesso)
        //            {
        //                hfLink.Set("sucesso", string.Format("Processo - {0} -  Já foi finalizado!.", protocolo));
        //                return;
        //            }

        //            //pegar as interferencias
        //            var listaInterferencias = Singleton<CaConsultaInterferenciasBLL>.Instance.RetornaTodasInterferenciasConsulta(consulta.Id);
        //            //pegar as analises do regin
        //            var listaAnalises = Singleton<ProtocoloReginAnaliseBLL>.Instance.RetornarAnalisesPorProtocolo(protocolo);

        //            foreach (var inter in listaInterferencias)
        //            {
        //                if (inter.SituacaoInterferencia.Id == 7 || inter.SituacaoInterferencia.Id == 8)
        //                {
        //                    var tipoInter = inter.ZonaInterferencia.Id;
        //                    var analise = listaAnalises.Where(x => x.TipoAnalise == tipoInter.ToString());

        //                    if (analise.ToList().Count == 0)
        //                    {
        //                        //se nao encontrou nenhuma analise, pega a primeira com area 89 e define o tipo para este
        //                        var a = listaAnalises.Where(x => x.CodigoArea == 89 && x.Status == EnumStatusAnalise.Pendente && string.IsNullOrEmpty(x.TipoAnalise)).FirstOrDefault();

        //                        var statusAnalise = inter.SituacaoInterferencia.Id == 7 ? EnumStatusAnalise.Deferido : EnumStatusAnalise.Indeferido;
        //                        a.TipoAnalise = ((int)RetornaTipoAnalise(inter.ZonaInterferencia.Id.ToString())).ToString(); //RetornaTipoAnalise(inter.ZonaInterferencia.Id.ToString()).GetStringValue();

        //                        Singleton<ProtocoloReginAnaliseBLL>.Instance.AlterarStatusRegistroAnalise(a, statusAnalise, inter.Detalhes);
        //                    }
        //                    else
        //                    {
        //                        var statusAnalise = inter.SituacaoInterferencia.Id == 7 ? EnumStatusAnalise.Deferido : EnumStatusAnalise.Indeferido;
        //                        var a = analise.FirstOrDefault();

        //                        Singleton<ProtocoloReginAnaliseBLL>.Instance.AlterarStatusRegistroAnalise(a, statusAnalise, inter.Detalhes);
        //                    }
        //                }
        //            }

        //            _repositorio.FinalizarProtocolo(command.CodigoCriacaoConsulta);

        //            transacao.Commit();
        //        }

        //        hfLink.Set("sucesso", string.Format("Protocolo {0} encontrado, Finalizado com sucesso! ", protocolo));
        //    }
        //    catch (Exception ex)
        //    {
        //        transacao.Rollback();
        //        hfLink.Set("erro", string.Format("Erro ao pesquisar protocolo - {0}", ex.Message));
        //    }
        //}

        private RetornoUsuario Validar(PedidoViabilidadeReginCDL pedidoViabilidade)
        {
            var retornoUsuario = new RetornoUsuario();
            ValidarAnalises(retornoUsuario, pedidoViabilidade);
            return retornoUsuario;
        }

        private RetornoUsuario ValidarAnalises(RetornoUsuario retorno, PedidoViabilidadeReginCDL pedido)
        {
            if (pedido == null)
            {
                retorno.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.ViabilidadeNaoIntegradaComREGIN.GetStringValue(), "Finalização Processo")));
                return retorno;
            }
            
            //pega a resposta para achar as analises
            var resposta = _repositorio.RetornarPorCodigo(pedido.CodigoCriacaoConsulta);

            //pegar lista de analises 
            var analises = _analises.RetornarAnalises(resposta.Id);
            // percorrer lista e  verificar se todas as analises foram feitas .

            foreach (var item in analises)
            {
                if (item.Status == EnumStatusAnalise.Pendente)
                    retorno.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.FaltamAnaliseParaCompletar.GetStringValue(), "Finalização Processo")));
            }

            return retorno;
        }

        public enum EMensagemValidacao
        {
            [StringValue("Nao foram feitas todas as analises")]
            FaltamAnaliseParaCompletar = 1,
            [StringValue("Viabilidade não integrada com regin")]
            ViabilidadeNaoIntegradaComREGIN = 2,
            //[StringValue("CpfCnpj inválido.")]
            //CpfCnpjInvalido = 2,
            //[StringValue("CpfCnpj nulo.")]
            //CpfCnpjnulo = 3,
            //[StringValue("O Pedido de viabilidade com este código já foi finalizado")]
            //PedidoViabilidadeFinalizado = 4
        }

    }

}
