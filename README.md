# Cursed Teacher

Juego de terror en primera persona. Te quedaste encerrado en una escuela técnica, de noche y sin luz: hay que juntar las horas, conseguir las llaves resolviendo trabajos de cada carrera y escapar antes de que te agarre el profesor.

Empezó en 2020 como proyecto de la secundaria y se terminó en 2026.

## Jugar

En **Releases** está `Instalar Cursed Teacher.exe` (Windows de 64 bits, unos 400 MB instalado). No pide permisos de administrador.

Como no está firmado, Windows puede mostrar "Windows protegió su PC": se entra en **Más información** y después en **Ejecutar de todas formas**.

## Abrirlo en Unity

- Unity **6000.7.1f1**.
- La partida es la escena `Assets/_ssets/Pruebas juego/Pruebas Juego (3).unity`; el menú, `Assets/Scenes/Menu.unity`.
- Cómo está armado y qué se puede ajustar: `Assets/Escuela/LEEME.txt`.
- Lo que quedó pendiente: `Assets/Escuela/PENDIENTES.txt`.
- Para rehacer el instalador después de compilar el juego:

```powershell
powershell -ExecutionPolicy Bypass -File Instalador\armar.ps1 -Juego "carpeta del juego compilado"
```

## Créditos y licencias

- El profesor es "The Bouncer" de Jungle Jim (Sketchfab), licencia CC BY 4.0.
- Texturas y modelos de Poly Haven, ambientCG y loafbrr, y sonidos de Kenney: todos CC0. El detalle está en `Assets/Escuela/LEEME.txt`.
- **La música y algunos sonidos tienen derechos de autor** (entre otros, Berserk y The Binding of Isaac). Hay que reemplazarlos antes de hacer público el repositorio o el juego.
