using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class FiscalizacaoRespostaDCDL
    {
        private int _id;
        private int _idFiscalizacaoOcorrencia;
        private int _idQuestao;
        private int? _respostaInt;
        private string _respostaString;
        private double? _respostaDecimal;
        private DateTime? _respostaDate;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public virtual int IdFiscalizacaoOcorrencia
        {
            get { return _idFiscalizacaoOcorrencia; }
            set { _idFiscalizacaoOcorrencia = value; }            
        }

        public virtual int IdQuestao
        {
            get { return _idQuestao; }
            set { _idQuestao = value; }
        }

        public virtual int? RespostaInt
        {
            get { return _respostaInt; }
            set { _respostaInt = value; }
        }

        public virtual string RespostaString
        {
            get { return _respostaString; }
            set { _respostaString = value; }
        }

        public virtual double? RespostaDecimal
        {
            get { return _respostaDecimal; }
            set { _respostaDecimal = value; }
        }

        public virtual DateTime? RespostaDate
        {
            get { return _respostaDate; }
            set { _respostaDate = value; }
        }
    }
}
