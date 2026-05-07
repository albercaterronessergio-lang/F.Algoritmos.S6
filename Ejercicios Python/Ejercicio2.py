acumulado = 0
cantidad = 0
puntaje_mayor = 0
puntaje_menor = float("inf")

calificacion = float(input("Ingrese nota (-1 para terminar): "))

while calificacion != -1:
    if calificacion < 0 or calificacion > 20:
        print("Nota inválida. Debe estar entre 0 y 20.")
    else:
        acumulado = acumulado + calificacion
        cantidad = cantidad + 1

        if calificacion > puntaje_mayor:
            puntaje_mayor = calificacion

        if calificacion < puntaje_menor:
            puntaje_menor = calificacion

    calificacion = float(input("Ingrese nota (-1 para terminar): "))

if cantidad > 0:
    promedio = acumulado / cantidad
    print(f"Notas ingresadas: {cantidad}")
    print(f"Nota más alta: {puntaje_mayor}")
    print(f"Nota más baja: {puntaje_menor}")
    print(f"Promedio: {promedio:.2f}")
else:
    print("No se ingresaron notas válidas.")