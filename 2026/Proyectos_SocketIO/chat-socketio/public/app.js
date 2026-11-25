const socket = io();

const form = document.getElementById("message-form");
const usernameInput = document.getElementById("username");
const messageInput = document.getElementById("message-input");
const messages = document.getElementById("messages");

function addMessage(data) {
  const welcome = messages.querySelector(".welcome");
  if (welcome) welcome.remove();

  const messageElement = document.createElement("article");
  messageElement.className = "message";

  const meta = document.createElement("div");
  meta.className = "message-meta";

  const name = document.createElement("span");
  name.textContent = data.username;

  const time = document.createElement("time");
  time.textContent = data.time;

  const text = document.createElement("p");
  text.textContent = data.message;

  meta.append(name, time);
  messageElement.append(meta, text);
  messages.appendChild(messageElement);
  messages.scrollTop = messages.scrollHeight;
}

form.addEventListener("submit", (event) => {
  event.preventDefault();

  const username = usernameInput.value.trim();
  const message = messageInput.value.trim();

  if (!username) {
    usernameInput.focus();
    usernameInput.placeholder = "Primero escribe tu nombre";
    return;
  }

  if (!message) return;

  socket.emit("chat message", { username, message });
  messageInput.value = "";
  messageInput.focus();
});

socket.on("chat message", (data) => {
  addMessage(data);
});
