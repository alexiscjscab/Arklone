# Arklone

Arklone es un juego 2D de romper bloques hecho en Unity. El jugador mueve una paleta para mantener la pelota en juego, destruye los bloques y avanza por dos niveles.

## Requisitos

- Unity **6000.3.22f1**. El proyecto declara esta versión en `ProjectSettings/ProjectVersion.txt`.
- Los paquetes del proyecto se restauran desde `Packages/manifest.json` al abrirlo en Unity.

## Cómo abrir y jugar

1. Abre Unity Hub y selecciona **Add / Open project**.
2. Selecciona la carpeta raíz del proyecto (la que contiene `Assets`, `Packages` y `ProjectSettings`).
3. Abre `Assets/Scenes/StartScreen.unity` y pulsa **Play**.
4. En el menú, selecciona **JUGAR** para comenzar `Level1`.

Las escenas incluidas en Build Settings están ordenadas así:

1. `StartScreen`
2. `Level1`
3. `Level2`
4. `EndScreen`

Mantén `Level1`, `Level2` y `EndScreen` en ese orden: `GameManager` avanza a la siguiente escena por índice cuando se destruyen todos los bloques de un nivel.

## Cómo era el menú antes

La escena de inicio ya tenía el fondo, el título **ARKLONE** y un botón **Jugar**. El botón estaba conectado a `GameManager.LoadNextScene`; no había opciones separadas para créditos o portafolio, ni un tratamiento visual propio para hover y selección.

## Qué se cambió

- Se reemplazó la presentación de inicio por un menú arcade de tonos azul oscuro y detalles cian.
- Se agregó `arkalone-background.png` como fondo compartido del menú principal y Créditos.
- Se usó una tarjeta translúcida azul-violeta, bordes suaves y un pequeño panel decorativo con los sprites reales de bloques, pelota y paleta para conectar el menú con el arte del juego.
- Se agregaron los botones **JUGAR**, **CREDITOS**, **PORTAFOLIO** y **SALIR**.
- El botón **CREDITOS** abre una pantalla con el nombre del autor, un enlace al portafolio y la opción de volver.
- Los botones cambian de color al pasar el cursor o seleccionarlos, y se agrandan suavemente. La selección también funciona con teclado mediante el EventSystem.
- Se conectó **JUGAR** directamente con la escena `Level1`.
- Se corrigió la escala del Canvas de la pantalla inicial para que no quede invisible.

## Cómo funciona el menú

El componente `StartScreenMenu` está agregado al Canvas de `StartScreen.unity`. Al iniciar:

1. Normaliza la escala del Canvas.
2. Carga el fondo desde `Assets/Resources/arkalone-background.png` y crea una capa semitransparente, las tarjetas, los textos y los botones encima.
3. Muestra el menú principal y selecciona **JUGAR** inicialmente.

La interfaz se construye por código durante la ejecución; no se crean prefabs para estos botones. Por eso, los cambios de textos, posiciones, colores y acciones se hacen en `Assets/Scripts/StartScreenMenu.cs`. El enlace al portafolio está en la constante `PortfolioUrl`.

`Assets/Scripts/MenuButtonHover.cs` se encarga de la animación de escala al pasar el cursor o mover la selección con teclado. El color de hover y el color de pulsación se configuran en el `ColorBlock` del botón dentro de `StartScreenMenu`.

La escena se limpió de los elementos estáticos y del `GameManager` que solo usaba el menú anterior. La jerarquía conserva `Main Camera`, `Canvas` y `EventSystem`. Como la interfaz se crea en `Start()`, el Canvas aparece vacío en modo edición; pulsa **Play** para ver el menú y Créditos.

## Estructura del proyecto

```text
Assets/
  Scenes/
    StartScreen.unity   Menú de inicio
    Level1.unity        Primer nivel
    Level2.unity        Segundo nivel
    EndScreen.unity     Pantalla final
  Scripts/
    StartScreenMenu.cs  Construcción y navegación del menú
    MenuUiFactory.cs    Creación reutilizable de controles UI
    MenuButtonHover.cs  Efecto hover y selección de botones
    GameManager.cs      Puntuación, vidas, HUD y flujo de escenas
    BreakableBlock.cs   Resistencia, categoría, daño y puntuación por bloque
    PlayerMovement.cs   Movimiento horizontal de la paleta
    BallMovement.cs     Lanzamiento de la pelota
    BallColllision.cs   Rebotes dirigidos en la paleta, bloques y zona de pérdida
  Resources/
    arkalone-background.png  Fondo del menú y de Créditos
  Sprites/              Fondo, pelota, paleta y bloques
  Prefabs/               Bloques y objetos reutilizables del juego
```

### Diseño de niveles y bloques

Las formaciones están configuradas manualmente en las escenas existentes y agrupadas bajo el objeto `Blocks`. Cada instancia hereda su sprite y colisión de un prefab, y guarda su categoría, resistencia y puntuación en la escena.

| Nivel | Formación | Bloques simples | Normales | Resistentes | Puntuación máxima |
|---|---:|---:|---:|---:|---:|
| `Level1` | 5 filas, simétrica con espacios en la base | 12 | 12 | 5 | 670 |
| `Level2` | 6 filas, estructura central con alas y huecos | 8 | 19 | 9 | 1.230 |

| Categoría | Prefabs | Impactos | Puntos por bloque destruido |
|---|---|---:|---:|
| Simple | `BlueBlock`, `GreenBlock`, `YellowBlock` | 1 | 10 |
| Normal | `RedBlock`, `WhiteBlock` | 2 | 25 |
| Resistente | `PurpleBlock` | 3 | 50 en `Level1`; 75 en `Level2` |

El HUD muestra la puntuación y las **3 vidas** iniciales. Perder una pelota resta una vida y la devuelve a la paleta, lista para lanzarla de nuevo; conserva la posición de la paleta, los bloques restantes y la puntuación. Las vidas y la puntuación también se conservan al pasar de `Level1` a `Level2`. Al perder la última vida se inicia una partida nueva desde `Level1`.

### Flujo del juego

- `PlayerMovement` lee el eje `Horizontal` para mover la paleta.
- `BallMovement` espera la acción `Launch` para lanzar la pelota.
- `BallColllision` dirige el rebote según el punto de contacto con la paleta: el centro mantiene una desviación mínima y los bordes generan trayectorias más laterales.
- `BallColllision` aplica un impacto a los bloques con el tag `Block`; al destruir uno, suma sus puntos y actualiza la condición de victoria. La zona `LossZone` resta una vida sin recargar la escena.
- `BreakableBlock` mantiene los impactos restantes por bloque y cambia su color al recibir daño.
- `GameManager` cuenta los bloques al iniciar. Cuando ya no quedan, carga la escena siguiente (`Level1` → `Level2` → `EndScreen`).
- Se conservaron los sprites pixel art existentes y los prefabs de bloques. `YellowBlock` recibió un `BoxCollider2D`, que era el único que no tenía colisión.

Los controles del juego usan los nombres de entrada `Horizontal` y `Launch`; revisa **Edit > Project Settings > Input Manager** si no responden como esperas.

## Portafolio

El enlace se puede abrir desde el menú principal o desde Créditos:

[alexisbeasdev.vercel.app](https://alexisbeasdev.vercel.app/)

## Crear la versión portable para Windows

Cada vez que cambies scripts, escenas o ajustes del juego, vuelve a generar la build para incluir esos cambios; hacer commit o push no actualiza automáticamente la copia portable. Esto no crea un instalador: produce una carpeta portable que se puede ejecutar sin abrir Unity. Las cuatro escenas deben estar habilitadas en **File > Build Profiles** y en el orden indicado en la sección de Build Settings.

1. Guarda los cambios y cierra Unity Editor para evitar que la compilación por terminal choque con una instancia abierta del mismo proyecto.
2. Abre PowerShell desde cualquier carpeta y ejecuta:

```powershell
$unity = "C:\Program Files\Unity\Hub\Editor\6000.3.22f1\Editor\Unity.exe"
$project = "C:\Users\Usuario\Documents\Cursos-Proyectos\unity\Arkanoid"
$out = Join-Path $env:USERPROFILE "Desktop\ARKLONE"
$exe = Join-Path $out "ARKLONE.exe"
$log = Join-Path $out "build.log"

New-Item -ItemType Directory -Force -Path $out | Out-Null
& $unity -batchmode -quit -nographics -projectPath $project `
  -buildTarget Win64 -buildWindows64Player $exe -logFile $log

if ($LASTEXITCODE -ne 0) {
    Get-Content -LiteralPath $log -Tail 60
    throw "La build de Unity falló."
}
```

Si instalaste Unity en otra ruta o moviste el proyecto, actualiza `$unity` o `$project`. La primera compilación puede tardar varios minutos mientras Unity importa recursos y shaders; no vuelvas a ejecutar el comando mientras ese proceso siga activo.

3. Comprueba el resultado:

```powershell
Select-String -LiteralPath $log -Pattern "Build Successful|Build Finished, Result: Success"
Test-Path -LiteralPath $exe
Test-Path -LiteralPath (Join-Path $out "ARKLONE_Data")
```

La carpeta `Desktop\ARKLONE` debe conservar juntos `ARKLONE.exe`, `ARKLONE_Data`, `UnityPlayer.dll`, `MonoBleedingEdge` y los demás archivos generados. No muevas ni compartas únicamente el `.exe`.

El acceso directo `ARKLONE.lnk` del escritorio apunta a esa ruta fija y seguirá funcionando al reconstruir en la misma carpeta. Si mueves la carpeta portable, crea de nuevo el acceso directo apuntando al nuevo `.exe`. Antes de compartir la build, prueba el recorrido desde el menú hasta Créditos, el rebote de la pelota y la pérdida de vidas en Windows.

## Comprobación

La comprobación final de las escenas, colisiones, puntuación y progresión debe hacerse en Unity Play Mode. Abre `StartScreen` y prueba el recorrido completo hasta `EndScreen`, incluyendo la pérdida de vidas y el reinicio del nivel.
