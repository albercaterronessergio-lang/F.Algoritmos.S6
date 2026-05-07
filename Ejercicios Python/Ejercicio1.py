balance = 1000.00
operaciones = 0

print("=== CAJERO AUTOMÁTICO ===")
print(f"Saldo disponible: S/{balance:.2f}")

cantidad = float(input("Monto a retirar (0 para salir): "))

while cantidad != 0:
    if cantidad < 0:
        print("Error: monto inválido.")
    elif cantidad > balance:
        print("Error: saldo insuficiente.")
    else:
        balance = balance - cantidad
        operaciones = operaciones + 1
        print(f"Retiro exitoso. Saldo: S/{balance:.2f}")
    cantidad = float(input("Monto a retirar (0 para salir): "))

print("--- RESUMEN ---")
print(f"Retiros realizados: {operaciones}")
print(f"Saldo final: S/{balance:.2f}")