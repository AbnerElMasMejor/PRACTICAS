TRES EN RAYA PARA DOS JUGADORES - SOCKET.IO

Requisitos: Node.js instalado.

Para iniciar:
1. Extrae el ZIP.
2. Abre la carpeta tres-en-raya-socketio en Visual Studio Code.
3. Abre la terminal dentro de esa carpeta.
4. Ejecuta: npm install
5. Ejecuta: npm start
6. Abre http://localhost:3000

Para jugar:
1. El primer jugador escribe su nombre y pulsa "Crear una sala".
2. Comparte el código de cinco caracteres.
3. El segundo jugador abre la misma dirección, escribe su nombre y el código y pulsa "Unirme a la partida".
4. X empieza. Luego juegan por turnos.
5. Al terminar, cualquiera puede pulsar "Jugar otra vez".

Prueba rápida: abre dos pestañas en el mismo navegador. Crea la sala en una y únete desde la otra con el código.

Para jugar desde dos computadoras en la misma Wi-Fi:
- En la computadora servidor ejecuta ipconfig en CMD y busca la dirección IPv4.
- En la otra computadora abre http://IP-DEL-SERVIDOR:3000.
- Permite Node.js en el Firewall de Windows para redes privadas si aparece el aviso.

Cada sala admite como máximo dos jugadores. La partida se valida en el servidor. Si un jugador se desconecta, el otro queda esperando. Si se cierra el servidor, las salas en memoria se pierden.
