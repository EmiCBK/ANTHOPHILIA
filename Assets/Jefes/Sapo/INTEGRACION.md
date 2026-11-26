# Jefe sapo integrado en Anthophilia

Escena: `Assets/Scenes/SampleScene.unity` (pantano existente).

El objeto `Encuentro jefe sapo - 8 enemigos` cuenta cada enemigo de AparicionEnemigos una sola vez. Un cocodrilo cuenta al desaparecer por el borde izquierdo, aunque sea invencible. Al alcanzar ocho, se retiran los enemigos y proyectiles hostiles de la travesía, se detienen las apariciones y el avance del fondo, y comienza la entrada del jefe. El agua conserva su animación.

El jefe permanece inactivo en la escena hasta ese momento. No debe activarse manualmente para jugar. Tiene asignados el JSON, los 264 sprites, el mosquito existente y los prefabs de lengua y lágrima.

## Ajustes del Inspector

- `EncuentroJefeSapo.enemigosParaJefe`: 8.
- `Vida.vidaMaxima` del jefe: 100.
- `JefeSapo.umbralFase2`: 0,5 (50 % de salud restante).
- Daños de contacto, lengua, mosquitos y lágrimas: 1, independientes.
- Pausas: inicial 1,5 s; tras lengua 1,6 s; tras mosquitos 2,4 s.
- Lágrimas: 4,3 unidades/s; intervalo 0,85 s; 7 carriles; corredor libre de 2,8 unidades; oleadas de 4 s. La pausa entre oleadas espera al menos a que las gotas anteriores despejen la pantalla.
- Tamaño y posición del jefe: proporcionales a la cámara; altura 72 % de pantalla y posición horizontal 79 %.

Los valores se pueden cambiar en la instancia del jefe dentro de la escena o en `Assets/Prefabs/JefeSapo.prefab`.

## Animación y daño

Las siete secuencias se reproducen con un reloj escalado común a 24 FPS. El controlador usa los cuadros y tiempos del JSON directamente para sincronizar dibujo y ataques, sin un Animator independiente que pueda desfasarse. También quedan generados los siete AnimationClip y su AnimatorController para edición. No hay recorte ni modificación de los PNG; importación sin compresión, filtro bilineal, 100 PPU y pivote corporal (0,5; 0,0625).

La entrada es invulnerable y sin contacto. La lengua se extiende en X conservando grosor, con daño desde la extensión hasta el cuadro 24 exclusivo y retracción sin daño. Los mosquitos usan las anclas de boca del JSON y salen exclusivamente en los cuadros 16, 20 y 24. Son el prefab existente y conservan su persecución y daño por contacto.

El cambio de fase espera al final del ataque. La derrota cancela lengua, mosquitos y lluvia, conserva el último cuadro del nocaut y permite a Partida mostrar la victoria al terminar la animación. El tiempo escalado respeta la pausa del juego.

## Archivos

Modificados: `Assets/Scenes/SampleScene.unity`, `Assets/Scripts/Vida.cs`, `Assets/Scripts/CocodriloEnemigo.cs` y `Assets/Scripts/CapaBosqueNocturno.cs`.

Añadidos: `Assets/Scripts/JefeSapo.cs`, `EncuentroJefeSapo.cs`, `DatosJefeSapo.cs`, `LenguaJefeSapo.cs`, `LagrimaJefeSapo.cs`; `Assets/Editor/IntegrarJefeSapo.cs`; prefabs `JefeSapo`, `LenguaJefeSapo` y `LagrimaJefeSapo`; recursos originales del ZIP en esta carpeta y sus metadatos Unity.

Adaptado: `Editor/ImportarJefeSapo.cs` del ZIP para entrada como estado inicial, regeneración de estados existentes, filtrado bilineal y duración sin cuadro extra.

No quedan referencias por asignar ni pasos manuales de integración. Se revisaron la importación, compilación, referencias guardadas y composición en modo edición. No se crearon ni ejecutaron pruebas ni escenas de demostración, y no se inició Play Mode. El comportamiento y el balance no se comprobaron durante una partida.

## Actualización de alta resolución
Se sustituyeron los PNG por la segunda entrega: cuerpo 2048×2048 y lengua 4096×2048, 400 PPU, máximo 4096, sin compresión. El ataque usa pivote (0,75; 0,0625). Por elección del usuario, el latigazo curvo sustituye la lengua recta: los renderizadores adicionales quedan ocultos y PolygonCollider2D sigue los contornos rosas de los SVG por cuadro (ColisionLenguaCurva.json). Se conservan los tiempos de daño, las siete secuencias y todas las referencias. Las hojas antiguas no se usan en ejecución; los sprites individuales son la fuente actualizada.

Actualización de presentación: después de ocho enemigos se detienen las apariciones y se espera a que no haya enemigos visibles. Entrada de 2,6 s con temblor suave y Anton inmóvil e invulnerable. Lluvia continua de una gota cada 0,12 s, origen sinusoidal de período 5 s, con rosas para parry. Cada expulsión de mosquito retiene su pose 0,45 s adicionales para espaciar las tres salidas. Ajustes disponibles en EncuentroJefeSapo y JefeSapo.

Ajuste actual: lluvia aleatoria continua por todo el ancho visible, intervalo base 0,23 s con variación, separación mínima 1,4 unidades entre gotas al generarse. Escala uniforme conservada, sin estirar ni animar la forma durante la caída. Se conservan las rosas para parry. El ataque ahora emite cinco mosquitos en las poses 16, 18, 20, 22 y 24 con retención adicional de 0,7 s por expulsión, reemplazando la secuencia anterior de tres.
