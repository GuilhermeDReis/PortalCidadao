# ANÁLISE DE IMPACTO - CNPJ ALFANUMÉRICO

## Objetivo
Análise completa dos locais no sistema que precisarão ser alterados para suportar o novo formato de CNPJ alfanumérico (contendo letras além de números).

**Data da Análise:** 19/11/2025

---

## 1. VALIDAÇÕES DE CNPJ

### 1.1 Validações Backend (C#)

#### Arquivo: `feesc/FEESC.Model/Util.cs`
- **Função:** `CPFCNPJValido(string cpfcnpj, bool vazio)` (linhas 79-128)
- **Localização:** Função central de validação
- **Problema:**
  - Remove caracteres não numéricos com regex `[^0-9]`
  - Verifica comprimento exato de 14 dígitos
  - Calcula dígitos verificadores usando algoritmo numérico
- **Impacto:** CRÍTICO - Usada em todo o sistema

#### Arquivo: `FEESC.Web.App/ControllersCode/CAD_PESSOA.cs`
- **Função:** `Valida_CNPJ(string cnpj)` (linhas 106-133)
- **Localização:** Cadastro de pessoas
- **Problema:** Usa `FeescUtil.ValidaCNPJ` que aceita apenas números
- **Impacto:** ALTO

#### Outras Classes BLL com Validação:
- `feesc/FEESC.Model/BLL/Siatu/ViPessoaJuridicaSiatuBLL.cs` (linha 183)
- `FEESC.Web.App/Pages/Visa/Publico/InscricaoPalestraOnline.aspx.cs` (linha 213)
- Diversas outras classes que chamam `FeescUtil.ValidaCNPJ()`

### 1.2 Validações Frontend (JavaScript)

#### Arquivo: `FEESC.Web.App/Pages/PracaEmpreendedor/PracaEmpreendedor.aspx`
- **Função:** `cnpjEhValido(cnpj)` (linhas 22-73)
- **Problema:**
  - Remove não dígitos: `cnpj.replace(/[^\d]+/g, '')`
  - Verifica tamanho de 14 caracteres
  - Valida CNPJs repetidos (00000000000000, etc.)
  - Calcula dígitos verificadores
- **Impacto:** ALTO - Usado em formulários web

---

## 2. MÁSCARAS DE CNPJ

### 2.1 Máscaras Backend (C#)

#### Arquivo: `feesc/FEESC.Model/Util.cs`
- **Função:** `FormataCpfCnpj(string cpfCnpj)` (linhas 69-77)
- **Problema:**
  - Converte para `UInt64` (apenas números): `Convert.ToUInt64(cpfCnpj)`
  - Formata como: `XX.XXX.XXX/XXXX-XX`
- **Impacto:** CRÍTICO - Usada para exibição em relatórios e telas

### 2.2 Máscaras Frontend (JavaScript)

#### Arquivo: `FEESC.Web.App/Pages/PracaEmpreendedor/PracaEmpreendedor.aspx`
- **Função:** `cnpj(v)` (linhas 149-167)
- **Problema:** Remove não dígitos e aplica máscara numérica
- **Impacto:** ALTO

- **Função:** `AplicarMascaraCnpj(o, f)` (linhas 105-113)
- **Problema:** Wrapper para aplicar máscara numérica
- **Impacto:** MÉDIO

### 2.3 Máscaras AJAX/DevExpress

#### Arquivo: `FEESC.Web.App/Pages/Visa/Publico/InscricaoPalestraOnline.aspx`
- **Componente:** `MaskedEditExtender` (linhas 80-82)
- **Problema:** Máscara definida como `99.999.999/9999-99` (apenas números)
- **Impacto:** ALTO - Padrão usado em vários formulários

---

## 3. CAMPOS DE FORMULÁRIO

### 3.1 Páginas ASPX

#### Arquivo: `FEESC.Web.App/Pages/Visa/Publico/InscricaoPalestraOnline.aspx`
- **Campo:** `txtCNPJPalestra` (linha 78)
- **Problema:** MaxLength=14, MaskedEditExtender numérico
- **Impacto:** MÉDIO

- **Campo:** `txtCNPJC` (linha 344)
- **Problema:** MaxLength=14
- **Impacto:** MÉDIO

### 3.2 User Controls

#### Arquivo: `FEESC.Web.App/UserControl/Siatu/Pesquisa/UcPesquisaPessoa.ascx`
- **Campo:** `txtCPFCNPJPessoa` (linhas 22-26)
- **Problema:** ASPxTextBox DevExpress configurado para CPF/CNPJ
- **Impacto:** ALTO - Usado em múltiplas telas de pesquisa

#### Arquivo: `FEESC.Web.App/Pages/PracaEmpreendedor/UserControls/UCPracaEmpCadastroInfoBasico.ascx`
- **Campo:** `tbxCnpjCpf` (linha 105)
- **Problema:**
  - MaxLength=18 (com máscara)
  - Validação JavaScript `cnpjEhValido`
  - Máscara aplicada via `AplicarMascaraCnpj`
- **Impacto:** ALTO

---

## 4. APIs E ENDPOINTS

### 4.1 Business Logic Layer (BLL)

#### Arquivo: `feesc/FEESC.Model/BLL/Siatu/ViPessoaJuridicaSiatuBLL.cs`
- **Método:** `SelectByCNPJ(string cnpj)` (linhas 32-41)
- **Problema:** Busca usando campo `CpfCnpjPesquisa`
- **Impacto:** ALTO

- **Método:** `PessoaExiste(string cnpj)` (linhas 43-53)
- **Problema:** Verificação de existência por CNPJ
- **Impacto:** ALTO

- **Método:** `InserePessoaJuridica(...)` (linhas 55-124)
- **Problema:** Validação `FeescUtil.ValidaCNPJ(pCnpj)` na linha 183
- **Impacto:** CRÍTICO

#### Arquivo: `feesc/FEESC.Model/BLL/Siatu/PessoaPjBLL.cs`
- **Método:** `RetornaPessoaPjPorCnpj(string cnpj)` (linhas 25-34)
- **Problema:** Query SQL direto: `select * from siatublu.pessoa_pj p where p.cpf_cnpj = '{0}'`
- **Impacto:** ALTO

### 4.2 Stored Procedures

#### Arquivo: `feesc/FEESC.Model/BLL/Siatu/ViPessoaJuridicaSiatuBLL.cs`
- **Procedure:** `PK_FEESC.INSERIR_PESSOA_JURIDICA` (linha 212)
- **Problema:** Parâmetro `P_CNPJ` (DbType.String) - verificar no banco
- **Impacto:** CRÍTICO

#### Arquivo: `feesc/FEESC.Model/BLL/Visa/ViPessoaPfPjSiatuBLL.cs`
- **Procedures:**
  - `PK_FEESC.INSERIR_PESSOAS_PF_PJ` (linha 368)
  - `PK_FEESC.INSERIR_PESSOAS_PJ_CONT` (linha 585)
- **Impacto:** CRÍTICO

### 4.3 Controllers

#### Arquivo: `FEESC.Web.App/Pages/Siatu/ConsultaEmpresa.aspx.cs`
- **Método:** `btnConfirmar_Click` (linhas 58-172)
- **Problema:**
  - Validação de comprimento: `txtCpfCnpj.Text.Length != 11 && txtCpfCnpj.Text.Length != 14`
  - Limpeza: `.Replace(".", "").Replace("/", "")`
- **Impacto:** ALTO

---

## 5. BANCO DE DADOS

### 5.1 Schemas e Mappings (NHibernate)

#### Arquivo: `feesc/FEESC.Model/CDL/Siatu/PessoaPjCDL.hbm.xml`
- **Tabela:** `SIATUBLU.PESSOA_PJ`
- **Campo:** `CPF_CNPJ` (linha 8)
- **Tipo:** System.String
- **Impacto:** CRÍTICO - Verificar tipo no banco Oracle

#### Arquivo: `feesc/FEESC.Model/CDL/Siatu/PessoaCDL.hbm.xml`
- **Tabela:** `SIATUBLU.PESSOA`
- **Campo:** `CPF_CNPJ` (linha 9)
- **Tipo:** System.String
- **Impacto:** CRÍTICO

#### Outros Mappings com campo CPF_CNPJ:
- `PessoaPjContribuinteCDL.hbm.xml`
- `ViPessoaJuridicaSiatuCDL.hbm.xml`
- `ViPessoaPfPjSiatuCDL.hbm.xml`
- `LogPessoaPjCDL.hbm.xml`
- `SimplesNacProdamCDL.hbm.xml`
- E diversos outros mappings

**Ação Necessária:** Verificar no banco de dados Oracle se os campos VARCHAR têm tamanho adequado

---

## 6. FILTROS E BUSCA

#### Arquivo: `FEESC.Web.App/Pages/Siatu/ConsultaEmpresa.aspx.cs`
- **Método:** `btnConfirmar_Click` (linha 98)
- **Problema:** Query com limpeza `txtCpfCnpj.Text.Replace(".", "").Replace("/", "")`
- **Impacto:** ALTO

#### Arquivo: `feesc/FEESC.Model/BLL/Siatu/ViPessoaTodasBLL.cs`
- **Métodos:** `SelectToWebCND`, `SelectPessoa`
- **Problema:** Usa campo `CpfCnpjPesquisa`
- **Impacto:** ALTO

---

## 7. CONVERSÕES E REMOÇÃO DE FORMATAÇÃO

### Padrões Identificados que Precisam Alteração:

#### 7.1 Regex para Remover Não-Numéricos
**C#:**
```
Regex.Replace(cpfcnpj, "[^0-9]", string.Empty)
```

**JavaScript:**
```
cnpj.replace(/[^\d]+/g, '')
```

**Impacto:** CRÍTICO - Precisam aceitar `[A-Z0-9]`

#### 7.2 Replace de Caracteres de Formatação
```
.Replace(".", "").Replace("/", "").Replace("-", "")
```
**Impacto:** ALTO - Padrão usado em múltiplos arquivos

#### 7.3 Conversão para Número
```
Convert.ToUInt64(cpfCnpj)
```
**Impacto:** CRÍTICO - Não funcionará com alfanuméricos

### Arquivos com Conversões:
- `feesc/FEESC.Model/Util.cs`
- `FEESC.Web.App/Pages/Siatu/ConsultaEmpresa.aspx.cs`
- `feesc/FEESC.View/Siatu/Pesquisa/UcPesquisaPessoaFAEMA.ascx.cs`
- `feesc/FEESC.Model/BLL/Siatu/LancamentoBLL.cs`
- E muitos outros

---

## 8. REGEX/PATTERNS

### Patterns que Precisam Atualização:

1. **Máscara CNPJ:** `99.999.999/9999-99` → Precisa aceitar letras
2. **Regex de remoção:** `[^0-9]` ou `[^\d]+` → Mudar para `[^A-Z0-9]`
3. **Regex de formatação JavaScript:**
   - `/^(\d{2})(\d)/` → Primeiro ponto
   - `/^(\d{2})\.(\d{3})(\d)/` → Segundo ponto
   - `/\.(\d{3})(\d)/` → Barra
   - `/(\d{4})(\d)/` → Hífen

**Impacto:** ALTO - Todos os patterns precisam aceitar `[A-Z0-9]`

---

## 9. COMPONENTES DE UI

### Componentes DevExpress:
- ASPxTextBox (múltiplas páginas)
- ASPxSpinEdit (se usado para CNPJ)
- ASPxGridLookup
- ASPxMaskedEdit

### Componentes AJAX:
- MaskedEditExtender (usado extensivamente)

### Páginas Principais Afetadas:
- `InscricaoPalestraOnline.aspx`
- `PracaEmpreendedor.aspx` e seus UserControls
- `ConsultaEmpresa.aspx`
- `UcPesquisaPessoa.ascx`
- Múltiplas páginas de emissão de guias e documentos

**Impacto:** ALTO - Componentes precisam ter máscaras e validações atualizadas

---

## 10. BIBLIOTECAS E UTILITÁRIOS

### Classes Utilitárias Internas:
- `FEESC.Framework.Util.FeescUtil` - Validações
- `FEESC.Model.Util` - Funções de validação e formatação
- Validações JavaScript customizadas

**Nota:** Não foram identificadas bibliotecas externas de validação de CPF/CNPJ.

---

## RESUMO DE IMPACTO POR PRIORIDADE

### ⚠️ IMPACTO CRÍTICO (Alteração Obrigatória):

1. **Validações Backend**
   - `feesc/FEESC.Model/Util.cs` → Função `CPFCNPJValido`
   - `feesc/FEESC.Model/Util.cs` → Função `FormataCpfCnpj`

2. **Banco de Dados**
   - Verificar tipo e tamanho dos campos `CPF_CNPJ` nas tabelas Oracle
   - Stored Procedures: `PK_FEESC.INSERIR_PESSOA_JURIDICA` e outros

3. **Regex e Conversões**
   - Todas as regex `[^0-9]` → Mudar para `[^A-Z0-9]`
   - Remover conversões `Convert.ToUInt64()`

4. **Validações JavaScript**
   - `PracaEmpreendedor.aspx` → Função `cnpjEhValido`

5. **BLL de Inserção**
   - `ViPessoaJuridicaSiatuBLL.cs` → Método `InserePessoaJuridica`

### 🔶 IMPACTO ALTO:

1. **Máscaras Frontend**
   - JavaScript: Funções `cnpj(v)` e `AplicarMascaraCnpj`
   - AJAX: `MaskedEditExtender` com mask `99.999.999/9999-99`

2. **Campos de Formulário**
   - Ajustar MaxLength onde necessário
   - Atualizar componentes DevExpress

3. **BLL de Busca**
   - `SelectByCNPJ`, `PessoaExiste`, `RetornaPessoaPjPorCnpj`

4. **Controllers**
   - `ConsultaEmpresa.aspx.cs` e outros

5. **User Controls de Pesquisa**
   - `UcPesquisaPessoa.ascx`
   - `UCPracaEmpCadastroInfoBasico.ascx`

### 🔷 IMPACTO MÉDIO:

1. Formulários específicos de cadastro
2. Relatórios que formatam CNPJ
3. Telas de consulta e emissão de documentos

---

## RECOMENDAÇÕES TÉCNICAS

### 1. Validação
- Criar nova função que aceite alfanuméricos mantendo compatibilidade com CNPJs numéricos antigos
- Atualizar algoritmo de dígito verificador (verificar especificação oficial do novo CNPJ)

### 2. Máscara
- Definir novo padrão: `XX.XXX.XXX/XXXX-XX` onde X pode ser letra ou número
- Manter formatação visual idêntica

### 3. Banco de Dados
- Verificar se campos VARCHAR têm tamanho >= 14 caracteres
- Verificar índices e constraints
- Testar performance de queries com alfanuméricos

### 4. Regex
- Atualizar para aceitar `[A-Z0-9]` ao invés de apenas `[0-9]`
- Manter case-insensitive ou forçar uppercase

### 5. MaxLength
- Manter em 14 para campos sem máscara
- Manter em 18 para campos com máscara (pontos, barra, hífen)

### 6. Testes
- Testar todas as integrações com sistemas externos:
  - SEFAZ
  - Junta Comercial
  - Receita Federal
  - Sistemas de consulta de tributos

### 7. Migração
- Planejar período de transição onde ambos os formatos sejam aceitos
- Criar scripts de validação de dados existentes

---

## PRÓXIMOS PASSOS SUGERIDOS

1. Validar com Receita Federal o novo formato e algoritmo de validação
2. Verificar estrutura física do banco de dados Oracle
3. Criar ambiente de testes com CNPJs alfanuméricos de exemplo
4. Desenvolver e testar nova função de validação
5. Atualizar máscaras e validações frontend
6. Atualizar stored procedures
7. Realizar testes integrados
8. Planejar deploy gradual

---

**Documento gerado automaticamente pela análise do codebase**
**Data:** 19/11/2025
