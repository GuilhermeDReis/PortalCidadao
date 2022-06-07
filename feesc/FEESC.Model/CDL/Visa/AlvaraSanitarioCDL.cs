using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using NHibernate.Type;
using System;
using System.Collections.Generic;


namespace FEESC.Model.CDL.Visa
{

    [Serializable]
    public class AlvaraSanitarioCDL : GenericCDL
    {
        public bool AlvaraSanitarioAtual { get; set; }
        public AlvaraSanitarioCDL AlvaraSanitarioAnterior { get; set; }
        public EnumStatusAlvara Status { get; set; }
        public EnumStatusDocumentacaoAlvara StatusDocumentacao { get; set; }
        public string Ativo { get; set; }
        public int NumeroAlvara { get; set; }
        public bool DocumentacaoEntregue { get; set; }
        public IList<LancamentoCDL> Lancamentos { get; set; }
        public TipoProcessoCDL TipoProcesso { get; set; }
        public ViImovelUnidadeCDL ImovelUnidade { get; set; }
        public IList<AtoCDL> Atos { get; set; }
        public IList<ResponsavelTecnicoCDL> Tecnicos { get; set; }
        public bool ProjetoAprovado { get; set; }
        public virtual DateTime? DataValidade { get; set; }
        public virtual ViPessoaTodasCDL Pessoa { get; set; }
        public virtual int Exercicio { get; set; }
        public virtual DateTime? DataEmissao { get; set; }
        public virtual DateTime? DataPeticao { get; set; }
        public virtual ProcessoCDL Processo { get; set; }
        public virtual string Obs { get; set; }
        public virtual string EmailRequerente { get; set; }
        public virtual string EmailSolicitante { get; set; }
        public IList<ResponsavelTecnicoCDL> TecnicosBaixados { get; set; }
		public string Hash { get; set; }
        public String NroAlvaraAno
        {
            get { return NumeroAlvara.ToString("000000") + "/" + Exercicio; }
        }
        public string RazaoSocial { get; set; }
        public int IdBairro { get; set; }
        public int IdLogradouro { get; set; }
        public string NumeroParede { get; set; }
        public string DescricaoLogradouro { get; set; }
        public string SituacaoAlvaraSanitario()
        {
            string situacao = "PESSOA SEM ALVARÁ";
            if (this.TipoProcesso.Id == 125)
            {
                situacao = "EM PROCESSO";
            }
            else if (this.DataValidade == null)
            {
                situacao = "ALVARÁ SEM DATA VALIDADE";
            }
            else if (this.DataValidade < DateTime.Now)
            {
                situacao = "ALVARÁ VENCIDO";
            }
            else if (this.DataValidade >= DateTime.Now)
            {
                situacao = "ALVARÁ NORMAL";
            }
            return situacao;
        }
        public string EhCovs { get; set; }
        public bool DocumentacaoPendente { get; set; }
        //public int IdProcessoOrigem{ get; set; }

        public bool AlvaraVencido()
        {
            return (DataValidade < DateTime.Today && DataEmissao != null);
        }

        public bool AlvaraBaixado()
        {
            //return (TipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa && DataEmissao != null);
            return (TipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa);
        }

        public bool AlvaraEmAndamento()
        {
            return (DataEmissao == null);
        }

        public bool AlvaraEmitido()
        {
            return (DataEmissao != null);
        }

        public bool PermiteRevalidacao()
        {
            if (DataValidade != null && DateTime.Now.AddDays(60) > this.DataValidade)
                return true;
            return false;
        }

        public bool AlvaraAprovado()
        {
            foreach (AtoCDL ato in Atos)
            {
                if (ato.RequerAnalise && !ProjetoAprovado)
                    return false;
            }
            return true;
        }
    }

    public enum EnumStatusDocumentacaoAlvara
    {
        NaoInformado = 0,
        AguardandoDocumentacao = 1,
        DocumentacaoDeferida = 2
    }

    public class PersistentEnumStatusDocumentacaoAlvara : PersistentEnumType
    {
        public PersistentEnumStatusDocumentacaoAlvara()
            : base(typeof(EnumStatusDocumentacaoAlvara))
        {
        }
    }

    public enum EnumStatusAlvara
    {
        Pendente = 1,
        Deferido = 2,
        Indeferido = 3
    }

    public class PersistentEnumStatusAlvara : PersistentEnumType
    {
        public PersistentEnumStatusAlvara()
            : base(typeof(EnumStatusAlvara))
        {
        }
    }

    public enum enumTipoProcessoVisa
    {
        AlvaraSanitarioInicial = 2,
        AlvaraSanitarioRevalidacao = 3,
        AlvaraSanitarioBaixa = 7,
        AlvaraSanitarioInclusaoResponsavel = 10,
        AlvaraSanitarioBaixaResponsavelTecnico = 42,
        AlvaraSanitarioSegundaVia = 123,
        AlvaraSanitarioInclusaoAtividade = 61
    }
}
