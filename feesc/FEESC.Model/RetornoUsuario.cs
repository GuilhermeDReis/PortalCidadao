using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FEESC.Model
{
    public class RetornoUsuario
    {
        public bool BooleanRetorno { get; set; }

        public IList<Notification> Notifications { get; private set; }

        public RetornoUsuario()
        {
            Notifications = new List<Notification>();
        }

        public void AdicionaNotificacoes(Notification notification)
        {
            BooleanRetorno = true;
            if (!Notifications.Any(x => x.Mensagem == notification.Mensagem))
                this.Notifications.Add(notification);
        }

        public string MensagemUsuarioToString(IEnumerable<Notification> mensagemRetorno)
        {

            return Notification.NotificationsToString(mensagemRetorno.ToList());
        }
    }

    public sealed class Notification
    {
        public string NomePropriedade { get; private set; }
        public string Mensagem { get; private set; }

        public Notification(string message, string property = "")
        {
            NomePropriedade = property;
            Mensagem = message;
        }

        public static string NotificationsToString(IList<Notification> NotificationsList)
        {
            var retorno = string.Empty;

            foreach (var msg in NotificationsList)
            {

                retorno += string.Format("\n\r {0} - {1} \n\r", msg.NomePropriedade, msg.Mensagem);
            }

            return retorno;
        }

        public static Notification Parcelamento_Vencido_nao_pago { get { return new Notification(EnumMensagemRetorno.ParcelamentoVencidoNaoPago.GetStringValue(), "Parcela"); } }
        public static Notification Debito_Alvara_vencido { get { return new Notification(EnumMensagemRetorno.Debito_vencido.GetStringValue(), "Alvará"); } }
        public static Notification Debito_Alvara_Enviado_Protesto { get { return new Notification(EnumMensagemRetorno.Debito_Enviado_Protesto.GetStringValue(), "Alvará"); } }
        public static Notification Debito_Protestado { get { return new Notification(EnumMensagemRetorno.Debito_Protestado.GetStringValue(), "Alvará"); } }
        public static Notification Debito_Emitido_CDA { get { return new Notification(EnumMensagemRetorno.Debito_Emitido_CDA.GetStringValue(), "Alvará"); } }
        public static Notification Debito_Ajuizado { get { return new Notification(EnumMensagemRetorno.Debito_Ajuizado.GetStringValue(), "Alvará"); } }
        public static Notification Debito_TaxasDiversas { get { return new Notification(EnumMensagemRetorno.Debito_TaxasDiversas.GetStringValue(), "TaxasDiversas"); } }
        public static Notification Debito_AlvaraVigilanciaSanitaria { get { return new Notification(EnumMensagemRetorno.Debito_vencido.GetStringValue(), "Alvará-VISA"); } }


        public static Notification BICIM_Erro_Generico { get { return new Notification(EnumMensagemRetorno.BICIM_Erro_Generico.GetStringValue(), "erro_BICIM"); } }
        public static Notification BICIM_Erro_Cadastro_Contribuinte { get { return new Notification(EnumMensagemRetorno.BICIM_Erro_Cadastro_Contribuinte.GetStringValue(), "erro_BICIM"); } }
        public static Notification BICIM_Erro_Envio_Documentos_Analise { get { return new Notification(EnumMensagemRetorno.BICIM_Erro_Envio_Documentos_Analise.GetStringValue(), "erro_BICIM"); } }// este erro_BCIM nao pode alterar pois utiliza no javascript para detectar o erro
        public static Notification BAIXA_Ja_existe_processo_em_Andamento { get { return new Notification(EnumMensagemRetorno.BAIXA_Ja_existe_processo_em_Andamento.GetStringValue(), "Processo de Baixa"); } }
        public static Notification BICIM_Boletim_ja_esta_em_analise { get { return new Notification(EnumMensagemRetorno.BICIM_Boletim_ja_esta_em_analise.GetStringValue(), "Processo"); } }
        public static Notification BAIXA_Erro_ao_gravar_boletimCancelado { get { return new Notification(EnumMensagemRetorno.BAIXA_Erro_ao_gravar_boletimCancelado.GetStringValue(), "Processo de Baixa"); } }
        public static Notification BAIXA_Erro_Pessoa_Nao_Encontrada { get { return new Notification(EnumMensagemRetorno.BAIXA_Erro_Pessoa_Nao_Encontrada.GetStringValue(), "Processo de Baixa"); } }
        public static Notification BAIXA_Erro_de_atualizacao_cadastro { get { return new Notification(EnumMensagemRetorno.BAIXA_Erro_de_atualizacao_cadastro.GetStringValue(), "Processo de Baixa"); } }
        public static Notification BICIM_Erro_Socios { get { return new Notification(EnumMensagemRetorno.BAIXA_Erro_de_atualizacao_cadastro.GetStringValue(), "erro_BICIM"); } }



    }

    public enum EnumMensagemRetorno
    {
        [StringValue("Existem tributos parcelados que não estão em dia, favor providenciar a quitação destes para fazer uma baixa normal.")]
        ParcelamentoVencidoNaoPago = 1,

        [StringValue("Existe(m) débito(s) vencido(s). Para baixa normal, é necessário quitar estes débitos.")]
        Debito_vencido = 2,

        [StringValue("Existe(m) débito(s) de alvará enviado(s) para protesto.")]
        Debito_Enviado_Protesto = 3,

        [StringValue("Existe(m) débito(s) Protestado(s).")]
        Debito_Protestado = 4,

        [StringValue("Emitido CDA (Certidão de Dívida Ativa).")]
        Debito_Emitido_CDA = 5,

        [StringValue("Existe(m) Débito(s) Ajuizado(s)")]
        Debito_Ajuizado = 6,

        [StringValue("Ops! Desculpe. Algo inesperado aconteceu, tente novamente ou informe a Praça do Empreendedor. Código: ")]
        BICIM_Erro_Generico = 7,

        [StringValue("Ops! Desculpe. Este contribuinte encontra-se com erro de cadastro, entre em contato com a Praça do Empreendedor informando essa mensagem e o CMC do contribuinte.")]
        BICIM_Erro_Cadastro_Contribuinte = 8,

        [StringValue("Ops! Desculpe, algo inesperado aconteceu, favor enviar os documentos novamente ou comunicar a Praça do Empreendedor. Código: ")]
        BICIM_Erro_Envio_Documentos_Analise = 9,

        [StringValue("Já Existe um processo de Baixa em andamento para este CMC.")]
        BAIXA_Ja_existe_processo_em_Andamento = 10,

        [StringValue("Este processo já foi enviado para análise")]
        BICIM_Boletim_ja_esta_em_analise = 11,

        [StringValue("Não foi possível gravar Boletim Cancelado")]
        BAIXA_Erro_ao_gravar_boletimCancelado = 12,

        [StringValue("Desculpe, não foi possivel encontrar a pessoa que está cancelando este boletim, por favor saia do sistema e entre novamente.")]
        BAIXA_Erro_Pessoa_Nao_Encontrada = 13,

        [StringValue("Erro ao atualizar cadastro pessoa.")]
        BAIXA_Erro_de_atualizacao_cadastro = 14,

        [StringValue("O cadastro de um dos sócios está com erro no SIATU, impedindo o carregamento das informações (Faltando 'idPessoa').")]
        BICIM_Erro_Socios = 15,

        [StringValue("Existe(m) Débito(s) em aberto.")]
        Debito_TaxasDiversas = 16,

        [StringValue("Existe(m) débito(s) em aberto. Para baixa normal, é necessário quitar estes débitos.")]
        Debito_AlvaraVigilanciaSanitaria = 17,




    }

    public static class ExtensionMethods
    {
        public static string GetStringValue(this Enum value)
        {
            string stringValue = value.ToString();
            Type type = value.GetType();
            FieldInfo fieldInfo = type.GetField(value.ToString());
            StringValue[] attrs = fieldInfo.
                GetCustomAttributes(typeof(StringValue), false) as StringValue[];
            if (attrs.Length > 0)
            {
                stringValue = attrs[0].Value;
            }
            return stringValue;
        }
    }

    public class StringValue : Attribute
    {
        public string Value { get; private set; }

        public StringValue(string value)
        {
            Value = value;
        }
    }
}
