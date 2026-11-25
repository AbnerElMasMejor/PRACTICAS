# Chat en tiempo real con Socket.IO

## Requisitos
- Node.js instalado (incluye npm).
- Conexión a internet la primera vez para instalar las dependencias.

## Cómo ejecutarlo
1. Extrae la carpeta `chat-socketio`.
2. Abre esa carpeta en Visual Studio Code.
3. Abre una terminal dentro de la carpeta.
4. Ejecuta: `npm install`
5. Cuando termine, ejecuta: `npm start`
6. Abre `http://localhost:3000` en el navegador.

## Cómo probarlo
- Abre la dirección en dos pestañas o ventanas.
- Escribe un nombre diferente en cada una.
- Envía un mensaje desde una y comprueba que aparece en ambas.

## Probarlo desde otro dispositivo de la misma red Wi-Fi
1. Conecta ambos dispositivos a la misma red.
2. Averigua la dirección IPv4 de la computadora que ejecuta el servidor (en Windows: `ipconfig`).
3. En el otro dispositivo abre `http://DIRECCION-IP:3000`, sustituyendo DIRECCION-IP por la IPv4.
4. Si no conecta, permite Node.js en el Firewall de Windows para redes privadas.

El servidor escucha en `0.0.0.0` para aceptar conexiones de la red local.
