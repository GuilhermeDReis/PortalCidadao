namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using System.Collections;

    [Serializable]
    public class ImovelCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _idEnderecoFisico;
        private int _idEnderecoCorrespondencia;
        private int _numeroCadastro;
        private String _inscricaoCadastral;

        public int IdEnderecoFisico
        {
            get { return _idEnderecoFisico; }
            set { _idEnderecoFisico = value; }
        }

        public int IdEnderecoCorrespondencia
        {
            get { return _idEnderecoCorrespondencia; }
            set { _idEnderecoCorrespondencia = value; }
        }

        public String InscricaoCadastral
        {
            get { return _inscricaoCadastral; }
            set { _inscricaoCadastral = value; }
        }

        public int NumeroCadastro
        {
            get { return _numeroCadastro; }
            set { _numeroCadastro = value; }
        }
    }
}
