FROM ubuntu:24.04

WORKDIR /app

RUN apt-get update && apt-get install -y gfortran

COPY factura.f90 .

RUN gfortran factura.f90 -o factura

CMD ["./factura"]
