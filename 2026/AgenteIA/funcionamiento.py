"""
DOCUMENTACIÓN DEL PROGRAMA: main.py, agent.py Y EL ARCHIVO .env
===============================================================

Este archivo es documentación en español y palabras sencillas. No ejecuta el
agente ni cambia los otros archivos. Su objetivo es explicar cómo se conectan
las partes del proyecto y qué ocurre cuando se usa.

1. ¿QUÉ HACE EL PROYECTO?
-------------------------
El proyecto implementa un asistente de consola conectado a la API de OpenAI.
La persona escribe mensajes; el modelo genera respuestas y, si lo considera
necesario, puede solicitar que el programa use herramientas para listar,
leer o editar archivos. El programa ejecuta esas herramientas y devuelve sus
resultados al modelo.

Hay tres piezas principales:

- main.py: inicia la conversación, envía mensajes al modelo y controla el ciclo.
- agent.py: guarda el historial y define/ejecuta las herramientas de archivos.
- .env: suele guardar variables de configuración privadas, especialmente la
  clave de acceso a la API. El código no incluye el valor de esa clave.

2. ¿QUÉ SE NECESITA PARA EJECUTARLO?
-----------------------------------
- Una versión de Python compatible con las bibliotecas usadas.
- Los paquetes `openai` y `python-dotenv` instalados en el entorno de Python.
- Una clave válida de API de OpenAI, normalmente guardada como
  `OPENAI_API_KEY` dentro de `.env`.
- Acceso a internet para comunicarse con el servicio de OpenAI.
- Ejecutar el programa desde una ubicación donde Python pueda encontrar
  `main.py`, `agent.py` y el archivo `.env`.

Una instalación habitual de dependencias se hace con:
    pip install openai python-dotenv

El modelo está escrito directamente en main.py como `gpt-6-luna`. Para que la
solicitud funcione, ese nombre debe corresponder a un modelo disponible para
la cuenta y la API. Si no está disponible, la API devolverá un error.

3. ¿QUÉ ES Y CÓMO SE USA .env?
-----------------------------
`.env` es un archivo de texto para guardar ajustes que no conviene escribir
fijos en el código. En este proyecto, main.py llama a `load_dotenv()` al
principio. Esa función busca el archivo `.env` (normalmente en el directorio
actual o sus directorios superiores) y carga sus variables en el entorno del
proceso.

La biblioteca `openai` crea el cliente con `OpenAI()` sin recibir una clave
explícita. Por defecto, el cliente busca la variable de entorno
`OPENAI_API_KEY`; por eso se espera que la clave se haya cargado desde `.env`
o que ya exista en el entorno del sistema.

El formato normal es una variable por línea, por ejemplo:
    OPENAI_API_KEY=tu_clave_privada

La línea de arriba es solo un ejemplo de formato: no debe usarse literalmente.
Se debe colocar la clave real de forma privada y nunca compartirla en mensajes,
publicarla en repositorios ni escribirla en la documentación. Si `.env` falta,
la variable está vacía o la clave no sirve, el cliente no podrá autenticarse.

El código mostrado no lee directamente otras variables de `.env`. Por tanto,
si el archivo contiene otros ajustes, no hay que asumir que el programa los
utiliza. `load_dotenv()` solo los carga; alguna parte del programa debe
consultarlos para que tengan efecto. También conviene excluir `.env` del
control de versiones y proteger sus permisos.

4. RECORRIDO DE main.py
-----------------------
Al iniciar main.py sucede lo siguiente:

1. Importa `OpenAI`, `load_dotenv` y la clase `Agent`. También importa `os` y
   `json`, aunque en main.py no se usan directamente.
2. Ejecuta `load_dotenv()` para cargar ajustes del archivo `.env`.
3. Muestra el título `Mi primer agente de IA`.
4. Crea el cliente de OpenAI con `OpenAI()` y crea un objeto `Agent()`.
5. Entra en un ciclo que continúa hasta que la persona escriba una palabra de
   salida.
6. Pide un mensaje con `input()` y usa `strip()` para quitar espacios al
   principio y al final.
7. Si el mensaje queda vacío, no lo envía: vuelve a pedir otro.
8. Si, sin importar mayúsculas, el mensaje es `salir`, `exit`, `bye` o
   `sayonara`, imprime `¡Hasta luego!` y termina el ciclo.
9. En cualquier otro caso, añade el mensaje al historial del agente como un
   mensaje de rol `user`.
10. Envía el historial completo y las definiciones de herramientas a la API,
    usando el modelo indicado en el código.
11. Pasa la respuesta a `agent.process_response()`.
12. Si el modelo pidió una herramienta, el programa repite la solicitud a la
    API para que el modelo pueda continuar con el resultado de esa herramienta.
    Si no pidió ninguna, termina ese ciclo interno y espera otro mensaje.

La conversación no se guarda en un archivo: el historial vive en memoria
mientras el programa está abierto y se pierde al cerrarlo.

5. RECORRIDO DE agent.py
------------------------
`agent.py` define la clase `Agent`, que reúne el historial y las herramientas.
Al crear `Agent()`:

- Ejecuta `setup_tools()` para describir al modelo las herramientas permitidas.
- Inicia `messages` con un mensaje de sistema que pide al asistente hablar en
  español y responder con mucha concisión.

Las descripciones de herramientas son instrucciones para la API: especifican
el nombre, para qué sirve y qué argumentos espera cada herramienta. No ejecutan
por sí solas ninguna acción. La ejecución real ocurre en los métodos de Agent.

Herramientas incluidas:

A. `list_files_in_dir(directory=".")`
   - Lista los nombres de los elementos de un directorio.
   - Si no se indica directorio, usa `.` (el directorio actual del proceso).
   - Devuelve una lista dentro de un objeto con la clave `files`.
   - Si ocurre un error, devuelve un texto de error.

B. `read_file(path)`
   - Abre el archivo indicado en modo de lectura y usa codificación UTF-8.
   - Devuelve su contenido como texto.
   - Si falla, imprime un aviso y devuelve un mensaje de error.

C. `edit_file(path, prev_text, new_text)`
   - Si el archivo existe y `prev_text` no está vacío, lee el archivo y busca
     ese texto. Si no lo encuentra, no hace el reemplazo y devuelve un aviso.
   - Si lo encuentra, reemplaza todas las apariciones de `prev_text` por
     `new_text` y guarda el resultado.
   - Si el archivo no existe, o `prev_text` está vacío, escribe `new_text`
     directamente. En el segundo caso, si ya existía, el contenido anterior
     queda sobrescrito.
   - Crea las carpetas necesarias cuando corresponde.
   - Devuelve un mensaje indicando si creó o editó el archivo, o un error.

`process_response(response)` procesa lo que devolvió la API:

- Añade los elementos recibidos al historial `messages`.
- Revisa cada elemento de la respuesta.
- Si encuentra una llamada a función, lee el nombre y convierte los argumentos
  JSON a datos de Python.
- Ejecuta el método correspondiente de Agent.
- Añade al historial la salida asociada al identificador de esa llamada para
  que la API reciba el resultado en la siguiente vuelta.
- Si recibe un mensaje normal, extrae el texto y lo imprime como respuesta del
  asistente.
- Devuelve `True` cuando procesó una llamada a herramienta y `False` cuando
  no hubo una. main.py usa ese valor para decidir si vuelve a consultar la API.

6. CÓMO SE COMPLETA UNA LLAMADA A HERRAMIENTA
--------------------------------------------
El modelo no modifica archivos directamente. La secuencia es esta:

1. main.py envía el historial y la lista de herramientas a la API.
2. La API puede responder con una solicitud de herramienta y sus argumentos.
3. `process_response()` identifica esa solicitud y llama al método local.
4. El método local lista, lee o edita, según corresponda.
5. El resultado se añade al historial como salida de la llamada.
6. main.py envía otra solicitud a la API con el historial actualizado.
7. El modelo puede usar el resultado para redactar una respuesta final o pedir
   otra herramienta.

Por eso el ciclo interno de main.py continúa mientras se procesen llamadas a
herramientas. Cuando el modelo devuelve una respuesta normal, el ciclo termina.

7. SEGURIDAD Y LIMITACIONES IMPORTANTES
---------------------------------------
- Las herramientas pueden leer y escribir archivos accesibles al proceso de
  Python. Antes de permitir su uso, hay que considerar qué carpetas y archivos
  quedan al alcance.
- `edit_file` puede sobrescribir un archivo cuando se llama con `prev_text`
  vacío. Conviene revisar cuidadosamente las modificaciones importantes y
  mantener copias de seguridad.
- No se debe guardar una clave real en main.py, agent.py ni en esta documentación.
  El archivo `.env` tampoco debe publicarse ni compartirse.
- El código no valida si las rutas solicitadas son seguras o están dentro de
  una carpeta concreta. Las herramientas usan las rutas que reciben.
- La lectura y edición presuponen que los archivos son texto compatible con
  UTF-8; archivos binarios pueden fallar o no ser adecuados para estas funciones.
- Los errores de la API (por ejemplo, problemas de conexión, autenticación o
  modelo) no se manejan explícitamente en main.py y podrían detener el programa.
- `agent.py` tampoco define una acción alternativa para un nombre de función
  desconocido. En ese caso, el procesamiento podría fallar.
- `os` y `json` importados en main.py no se usan allí; `json` y `os` sí se usan
  en agent.py.
- El programa imprime llamadas y ciertos errores en la consola, pero no tiene
  un sistema de registro permanente ni conserva el historial tras cerrarse.

8. RESUMEN RÁPIDO
-----------------
main.py organiza la conversación y llama a la API. agent.py explica al modelo
qué herramientas existen, las ejecuta localmente y conserva el historial de
la conversación. `.env` permite cargar de forma privada la clave de API que el
cliente de OpenAI necesita. El modelo decide si responde directamente o si
solicita una herramienta; el código local realiza esa acción y le devuelve el
resultado.
"""
