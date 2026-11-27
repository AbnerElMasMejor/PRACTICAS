# Este archivo contiene un programa pequeño que realiza tres operaciones
# aritméticas básicas con dos números introducidos por la persona usuaria.
# Los comentarios son deliberadamente abundantes para explicar incluso
# detalles que normalmente se darían por entendidos.


# Definimos una función llamada `sumar` para agrupar la operación de suma.
# `a` y `b` son los nombres de los dos valores que recibirá la función.
# Los parámetros se pueden usar dentro del cuerpo de la función.
def sumar(a, b):
    # El operador `+` suma los valores de `a` y `b`.
    # `return` entrega el resultado a quien haya llamado a esta función.
    return a + b


# Definimos otra función, independiente de `sumar`, para restar valores.
# Esta función también recibe dos argumentos: primero `a` y después `b`.
def restar(a, b):
    # El operador `-` calcula la diferencia: al primer valor se le resta el segundo.
    # El resultado se devuelve al lugar desde el que se llamó a la función.
    return a - b


# Esta función agrupa la operación de multiplicación.
# Al igual que las funciones anteriores, recibe dos valores como argumentos.
def multiplicar(a, b):
    # El operador `*` multiplica los dos valores recibidos.
    # Devolvemos el producto para que el resto del programa pueda utilizarlo.
    return a * b


# `main` reúne los pasos principales del programa en un solo lugar.
# Separar estos pasos en una función hace que el flujo sea más fácil de reconocer.
def main():
    # `input` muestra el mensaje y espera a que la persona escriba algo.
    # El texto que devuelve `input` siempre es una cadena de caracteres.
    # `float` intenta convertir esa cadena en un número decimal (tipo flotante).
    # El resultado de la conversión queda guardado en la variable `a`.
    a = float(input("Ingresa el primer número: "))

    # Solicitamos el segundo valor con el mismo procedimiento que el primero.
    # Primero se lee como texto y después se convierte a número con `float`.
    # Esta segunda cantidad se almacena en la variable `b`.
    b = float(input("Ingresa el segundo número: "))

    # Llamamos a `sumar` pasando `a` y `b` como sus dos argumentos.
    # La función devuelve el resultado, que se incorpora al texto de salida.
    # La letra `f` antes de las comillas permite interpolar expresiones con `{}`.
    # `print` muestra en la consola la etiqueta y el resultado calculado.
    print(f"Suma: {sumar(a, b)}")

    # Llamamos a `restar` con los mismos números y en el mismo orden.
    # El orden importa: la operación realizada es `a - b`, no `b - a`.
    # El resultado se inserta en la cadena formateada y se imprime en pantalla.
    print(f"Resta: {restar(a, b)}")

    # Llamamos a `multiplicar` con los dos valores introducidos.
    # La expresión entre llaves se evalúa antes de mostrar el texto.
    # Así se presenta el producto precedido por la etiqueta "Multiplicación:".
    print(f"Multiplicación: {multiplicar(a, b)}")


# Python asigna a `__name__` el valor especial `"__main__"` cuando este archivo
# se ejecuta directamente como programa, en lugar de importarse desde otro archivo.
# Esta condición evita que `main()` se ejecute automáticamente al importar
# las funciones `sumar`, `restar` o `multiplicar` desde otro módulo.
if __name__ == "__main__":
    # Como el archivo se está ejecutando directamente, iniciamos el programa
    # llamando a la función que solicita los datos y muestra los resultados.
    main()
