# Enemigos del nivel

Los ZIP originales se importaron en Cocodrilo y Mosquito. Sus guías son referencias de los recursos; la configuración final sigue las correcciones del usuario.

- Cocodrilo: invulnerable, parcialmente fuera del borde inferior, aparece por la derecha, camina a la izquierda con altura constante y conserva el cañón dibujado en el cuerpo. Dispara hacia arriba, sin apuntar a Anton, usando BurbujaTurquesaSapo. Cada ciclo reproduce tres veces Disparo_En_Marcha; cada fotograma 011 crea tres proyectiles simultáneos. AperturaAbanico es el ángulo total entre las dos trayectorias exteriores. SeparacionRafagas es la espera adicional al terminar cada clip; PausaCiclos empieza tras el tercer clip. Las miradas son breves y el ataque tiene prioridad visual.
- Mosquito: aparece desde arriba (55 %), derecha (40 %) o izquierda (5 %), sigue a Anton y selecciona los ciclos horizontal, ascenso, descenso, vuelo y giro. Al morir gira, cae y se desvanece durante duracionMuerte, con las colisiones desactivadas. No dispara. El contacto usa Vida.RecibirDanio y la invulnerabilidad existente de Anton.

Prefabs: Assets/Prefabs/CocodriloEnemigo.prefab y MosquitoEnemigo.prefab. Cambiar tamano, velocidad y danio en sus componentes de comportamiento; vidaMaxima en Vida. El cocodrilo expone además velocidadBalas, aperturaAbanico, separacionRafagas, pausaCiclos e intervaloMirada. Los sprites se reproducen a 24 fps mediante los componentes, siguiendo el sistema existente del sapo, sin Animator adicional.

En SampleScene, AparicionEnemigosNivel permite configurar primeraAparicion, intervalo, maximosSimultaneos y alturaPantalla para cada enemigo. Los tiempos usan el reloj del juego y respetan la pausa. Partida.completarAlDerrotarEnemigo está desactivado: derrotar sapos permite seguir jugando.

La herramienta Anthophilia/Integrar cocodrilo y mosquito reconstruye los prefabs y restablece sus valores iniciales; úsala solo si quieres regenerar la integración. Para ajustes normales usa el Inspector.

Validación: compilación y Play Mode, medición de persecución, altura constante y conteo por fotograma de las ráfagas. Los informes de prueba están en Temp/PruebaEnemigos.txt y Temp/PruebaEnemigosFinal.txt (Unity puede limpiar Temp). Queda por ajustar dificultad, frecuencia y tamaños según la experiencia de juego deseada, y verificar una compilación para la plataforma final.


SapoNenufar.prefab usa el sapo existente sobre la hoja generada Assets/Arte/Sapo/Nenufar.png (prompt en Nenufar.prompt.txt). Aparece a los 6 segundos, intervalo 22 segundos y máximo uno simultáneo; deriva hacia la izquierda con balanceo suave. Cocodrilo: velocidad 1.1 y distanciaAtaque horizontal de 4 unidades; no emite balas fuera de ese alcance. Todos estos parámetros son configurables en el Inspector.


Balance de nivel 1 actualizado: sapo con abanico total 100 grados, velocidad de burbujas 4 y pausa adicional entre rafagas 0.35 s; cocodrilo con abanico total 90 grados y velocidad de balas 3.8. Mosquitos cada 6 s, maximo 3 simultaneos. Tamano de burbujas conservado en escala 0.65. Los abanicos mas abiertos dejan mas espacio entre trayectorias y las velocidades menores dan mas tiempo de reaccion. Falta valorar la dificultad mediante partidas completas con el jugador.

Audio del nivel: Assets/Resources/Audio/Nivel1.mp3, en bucle mediante el sistema de musica y volumen de MenuAnthophilia. AvisoMosquito.mp3 se reproduce solo al aparecer, limitado por duracionAviso (0.75 s), con entrada y salida suaves y volumen de efectos. Cocodrilo: alturaPantalla -0.14. Burbujas turquesas y rosas: duracion 12 s y limpiarAlSalirDePantalla; evita desaparecer a los 4 s con las velocidades lentas y libera proyectiles tras cruzar el borde.
