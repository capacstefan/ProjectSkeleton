Folosirea AI-ului in realizarea acestui proiect a fost la baza o consultare chat-based cu LLM-uri + putin autocomplete in defavoarea Agentilor cu tooluri integrate pentru generare, rulare,servere MCP, debug.

**Disclaimer:**
Ideea de joc, constrangerile, gameplay-ul, logica principala, customizarea, flow-ul, fizica, assets-urile sunt personale si autentice.

LLM-urile folosite au fost:
1. Gemini : 3.1 Flash-Lite
2. DeepSeek : V4-Flash

Folosind Gemini mi-am expus ideea si am cerut o sugestie pentru impartirea pe fisiere a aplicatiei, gurparea functiilor, bibliotecile necesare si clasele de care dispun acestea(+ exemple de utilizare)
Cum serverele de la Google au fost incarcate, a trebuit sa consult DeepSeek pentru anumite explicatii ale claselor (in principiu SDL,Renderer din ce imi amintesc), dar acelasi raspuns l-as fi primit de la orice alt LLM si model

Tot prin aceste LLM-uri am gasit solutii la anumite cazuri specifice unui joc:
    - comutarea MENU -> PLAYING -> GAMEOVER
    - Afisarea si gestionarea anumitor erori (Console.Error + Try/Catch)
    - tipul atributelor (ex: butoanele sunt statice si readonly)

Daca in cod se gasesc practici foarte standardizat este pentru ca am cerut imbunatariri si sugestii acesto LLM-uri la anumite sectiuni din codul meu, majoritatea mi s-au parut bloat(ex: in loc sa fac clasa unsafe mi se sugera deschiderea a 10000000 de blocuri unsafe separate) pentru jocul meu simplu si nu le-am inclus dar sunt parti unde totusi am adaugat imbunatatirile prin copy-paste(ex: rescrierea atributelor clasei principale tip _handle, argumete in plus la anumite instantieri de clasa).

### Autocomplete:
Modelul folosit de copilot este(dupa cum spune Gemini) o derivare din GPT-3.5 Turbo

Pe parcursul codului sunt marcate zonele full/>80% autocompleted cum s-a specificat in cerinta // AI-generated ..... //end AI-generated, in principal am folosit autocomplete pentru blocurile de cod unde trebuia sa folosesc fucntii pentru randare, ale caror multi parametrii pe unii ii intuiam, iar pe unii ii lasam sa imi fie sugerati de inline suggestions.
Fisierul GameTexture.cs (40 linii de cod) este singurul facut cap-coada prin autocomplete, dar i-am inteles pe deplin rolul: Creaza un wrapper C# deoarece biblioteca de texturi default nu are Garbage Collector si ar corupe VRAM-ul daca ar fi folosit pur si simplu.


### Agent 
Am folosit insesizabil Claude Sonet 4.5 la finalaizarea proiectului sa verifice fisierele de configurare specifice ca sa nu existe vreun confilict (1 sau 2 prompt-uri maxim)