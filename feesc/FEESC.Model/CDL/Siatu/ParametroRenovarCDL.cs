using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Siatu
{
    /// <summary>
    /// Permite configurarmos o renovar para os demais anos, inclusive para o parcelamento
    /// </summary>
    public class ParametroRenovarCDL : FEESC.Framework.CDL.GenericCDL
    {
        public int Exercicio { get; set; }
        /// <summary>
        /// "A" - A vista; "P" - Parcelado
        /// </summary>
        public string Tipo { get; set; }
        /// <summary>
        /// Quantidade de dias para o vencimento da primeira parcela;
        /// </summary>
        public int DiaVencimentoPrimeiraParcela { get; set; }
        /// <summary>
        ///  Quantidade de dias para o vencimento das demais parcelas;
        /// </summary>
        public int DiaVencimentoDemaisParcela { get; set; }
        /// <summary>
        /// Quantidade de dias para o vencimento das parcelas a partir da primeira;
        /// </summary>
        public int VencimentoSegundaParcelaAPartirPrimeira { get; set; }
        /// <summary>
        ///  Valor mínimo da parcela Pessoa Fisica;
        /// </summary>
        public double ValorMinimoPf { get; set; }
        /// <summary>
        /// Valor mínimo da parcela Pessoa Fisica;
        /// </summary>
        public double ValorMinimoPj { get; set; }

        /// <summary>
        /// Quantidade de parcelas.
        /// </summary>
        public int QuantidadeParcelas { get; set; }

        /// <summary>
        /// Percentual de desconto para pagamento a vista
        /// </summary>
        public int DescontoMulta01 { get; set; }

        /// <summary>
        /// Percentual de desconto para pagamento em 6 parcelas
        /// </summary>
        public int DescontoMulta06 { get; set; }

        /// <summary>
        /// Percentual de desconto para pagamento em 12 parcelas
        /// </summary>
        public int DescontoMulta12 { get; set; }

        /// <summary>
        /// Percentual referente ao juros calculado sobre a parcela, caso a regra exiga
        /// </summary>
        public int PercentualJurosParcela { get; set; }

        /// <summary>
        /// PERCENTUAL_HONORARIOS
        /// </summary>
        public int PercentualHonorarios { get; set; }

        /// <summary>
        /// Dias maximo vencimento a vista
        /// </summary>
        public int LimiteVencimento { get; set; }
        /*
         * 12.07.2021 [11:12] Cláudio de Almeida Andrade
                -> PARAMETRO_RENOVAR
                        exercicio -> Exercício vigente para o renvar;
                        
                        tipo -> A - A vista / P - A prazo;
                        
                        DiaVencPrimeiraParc -> Quantidade de dias para o vencimento da primeira parcela;
                        
                        DiaVencDemaisParc -> Quantidade de dias para o vencimento das demais parcelas;
                        
                        VencSegunParcAPartirPrimeira -> Quantidade de dias para o vencimento das parcelas a partir da primeira;
                        
                        valor_minimo ->  Valor mínimo da parcela;
                        
                        quantidade_parcelas -> Quantidade de parcelas.
        foi criado a tabela a cima para permitir configurarmos o renovar para os demais anos, inclusive para o parcelamento
        */
    }
}
