const express = require("express");
const http = require("http");
const { Server } = require("socket.io");

const app = express();
const server = http.createServer(app);
const io = new Server(server);

const PORT = process.env.PORT || 3000;

app.use(express.static("public"));

io.on("connection", (socket) => {
  console.log("Un usuario se conectó:", socket.id);

  socket.on("chat message", (data) => {
    if (!data || typeof data.username !== "string" || typeof data.message !== "string") {
      return;
    }

    const username = data.username.trim().slice(0, 20);
    const message = data.message.trim().slice(0, 500);

    if (!username || !message) return;

    // Se envía el mensaje a todos los usuarios conectados, incluido quien lo envió.
    io.emit("chat message", {
      username,
      message,
      time: new Date().toLocaleTimeString("es-GT", {
        hour: "2-digit",
        minute: "2-digit"
      })
    });
  });

  socket.on("disconnect", () => {
    console.log("Un usuario se desconectó:", socket.id);
  });
});

server.listen(PORT, "0.0.0.0", () => {
  console.log(`Chat disponible en http://localhost:${PORT}`);
});
