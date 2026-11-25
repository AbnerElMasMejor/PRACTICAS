const express = require('express');
const cors = require('cors');

const app = express();
app.use(cors()); // Permite que el sitio web se conecte a la API
app.use(express.json());

let usuarios = [];
let siguienteId = 1;

app.get('/usuarios', (req, res) => res.json(usuarios));

app.get('/usuarios/:id', (req, res) => {
    const id = parseInt(req.params.id);
    const usuario = usuarios.find(u => u.id === id);
    if (!usuario) return res.status(404).json({ mensaje: 'Usuario no encontrado' });
    res.json(usuario);
});

app.post('/usuarios', (req, res) => {
    const { nombre, correo } = req.body;
    if (!nombre || !correo) return res.status(400).json({ mensaje: 'El nombre y el correo son obligatorios' });
    const nuevoUsuario = { id: siguienteId++, nombre, correo };
    usuarios.push(nuevoUsuario);
    res.status(201).json(nuevoUsuario);
});

app.put('/usuarios/:id', (req, res) => {
    const id = parseInt(req.params.id);
    const usuario = usuarios.find(u => u.id === id);
    if (!usuario) return res.status(404).json({ mensaje: 'Usuario no encontrado' });
    const { nombre, correo } = req.body;
    if (!nombre || !correo) return res.status(400).json({ mensaje: 'El nombre y el correo son obligatorios' });
    usuario.nombre = nombre;
    usuario.correo = correo;
    res.json({ mensaje: 'Usuario actualizado', usuario });
});

app.delete('/usuarios/:id', (req, res) => {
    const id = parseInt(req.params.id);
    const indice = usuarios.findIndex(u => u.id === id);
    if (indice === -1) return res.status(404).json({ mensaje: 'Usuario no encontrado' });
    const usuarioEliminado = usuarios.splice(indice, 1)[0];
    res.json({ mensaje: 'Usuario eliminado', usuario: usuarioEliminado });
});

app.listen(3000, '0.0.0.0', () => {
    console.log('API REST funcionando en http://localhost:3000');
});
