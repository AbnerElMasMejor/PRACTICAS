
PROGRAM FACTURA
    IMPLICIT NONE

    CHARACTER(50) :: CLIENTE
    INTEGER :: NUMERO
    REAL :: SUBTOTAL, IVA, ISR, TOTAL

    PRINT *, "================================"
    PRINT *, "      SISTEMA DE FACTURACION"
    PRINT *, "================================"

    PRINT *, "Ingrese nombre del cliente:"
    READ *, CLIENTE

    PRINT *, "Ingrese numero de factura:"
    READ *, NUMERO

    PRINT *, "Ingrese subtotal:"
    READ *, SUBTOTAL

    IVA = SUBTOTAL * 0.12
    ISR = SUBTOTAL * 0.05
    TOTAL = SUBTOTAL + IVA - ISR

    PRINT *, " "
    PRINT *, "========= RESULTADOS ========="
    PRINT *, "Cliente: ", TRIM(CLIENTE)
    PRINT *, "Factura: ", NUMERO
    PRINT *, "Subtotal: ", SUBTOTAL
    PRINT *, "IVA (12%): ", IVA
    PRINT *, "ISR (5%): ", ISR
    PRINT *, "Total: ", TOTAL

END PROGRAM FACTURA
