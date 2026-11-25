const socket=io();
const $=id=>document.getElementById(id);
let mySymbol=null,roomCode=null,joined=false;
const cells=[...document.querySelectorAll("#board button")];
function showLobby(msg=""){$("lobby").classList.remove("hidden");$("game").classList.add("hidden");$("error").textContent=msg;joined=false;mySymbol=null;roomCode=null;}
function showGame(){$("lobby").classList.add("hidden");$("game").classList.remove("hidden");}
function name(){return $("name").value.trim()||"Jugador";}
$("create").onclick=()=>{ $("error").textContent="";socket.emit("create",{name:name()},r=>{if(!r?.ok)return $("error").textContent="No se pudo crear la sala.";mySymbol=r.symbol;roomCode=r.code;joined=true;showGame();});};
$("join").onclick=()=>{const code=$("code").value.trim().toUpperCase();if(code.length!==5)return $("error").textContent="Escribe el código de 5 caracteres.";socket.emit("join",{name:name(),code},r=>{if(!r?.ok)return $("error").textContent=r?.message||"No se pudo entrar.";mySymbol=r.symbol;roomCode=r.code;joined=true;showGame();});};
$("code").oninput=()=>{$("code").value=$("code").value.toUpperCase().replace(/[^A-Z0-9]/g,"").slice(0,5);};
cells.forEach(cell=>cell.onclick=()=>socket.emit("move",{index:Number(cell.dataset.i)},r=>{if(r&&!r.ok)$("note").textContent=r.message;}));
$("again").onclick=()=>socket.emit("again");
$("copy").onclick=async()=>{try{await navigator.clipboard.writeText(roomCode);$("copy").textContent="¡Copiado!";}catch{$("copy").textContent=roomCode;}};
$("leave").onclick=()=>{socket.disconnect();showLobby("Saliste de la sala. Recarga la página para volver a jugar.");};
socket.on("state",s=>{
 showGame();roomCode=s.code;$("room-code").textContent=s.code;
 const x=s.players.find(p=>p.symbol==="X"),o=s.players.find(p=>p.symbol==="O");
 $("nx").textContent=x?.name||"Esperando...";$("no").textContent=o?.name||"Esperando...";
 $("yx").classList.toggle("visible",mySymbol==="X");$("yo").classList.toggle("visible",mySymbol==="O");
 $("px").classList.toggle("active",s.players.length===2&&s.turn==="X"&&!s.winner&&!s.draw);
 $("po").classList.toggle("active",s.players.length===2&&s.turn==="O"&&!s.winner&&!s.draw);
 cells.forEach((c,i)=>{const v=s.board[i];c.textContent=v||"";c.classList.toggle("o",v==="O");c.disabled=s.players.length!==2||!!v||!!s.winner||s.draw||mySymbol!==s.turn;});
 $("again").disabled=s.players.length!==2;
 if(s.players.length<2){$("status").textContent="Esperando al segundo jugador...";$("note").textContent="Comparte el código para que se una otra persona.";}
 else if(s.winner){const p=s.players.find(p=>p.symbol===s.winner);$("status").textContent=`¡${p.name} (${s.winner}) ganó!`;$("note").textContent="Pulsa «Jugar otra vez» para comenzar una nueva ronda.";}
 else if(s.draw){$("status").textContent="¡Empate!";$("note").textContent="Pulsa «Jugar otra vez» para comenzar una nueva ronda.";}
 else{$("status").textContent=`Turno de ${(s.players.find(p=>p.symbol===s.turn)||{}).name} (${s.turn})`;$("note").textContent=mySymbol===s.turn?"¡Es tu turno! Elige una casilla.":"Espera tu turno; el tablero se actualizará automáticamente.";}
});
socket.on("opponent-left",()=>{$("status").textContent="El otro jugador salió de la sala.";$("note").textContent="Comparte el código para que se una otro jugador.";});
socket.on("disconnect",()=>{if(joined){$("status").textContent="Conexión perdida";$("note").textContent="Recarga la página para conectarte de nuevo.";cells.forEach(c=>c.disabled=true);}});
