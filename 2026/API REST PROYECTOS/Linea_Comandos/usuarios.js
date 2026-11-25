const API = 'http://localhost:3000/usuarios';
const readline = require('node:readline/promises');
const { stdin: input, stdout: output } = require('node:process');
const rl = readline.createInterface({ input, output });

async function pedir(metodo, url = API, datos = null) {
  const opciones = { method: metodo, headers: { 'Content-Type': 'application/json' } };
  if (datos) opciones.body = JSON.stringify(datos);
  const r = await fetch(url, opciones);
  const texto = await r.text();
  let resultado = {};
  try { resultado = texto ? JSON.parse(texto) : {}; } catch {}
  if (!r.ok) throw new Error(resultado.mensaje || `Error HTTP ${r.status}`);
  return resultado;
}

async function ejecutar() {
  while (true) {
    console.log('\n=== CLIENTE DE API REST ===');
    console.log('1. Consultar usuarios');
    console.log('2. Buscar usuario por ID');
    console.log('3. Registrar usuario');
    console.log('4. Actualizar usuario');
    console.log('5. Eliminar usuario');
    console.log('0. Salir');
    const opcion = (await rl.question('Elige una opción: ')).trim();
    try {
      if (opcion === '1') console.log(await pedir('GET'));
      else if (opcion === '2') { const id = (await rl.question('ID: ')).trim(); console.log(await pedir('GET', `${API}/${id}`)); }
      else if (opcion === '3' || opcion === '4') {
        const datos = { nombre: (await rl.question('Nombre: ')).trim(), correo: (await rl.question('Correo: ')).trim() };
        if (opcion === '3') console.log(await pedir('POST', API, datos));
        else { const id = (await rl.question('ID del usuario: ')).trim(); console.log(await pedir('PUT', `${API}/${id}`, datos)); }
      } else if (opcion === '5') { const id = (await rl.question('ID del usuario: ')).trim(); console.log(await pedir('DELETE', `${API}/${id}`)); }
      else if (opcion === '0') break;
      else console.log('Opción no válida.');
    } catch (e) { console.log('Error:', e.message); }
  }
  rl.close();
}

ejecutar();
