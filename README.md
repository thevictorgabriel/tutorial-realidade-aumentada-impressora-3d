# Tutorial Interativo de Impressora 3D em Realidade Aumentada

Este projeto consiste em um aplicativo móvel em Realidade Aumentada (RA) desenvolvido para transformar um **Procedimento Operacional Padrão (POP)** tradicional em uma experiência de aprendizado interativa e visual. O aplicativo guia o usuário passo a passo na operação e manutenção de uma impressora 3D **Ender 3**, projetando indicadores visuais diretamente sobre o equipamento real por meio de um marcador físico.

---

## 🚀 Funcionalidades

- **Projeção em Realidade Aumentada (RA):** Rastreamento espacial e inserção de elementos 3D no ambiente físico utilizando um marcador (QR Code).
- **POP Interativo:** Textos técnicos longos e complexos foram resumidos e transformados em instruções curtas, dinâmicas e de fácil leitura.
- **Sincronização entre UI e Modelo 3D:** Conforme o usuário avança nos passos do tutorial na interface, setas animadas, luzes e indicadores visuais aparecem nas partes exatas da impressora 3D correspondente à instrução.
- **Navegação Intuitiva:** Sistema de menus e botões direcionais responsivos, garantindo uma boa experiência em qualquer tamanho de tela de celular.

---

## 🛠️ Tecnologias Utilizadas

- **Engine:** Unity 6.3 (6000.3.10f1) LTS
- **Render Pipeline:** Universal Render Pipeline (URP) — garantindo alta performance e materiais otimizados para dispositivos móveis.
- **SDK de Realidade Aumentada:** AR Foundation & Google ARCore (Suporte para Android).
- **Interface do Usuário (UI):** Componentes projetados no Figma e implementados via TextMeshPro na Unity para alta definição de texto.
- **Linguagem:** C# (Arquitetura baseada no padrão de projeto Observer para sincronia de elementos).

---

## 📁 Estrutura Principal do Projeto

O repositório está organizado da seguinte forma para manter uma arquitetura limpa:

* 📂 `Assets/img/` — Armazena as imagens de interface e texturas do projeto.
* 📂 `Assets/Material/` — Modelos tridimensionais (incluindo o modelo fiel da Ender 3) e seus respectivos materiais.
* 📂 `Assets/Scripts/` — Scripts C# responsáveis pelo fluxo de telas, animações e lógica do tutorial.
* 📂 `Assets/Scene/` — Telas principais da aplicação (Menu Inicial e Câmera de RA).
* 📂 `telas/` — Imagens de demonstração da interface para documentação.

---

## 📲 Download e Marcador

Para testar o aplicativo em seu dispositivo Android (com suporte ao ARCore), faça o download dos arquivos necessários nos links abaixo:

* [📥 Baixar o Aplicativo (.APK) e 🖨️ Baixar Marcador QR Code (Para Impressão)](https://drive.google.com/drive/folders/1Lb7vRn5BAL_c0PyvYY-_JrnAyCVYLcJP?usp=sharing)

> 💡 **Como usar:** Baixe e instale o arquivo `.apk` no seu celular. Imprima o marcador QR Code (ou abra-o em outra tela) e aponte a câmera do aplicativo para ele para iniciar a experiência em Realidade Aumentada.

---

## 📸 Telas do Aplicativo

Aqui estão as principais interfaces do sistema (Menu Principal e Modo de Realidade Aumentada):

<table>
  <tr>
    <td align="center">
      <img src="telas/menu.jpeg" width="350" alt="Menu Principal do Aplicativo"><br>
      <b>Menu Principal</b>
    </td>
    <td align="center">
      <img src="telas/camera-realidade-aumentada.jpeg" width="350" alt="Câmera de Realidade Aumentada com POP Interativo"><br>
      <b>Interface de Tutorial em RA</b>
    </td>
  </tr>
</table>

---