using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class FmConfigRespTipoNotifDCDL
    {
        private int _id;
        private bool _ativo;
        private int _idQuestaoOpcao;
        private int _idTipoNotificacao;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public bool Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }

        public int IdTipoNotificacao
        {
            get { return _idTipoNotificacao; }
            set { _idTipoNotificacao = value; }
        }
        public int IdQuestaoOpcao
        {
            get { return _idQuestaoOpcao; }
            set { _idQuestaoOpcao = value; }
        }


    }
}
