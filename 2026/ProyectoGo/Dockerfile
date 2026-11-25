FROM golang:1.26.8-bookworm

WORKDIR /app

COPY go.mod .
COPY main.go .

RUN go build -o factura .

CMD ["./factura"]
