===============================================================================
                          SUPERCALIENTE
===============================================================================

Juego de accion shooter desarrollado en Unity.

CARACTERISTICAS
===============

✓ Sistema de spawn de enemigos en puntos especificos
✓ IA de enemigos con patrullaje y combate
✓ Sistema de objetivos (eliminar 3 enemigos para ganar)
✓ Menu principal funcional
✓ Menu de pausa in-game (ESC)
✓ Sistema de salud del jugador
✓ Combate con armas y proyectiles

===============================================================================

CONFIGURACION DEL PROYECTO
===========================

Requisitos:
-----------
- Unity 6000.2.6f2 o superior
- Input System package
- TextMesh Pro package

Instalacion:
------------

1. Clona el repositorio:
   git clone https://github.com/tu-usuario/SuperCaliente.git

2. Abre el proyecto en Unity Hub

3. Configura las escenas en Build Settings:
   - Escena 0: menu
   - Escena 1: Prueba

4. Revisa las guias de configuracion:
   - Assets/SETUP_GUIDE.txt - Configuracion general
   - Assets/PAUSE_MENU_SETUP.txt - Configuracion del menu de pausa

===============================================================================

CONTROLES
=========

- WASD - Movimiento
- Mouse - Mirar
- Click izquierdo - Disparar
- Espacio - Ataque cuerpo a cuerpo
- ESC - Menu de pausa

===============================================================================

ESTRUCTURA DEL PROYECTO
========================

Assets/
├── Scenes/
│   ├── menu.unity          (Menu principal)
│   └── Prueba.unity         (Nivel de juego)
├── script/
│   ├── Player.cs
│   ├── Weapon.cs
│   ├── SaludJugador.cs
│   ├── Menu.cs
│   ├── PauseMenu.cs
│   └── enemigos/
│       ├── Enemigo.cs
│       ├── EnemySpawner.cs
│       ├── GameManager.cs
│       ├── Bala.cs
│       └── BalaEnemiga.cs
└── ...

===============================================================================

COMO JUGAR
==========

1. Inicia el juego desde la escena "menu"
2. Haz clic en "Play"
3. Elimina 3 enemigos para ganar
4. Presiona ESC para pausar

===============================================================================

NOTAS DE DESARROLLO
====================

- Los enemigos se generan en puntos de spawn configurables
- El sistema de IA incluye patrullaje y 3 estados de combate
- El juego usa el nuevo Input System de Unity

===============================================================================

CONTRIBUCIONES
==============

Este es un proyecto educativo. Las contribuciones son bienvenidas.

===============================================================================

LICENCIA
========

[Especificar licencia]

===============================================================================
