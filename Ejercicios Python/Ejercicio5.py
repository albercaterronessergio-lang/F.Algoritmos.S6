capital_actual = float(input("Depósito inicial: S/"))
objetivo = float(input("Meta a alcanzar: S/"))

rendimiento = 0.015
periodos = 0

print(f"Mes 0: S/{capital_actual:.2f}")

while capital_actual < objetivo:
    capital_actual = capital_actual * (1 + rendimiento)
    periodos = periodos + 1
    print(f"Mes {periodos}: S/{capital_actual:.2f}")

print(f"Alcanzará la meta en {periodos} meses.")