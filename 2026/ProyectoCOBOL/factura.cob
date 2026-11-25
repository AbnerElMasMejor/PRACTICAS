
       IDENTIFICATION DIVISION.
       PROGRAM-ID. FACTURA.

       DATA DIVISION.
       WORKING-STORAGE SECTION.

       01 NOMBRE-CLIENTE PIC X(40).
       01 NUM-FACTURA PIC 9(5).
       01 SUBTOTAL PIC 9(7)V99.
       01 IVA PIC 9(7)V99.
       01 ISR PIC 9(7)V99.
       01 TOTAL PIC 9(7)V99.
       01 TOTAL-NETO PIC 9(7)V99.

       PROCEDURE DIVISION.

           DISPLAY "================================".
           DISPLAY "     SISTEMA DE FACTURACION".
           DISPLAY "================================".

           DISPLAY "Ingrese nombre del cliente:".
           ACCEPT NOMBRE-CLIENTE.

           DISPLAY "Ingrese numero de factura:".
           ACCEPT NUM-FACTURA.

           DISPLAY "Ingrese subtotal de factura:".
           ACCEPT SUBTOTAL.

           COMPUTE IVA = SUBTOTAL * 0.12.
           COMPUTE ISR = SUBTOTAL * 0.05.
           COMPUTE TOTAL = SUBTOTAL + IVA.
           COMPUTE TOTAL-NETO = TOTAL - ISR.

           DISPLAY " ".
           DISPLAY "======= RESULTADOS =============".

           DISPLAY "Cliente: " NOMBRE-CLIENTE.
           DISPLAY "Factura: " NUM-FACTURA.
           DISPLAY "Subtotal: Q" SUBTOTAL.
           DISPLAY "IVA 12%: Q" IVA.
           DISPLAY "ISR 5%: Q" ISR.
           DISPLAY "Total con IVA: Q" TOTAL.
           DISPLAY "Total despues de ISR: Q"
                   TOTAL-NETO.

           DISPLAY "================================".

           STOP RUN.
