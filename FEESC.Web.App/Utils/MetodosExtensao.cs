using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FEESC.Web.App.Utils
{
    public static class MetodosExtensao
    {
        /// <summary>
        /// Este método equivale igual à expressão de SQL "IN". Exemplo: valorComparador = campo Descricao IN (valoresComparadores)
        /// </summary>
        /// <typeparam name="T">Tipo do objeto que será retornado na consulta</typeparam>
        /// <typeparam name="Comparador">É a propriedade que será usada para comparar com os valores informados</typeparam>
        /// <param name="lista"></param>
        /// <param name="valorComparado">Campo usado para comparar</param>
        /// <param name="valoresComparadores">Valores usados nas comparações</param>
        /// <returns></returns>
        public static IEnumerable<T> In<T, Comparador>(this IEnumerable<T> lista, Func<T, Comparador> valorComparado, params Comparador[] valoresComparadores)
        {
            if ((valoresComparadores == null || !valoresComparadores.Any()))
            {
                return lista;
            }
            return lista.Where(x => valoresComparadores.Any(v => v.Equals(valorComparado.Invoke(x))));
        }

        public static bool EqualsIn<T>(this T valor, params T[] valores)
        {
            if (valores == null)
            {
                return false;
            }
            return valores.Any(v => v.Equals(valor));
        }

        public static bool EqualsIn(this string valor, bool ignoreCase, params string[] valores)
        {
            if (valores == null)
            {
                return false;
            }
            return valores.Any(v => v.Trim().ToLower().Equals(valor.Trim().ToLower()));
        }
    }
}