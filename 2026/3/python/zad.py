ARABSKIE = {
    1000: "M",
    900: "CM",
    500: "D",
    400: "CD",
    100: "C",
    90: "XC",
    50: "L",
    40: "XL",
    10: "X",
    9: "IX",
    5: "V",
    4: "IV",
    1: "I",
}
def naRzymska(arabska):
    wynik = ""

    for wartosc, symbol in ARABSKIE.items():
        while arabska >= wartosc:
            wynik += symbol
            arabska -= wartosc

    return wynik

RZYMSKIE = {
    "I": 1, 
    "V": 5, 
    "X": 10, 
    "L": 50, 
    "C": 100, 
    "D": 500, 
    "M": 1000
}
def naArabska(rzymska):
    wynik = 0
    poprzednia = 0

    for i in range(len(rzymska) - 1, -1, -1):
        c = rzymska[i]

        if RZYMSKIE[c] < poprzednia:
            wynik -= RZYMSKIE[c]
        else:
            wynik += RZYMSKIE[c]

        poprzednia = RZYMSKIE[c]
    
    return wynik

def dodajLiczby(liczby):
    arabska1 = naArabska(liczby[0])
    arabska2 = naArabska(liczby[1])

    return naRzymska(arabska1 + arabska2)

# MAIN
liczby = input().split()

print(dodajLiczby(liczby))

"""
I I
--
II

LXV VII
--
LXXII
"""