# 🚀 Space Robot

> Juego 2.5D de nave en Unity con control por empuje y combustible limitado, enemigos voladores, **disparo cargado**, **parada del tiempo estilo *The World*** y una **boss fight** con dos fases.

![Unity](https://img.shields.io/badge/Unity-6-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-scripts-239120?logo=csharp&logoColor=white)
![Render Pipeline](https://img.shields.io/badge/Render%20Pipeline-URP-blue)
![Input System](https://img.shields.io/badge/Input-Input%20System-orange)
![DOTween](https://img.shields.io/badge/Tweening-DOTween-green)
![Estado](https://img.shields.io/badge/estado-en%20desarrollo-yellow)

---

## 📑 Índice

1. [Descripción](#-descripción)
2. [Características](#-características)
3. [Cómo se juega](#-cómo-se-juega)
4. [Controles](#-controles)
5. [Sistemas principales](#-sistemas-principales)
6. [Estructura del proyecto](#-estructura-del-proyecto)
7. [Requisitos e instalación](#-requisitos-e-instalación)
8. [Configuración de la escena](#-configuración-de-la-escena)
9. [Arquitectura y decisiones de diseño](#-arquitectura-y-decisiones-de-diseño)
10. [Hoja de ruta](#-hoja-de-ruta)
11. [Créditos](#-créditos)
12. [Licencia](#-licencia)

---

## 📖 Descripción

**Space Robot** es un juego de nave en el que controlas el empuje y la rotación de una nave con físicas reales (`Rigidbody`). Cada segundo de propulsión gasta combustible, así que cada vuelo es una decisión: llegar a la **plataforma de aterrizaje** del nivel antes de quedarte sin energía, esquivando obstáculos, eliminando enemigos y recogiendo power-ups por el camino.

El juego se mueve en el plano XY con profundidad fija (**2.5D**). Los niveles avanzan en horizontal o en vertical, y el último reto es un **jefe** con barra de vida, disparos dirigidos y oleadas de enemigos.

---

## ✨ Características

- 🕹️ **Control de nave basado en físicas**: empuje relativo a la orientación, rotación manual y partículas de propulsores laterales.
- ⛽ **Combustible limitado** con barra en el HUD. Si te quedas sin combustible y tocas cualquier superficie que no sea la plataforma de aterrizaje, pierdes.
- ❤️ **Sistema de vidas** (3 por defecto) con invencibilidad temporal, material rojo al recibir un golpe y una cara en el HUD que empeora con cada vida perdida.
- 🔫 **Disparo con munición**, *object pool* de balas, sonidos aleatorios y cadencia configurable.
- 💥 **Disparo cargado**: cada 5 enemigos eliminados, el siguiente disparo es una bala enorme, gratuita y que **atraviesa** enemigos.
- ⏱️ **Parada del tiempo**: un power-up congela enemigos, proyectiles, jefe y obstáculos mientras tú sigues moviéndote, con una onda de pantalla completa (shader propio) en negativo y blanco y negro.
- 👾 **Enemigos voladores** con estados (idle, perseguir, volver), animación de aparición y *spawner* por grupos con reglas de seguridad.
- 👹 **Boss fight en 2 fases**: movimiento en ocho, disparo apuntado (en abanico en fase 2), oleadas de esbirros y barra de vida suave.
- 🧱 **Obstáculos animados** con DOTween: móviles, giratorios y que cambian de tamaño.
- 🚩 **Checkpoints** que persisten entre reintentos del mismo nivel.
- 🧭 **Menús completos**: menú principal, selector de niveles con bloqueo por progreso, ajustes de audio, créditos, pausa, pantalla de muerte y de victoria.
- 🔊 **Audio con mixer**: volúmenes de música y efectos guardados con `PlayerPrefs`, música de menú persistente entre escenas.

---

## 🎮 Cómo se juega

1. Despega e impulsa la nave con cuidado: el combustible se gasta mientras propulsas.
2. Dispara a los enemigos para sumar **100 puntos** por cada uno.
3. Con **5 kills** consigues un disparo cargado que elimina de un golpe.
4. Recoge power-ups: **combustible**, **munición**, **vida** y **parada del tiempo**.
5. Activa checkpoints por el camino: si mueres, reintentas desde el último.
6. Toca la **plataforma de aterrizaje (`LandingPad`)** para ganar el nivel.
7. En el nivel del jefe, derrótalo antes de que te desborden sus esbirros.

### Power-ups

| Power-up | Efecto | Se recoge solo si... |
|---|---|---|
| ⛽ Combustible | Rellena combustible (25 por defecto) | No tienes el depósito lleno |
| 🔫 Munición | Rellena balas | No tienes la munición al máximo |
| ❤️ Vida | Suma una vida | No estás al máximo de vidas |
| ⏱️ Parada del tiempo | Congela el mundo unos 5 s | Siempre (si ya está activo, **reinicia el contador**) |

### Qué te hace perder vida

| Fuente | Resultado |
|---|---|
| Enemigo (`Enemies`) | −1 vida |
| Explosión / proyectil del jefe (`Explosion`) | −1 vida |
| Barril (`Barrel`) | −1 vida y el barril se destruye |
| Sin combustible + tocar una superficie | Muerte instantánea |

Tras cada golpe hay un periodo de invencibilidad (1 s por defecto) sin sonido ni partículas adicionales.

---

## ⌨️ Controles

Los controles están definidos como `InputAction` serializadas en `PlayerMovement`, por lo que **se reasignan desde el Inspector**.

| Acción | Entrada |
|---|---|
| Propulsión | *(configurable en el Inspector)* |
| Rotación izquierda / derecha | *(configurable en el Inspector)* |
| Disparar | *(configurable en el Inspector)* |
| Pausa | `Esc` |

<!-- TODO: rellena la tabla con tus teclas/botones reales -->

---

## 🧩 Sistemas principales

### 🚀 Jugador

| Script | Función |
|---|---|
| `PlayerMovement` | Empuje con `AddRelativeForce`, rotación manual, consumo de combustible por segundo, HUD de combustible (texto + barra) y partículas/audio de propulsión |
| `PlayerShooting` | Cadencia, munición, bala del *pool*, disparo cargado, sonidos aleatorios y salida a un grupo del `AudioMixer` (SFX) |
| `PlayerHealth` | Vidas, invencibilidad, feedback de golpe con material rojo, caras del HUD y muerte |
| `CollisionManager` | Reacciona a las colisiones según el **tag** (`LandingPad`, `Explosion`, `Enemies`, `Barrel`) y controla la derrota por falta de combustible |

### 🔫 Munición y puntuación

| Script | Función |
|---|---|
| `ObjectPool` | Pool genérico: reutiliza objetos inactivos y crece si hace falta (balas y enemigos) |
| `BulletController` | Daño, vida útil, escala de la bala cargada y colisión contra `IDamageable` |
| `ScoreManager` | Puntos, progreso hacia el disparo cargado y rombos del HUD |
| `IDamageable` | Interfaz común para recibir daño: la usan enemigos normales y el jefe |

La bala cargada hace **9999 de daño**, es más grande y no se destruye al impactar, por lo que puede atravesar varios enemigos.

### 👾 Enemigos

| Script | Función |
|---|---|
| `FlyingEnemy` | Máquina de estados (idle / perseguir / volver), flotación y movimiento con DOTween, animación de aparición |
| `EnemiesHealth` | Vida desde un `EnemyData`, partículas de impacto, registro de *kill* en el `ScoreManager` |
| `EnemyData` | `ScriptableObject` con nombre, prefab, vida y daño |
| `EnemySpawner` | Grupos de aparición con *pools*, activados al pasar una posición en X o Y |

**Reglas del spawner:** los enemigos aparecen en una **elipse** alrededor de un `spawnCenter`, nunca bajo el suelo, **nunca detrás del jugador**, a una distancia mínima de la nave y **sin solaparse** entre ellos. Si no encuentra hueco, reintenta cada 0,25 s. También espera mientras el tiempo está parado.

### ⏱️ Parada del tiempo

Un mismo flag estático, `TimeStopManager.IsStopped`, es consultado al inicio del `Update` de cada elemento que debe congelarse (jefe, proyectiles, enemigos, spawner). Los movimientos hechos con **DOTween** se congelan con `DOTween.PauseAll()` y se reanudan con `PlayAll()`.

No se usa `Time.timeScale = 0` para que el jugador siga moviéndose.

Secuencia de la corrutina `TimeStopRoutine`:

1. Activa `IsStopped`, pausa DOTween, reproduce el sonido y pausa la música.
2. **Onda en negativo** que se expande desde la nave hasta cubrir la pantalla.
3. Fundido a **blanco y negro**, que se mantiene durante toda la parada.
4. Espera hasta `stopEndTime`. Si recoges otro power-up, solo se alarga ese instante final.
5. Fundido de vuelta al negativo.
6. Reanuda el tiempo con una **onda inversa** que devuelve el color desde la nave.

El efecto visual lo dibuja `TimeStopFullscreen.shader` (URP), controlado desde código mediante estas propiedades: `_Radius`, `_Center`, `_Reverse`, `_Hold`, `_EdgeWidth`, `_Desaturate`, `_Contrast`, `_HoldInvert` y `_RingColor`.

### 👹 Jefe

| Script | Función |
|---|---|
| `BossController` | Activación por distancia, movimiento en ocho, disparo apuntado, cambio de fase y oleadas de esbirros |
| `BossHealth` | Vida, tope de daño por golpe, barra de vida con suavizado, partículas y evento de muerte |
| `BossProjectile` | Proyectil cinemático con tag `Explosion`; se congela con la parada del tiempo |

**Comportamiento**

- El jefe es **invulnerable hasta que empieza el combate** (cuando la nave entra en su `activationRange`).
- Al empezar, todos los enemigos persiguen al jugador desde cualquier distancia (`FlyingEnemy.AlwaysChase`).
- **Fase 1:** un disparo dirigido al jugador cada 2 s.
- **Fase 2** (por debajo del 50 % de vida): dispara en **abanico de 3 proyectiles** y más rápido (×0,6 de intervalo), y lanza una oleada de esbirros de inmediato.
- Cada 12 s lanza otra oleada mediante `EnemySpawner.SpawnGroupNow(index)`.
- Daño máximo por golpe de **60** sobre 300 de vida: ni siquiera el disparo cargado (9999) lo mata de un golpe.
- Al morir: se detienen los *spawns*, se desactivan los esbirros y se invoca el evento `onDeath` (por ejemplo, para la victoria).

### 🧭 Flujo de juego y menús

| Script | Función |
|---|---|
| `MenuManager` | Navegación entre escenas: nivel, selector, créditos, ajustes y salir |
| `LevelSelector` / `LevelSelectUnlocker` | Activa solo los botones de niveles desbloqueados (`PlayerPrefs`, clave `UnlockedLevel`) |
| `PauseMenu` | Pausa con `Esc`, cursor visible, botones de reanudar y salir al menú |
| `DeathScreen` | Fundido de música, panel con *Reintentar* y *Menú* |
| `VictoryScreen` | Fundido de audio, panel con *Siguiente nivel* (oculto si es el último) y *Menú* |
| `LandingPadTrigger` | Detecta la llegada a la plataforma y muestra la victoria |
| `Checkpoint` / `CheckpointData` / `CheckpointRespawn` | Guardan y restauran posición y rotación al reintentar |
| `SettingsMenu` / `AudioVolumeLoader` | Sliders de música y SFX con conversión a decibelios y persistencia |
| `MusicManager` | Música de menú persistente entre escenas (`DontDestroyOnLoad`, patrón singleton) |
| `CreditsManager` | Vuelta al menú desde los créditos |

### 🧱 Obstáculos

| Script | Efecto |
|---|---|
| `MovingObstacle` | Va y vuelve entre su posición y `posición + movimiento` (*yoyo*, ease sinusoidal) |
| `RotatingObstacle` | Rotación continua con DOTween |
| `SizeObstacle` | Cambio de escala en bucle |

---

## 📂 Estructura del proyecto

```text
Assets/
└── Scripts/
    ├── Player/
    │   ├── PlayerMovement.cs
    │   ├── PlayerShooting.cs
    │   ├── PlayerHealth.cs
    │   └── CollisionManager.cs
    ├── Combat/
    │   ├── BulletController.cs
    │   ├── ObjectPool.cs
    │   ├── ScoreManager.cs
    │   └── IDamageable.cs
    ├── Enemies/
    │   ├── FlyingEnemy.cs
    │   ├── EnemiesHealth.cs
    │   ├── EnemyData.cs
    │   └── EnemySpawner.cs
    ├── Boss/
    │   ├── BossController.cs
    │   ├── BossHealth.cs
    │   └── BossProjectile.cs
    ├── TimeStop/
    │   ├── TimeStopManager.cs
    │   ├── TimeStopPowerUp.cs
    │   ├── TimeStopFullscreen.shader
    │   └── TimeStopMaterial.mat
    ├── PowerUps/
    │   ├── FuelPowerUp.cs
    │   ├── AmmoPowerUp.cs
    │   └── LifePowerUp.cs
    ├── Obstacles/
    │   ├── MovingObstacle.cs
    │   ├── RotatingObstacle.cs
    │   └── SizeObstacle.cs
    ├── Level/
    │   ├── LandingPadTrigger.cs
    │   ├── Checkpoint.cs
    │   ├── CheckpointData.cs
    │   └── CheckpointRespawn.cs
    └── UI/
        ├── MenuManager.cs
        ├── LevelSelector.cs
        ├── LevelSelectUnlocker.cs
        ├── PauseMenu.cs
        ├── DeathScreen.cs
        ├── VictoryScreen.cs
        ├── SettingsMenu.cs
        ├── AudioVolumeLoader.cs
        ├── MusicManager.cs
        ├── CreditsManager.cs
        └── TextFuel.cs
```

> Esta es la organización recomendada por carpetas; en el proyecto actual los scripts pueden estar todos en una sola carpeta `Scripts/`.

---

## 🛠️ Requisitos e instalación

### Requisitos

| Requisito | Notas |
|---|---|
| **Unity 6** | El código usa APIs de Unity 6 (`Rigidbody.linearVelocity`, `FindObjectsByType`, `FindAnyObjectByType`) |
| **Universal Render Pipeline (URP)** | El shader del efecto de tiempo parado está escrito para URP |
| **Input System** | Paquete `com.unity.inputsystem` |
| **TextMeshPro** | Para textos del HUD |
| **[DOTween](http://dotween.demigiant.com/)** | Animaciones y movimiento de enemigos/obstáculos; hay que importarlo y ejecutar su *Setup* |

### Instalación

```bash
# 1. Clona el repositorio
git clone https://github.com/<tu-usuario>/<tu-repositorio>.git

# 2. Abre la carpeta con Unity Hub (Add > Add project from disk)
# 3. Importa DOTween desde el Asset Store (Window > Package Manager > My Assets)
#    y ejecuta Tools > Demigiant > DOTween Utility Panel > Setup DOTween
# 4. Abre la escena MainMenu y pulsa Play
```

> **Nota:** si DOTween es un asset de pago o de terceros que no puedes redistribuir, **no lo subas al repositorio** y añádelo al `.gitignore`.

### Escenas

Añade todas estas escenas a **File ▸ Build Profiles ▸ Scene List**, con estos nombres exactos, porque el código las carga por nombre:

| Escena | Uso |
|---|---|
| `MainMenu` | Menú principal |
| `SelectLevel` | Selector de niveles (cargada desde `MenuManager.StartGameMenu()`) |
| `Level1`, `Level2`, ... | Niveles (cargados con `Level{n}`) |
| `Settings` | Ajustes de audio |
| `Credits` | Créditos |

El botón *Siguiente nivel* carga la escena con el siguiente `buildIndex`, así que el **orden en Build Settings importa**.

---

## 🧰 Configuración de la escena

### Tags necesarios

Crea estos tags en **Project Settings ▸ Tags and Layers**:

| Tag | Usado por |
|---|---|
| `Player` | Nave del jugador |
| `Enemies` | Enemigos y esbirros (las balas y el jefe los reconocen por aquí) |
| `Explosion` | Proyectiles del jefe y peligros que quitan vida |
| `Barrel` | Barriles destructibles |
| `LandingPad` | Plataforma de aterrizaje / meta |
| `Launchpad` | Plataforma de despegue |

### La nave (Player)

Componentes en el objeto del jugador: `Rigidbody`, `AudioSource`, `PlayerMovement`, `PlayerShooting`, `PlayerHealth`, `CollisionManager` y `ObjectPool` (con el prefab de la bala). Debe tener un hijo llamado **`ShootPoint`**, de donde salen las balas.

### Efecto de parada del tiempo

1. Crea un material con el shader **`Custom/TimeStopFullscreen`**.
2. Añade un **Full Screen Pass Renderer Feature** al *Renderer* de URP y asígnale ese material.
3. Arrastra el material al campo *Effect Material* del `TimeStopManager`.
4. Crea un objeto vacío con `TimeStopManager` (sonidos, duración y, opcionalmente, el `AudioSource` de la música).
5. Coloca prefabs con `TimeStopPowerUp` y un *Collider* con *Is Trigger* activado.

### Jefe

1. Añade `BossHealth` y `BossController` al objeto del jefe (el segundo exige el primero).
2. Asigna el prefab del proyectil, el `firePoint`, la barra de vida (`healthBarRoot` y `healthBarFill`) y el `EnemySpawner`.
3. En el `EnemySpawner`, deja un grupo reservado para el jefe y pon su índice en **Minion Group Index** del `BossController`.
4. Conecta la victoria en el evento `onDeath` del `BossHealth`.

### Spawner de enemigos

Cada `SpawnGroup` define: pool, centro de aparición, color, posición de inicio (X, o Y en niveles verticales), cantidad, intervalo y rotación opcional. Los ajustes globales (radios de la elipse, separación mínima, distancia a la nave, altura mínima) están en el propio componente.

---

## 🏗️ Arquitectura y decisiones de diseño

- **Flag global en vez de `Time.timeScale`:** el tiempo parado solo debe afectar al mundo, no a la nave. Cada sistema decide cómo congelarse (`return` en el `Update`, `PauseAll` de DOTween o `WaitUntil` en corrutinas).
- **Proyectiles cinemáticos:** `BossProjectile` mueve su `transform` por código, así que el mismo `return` los congela sin tocar la física.
- **`IDamageable`:** las balas no distinguen entre enemigo normal y jefe, solo llaman a `TakeDamage`.
- **Object pooling:** balas y enemigos se reutilizan; por eso hay métodos como `FlyingEnemy.Spawn()` y `BulletController.SetCharged()` que reinician el estado del objeto cada vez que sale del pool.
- **Tope de daño en el jefe:** `maxDamagePerHit` evita que el disparo cargado rompa el combate.
- **Barra de vida suave:** separa la vida real de la fracción mostrada y la acerca con `Mathf.MoveTowards`.
- **Limpieza de tweens:** `DOKill()` al desactivar o destruir objetos animados y `SetLink(gameObject)` en los obstáculos evitan avisos de objetos nulos.
- **Estado estático reiniciado:** `TimeStopManager`, `FlyingEnemy.AlwaysChase` y `CheckpointData` se reinician en `Awake`/`OnDestroy`/al salir al menú para no arrastrar valores entre escenas.
- **2.5D:** el spawner, el jefe y sus proyectiles fuerzan la `Z` del jugador para que todo ocurra en su mismo plano de profundidad.

---

## 🗺️ Hoja de ruta

- [x] Movimiento con combustible y disparo
- [x] Vidas, HUD y pantallas de muerte/victoria
- [x] Spawner de enemigos con *pooling*
- [x] Disparo cargado por kills
- [x] Parada del tiempo con shader
- [x] Boss fight de dos fases
- [x] Checkpoints, pausa y ajustes de audio
- [ ] Más niveles
- [ ] Más tipos de enemigo y de jefe
- [ ] Guardado del progreso al ganar un nivel
- [ ] Soporte para mando
- [ ] Build jugable publicada (itch.io)

<!-- TODO: ajusta esta lista a tus planes reales -->

---

## 🙌 Créditos

- Desarrollo: **G** <!-- TODO: añade tu nombre o enlace a tu perfil -->
- [DOTween](http://dotween.demigiant.com/) por Demigiant
- <!-- TODO: modelos, música, efectos de sonido y otros assets de terceros con su licencia -->

---

## 📄 Licencia

<!-- TODO: elige una licencia (por ejemplo MIT) y añade el archivo LICENSE -->
Pendiente de definir. Mientras no haya un archivo `LICENSE`, todos los derechos quedan reservados.
