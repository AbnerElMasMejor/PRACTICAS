package com.example.usuariosapi

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import org.json.JSONArray
import org.json.JSONObject
import java.net.HttpURLConnection
import java.net.URL

// En el emulador de Android usa 10.0.2.2. En un teléfono físico, usa la IP local de tu PC.
private const val API_URL = "http://192.168.0.10:3000/usuarios"

data class Usuario(val id: Int, val nombre: String, val correo: String)

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent { MaterialTheme { PantallaUsuarios() } }
    }
}

private suspend fun solicitud(metodo: String, urlTexto: String = API_URL, datos: JSONObject? = null): String = withContext(Dispatchers.IO) {
    val conexion = (URL(urlTexto).openConnection() as HttpURLConnection)
    try {
        conexion.requestMethod = metodo
        conexion.connectTimeout = 5000
        conexion.readTimeout = 5000
        if (datos != null) {
            conexion.doOutput = true
            conexion.setRequestProperty("Content-Type", "application/json; charset=UTF-8")
            conexion.outputStream.use { it.write(datos.toString().toByteArray(Charsets.UTF_8)) }
        }
        val codigo = conexion.responseCode
        val flujo = if (codigo in 200..299) conexion.inputStream else conexion.errorStream
        val respuesta = flujo?.bufferedReader()?.use { it.readText() } ?: ""
        if (codigo !in 200..299) throw Exception(respuesta.ifBlank { "Error HTTP $codigo" })
        respuesta
    } finally { conexion.disconnect() }
}

@Composable
fun PantallaUsuarios() {
    val scope = rememberCoroutineScope()
    var usuarios by remember { mutableStateOf(listOf<Usuario>()) }
    var nombre by remember { mutableStateOf("") }
    var correo by remember { mutableStateOf("") }
    var seleccionado by remember { mutableStateOf<Int?>(null) }
    var mensaje by remember { mutableStateOf("Pulsa Cargar para consultar la API") }

    fun ejecutar(accion: suspend () -> Unit) {
        scope.launch {
            try { accion() } catch (e: Exception) { mensaje = "Error: ${e.message}" }
        }
    }
    fun cargar() = ejecutar {
        val json = JSONArray(solicitud("GET"))
        usuarios = (0 until json.length()).map { i ->
            val u = json.getJSONObject(i)
            Usuario(u.getInt("id"), u.getString("nombre"), u.getString("correo"))
        }
        mensaje = "Usuarios cargados desde la API"
    }

    Column(Modifier.fillMaxSize().padding(16.dp), verticalArrangement = Arrangement.spacedBy(8.dp)) {
        Text("Usuarios - API REST", style = MaterialTheme.typography.headlineSmall)
        OutlinedTextField(nombre, { nombre = it }, label = { Text("Nombre") }, modifier = Modifier.fillMaxWidth())
        OutlinedTextField(correo, { correo = it }, label = { Text("Correo") }, modifier = Modifier.fillMaxWidth())
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            Button(onClick = {
                ejecutar {
                    val datos = JSONObject().put("nombre", nombre).put("correo", correo)
                    solicitud("POST", datos = datos)
                    nombre = ""; correo = ""; seleccionado = null
                    mensaje = "Usuario registrado"; cargar()
                }
            }) { Text("Registrar") }
            Button(onClick = {
                val id = seleccionado
                if (id == null) mensaje = "Selecciona un usuario de la lista" else ejecutar {
                    solicitud("PUT", "$API_URL/$id", JSONObject().put("nombre", nombre).put("correo", correo))
                    mensaje = "Usuario actualizado"; cargar()
                }
            }) { Text("Actualizar") }
        }
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            Button(onClick = { cargar() }) { Text("Cargar") }
            Button(onClick = {
                val id = seleccionado
                if (id == null) mensaje = "Selecciona un usuario de la lista" else ejecutar {
                    solicitud("DELETE", "$API_URL/$id")
                    seleccionado = null; nombre = ""; correo = ""; mensaje = "Usuario eliminado"; cargar()
                }
            }) { Text("Eliminar") }
        }
        Text(mensaje, style = MaterialTheme.typography.bodyMedium)
        Text("Toca un usuario para seleccionarlo y editarlo:")
        LazyColumn(verticalArrangement = Arrangement.spacedBy(6.dp)) {
            items(usuarios) { u ->
                Card(Modifier.fillMaxWidth().clickable {
                    seleccionado = u.id; nombre = u.nombre; correo = u.correo
                }) {
                    Column(Modifier.padding(10.dp)) {
                        Text("${u.id}. ${u.nombre}", style = MaterialTheme.typography.titleMedium)
                        Text(u.correo)
                    }
                }
            }
        }
    }
}
