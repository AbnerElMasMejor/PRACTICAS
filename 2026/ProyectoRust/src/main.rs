
use std::io;

fn main() {
    let mut cliente = String::new();
    let mut numero = String::new();
    let mut entrada = String::new();

    let subtotal: f64;
    let iva: f64;
    let isr: f64;
    let total: f64;

    println!("================================");
    println!("      SISTEMA DE FACTURACION");
    println!("================================");

    println!("Ingrese nombre del cliente:");
    io::stdin()
        .read_line(&mut cliente)
        .expect("Error al leer el nombre");

    println!("Ingrese numero de factura:");
    io::stdin()
        .read_line(&mut numero)
        .expect("Error al leer el numero");

    println!("Ingrese subtotal:");
    io::stdin()
        .read_line(&mut entrada)
        .expect("Error al leer el subtotal");

    subtotal = entrada.trim().parse()
        .expect("Ingrese un subtotal valido");

    iva = subtotal * 0.12;
    isr = subtotal * 0.05;
    total = subtotal + iva - isr;

    println!("");
    println!("========= RESULTADOS =========");
    println!("Cliente: {}", cliente.trim());
    println!("Factura: {}", numero.trim());
    println!("Subtotal: {:.2}", subtotal);
    println!("IVA (12%): {:.2}", iva);
    println!("ISR (5%): {:.2}", isr);
    println!("Total: {:.2}", total);
}
