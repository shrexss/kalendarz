def obliczWynik(wyniki):
    wynik = 0
    for i in range(len(wyniki)):
        if wyniki[i] > wynik:
            wynik = wyniki[i]
            
    return wynik

def obliczWyniki(przelozeni):
    wyniki = [0] * ilosc

    for i in range(len(przelozeni)):
        if przelozeni[i] == 0:
            continue

        wyniki[i] += wyniki[przelozeni[i] - 1] + 1

    return wyniki

def wczytajPrzelozeni(ilosc):
    przelozeni = []
    for _ in range(ilosc):
        przelozeni.append(int(input()))

    return przelozeni

# MAIN
ilosc = int(input())
przelozeni = wczytajPrzelozeni(ilosc)
wyniki = obliczWyniki(przelozeni)

print(obliczWynik(wyniki))

"""
8
0
1
2
1
2
2
3
4
--
3
"""