## Contornos Bézier y alta resolución

Los 264 cuadros del jefe se han convertido en dibujos vectoriales con curvas Bézier suavizadas y colores planos. La carpeta Vectores incluye sus SVG editables. Los PNG transparentes se rasterizan desde esos vectores a 2048 × 2048, y el ataque de lengua a 4096 × 2048.

Ejecuta de nuevo el importador incluido para aplicar 400 píxeles por unidad, filtro Bilinear, compresión desactivada y tamaño máximo de 4096. Esto conserva la escala visual del cuerpo y permite mostrar los nuevos contornos con suavidad. El importador requiere comprobarse dentro de tu proyecto Unity.

## Actualización de calidad y latigazo

Los contornos se han reconstruido y suavizado antes de rasterizar los cuadros a 2048 × 2048. Se conservan las poses y la paleta. El latigazo usa un lienzo de 4096 × 2048 para incluir su recorrido curvo hacia la izquierda, con el cuerpo del jefe al mismo tamaño que en las otras secuencias.

El importador configura 400 píxeles por unidad. El pivote del ataque es (0.75, 0.0625) y el de las otras animaciones es (0.5, 0.0625), para mantener al cuerpo en la misma posición.

La lengua completa ya forma parte de los cuadros del ataque. Desactiva su antiguo renderizador adicional para evitar una lengua duplicada. Mantén la colisión sincronizada con la imagen visible. Los efectos separados siguen disponibles para adaptar el alcance a otro tamaño de mapa.

Las hojas de animación se dividen en partes de hasta 4096 × 4096. La numeración de los PNG y los tiempos de las siete secuencias se conservan.

# Jefe sapo de Anthophilia

El personaje usa el diseño definitivo elegido y su paleta oliva, amarillo pálido y verde azulado. Los cuadros tienen fondo transparente, lienzo de 2048 × 2048 y un punto de apoyo común en el píxel (1024, 1920). El tamaño y la colocación dentro del escenario se ajustan desde el objeto del jefe.

El paquete contiene 264 cuadros para siete secuencias a 24 FPS. Se prepararon 84 dibujos principales y cuadros intermedios mediante deformación de esos dibujos. Las hojas de la carpeta Hojas repiten los mismos cuadros individuales y se leen por filas, de izquierda a derecha.

| Secuencia | Cuadros | Duración | Reproducción |
| --- | --- | --- | --- |
| 01_Entrada_Agua | 36 | 1.50 s | Una vez |
| 02_Fase1_Reposo | 36 | 1.50 s | En bucle |
| 03_Ataque_Lengua | 36 | 1.50 s | Una vez |
| 04_Escupir_Mosquitos | 36 | 1.50 s | Una vez |
| 05_Transicion_Fase2 | 36 | 1.50 s | Una vez |
| 06_Fase2_Llanto | 36 | 1.50 s | En bucle |
| 07_Derrota_Nocaut | 48 | 2.00 s | Una vez y conservar la pose final |

Estas duraciones son una propuesta de montaje y se pueden ajustar desde el controlador. La segunda fase empieza según el umbral de salud que defina el juego.

## Preparación en Unity

1. Copia la carpeta Anthophilia_Jefe_Sapo completa dentro de Assets.
2. Espera a que termine la importación.
3. Abre Tools > Anthophilia > Preparar animaciones del jefe sapo.
4. El comando prepara los sprites individuales, crea los siete clips y un controlador en Animaciones_Unity.
5. Usa un SpriteRenderer y un Animator en el mismo objeto visual del jefe. Asigna el controlador y conecta la selección de estados con el controlador de combate existente.

El importador configura los PNG como Sprite Single, 400 píxeles por unidad, transparencia, Full Rect, filtro Bilinear y compresión desactivada. Los cuadros del cuerpo usan un pivote personalizado de (0.5, 0.0625). Los efectos usan el centro como pivote.

El controlador generado contiene los siete estados con los mismos nombres que las secuencias y empieza en 02_Fase1_Reposo. El controlador de combate puede reproducir cada estado con Animator.Play. Debe gestionar la entrada, el regreso al reposo, la transición al llanto y la pose final de nocaut.

El importador está incluido como ayuda de integración y requiere ejecutarse dentro del Editor de Unity. Se revisaron los archivos de imagen y el montaje de referencia. La ejecución del importador y el combate no se comprobaron en un proyecto Unity en esta entrega.

## Lengua en forma de latigazo

La secuencia 03_Ataque_Lengua ya incluye la lengua larga, curva y continua. Usa sus 36 PNG con pivote (0.75, 0.0625) y 400 píxeles por unidad. La anticipación ocupa los cuadros 0–11, la extensión los cuadros 12–18, el golpe los cuadros 18–23 y la recogida los cuadros 24–29. Los cuadros 30–35 corresponden a la recuperación.

Desactiva el renderizador de la lengua anterior para evitar que se dibujen dos lenguas. Ajusta la colisión al recorrido visible. El efecto Lengua_Latigazo_Curva.png está disponible por separado si el ancho del mapa requiere adaptar el alcance de forma independiente.

## Expulsión de tres mosquitos

Emite exactamente tres instancias del prefab de mosquito existente en los cuadros 16, 20 y 24 de 04_Escupir_Mosquitos. Los enemigos se dibujan y se mueven como entidades independientes. Mosquito_Referencia.png es el diseño original proporcionado para mantener su identidad visual.

## Segunda fase y lágrimas

Reproduce 05_Transicion_Fase2 una vez y después 06_Fase2_Llanto en bucle. Las corrientes de lágrimas del rostro forman parte de los cuadros del jefe.

Para el ataque usa Lagrima_01.png, Lagrima_02.png y Lagrima_03.png como variantes de caída. Aparecen arriba del área jugable y caen hacia el agua. Los dos sprites Impacto_Lagrima sirven para la salpicadura al tocar el agua.

La lluvia del cielo se programa en el controlador de combate para poder esquivarla y controlar sus colisiones. Ajusta intervalos, velocidad y zonas de aparición según el nivel.

## Nocaut

Al derrotar al jefe, cancela sus ataques, elimina o desactiva los proyectiles que el juego requiera y reproduce 07_Derrota_Nocaut una sola vez. Mantén el último cuadro con los ojos en cruz y la lengua caída. La secuencia incluye una pausa final de medio segundo.

## Datos de integración

animaciones.json contiene las rutas de los cuadros, duración, FPS, bucles y los momentos propuestos de los ataques. Las posiciones de salida de boca se guardan por cuadro como mouthAnchors, en píxeles del lienzo de 2048 × 2048 y con el origen arriba a la izquierda.

Para convertir una posición de boca a coordenadas locales del SpriteRenderer, usa localX = (x − 1024) / 400 y localY = (1920 − y) / 400. En el ataque de lengua usa localX = (x − 3072) / 400. Después aplica TransformPoint desde el objeto visual del jefe. Si se invierte la orientación, adapta también la salida y el sentido de la lengua.

La vista previa usa la captura del escenario facilitada, con el jefe colocado a la derecha, mosquitos y lluvia de lágrimas como demostración del montaje. La captura de fondo solo se utiliza en la vista previa.

## Documentación de la ayuda de importación

[Curvas de sprites en AnimationClip](https://docs.unity3d.com/ScriptReference/AnimationUtility.SetObjectReferenceCurve.html)

[Pivote de sprites](https://docs.unity3d.com/ScriptReference/TextureImporterSettings-spritePivot.html)
