inventario = 500
despachos = 0

pedido = int(input("Unidades vendidas (0 para salir): "))

while pedido != 0:
    if pedido < 0:
        print("Error: cantidad no puede ser negativa.")
    elif pedido > inventario:
        print(f"Error: stock insuficiente. Quedan {inventario}")
    else:
        inventario = inventario - pedido
        despachos = despachos + pedido
        print(f"Venta registrada. Stock: {inventario}")

    pedido = int(input("Unidades vendidas (0 para salir): "))

print(f"Stock restante: {inventario}")
print(f"Total vendido: {despachos}")