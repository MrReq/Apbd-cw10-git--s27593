jak uruchomić aplikację,<br>
clone repository, migracja bazy danych, uruchamiany aplikacje i wchodzimy na localhosta na porcie 5166,<br>
jak utworzyć użytkownika testowego,<br>
Rejestrujemy użytkownika za pomocą endpointu /Account/Register <br>
jak zalogować się jako Admin,<br>
Jako Admin będziemy się logować za pomocą maila adminoo@wp.pl Hasło: admin1234
gdzie jest kod hashowania hasła,<br>
Hashowanie wykonuje się podczas rejestracji użytkownika,<br>
gdzie jest konfiguracja uwierzytelniania,<br>
Konfiguracja urwierzytelnienia znajduje się w klasie programu głównej <br>
które akcje są zabezpieczone przez [Authorize].<br>
Dostanie się do Dashbordu jest zabezpieczone przez [Authorize] <><br>
Nie wpisujcie w README prawdziwych haseł produkcyjnych ani sekretów. Jeżeli podajecie hasło testowe, ma być wyłącznie lokalne i przykładowe.<br>
<br>

Czy aplikacja się uruchamia?<br>
Czy rejestracja działa?<br>
Czy w bazie nie ma hasła w postaci jawnej?<br>
Czy logowanie działa dla poprawnych danych?<br>
Czy logowanie nie działa dla błędnych danych?<br>
Czy niezalogowany użytkownik nie widzi panelu prywatnego?<br>
Czy zwykły użytkownik nie może wejść na panel admina?<br>
Czy admin może wejść na /Admin?<br>
Czy wylogowanie działa?<br>
Czy prywatne notatki jednego użytkownika nie są widoczne dla innego użytkownika?<br>


Dlaczego nie wolno przechowywać haseł w postaci jawnej?<br>
Bo jak jest wyciek z bazy danych, jest łatwo je wykorzystać?<br> 
Dlaczego sam SHA-256 nie jest dobrym wyborem do haseł?<br>
Ponieważ hasła mogą się powtórzyć, a wtedy mamy takie same hashe.<br>
Po co używa się soli?<br>
Aby sprawić, że nasze hasło będzie jeszcze bardziej unikalne.<br>
Czym różni się sól od pieprzu?<br>
Sól dodaje się najpier i sposób solenia jest przechowywany w bazie danych. Zaś pieprz jest przechowywany w innej lokalizacji<br>
Czym różni się uwierzytelnienie od autoryzacji?<br>
Uwierzytelnianie to sprawdzanie kim się jest, zaś autoryzowanie to sprawdzanie co można zrobić.<br>
Dlaczego ukrycie linku w widoku nie wystarcza jako zabezpieczenie?<br>
Ponieważ można wpisać adres URL ręcznie.<br>
Dlaczego komunikat „nie ma takiego użytkownika” przy logowaniu może być problemem?<br>
Ponieważ ułatwia to w możliwych atakach, Jest to wiedza dla hackera że nie ma co dopasowywać hashy dla danego użytkownika bo taki nie istnieje <br>