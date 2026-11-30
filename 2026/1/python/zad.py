def OdejmijCyfry(cyfra1, cyfra2, reszta):
    wynik = cyfra1
    nowa_reszta = 0

    for _ in range(cyfra2):
        if wynik == 0:
            wynik = 9
            nowa_reszta = 1
        else:
            wynik -= 1

    if reszta == 1:
        if wynik == 0:
            wynik = 9
            nowa_reszta = 1
        else:
            wynik -= 1

    return wynik, nowa_reszta

def ObliczWynik(liczba1, liczba2):
    wynik = ""
    reszta = 0
    roznica = len(liczba1) - len(liczba2)

    for i in range(len(liczba1) - 1, -1, -1):
        if i < roznica:
            cyfra, reszta = OdejmijCyfry(int(liczba1[i]), 0, reszta)
        else:
            cyfra, reszta = OdejmijCyfry(int(liczba1[i]), int(liczba2[i - roznica]), reszta)
            
        wynik = str(cyfra) + wynik

    return wynik.lstrip("0")

def ObliczWyniki(liczby1, liczby2):
    wyniki = []

    for i in range(len(liczby1)):
        wyniki.append(ObliczWynik(liczby1[i], liczby2[i]))

    return wyniki

# MAIN
liczby1 = input().split()
liczby2 = input().split()

wyniki = ObliczWyniki(liczby1, liczby2)
print(f"{wyniki[0]} {wyniki[1]} {wyniki[2]}")

"""
25394 66572 84124
3274 5382 21940
--
22120 61190 62184

25394 66572 84124
23274 5382 21940
--
2120 61190 62184
"""