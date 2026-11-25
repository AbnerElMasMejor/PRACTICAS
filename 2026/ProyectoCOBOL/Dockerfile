
FROM ubuntu:24.04

RUN apt-get update && \
    apt-get install -y gnucobol4 && \
    rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY factura.cob .

RUN cobc -x -o factura factura.cob

CMD ["./factura"]
