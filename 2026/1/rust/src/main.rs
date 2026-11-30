use std::io; 

fn odejmij_cyfry(cyfra1: u8, cyfra2: u8, reszta: u8) -> (u8, u8) {
    let mut wynik = cyfra1;
    let mut nowa_reszta= 0;

    for _ in 0..cyfra2{
        if wynik == 0 {
            wynik = 9;
            nowa_reszta = 1;
        }
        else {
            wynik -= 1;
        }
    }

    if reszta == 1 {
        if wynik == 0 {
            wynik = 9;
            nowa_reszta = 1;
        }
        else {
            wynik -= 1;
        }
    }

    (wynik, nowa_reszta)
}

fn oblicz_wynik(liczba1: &String, liczba2: &String) -> String {
    let mut wynik: String = String::new();
    let mut reszta: u8 = 0;
    let roznica: usize = liczba1.len() - liczba2.len();

    for i in (0..liczba1.len()).rev(){
        let cyfra: u8;

        if i < roznica {
            (cyfra, reszta) = odejmij_cyfry(liczba1.as_bytes()[i], b'0', reszta)
        }
        else {
            (cyfra, reszta) = odejmij_cyfry(liczba1.as_bytes()[i], liczba2.as_bytes()[i - roznica], reszta)
        }

        wynik = cyfra.to_string() + &wynik;
    }

    wynik.trim_start_matches('0').to_string()
}

fn oblicz_wyniki(liczby1: Vec<String>, liczby2: Vec<String>) -> Vec<String> {
    let mut wyniki: Vec<String> = Vec::new();

    for i in 0..liczby1.len(){
        wyniki.push(oblicz_wynik(&liczby1[i], &liczby2[i]));
    }

    wyniki
}

fn main() {
    let mut linia1: String = String::new();
    io::stdin().read_line(&mut linia1).expect("Błąd zczytywania pierwszej linii");
    let liczby1: Vec<String> = linia1.split_whitespace().map(|s| s.to_string()).collect();

    let mut linia2: String = String::new();
    io::stdin().read_line(&mut linia2).expect("Błąd zczytywania drugiej linii");
    let liczby2: Vec<String> = linia2.split_whitespace().map(|s| s.to_string()).collect();

    let obliczone_wyniki: Vec<String> = oblicz_wyniki(liczby1, liczby2);
    println!("{} {} {}", obliczone_wyniki[0], obliczone_wyniki[1], obliczone_wyniki[2]);
}

/*
25394 66572 84124
3274 5382 21940
--
22120 61190 62184 

25394 66572 84124
23274 5382 21940
--
2120 61190 62184 
*/