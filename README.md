**Fap-Fap** este un joc asemanator Flappy-Bird. Obiectivul, cunoscut de majoritatea lumii este acumularea unui scor cat mai mare prin dirijarea pasarii prin apasare tastei **SPACE** printre pipe-urile care ii obstructioneaza calea, fiecare pipe depasit aduce +1 la **SCORE**.

**HIGHSCORE**-urile obtinute sunt stocate pe disc in fisierul `save.json` alaturi de alte cateva detalii.

Pentru a aduce un plus de valoare am creat in paint de la 0 atat asset-urile pentru Pasare (3 skin-uri diferite pentru diversificare) dar si 3 background-uri diferite in meniu care se afla in corelatie cu 3 background-uri diferite in-game. Comutarea intre cele 3 skin-uri ale pasarii se face prin sagetile **< >** iar comutarea background-ului se face prin butonul **THEME**.

Pentru a intra in jocul propriu-zis, este nevoie ca user-ul sa apese butonul **START** in meniul principal si imediat va fi transportat in joc. Apasarea tastei **SPACE** face ca pasarea sa urce in altitudine, contrar continuei caderi programate a acesteia. 

Nu exista un caz de **WIN**, scopul este acumularea unui **SCORE** cat mai mare, fara limita. Cazurile de **LOSE** sunt coborarea altitudinii sub minimul si maximul ferestrei sau lovirea de un pipe.

Cand user-ul atinge unul din cele 3 cazuri de **LOSE** sau apasa **ESC**, acesta e redirectionat la meniul **GAMEOVER** unde se afiseaza **SCORE**-ul obtinut plus 2 butoane **RETRY** si **MENU** pentru reinceperea jocului sau comutarea la meniul princiapal.