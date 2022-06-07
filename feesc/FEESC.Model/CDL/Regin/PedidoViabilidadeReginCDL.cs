using FEESC.Framework;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.Enums;
using FEESC.Model.Utils;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Regin
{
    public class PedidoViabilidadeReginCDL : GenericCDL
    {
        public int IdProtocoloRegin { get; set; }
        public string CodigoCriacaoConsulta { get; set; }
        public string UrlCriacaoConsulta { get; set; }
        public DateTime DataCriacaoConsulta { get; set; }
        public int IdConsulta { get; set; }
        public EnumTipoEmpresa TipoEmpresa { get; set; }
        public EnumTipoPessoa TipoPessoa { get; set; }
        public string CpfCnpj { get; set; }
        public string CpfCnpjSolicitante { get; set; }
        public string NomeEmpresa { get; set; }
        public string Email { get; set; }
        public bool EhSn { get; set; }
        public EnumEnquadramentoFiscal EnquadramentoFiscal { get; set; }
        public EnumNaturezaJuridica NaturezaJuridica { get; set; }
        public EnumTipoEstabelecimento TipoEstabelecimento { get; set; }
        public decimal AreaUtilizada { get; set; }
        public string ObjetoSocial { get; set; }
        public string Erro { get; set; }

    }
    
    public enum EnumTipoEmpresa
    {
        Empresario = 10,
        SociedadeLimitada = 11,
        Autonomo = 12,
        MEI = 13,
        SociedadeAnonima = 14,
        Cooperativa = 15,
        Consorcios = 16,
        ERELI = 20
    }
  
    public class PersistentEnumTipoEmpresa : PersistentEnumType
    {
        public PersistentEnumTipoEmpresa()
            : base(typeof(EnumTipoEmpresa))
        { }
    }

    public enum EnumTipoPessoa
    {
        Exemplo = 0,
        Exemplo2 = 1,
    }
    public class PersistentEnumTipoPesssoa : PersistentEnumType
    {
        public PersistentEnumTipoPesssoa()
            : base(typeof(EnumTipoPessoa))
        { }
    }

    public enum EnumEnquadramentoFiscal
    {
        Exemplo = 0,
        Exemplo2 = 1,
    }
    public class PersistentEnumEnquadramentoFiscal : PersistentEnumType
    {
        public PersistentEnumEnquadramentoFiscal()
            : base(typeof(EnumEnquadramentoFiscal))
        { }
    }
    
    public class PersistentEnumNaturezaJuridica : PersistentEnumType
    {
        public PersistentEnumNaturezaJuridica()
            : base(typeof(EnumNaturezaJuridica))
        { }
    }

    public enum EnumTipoEstabelecimento
    {
        Matriz = 1,
        Filial = 2,
    }
    public class PersistentEnumTipoEstabelecimento : PersistentEnumType
    {
        public PersistentEnumTipoEstabelecimento()
            : base(typeof(EnumTipoEstabelecimento))
        { }
    }

}
