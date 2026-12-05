# AR Markers: Knight vs Slime

Mini-jogo Android de **realidade aumentada com marcadores**: ao apontar a câmera para dois marcadores impressos, um **cavaleiro** e um **slime** aparecem sobre eles. Você controla o cavaleiro com um joystick virtual e ataca o slime com a espada até derrotá-lo.

Projeto acadêmico desenvolvido na **UTFPR** (2025) com **Unity 6** e **Vuforia Engine**.

| Marcador do cavaleiro | Marcador do slime |
|:---:|:---:|
| <img src="Assets/Editor/Vuforia/ImageTargetTextures/ARMarkers/knightimg_scaled.jpg" width="280"> | <img src="Assets/Editor/Vuforia/ImageTargetTextures/ARMarkers/slimeimg_scaled.jpg" width="280"> |

---

## Sumário

- [Como funciona](#como-funciona)
- [Tecnologias e versões](#tecnologias-e-versões)
- [Requisitos](#requisitos)
- [Replicando o ambiente](#replicando-o-ambiente)
- [Testando no editor com a webcam](#testando-no-editor-com-a-webcam)
- [Gerando o APK para Android](#gerando-o-apk-para-android)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Problemas comuns](#problemas-comuns)

---

## Como funciona

**Rastreamento (Vuforia)**
- A cena usa uma **ARCamera** do Vuforia e dois **Image Targets** da base de dados local `ARMarkers`:
  - **KnightTarget** → marcador `knightimg` → cavaleiro (`Cha_Knight`)
  - **SlimeTarget** → marcador `slimeimg` → slime (`Cha_Slime`)
- A base de dados (`Assets/StreamingAssets/Vuforia/ARMarkers.dat/.xml`) roda **offline** no aparelho e também contém os alvos `utfpr`, `2pila` e `2pilareverso`, que não são usados na cena.

**Gameplay**
- [`PlayerController.cs`](Assets/Scripts/PlayerController.cs): lê o **Fixed Joystick** da interface e move o cavaleiro pelo `Rigidbody` (velocidade = direção × 2), alternando as animações `Walk` e `Wait`.
  - O botão **Atacar** chama `Attack()`, que toca a animação `Attack` por toda a duração do clipe e trava o movimento enquanto isso (corrotina).
- [`SlimeController.cs`](Assets/Scripts/SlimeController.cs): quando o collider com a tag **`Sword`** (a espada do cavaleiro) entra no *trigger* do slime:
  - aplica **20 de dano** (vida inicial 100) e atualiza a barra de vida;
  - toca `Damage` e volta para `Wait`;
  - tem **cooldown de 1 s** entre golpes, para não contar o mesmo golpe várias vezes;
  - ao chegar a 0, toca `Dead` e o slime some depois de 2,5 s. São necessários **5 golpes**.

---

## Tecnologias e versões

| Componente | Versão / Origem |
|---|---|
| Unity Editor | **6000.0.43f1** (Unity 6) |
| Universal Render Pipeline (URP) | 17.0.4 |
| Vuforia Engine | **11.3.4** (pacote local, *não versionado*, veja abaixo) |
| Joystick Pack | Unity Asset Store, gratuito (*não versionado*) |
| Modelos Knight/Slime (`cha_data`) | Unity Asset Store, gratuito (*não versionado*) |

As versões dos pacotes da Unity estão travadas em [`Packages/manifest.json`](Packages/manifest.json) e [`Packages/packages-lock.json`](Packages/packages-lock.json).

> **Por que algumas dependências não estão no repositório?** O SDK do Vuforia tem 122 MB (acima do limite do GitHub) e a licença dele não permite redistribuição. Os pacotes da Asset Store também não podem ser redistribuídos em repositório público. Os passos abaixo mostram como obter cada um, todos gratuitos.

### Configurações de Player (Android)

| Configuração | Valor |
|---|---|
| Package name | `br.edu.utfpr.pacotee` |
| Minimum API Level | **Android 9.0 (API 28)** |
| Scripting Backend | Mono |
| Arquitetura | ARMv7 |
| Graphics APIs | Vulkan, OpenGL ES 3 |
| Color Space | Linear |

---

## Requisitos

**No computador**
- [Unity Hub](https://unity.com/download)
- **Unity 6000.0.43f1** com os módulos:
  - ✅ Android Build Support
  - ✅ OpenJDK
  - ✅ Android SDK & NDK Tools
- Conta gratuita no [Vuforia Developer Portal](https://developer.vuforia.com/)
- Conta Unity (para baixar os pacotes da Asset Store)
- Git

> Se a versão 6000.0.43f1 não aparecer no Hub, instale pelo [arquivo de versões da Unity](https://unity.com/releases/editor/archive).

**No celular**
- Android **9 ou superior**
- Depuração USB ativada (Opções do desenvolvedor → Depuração USB)
- Os dois marcadores impressos ou abertos em outra tela

---

## Replicando o ambiente

### 1. Clonar e abrir

```bash
git clone https://github.com/Jaaum32/ARMarkers.git
```

Abra o **Unity Hub** → **Add** → **Add project from disk** → selecione a pasta.

> Na primeira abertura vão aparecer **erros de compilação** (falta `Joystick` e o pacote do Vuforia). Isso é esperado: clique em **Ignore** / entre em **Safe Mode** e siga os passos abaixo.

### 2. Instalar o Vuforia Engine 11.3.4

1. Entre em [developer.vuforia.com/downloads/sdk](https://developer.vuforia.com/downloads/sdk). Se a 11.3.4 não estiver na lista principal, procure no arquivo de versões anteriores.
2. Baixe o pacote **Vuforia Engine 11.3.4 para Unity**, que vem como `add-vuforia-package-11-3-4.unitypackage`.
3. Com o projeto aberto: **Assets → Import Package → Custom Package…** → selecione o arquivo → **Import**.
4. O script de migração copia `com.ptc.vuforia.engine-11.3.4.tgz` para `Packages/`, que é exatamente o caminho que o `manifest.json` espera.

> Alternativa: se você já tiver o arquivo `com.ptc.vuforia.engine-11.3.4.tgz`, basta copiá-lo para a pasta `Packages/`.

### 3. Importar os pacotes da Asset Store

Importe os dois pacotes **mantendo os caminhos padrão**. Assim os arquivos ficam com os mesmos GUIDs e a cena reconecta as referências sozinha.

| Pacote | Onde obter | Pasta criada |
|---|---|---|
| **Joystick Pack** | [Asset Store #107631](https://assetstore.unity.com/packages/tools/input-management/joystick-pack-107631) | `Assets/Joystick Pack/` |
| **Pacote de personagens Knight & Slime** | Unity Asset Store (gratuito) | `Assets/cha_data/` |

No Unity: **Window → Package Manager → My Assets** → procure o pacote → **Download** → **Import**.

### 4. Configurar sua chave de licença do Vuforia

A chave **não** vem no repositório, porque é pessoal e vinculada à conta.

1. No [Vuforia Developer Portal](https://developer.vuforia.com/), abra o **License Manager** e gere uma **Basic License** (gratuita).
2. Copie a chave gerada.
3. No Unity, selecione `Assets/Resources/VuforiaConfiguration` (ou clique em **Open Vuforia Engine configuration** no objeto **ARCamera**) e cole em **App License Key**.

### 5. Abrir a cena

Abra **`Assets/Scenes/SampleScene.unity`**. Os objetos **KnightTarget** e **SlimeTarget** devem mostrar as imagens dos marcadores, e o cavaleiro e o slime aparecem sobre eles.

---

## Testando no editor com a webcam

O Vuforia usa a webcam do computador no modo Play:

1. Abra os marcadores no celular ou imprima-os.
2. Dê **Play** e mostre os marcadores para a webcam.
3. Use o joystick e o botão com o mouse.

---

## Gerando o APK para Android

1. **File → Build Profiles** (ou *Build Settings*) → **Android** → **Switch Platform**.
2. Confirme que `Assets/Scenes/SampleScene` está na lista de cenas.
3. Conecte o celular via USB e clique em **Build And Run**.
4. No app, aponte a câmera para os dois marcadores, um ao lado do outro, e lute!

> **Dica:** o projeto está configurado para **ARMv7 + Mono**. Para publicar na Google Play ou rodar melhor em aparelhos recentes, troque em **Player Settings → Other Settings** para **IL2CPP** e marque **ARM64**.

---

## Estrutura do projeto

```
ARMarkers/
├── Assets/
│   ├── Editor/
│   │   ├── Migration/            # Script do Vuforia que instala o pacote .tgz
│   │   └── Vuforia/ImageTargetTextures/ARMarkers/  # Imagens dos marcadores
│   ├── Resources/
│   │   └── VuforiaConfiguration.asset   # Configuração do Vuforia (chave vazia no repo)
│   ├── Scenes/SampleScene.unity          # Cena principal
│   ├── Scripts/
│   │   ├── PlayerController.cs   # Movimento por joystick + ataque
│   │   └── SlimeController.cs    # Dano, cooldown, barra de vida e morte
│   ├── StreamingAssets/Vuforia/  # Base de dados de marcadores (ARMarkers.dat/.xml)
│   ├── Joystick Pack/            # (Asset Store, não versionado)
│   └── cha_data/                 # (Asset Store, não versionado)
├── Packages/
│   ├── manifest.json             # Aponta para com.ptc.vuforia.engine-11.3.4.tgz
│   └── packages-lock.json
└── ProjectSettings/
```

---

## Problemas comuns

| Problema | Solução |
|---|---|
| `The type or namespace name 'Joystick' could not be found` | Falta importar o **Joystick Pack** (passo 3). |
| `Cannot find package com.ptc.vuforia.engine` | Falta o `.tgz` do Vuforia em `Packages/` (passo 2). |
| Cavaleiro/slime aparecem como "Missing Prefab" | O pacote `cha_data` não foi importado ou foi importado em outra pasta. Reimporte com o caminho padrão. |
| Tela preta / erro de licença ao dar Play | Chave do Vuforia vazia ou inválida (passo 4). |
| O marcador não é reconhecido | Melhore a iluminação, evite reflexo na tela/papel e mostre o marcador inteiro. |
| O slime não toma dano | O collider da espada precisa ter a tag **`Sword`** e estar marcado como **Is Trigger** no slime. |

---

Feito por [Jaaum32](https://github.com/Jaaum32).
