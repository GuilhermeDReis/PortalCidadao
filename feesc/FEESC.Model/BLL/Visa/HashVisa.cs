using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Visa
{
    public class HashVisa
    {
        public static string Saltnumber()
        {
            var salt = Guid.NewGuid().ToString();
            return salt;
        }

        public string RetornaHashNovo(string texto, int numeroDeCaracteres)
        {
            bool hashNovo = true;
            string resultado = "";
            while(hashNovo)
            {
                var hash = Hash(texto,numeroDeCaracteres);
                if(!VerificaHashExistente(hash))
                {
                    resultado = hash;
                    hashNovo = false;
                }
            }

            return resultado;
        }

        public bool VerificaHashExistente(string hash)
        {
            var sql = @"select alv.hash from vs_alvara_sanitario alv
                           where alv.hash = '"+hash+@"'
                        union
                        select lic.hash from vs_licenca_transporte lic
                           where lic.hash = '" + hash + @"'
                        union
                        select baixa.hash from vs_alvara_sanit_baixa_rt baixa    
                         where baixa.hash = '" + hash + @"'";
            var lista = Singleton<ProcessoBLL>.Instance.ExecutaSqlQueryAsHashtable(sql);
            return lista != null && lista.Count > 0;
        }

        public static string Hash(string texto, int numeroDeCaracteres)
        {
            using (SHA1Managed sha1 = new SHA1Managed())
            {
                var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(texto + Saltnumber()));
                var sb = new StringBuilder(hash.Length * 2);

                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("X2"));
                }

                if (numeroDeCaracteres < sb.ToString().Length)
                    return sb.ToString().Substring(0, numeroDeCaracteres);
                else
                    return sb.ToString();
            }
        }

    }
}
