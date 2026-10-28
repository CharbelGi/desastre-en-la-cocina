🎮 CatchGame3 — Videojuego desarrollado en Unity

📌 1. Descripción del proyecto

**CatchGame3** es un proyecto de desarrollo de videojuegos creado con el motor gráfico **Unity**, utilizando el lenguaje de programación **C#** para implementar las mecánicas, interacciones y funcionalidades del juego.

El videojuego presenta una temática de cocina, donde el jugador interactúa con diferentes elementos como alimentos, utensilios y escenarios, mediante mecánicas diseñadas para ofrecer una experiencia dinámica y entretenida.

El objetivo principal es desarrollar un videojuego funcional que integre movimientos de personajes, generación de objetos, interacción con elementos del escenario, menús y diferentes pantallas.

El proyecto es desarrollado de manera colaborativa por un equipo de cinco integrantes, quienes participan en el diseño de escenarios, programación de scripts, implementación de recursos gráficos y pruebas de funcionamiento.

Para administrar los avances se utilizan **Git, GitHub y GitHub Desktop**, permitiendo trabajar mediante ramas individuales e integrar las funcionalidades a la rama principal de desarrollo `develop` a través de Pull Requests.

Objetivos del proyecto

- Desarrollar un videojuego interactivo utilizando Unity.
- Implementar funcionalidades mediante programación en C#.
- Diseñar personajes, escenarios y elementos gráficos.
- Organizar los recursos mediante escenas, scripts y prefabs.
- Aplicar control de versiones utilizando Git y GitHub.
- Fomentar el trabajo colaborativo y las buenas prácticas de programación.

---

🛠️ 2. Stack del proyecto

El desarrollo de CatchGame3 utiliza diferentes herramientas y tecnologías que permiten crear, programar, administrar y ejecutar el videojuego.

| Tecnología | Descripción |
|---|---|
| **Unity** | Motor de desarrollo utilizado para crear el videojuego, gestionar escenas, objetos y animaciones. |
| **C#** | Lenguaje de programación utilizado para desarrollar scripts y mecánicas del juego. |
| **Visual Studio Code** | Editor utilizado para escribir, modificar y organizar los scripts. |
| **Unity Hub** | Herramienta utilizada para administrar proyectos y versiones de Unity. |
| **Git** | Sistema de control de versiones para registrar los cambios del proyecto. |
| **GitHub** | Plataforma utilizada para almacenar el repositorio y colaborar en equipo. |
| **GitHub Desktop** | Aplicación gráfica para administrar commits, ramas y actualizaciones. |

Herramientas complementarias

- **Unity Inspector:** permite configurar propiedades y componentes de los objetos.
- **Unity Console:** facilita la identificación de errores y mensajes durante la ejecución.
- **GitHub Pull Requests:** permiten revisar e integrar los avances de los colaboradores.
- **Unity Asset Store:** proporciona recursos y complementos para el desarrollo del videojuego.

---

🏗️ 3. Arquitectura del proyecto

CatchGame3 utiliza una arquitectura basada en escenas, objetos y componentes de Unity, permitiendo organizar los recursos gráficos, scripts, escenarios y funcionalidades del videojuego.

Esta estructura facilita la separación de responsabilidades, el mantenimiento del código y la integración de nuevas funcionalidades desarrolladas por los integrantes del equipo.

📁 3.1 Estructura de carpetas

La siguiente estructura representa la organización del proyecto identificada en Unity.

```text
catchgame3/
│
├── Assets/
│   ├── _Project/
│   │   ├── Art/
│   │   │   └── sprites/
│   │   │       ├── ChefTomas
│   │   │       ├── fondo
│   │   │       ├── Manzana
│   │   │       ├── menu
│   │   │       ├── pantalla
│   │   │       └── Sarten
│   │   │
│   │   ├── Audio/
│   │   ├── Data/
│   │   ├── Prefabs/
│   │   │
│   │   ├── Scenes/
│   │   │   ├── menu_fernando.unity
│   │   │   ├── pantallacarga_majo.unity
│   │   │   └── Pieza1_zepe.unity
│   │   │
│   │   └── Scripts/
│   │       └── Player/
│   │           ├── ChefController.cs
│   │           ├── FallingObject.cs
│   │           ├── GameManager.cs
│   │           ├── ItemSpawner.cs
│   │           ├── MainMenuController.cs
│   │           └── pantallacarga.cs
│   │
│   ├── _Recovery/
│   ├── Scenes/
│   ├── Settings/
│   ├── TextMesh Pro/
│   └── Welcome/
│
├── Packages/
├── ProjectSettings/
├── .gitignore
└── README.md
```

🎨 3.2 Recursos gráficos (Sprites)

**Ubicación:** `Assets/_Project/Art/sprites/`

Esta carpeta contiene los elementos gráficos utilizados para representar personajes, objetos y escenarios dentro del videojuego.

| Recurso | Descripción |
|---|---|
| `ChefTomas` | Sprite del personaje principal, representado por un chef. |
| `fondo` | Imagen utilizada como fondo visual de los escenarios. |
| `Manzana` | Elemento gráfico de una manzana utilizada como objeto interactivo. |
| `menu` | Recurso gráfico utilizado para representar el menú del videojuego. |
| `pantalla` | Imagen utilizada para la presentación visual de una pantalla del juego. |
| `Sarten` | Recurso gráfico de una sartén utilizada como elemento dentro del videojuego. |

🎮 3.3 Organización de escenas

**Ubicación:** `Assets/_Project/Scenes/`

Las escenas permiten dividir el videojuego en diferentes pantallas y escenarios, facilitando su desarrollo y mantenimiento.

| Escena | Descripción |
|---|---|
| `menu_fernando` | Escena destinada a la presentación del menú principal del videojuego. |
| `pantallacarga_majo` | Escena destinada a mostrar una pantalla de carga durante la navegación. |
| `Pieza1_zepe` | Escena correspondiente a una sección o nivel del videojuego. |

💻 3.4 Organización de scripts

**Ubicación:** `Assets/_Project/Scripts/Player/`

El videojuego utiliza scripts desarrollados en C#, encargados de implementar la lógica, las interacciones y el comportamiento de los objetos dentro de Unity.

| Script | Funcionalidad prevista |
|---|---|
| `ChefController.cs` | Controlar el comportamiento y los movimientos del personaje principal. |
| `FallingObject.cs` | Administrar el comportamiento de los objetos que caen dentro del escenario. |
| `GameManager.cs` | Gestionar las reglas generales, los estados y el funcionamiento del videojuego. |
| `ItemSpawner.cs` | Controlar la generación de objetos durante la partida. |
| `MainMenuController.cs` | Administrar las acciones y la navegación del menú principal. |
| `pantallacarga.cs` | Gestionar el comportamiento de la pantalla de carga. |

*Las funciones descritas se basan en los nombres de los scripts y pueden actualizarse conforme avance su implementación.*

🧩 3.5 Carpetas complementarias

- **Audio:** almacenamiento de efectos de sonido y música.
- **Data:** organización de información y configuraciones.
- **Prefabs:** almacenamiento de objetos reutilizables.
- **Settings:** recursos de configuración del proyecto.
- **TextMesh Pro:** componentes para representar textos e interfaces.
- **Packages:** administración de paquetes y dependencias.
- **ProjectSettings:** configuración general del proyecto Unity.

---

## ▶️ 4. Ejecución del proyecto — Rama principal develop

Para ejecutar CatchGame3 desde la **rama principal de desarrollo `develop`**, es necesario contar con Unity Hub, una versión compatible del editor Unity y acceso al repositorio de GitHub.

4.1 Requisitos previos

- Tener instalado Unity Hub.
- Contar con la versión de Unity utilizada por el proyecto.
- Tener instalado Git o GitHub Desktop.
- Disponer de Visual Studio Code con las extensiones de C# y Unity.
- Contar con acceso al repositorio `catchgame3`.

4.2 Clonar el repositorio desde la rama develop

Abrir una terminal y ejecutar:

```bash
git clone -b develop https://github.com/CharbelGi/catchgame3.git
```

Este comando descarga el repositorio y selecciona automáticamente la rama `develop`, que contiene los avances integrados del equipo.

También puede realizarse desde GitHub Desktop:

1. Abrir GitHub Desktop.
2. Seleccionar **File → Clone repository**.
3. Buscar el repositorio `catchgame3`.
4. Seleccionar una carpeta de destino.
5. Presionar **Clone**.
6. En **Current Branch**, seleccionar `develop`.

4.3 Verificar la rama principal

Para comprobar que el proyecto se encuentra en `develop`, ejecutar:

```bash
git branch
```

El resultado esperado es:

```text
* develop
```

El asterisco indica la rama activa.

4.4 Abrir el proyecto en Unity

1. Abrir Unity Hub.
2. Seleccionar **Projects**.
3. Hacer clic en **Add → Add project from disk**.
4. Buscar la carpeta `catchgame3`.
5. Seleccionar la carpeta principal del proyecto.
6. Esperar a que Unity cargue e importe los archivos.

### 4.5 Ejecutar el videojuego

1. Abrir el proyecto en Unity.
2. Acceder a la carpeta `Assets/_Project/Scenes`.
3. Seleccionar la escena que se desea ejecutar.
4. Presionar el botón **Play**.
5. Verificar el funcionamiento del videojuego.

### 4.6 Descargar actualizaciones de develop

Para obtener los cambios más recientes de la rama principal:

```bash
git checkout develop
git pull origin develop
```

Este procedimiento actualiza la copia local de `develop` con los cambios integrados en GitHub.

**Importante:** Antes de actualizar, se recomienda guardar o respaldar cualquier modificación local pendiente.

### 4.7 Integrar cambios a una rama personal

Cada colaborador puede integrar las actualizaciones de `develop` a su rama de trabajo.

Ejemplo:

```bash
git checkout develop_charbellopez
git fetch origin
git merge origin/develop
```

Este procedimiento permite incorporar los cambios del equipo a una rama personal sin modificar directamente `develop`.

Si aparecen conflictos, deben resolverse antes de completar la integración.

---

👥 5. Colaboradores

El desarrollo de CatchGame3 se realiza mediante un equipo de cinco integrantes que participan en la programación, diseño de escenarios, implementación de mecánicas y pruebas del videojuego.

Cada integrante trabaja mediante una rama personal de GitHub, permitiendo mantener organizados los avances y evitar modificaciones directas sobre la rama principal `develop`.

5.1 Integrantes del equipo

| N.º | Nombre completo |
|---|---|
| 1 | **Josue Adrian Diaz Diaz** |
| 2 | **Maria Jose Hernandez Sanchez** |
| 3 | **Charbel Lopez Dominguez** |
| 4 | **Fernando David Vazquez Hernandez** |
| 5 | **Angel Manuel Zepeda Hernandez** |

5.2 Organización de ramas

| Integrante | Rama de trabajo |
|---|---|
| Josue Adrian Diaz Diaz | `develop_josuediaz` |
| Maria Jose Hernandez Sanchez | `develop_majohernandez` |
| Charbel Lopez Dominguez | `develop_charbellopez` |
| Fernando David Vazquez Hernandez | `develop_ferny` |
| Angel Manuel Zepeda Hernandez | `develop_zepeda` |

**Rama principal de desarrollo:** `develop`

5.3 Metodología de colaboración

El equipo utiliza GitHub para administrar los cambios y mantener una integración organizada de las funcionalidades.

El flujo de trabajo consiste en:

1. Cada integrante desarrolla sus actividades en su rama personal.
2. Guarda los cambios mediante commits.
3. Sube sus avances al repositorio remoto.
4. Crea un Pull Request dirigido a `develop`.
5. El líder o un integrante autorizado revisa los cambios.
6. Se integran las modificaciones aprobadas.
7. Los demás colaboradores actualizan sus ramas personales.

5.4 Reglas de colaboración

- No modificar directamente la rama `develop` sin autorización.
- Trabajar siempre desde una rama personal.
- Realizar commits con mensajes claros y descriptivos.
- Descargar las actualizaciones antes de integrar nuevos avances.
- Evitar modificar simultáneamente los mismos archivos de escenas.
- Resolver los conflictos antes de completar un merge.
- Verificar el funcionamiento del videojuego en Unity después de cada integración.
