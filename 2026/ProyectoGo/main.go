
package main

import "fmt"

func main() {

    var cliente string
    var numero int
    var subtotal, iva, isr, total float64

    fmt.Println("================================")
    fmt.Println("     SISTEMA DE FACTURACION")
    fmt.Println("================================")

    fmt.Print("Ingrese nombre del cliente: ")
    fmt.Scan(&cliente)

    fmt.Print("Ingrese numero de factura: ")
    fmt.Scan(&numero)

    fmt.Print("Ingrese subtotal: ")
    fmt.Scan(&subtotal)

    iva = subtotal * 0.12
    isr = subtotal * 0.05
    total = subtotal + iva - isr

    fmt.Println("\n========= RESULTADOS =========")
    fmt.Println("Cliente:", cliente)
    fmt.Println("Factura:", numero)
    fmt.Printf("Subtotal: %.2f\n", subtotal)
    fmt.Printf("IVA (12%%): %.2f\n", iva)
    fmt.Printf("ISR (5%%): %.2f\n", isr)
    fmt.Printf("Total: %.2f\n", total)

}
