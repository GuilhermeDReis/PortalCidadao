SELECT *
  FROM VI_LANCAMENTO V
 WHERE V.ID_LANCAMENTO IN
       (SELECT LANC.ID_LANCAMENTO
          FROM siatublu.pessoa pess
          LEFT OUTER JOIN siatublu.pessoa_pj_contribuinte pepjco ON pess.id_pessoa =
                                                                    pepjco.id_pessoa_pj_contribuinte
          LEFT OUTER JOIN siatublu.pessoa_pf_contribuinte pepfco ON pess.id_pessoa =
                                                                    pepfco.id_pessoa_pf_contribuinte
         INNER JOIN siatublu.lancamento lanc ON lanc.id_pessoa =
                                                pess.id_pessoa
         INNER JOIN SIATUBLU.CARNE_LANCAMENTO CALA ON CALA.ID_LANCAMENTO =
                                                      LANC.ID_LANCAMENTO
         INNER JOIN SIATUBLU.PARCELA PARC ON PARC.ID_CARNE = CALA.ID_CARNE
                                         AND PARC.ID_PARCELA IN
                                             (SELECT PARC1.ID_PARCELA
                                                FROM SIATUBLU.PARCELA PARC1
                                               WHERE PARC1.DATA_VENCIMENTO <
                                                     TRUNC(SYSDATE)
                                                 AND PARC1.TIPO_PARCELA = 2
                                                 AND PARC1.DATA_PAGAMENTO IS NULL
                                                 AND PARC1.ID_PARCELA =
                                                     PARC.ID_PARCELA
                                                 AND NOT EXISTS
                                               (SELECT PARC3.ID_PARCELA
                                                        FROM SIATUBLU.PARCELA PARC3
                                                       WHERE PARC3.TIPO_PARCELA = 1
                                                         AND PARC3.DATA_PAGAMENTO IS NOT NULL
                                                         AND PARC3.ID_CARNE =
                                                             PARC.ID_CARNE))
        
         WHERE ((lanc.exercicio = TO_CHAR(SYSDATE, 'yyyy')) OR
               (lanc.exercicio = TO_CHAR(SYSDATE, 'yyyy') - 1))
           AND ((pepjco.id_pessoa_situacao_alvara = 1) OR
               (pepfco.id_pessoa_situacao_alvara = 1))
           AND ((pepjco.data_encerramento IS NULL) OR
               (pepfco.data_encerramento IS NULL))
           AND lanc.id_tributo = 3
           AND pess.id_pessoa = 664659
        
        UNION all
        
        SELECT LANC.ID_LANCAMENTO
          FROM siatublu.pessoa pess
          LEFT OUTER JOIN siatublu.pessoa_pj_contribuinte pepjco ON pess.id_pessoa =
                                                                    pepjco.id_pessoa_pj_contribuinte
          LEFT OUTER JOIN siatublu.pessoa_pf_contribuinte pepfco ON pess.id_pessoa =
                                                                    pepfco.id_pessoa_pf_contribuinte
         INNER JOIN siatublu.lancamento lanc ON lanc.id_pessoa =
                                                pess.id_pessoa
         INNER JOIN SIATUBLU.CARNE_LANCAMENTO CALA ON CALA.ID_LANCAMENTO =
                                                      LANC.ID_LANCAMENTO
         INNER JOIN SIATUBLU.PARCELA PARC ON PARC.ID_CARNE = CALA.ID_CARNE
                                         AND PARC.ID_PARCELA IN
                                             (SELECT PARC4.ID_PARCELA
                                                FROM SIATUBLU.PARCELA PARC4
                                               WHERE PARC4.DATA_VENCIMENTO <
                                                     TRUNC(SYSDATE)
                                                 AND PARC4.TIPO_PARCELA = 1
                                                 AND PARC4.DATA_PAGAMENTO IS NULL
                                                 AND PARC4.ID_PARCELA =
                                                     PARC.ID_PARCELA
                                                 AND NOT EXISTS
                                               (SELECT PARC5.ID_PARCELA
                                                        FROM SIATUBLU.PARCELA PARC5
                                                       WHERE PARC5.ID_CARNE =
                                                             PARC.ID_CARNE
                                                         AND PARC5.TIPO_PARCELA = 2
                                                         AND PARC5.DATA_PAGAMENTO IS NOT NULL))
        
         WHERE ((lanc.exercicio = TO_CHAR(SYSDATE, 'yyyy')) OR
               (lanc.exercicio = TO_CHAR(SYSDATE, 'yyyy') - 1))
           AND ((pepjco.id_pessoa_situacao_alvara = 1) OR
               (pepfco.id_pessoa_situacao_alvara = 1))
           AND ((pepjco.data_encerramento IS NULL) OR
               (pepfco.data_encerramento IS NULL))
           AND lanc.id_tributo = 3
           AND pess.id_pessoa = 664659)
