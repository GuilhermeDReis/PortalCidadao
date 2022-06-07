using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class QuestionarioQuestaoDCDL
    {
        private int _id;
        private int _idQuestionario;
        private int _idQuestao;
        private int _ordem;

        public int Ordem
        {
            get { return _ordem; }
            set { _ordem = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int IdQuestionario
        {
            get { return _idQuestionario; }
            set { _idQuestionario = value; }
        }

        public int IdQuestao
        {
            get { return _idQuestao; }
            set { _idQuestao = value; }
        }
    }
}
