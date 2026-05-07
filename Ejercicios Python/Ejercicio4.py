import random

objetivo = random.randint(1, 50)
turnos = 0
limite_maximo = 7
acerto = False

print("Adivina el número entre 1 y 50. Tienes 7 intentos.")

while turnos < limite_maximo and not acerto:
    turnos = turnos + 1
    apuesta = int(input(f"Intento {turnos}: "))

    if apuesta == objetivo:
        acerto = True
    elif apuesta < objetivo:
        print("El número secreto es MAYOR.")
    else:
        print("El número secreto es MENOR.")

if acerto:
    print(f"Ganaste en {turnos} intentos.")
else:
    print(f"Perdiste. El número era {objetivo}.")