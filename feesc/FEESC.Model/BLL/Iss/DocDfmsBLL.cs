using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.DAL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Iss;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Iss
{
    public class DocDfmsBLL : GenericBLL<DocDfmsCDL>
    {
        public DocDfmsCDL GerarDocDfms(DocDfmsCDL doc)
        {
            ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(
                Singleton<TributoBLL>.Instance.SelectByKey(999),
                doc.DataEmissao.Year);

            doc.Id = RetornaProximoId();
            GetCodigoBarrasMaxicredito(paransBanco, doc);
            Singleton<DocDfmsBLL>.Instance.Insert(doc);
            return doc;
        }

        private int RetornaProximoId(){
            string sql = "select siatublu.SQ_DOC_DFMS.nextval from dual";
            return int.Parse(ExecutaSqlQueryAsHashtable(sql)[0]["NEXTVAL"].ToString());
        }
       
        private void GetCodigoBarrasMaxicredito(ParansBancoFichaCompCDL paransBanco, DocDfmsCDL doc)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();

            command.CommandText = "SIATUBLU.PK_FICHA_COMPENSACAO.GetCodBarrasMaxicredito";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param = command.CreateParameter();
            param.ParameterName = "PIdDocArrecadacao";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = doc.Id;
            command.Parameters.Add(param);

            IDbDataParameter PNumDoc = command.CreateParameter();
            PNumDoc = command.CreateParameter();
            PNumDoc.ParameterName = "PNumDoc";
            PNumDoc.DbType = DbType.Int32;
            PNumDoc.Direction = ParameterDirection.Input;
            PNumDoc.Value = DBNull.Value;
            command.Parameters.Add(PNumDoc);

            param = command.CreateParameter();
            param.ParameterName = "PDataVenc";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = doc.DataVencimento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PValorPrinc";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = Convert.ToDouble(doc.ValorDocumento);
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PModalidade";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PCodTributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = paransBanco.Tributo.Tributo;
            command.Parameters.Add(param);

            IDbDataParameter PCodBarras = command.CreateParameter();
            PCodBarras = command.CreateParameter();
            PCodBarras.ParameterName = "PCodBarras";
            PCodBarras.DbType = DbType.StringFixedLength;
            PCodBarras.Size = 256;
            PCodBarras.Direction = ParameterDirection.InputOutput;
            PCodBarras.Value = DBNull.Value;
            command.Parameters.Add(PCodBarras);

            IDbDataParameter PCodBarrasSemDV = command.CreateParameter();
            PCodBarrasSemDV = command.CreateParameter();
            PCodBarrasSemDV.ParameterName = "PCodBarrasSemDV";
            PCodBarrasSemDV.DbType = DbType.StringFixedLength;
            PCodBarrasSemDV.Size = 256;
            PCodBarrasSemDV.Direction = ParameterDirection.InputOutput;
            PCodBarrasSemDV.Value = DBNull.Value;
            command.Parameters.Add(PCodBarrasSemDV);

            IDbDataParameter PNumControle = command.CreateParameter();
            PNumControle = command.CreateParameter();
            PNumControle.ParameterName = "PNumControle";
            PNumControle.DbType = DbType.StringFixedLength;
            PNumControle.Size = 256;
            PNumControle.Direction = ParameterDirection.InputOutput;
            PNumControle.Value = DBNull.Value;
            command.Parameters.Add(PNumControle);


            IDbDataParameter PTipoIdentBanco = command.CreateParameter();
            PTipoIdentBanco = command.CreateParameter();
            PTipoIdentBanco.ParameterName = "PTipoIdentBanco";
            PTipoIdentBanco.DbType = DbType.StringFixedLength;
            PTipoIdentBanco.Size = 256;
            PTipoIdentBanco.Direction = ParameterDirection.InputOutput;
            PTipoIdentBanco.Value = DBNull.Value;
            command.Parameters.Add(PTipoIdentBanco);

            param = command.CreateParameter();
            param.ParameterName = "PDataReferencia";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = doc.DataEmissao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PCodigoCedente";
            param.DbType = DbType.StringFixedLength;
            param.Size = 256;
            param.Direction = ParameterDirection.Input;
            param.Value = paransBanco.CodCedente.ToString();
            command.Parameters.Add(param);


            IDbDataParameter PNumParcela = command.CreateParameter();
            PNumParcela = command.CreateParameter();
            PNumParcela.ParameterName = "PNumParcela";
            PNumParcela.DbType = DbType.Int32;
            PNumParcela.Direction = ParameterDirection.Input;
            PNumParcela.Value = DBNull.Value;
            command.Parameters.Add(PNumParcela);

            command.ExecuteNonQuery();

            doc.NumDocumento = int.Parse(PNumControle.Value.ToString());
            doc.LinhaDigitavel = PCodBarras.Value.ToString().Trim();
            doc.CodigoDeBarras = PCodBarrasSemDV.Value.ToString().Trim();
        }
    }
}
