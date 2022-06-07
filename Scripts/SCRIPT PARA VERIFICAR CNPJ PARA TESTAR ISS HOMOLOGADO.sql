SELECT  p.cpf_cnpj,
                                pr.numero,
                                pr.exercicio,
                                f.data_cadastro,
                                p.cmc,
                                p.nome,
                                f.id_fiscalizacao,
                                fu.matricula,
                                fu.nome nome_fiscal,
                                f.prazo_entrega
                        FROM    siatublu.fiscalizacao f,
                                siatublu.pessoa p,
                                siatublu.funcionario fu,
                                siatublu.processo pr
                        WHERE   f.id_contribuinte = p.id_pessoa
--                        and     f.id_fiscalizacao = 16630
                          and f.id_fiscalizacao in (



                          SELECT fino.id_fiscalizacao
FROM   siatublu.fiscaliz_notificacao fino,
       siatublu.fiscaliz_servico fsa,
       siatublu.lancamento l
WHERE  NOT EXISTS (
             SELECT ispala.id_lancamento
               FROM siatublu.iss_parc_lanc ispala, siatublu.iss_parcelamento ispa
              WHERE ispala.id_iss_parcelamento = ispa.id_iss_parcelamento
                AND ispala.id_lancamento = fino.id_lancamento
                AND ispa.id_iss_parc_situacao = 1)
AND    fino.id_fiscaliz_servico = fsa.id_fiscaliz_servico(+)
AND    fino.id_lancamento = l.id_lancamento(+)
AND    l.id_lancamento_situacao_motivo <> 24
--AND    fino.id_fiscalizacao = f.id_fiscalizacao
AND    L.ID_TRIBUTO IN (16,20)
group by fino.id_fiscalizacao
having count(*) > 1



                          )
                        AND     fu.id_funcionario = f.id_funcionario_fiscal
                        AND     pr.id_processo = f.id_processo
                        and     p.id_pessoa in (
                                select   v.id_pessoa
                                from     siatublu.vi_dividas_tributarias_pessoa v,
                                         siatublu.pessoa p
                                where    v.id_tributo = 16
                                and      p.id_pessoa = v.id_pessoa
                        )
                        and exists (
                          SELECT 1
                          FROM   siatublu.fiscaliz_notificacao fino,
                                 siatublu.fiscaliz_servico fsa,
                                 siatublu.lancamento l
                          WHERE  NOT EXISTS (
                                       SELECT ispala.id_lancamento
                                         FROM siatublu.iss_parc_lanc ispala, siatublu.iss_parcelamento ispa
                                        WHERE ispala.id_iss_parcelamento = ispa.id_iss_parcelamento
                                          AND ispala.id_lancamento = fino.id_lancamento
                                          AND ispa.id_iss_parc_situacao = 1)
                          AND    fino.id_fiscaliz_servico = fsa.id_fiscaliz_servico(+)
                          AND    fino.id_lancamento = l.id_lancamento(+)
                          AND    l.id_lancamento_situacao_motivo <> 24
                          AND    fino.id_fiscalizacao = f.id_fiscalizacao
                          AND    L.ID_TRIBUTO IN (16,20)
                        )
                        order by f.data_cadastro desc