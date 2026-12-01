def znajdzMinIndeks(liczby):
    indeks = 0
    min = liczby[0]
    for i in range(len(liczby)):
        if min > liczby[i]:
            indeks = i
            min = liczby[i]

    return indeks

def znajdzIndeksyRosnaco(iloscLiczb, liczby):
    indeksy = []

    while len(indeksy) < iloscLiczb:
        indeks = znajdzMinIndeks(liczby)
        indeksy.append(indeks)
        liczby.pop(indeks)

    return indeksy


def obliczWynik(iloscLiczb, liczby):
    wynik = 1
    indeksy = znajdzIndeksyRosnaco(iloscLiczb, liczby)

    for i in range(len(indeksy) - 1):
        if indeksy[i] > indeksy[i+1]:
            wynik += 1

    return wynik

# MAIN
iloscLiczb = int(input())
liczby = list(map(int, input().split()))

print(obliczWynik(iloscLiczb, liczby))

"""
3
0 2 1
--
2

6
5 3 4 0 1 2
--
3

7
0 3 1 0 5 2 6
--
3

"""