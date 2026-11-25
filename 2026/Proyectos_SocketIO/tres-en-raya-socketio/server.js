const express=require("express"), http=require("http");
const {Server}=require("socket.io");
const app=express(), server=http.createServer(app), io=new Server(server);
const rooms=new Map(), PORT=3000;
app.use(express.static("public"));
function code(){let s; do{s=Math.random().toString(36).slice(2,7).toUpperCase()}while(rooms.has(s)); return s;}
function state(r){return {code:r.code,board:r.board,players:r.players.map(p=>({name:p.name,symbol:p.symbol})),turn:r.turn,winner:r.winner,draw:r.draw};}
function send(r){io.to(r.code).emit("state",state(r));}
function cleanup(socket){
 const c=socket.data.room, r=rooms.get(c); if(!c)return;
 socket.leave(c); socket.data.room=null;
 if(!r)return;
 r.players=r.players.filter(p=>p.id!==socket.id);
 if(!r.players.length){rooms.delete(c);return;}
 r.board=Array(9).fill(null);r.turn="X";r.winner=null;r.draw=false;
 send(r);io.to(c).emit("opponent-left");
}
io.on("connection",socket=>{
 socket.on("create",({name},cb)=>{
  if(socket.data.room)cleanup(socket);
  const c=code(),r={code:c,board:Array(9).fill(null),players:[{id:socket.id,name:String(name||"Jugador 1").trim().slice(0,18)||"Jugador 1",symbol:"X"}],turn:"X",winner:null,draw:false};
  rooms.set(c,r);socket.join(c);socket.data.room=c;cb({ok:true,code:c,symbol:"X"});send(r);
 });
 socket.on("join",({name,code:c},cb)=>{
  if(socket.data.room)cleanup(socket);
  c=String(c||"").trim().toUpperCase();const r=rooms.get(c);
  if(!r)return cb({ok:false,message:"No existe esa sala. Revisa el código."});
  if(r.players.length>=2)return cb({ok:false,message:"La sala ya tiene dos jugadores."});
  r.players.push({id:socket.id,name:String(name||"Jugador 2").trim().slice(0,18)||"Jugador 2",symbol:"O"});
  socket.join(c);socket.data.room=c;cb({ok:true,code:c,symbol:"O"});send(r);
 });
 socket.on("move",({index},cb)=>{
  const r=rooms.get(socket.data.room),p=r?.players.find(x=>x.id===socket.id);
  if(!r||r.players.length!==2)return cb?.({ok:false,message:"Falta el segundo jugador."});
  if(!p||p.symbol!==r.turn||r.winner||r.draw||!Number.isInteger(index)||index<0||index>8||r.board[index])return cb?.({ok:false,message:"Movimiento no válido."});
  r.board[index]=p.symbol;
  const lines=[[0,1,2],[3,4,5],[6,7,8],[0,3,6],[1,4,7],[2,5,8],[0,4,8],[2,4,6]];
  const line=lines.find(([a,b,c])=>r.board[a]&&r.board[a]===r.board[b]&&r.board[a]===r.board[c]);
  if(line)r.winner=p.symbol;else if(r.board.every(Boolean))r.draw=true;else r.turn=r.turn==="X"?"O":"X";
  cb?.({ok:true});send(r);
 });
 socket.on("again",cb=>{
  const r=rooms.get(socket.data.room);
  if(!r||r.players.length!==2)return cb?.({ok:false});
  r.board=Array(9).fill(null);r.turn="X";r.winner=null;r.draw=false;send(r);cb?.({ok:true});
 });
 socket.on("disconnect",()=>cleanup(socket));
});
server.listen(PORT,"0.0.0.0",()=>console.log(`Abre http://localhost:${PORT}`));
