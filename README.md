# Tic Tac Toe

Juego de tres en raya para dos personas, desarrollado en C# como aplicación de consola.

## Funcionalidades

- Partidas para dos jugadores.
- Tablero de 3 × 3 con símbolos y coordenadas.
- Validación de filas y columnas ingresadas.
- Detección de victoria y empate.
- Personalización de nombres, símbolos y colores de los jugadores.
- Menú principal para jugar, personalizar jugadores, consultar el historial o salir.
- Lectura y escritura de registros de partidas en `historial.txt`.

## Requisitos

- Visual Studio con soporte para C# y aplicaciones de consola.

## Cómo ejecutar

1. Abre la solución `Tic Tac Toe.slnx` en Visual Studio.
2. Compila el proyecto.
3. Inicia la aplicación desde Visual Studio.
4. Usa el menú principal para seleccionar una opción.

## Guía de juego

1. En el menú principal, elige **Jugar** para iniciar una partida.
2. En cada turno, sigue las indicaciones e ingresa una fila y una columna entre 1 y 3.
3. Si la casilla ya está ocupada, el juego te pedirá otra jugada.
4. Gana quien complete una fila, columna o diagonal con su símbolo. Si se llenan las nueve casillas sin ganador, la partida termina en empate.
5. Elige **Personalizar jugadores** para cambiar sus nombres, símbolos o colores.
6. Elige **Ver historial** para consultar las partidas guardadas.
7. Elige **Salir** para cerrar el juego.

## Estructura del proyecto

- `Program.cs`: crea los objetos principales e inicia el menú.
- `Jugador.cs`: representa a cada jugador y sus datos.
- `Tablero.cs`: dibuja el tablero y valida las jugadas.
- `Juego.cs`: controla los turnos, la partida y su resultado.
- `HistorialPartidas.cs`: representa el registro de una partida.
- `GestorArchivo.cs`: lee y escribe el historial en un archivo.
- `Personalizacion.cs`: permite cambiar símbolos y colores.
- `Menu.cs`: muestra las opciones principales.
- `EstadoJuego.cs`: enumera los estados posibles de la partida.

## Historial

El historial se guarda en un archivo de texto llamado `historial.txt`, ubicado en el directorio de ejecución de la aplicación.
