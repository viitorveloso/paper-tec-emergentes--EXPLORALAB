# Meta Quest 2

O projeto usa Unity 6000.0.83f1 e gera um aplicativo Android para executar diretamente no headset. Nesta máquina, o Android Build Support, o SDK, o NDK e o OpenJDK estão instalados no Unity da conta do usuário. O instalador oficial concluiu sem elevação de administrador.

## Controles e cena

- Use o analógico esquerdo para andar e o direito para girar. Os pontos de teleporte complementam a circulação pelo laboratório, pavilhão, exposição e exterior.
- Aponte para uma das portas de vidro ou aproxime a mão do puxador. Aperte o botão lateral de pegar para abrir. Aperte novamente para fechar. A entrada do Sebrae Lab e a porta de vidro dos fundos são interativas.
- Para pegar um produto configurado, aperte e segure o botão lateral de pegar. Solte o botão para largar o produto. Os objetos voltam à exposição após serem soltos.

O teste em modo Play confirmou 52 destinos de teleporte e 68 objetos registrados para interação. Em ambas as portas, o teste confirmou a colisão com a porta fechada, a passagem livre com a porta aberta e a colisão restaurada após fechar.

## Gerar o APK

A cena de entrada é `Assets/Scenes/Sebrae.unity`. O APK de desenvolvimento é gerado em `Builds/Quest2/SebraeLabVR-Quest2.apk` com Android ARM64, IL2CPP e texturas ASTC. No Unity, use **SebraeLab → Quest 2 → Gerar APK de desenvolvimento**. Também é possível executar o comando abaixo com o projeto fechado no Unity.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/VRSetup/Quest2.ps1 -Action Build
```

## Conectar o headset

Com o modo de desenvolvedor habilitado na conta Meta, conecte o Quest 2 com um cabo USB de dados e aceite a depuração USB na tela dos óculos. O comando abaixo lista os dispositivos disponíveis para instalar o APK.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/VRSetup/Quest2.ps1 -Action Devices
```

A confirmação da circulação pelo cenário inteiro, da resposta dos controles e do desempenho depende de uma visita no headset.

- [Unity 6000.0.83f1 e módulos oficiais](https://unity.com/releases/editor/whats-new/6000.0.83f1)
- [Configuração do dispositivo para desenvolvimento Meta Quest](https://developers.meta.com/vr/documentation/native/android/mobile-device-setup/)
