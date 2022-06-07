using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class FiscalizacaoQuestionarioDCDL
    {
        private int _id;
        private int _idFiscalizacao;
        private int _idQuestionario;
        private char _resposta;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int IdFiscalizacao
        {
            get { return _idFiscalizacao; }
            set { _idFiscalizacao = value; }
        }

        public int IdQuestionario
        {
            get { return _idQuestionario; }
            set { _idQuestionario = value; }
        }

        public char Resposta
        {
            get { return _resposta; }
            set { _resposta = value; }
        }
    }
}
