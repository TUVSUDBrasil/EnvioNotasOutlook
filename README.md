# 📧 Envio Automatizado de Documentos via Outlook

## 📌 Descrição

Sistema desenvolvido em C# utilizando o Visual Studio 2022 para automatizar o envio de documentos (como boletos e notas fiscais) por e-mail através do Microsoft Outlook.

O objetivo do projeto é otimizar processos manuais de envio, garantindo agilidade, padronização e redução de erros operacionais.

---

## ⚙️ Tecnologias Utilizadas

* C#
* .NET Framework / .NET
* Microsoft Outlook Interop
* Microsoft Office Outlook

---

## 🚀 Funcionalidades

* 📎 Envio automático de e-mails com anexos (PDF)
* 🧾 Processamento de documentos
* 🏷️ Personalização de assunto e corpo do e-mail
* 📂 Leitura de arquivos em diretórios locais
* 🔁 Automação de envio em lote

---

## 🖥️ Pré-requisitos

Para executar o projeto, é necessário:

* Visual Studio 2022 instalado
* Microsoft Outlook instalado e configurado
* Conta de e-mail válida no Outlook
* .NET compatível com o projeto

---

## ▶️ Como executar o projeto

1. Clone o repositório:

   ```bash
   git clone https://github.com/seuusuario/seurepositorio.git
   ```

2. Abra o projeto no Visual Studio 2022

3. Restaure os pacotes (se necessário)

4. Configure os caminhos de arquivos no sistema

5. Execute o projeto

---

## ⚠️ Configurações importantes

* Verifique se o Outlook está aberto ou acessível
* Ajuste os caminhos de diretórios (entrada/saída)
* Não utilize dados reais em ambiente de testes

---

## 🔐 Segurança

Este projeto não deve conter:

* Credenciais de e-mail
* Dados sensíveis de clientes
* Arquivos reais (PDFs, boletos, etc.)

Utilize arquivos de configuração locais para esses dados.

---

## 📁 Estrutura do Projeto (exemplo)

```
/Projeto
 ├── Services
 │    └── OutlookEmailService.cs
 ├── Models
 ├── Utils
 ├── Program.cs
 └── README.md
```

---

## 🧠 Observações Técnicas

* O envio de e-mails depende da integração com o Outlook (Interop)
* Pode haver prompts de segurança do Outlook dependendo da configuração
* Ideal para uso em ambiente corporativo com Outlook instalado

---

## 📌 Melhorias Futuras

* Interface gráfica (WinForms/WPF)
* Integração com banco de dados
* Log de envios
* Tratamento avançado de erros
* Envio via SMTP (alternativa ao Outlook)

---

## 👨‍💻 Autor

Projeto desenvolvido para automação de envio de documentos corporativos.
