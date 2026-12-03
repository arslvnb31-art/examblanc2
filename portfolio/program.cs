< !DOCTYPE html >
< html lang = "fr" >
< head >
    < meta charset = "UTF-8" >
    < meta name = "viewport" content = "width=device-width, initial-scale=1.0" >
    < title > Portfolio - Arslane Ben Jebalia</title>
    <link rel = "stylesheet" href= "style.css" >
    < link rel= "stylesheet"
          href= "https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" >
</ head >
< body >

    < !--Navigation-- >
    < header class= "navbar" >
        < div class= "nav-container" >
            < a href = "#accueil" class= "logo" >
                < h2 > Arslane </ h2 >
            </ a >

            < nav >
                < ul class= "nav-menu" >
                    < li >< a href = "#accueil" > Accueil </ a ></ li >
                    < li >< a href = "#apropos" > À propos </ a ></ li >
                    < li >< a href = "#projets" > Projets </ a ></ li >
                    < li >< a href = "#competences" > Compétences </ a ></ li >
                    < li >< a href = "#veille" > Veille technologique </ a ></ li >
                    < li >< a href = "#contact" > Contact </ a ></ li >
                </ ul >
            </ nav >
        </ div >
    </ header >

    < main >
        < !--Accueil-- >
        < section id = "accueil" class= "hero" >
            < div class= "hero-content" >
                < h1 > Arslane Ben Jebalia</h1>
                <h2>Étudiant en BTS SIO SLAM</h2>
                <p>Développement web, programmation et informatique.</p>

                <div class= "hero-buttons" >
                    < a href = "#projets" class= "btn primary" > Découvrir mes projets</a>
                    <a href = "#contact" class= "btn secondary" > Me contacter </ a >
                </ div >
            </ div >
        </ section >

        < !--À propos-- >
        < section id = "apropos" class= "section" >
            < div class= "container" >
                < h2 class= "section-title" > À propos de moi</h2>

                <div class= "about-content" >
                    < div class= "about-text" >
                        < h3 > Mon parcours </ h3 >
                        < p >
                            Je suis étudiant en BTS SIO, option SLAM
                            (Solutions Logicielles et Applications Métiers).
                            Je m'intéresse au développement informatique,
                            à la programmation et à la création d'applications.
                        </p>

                        <h3>Mon objectif</h3>
                        <p>
                            Développer mes compétences techniques, réaliser
                            des projets concrets et apprendre à concevoir
                            des applications fiables, utiles et sécurisées.
                        </p>
                    </div>

                    <aside class= "about-info" >
                        < h3 > Informations </ h3 >
                        < ul >
                            < li >< strong > Formation :</ strong > BTS SIO </ li >
                            < li >< strong > Option :</ strong > SLAM </ li >
                            < li >< strong > Domaine :</ strong > Informatique </ li >
                            < li >< strong > Objectif :</ strong > Développement logiciel </ li >
                        </ ul >
                    </ aside >
                </ div >
            </ div >
        </ section >

        < !--Projets-- >
        < section id = "projets" class= "section bg-light" >
            < div class= "container" >
                < h2 class= "section-title" > Mes projets </ h2 >

                < div class= "projects-grid" >
                    < article class= "project-card" >
                        < div class= "project-content" >
                            < h3 > Portfolio </ h3 >
                            < p >
                                Création de mon portfolio personnel.
                            </p>
                            <div class= "project-tech" >
                                < span > HTML </ span >
                                < span > CSS </ span >
                                < span > JavaScript </ span >
                            </ div >
                        </ div >
                    </ article >

                    < article class= "project-card" >
                        < img src = "images/arsenal-store.webp"
                             alt = "Capture d'écran du site e-commerce Arsenal Store"
                             class= "project-preview" >
                        < div class= "project-content" >
                            < h3 > Site e - commerce </ h3 >
                            < p >
                                Création de mon site de ecommerce ou il y a en vente des produits de l'équipe Arsenal.
                            </p>
                            <div class= "project-tech" >
                                < span > Programmation </ span >
                                < span > SQL </ span >
                            </ div >
                        </ div >
                    </ article >

                    < article class= "project-card" >
                        < div class= "project-content" >
                            < h3 > Convertisseur </ h3 >
                            < p >
                                Création d'un convertisseur de données.
                            </p>
                            <div class= "project-tech" >
                                < span > Calculs </ span >
                                < span > C#</span>
                            </ div >
                        </ div >
                    </ article >
                </ div >
            </ div >
        </ section >

        < !--Compétences-- >
        < section id = "competences" class= "section" >
            < div class= "container" >
                < h2 class= "section-title" > Mes compétences </ h2 >

                < div class= "skills-grid" >
                    < div class= "skill-category" >
                        < h3 >< i class= "fas fa-code" ></ i > Développement </ h3 >

                        < div class= "skill-item" >
                            < span > HTML / CSS </ span >
                            < div class= "skill-bar" >
                                < div class= "skill-progress" style = "width: 75%" ></ div >
                            </ div >
                        </ div >

                        < div class= "skill-item" >
                            < span > JavaScript </ span >
                            < div class= "skill-bar" >
                                < div class= "skill-progress" style = "width: 50%" ></ div >
                            </ div >
                        </ div >

                        < div class= "skill-item" >
                            < span > Programmation </ span >
                            < div class= "skill-bar" >
                                < div class= "skill-progress" style = "width: 60%" ></ div >
                            </ div >
                        </ div >
                    </ div >

                    < div class= "skill-category" >
                        < h3 >< i class= "fas fa-database" ></ i > Bases de données et outils</h3>

                        <div class= "skill-item" >
                            < span > SQL </ span >
                            < div class= "skill-bar" >
                                < div class= "skill-progress" style = "width: 60%" ></ div >
                            </ div >
                        </ div >

                        < div class= "skill-item" >
                            < span > Git / GitHub </ span >
                            < div class= "skill-bar" >
                                < div class= "skill-progress" style = "width: 50%" ></ div >
                            </ div >
                        </ div >

                        < div class= "skill-item" >
                            < span > Résolution de problèmes</span>
                            <div class= "skill-bar" >
                                < div class= "skill-progress" style = "width: 65%" ></ div >
                            </ div >
                        </ div >
                    </ div >
                </ div >
            </ div >
        </ section >

        < !--Veille technologique-- >
        < section id = "veille" class= "section bg-light" >
            < div class= "container" >
                < h2 class= "section-title" > Veille technologique </ h2 >

                < div class= "veille-layout" >
                    < div class= "veille-main" >
                        < h3 class= "veille-intro-title" >
                            Les attaques informatiques les plus courantes
                        </h3>

                        <p class= "veille-intro" >
                            Dans le cadre de mon BTS SIO SLAM, je m'intéresse
                            aux principales attaques informatiques, à leurs
                            conséquences et aux moyens de protéger les applications web.
                        </p>

                        <!-- Cartes des attaques -->
                        <div class= "veille-grid" >

                            < article class= "veille-card" >
                                < div class= "veille-icon" >
                                    < i class= "fas fa-envelope-open-text" ></ i >
                                </ div >
                                < h3 > 1.Le Phishing </ h3 >
                                < p >
                                    Le phishing, ou hameçonnage, consiste à tromper
                                    une personne avec un faux e-mail ou un faux site
                                    web afin de voler ses identifiants ou ses
                                    informations personnelles.
                                </p>
                                <div class= "veille-tag" > Vol d'informations</div>
                            </article>

                            <article class= "veille-card" >
                                < div class= "veille-icon" >
                                    < i class= "fas fa-lock" ></ i >
                                </ div >
                                < h3 > 2.Le Ransomware </ h3 >
                                < p >
                                    Un ransomware est un logiciel malveillant qui
                                    chiffre des fichiers ou bloque l'accès à un
                                    système afin d'exiger une rançon.
                                </p>
                                <div class= "veille-tag" > Blocage des données</div>
                            </article>

                            <article class= "veille-card" >
                                < div class= "veille-icon" >
                                    < i class= "fas fa-database" ></ i >
                                </ div >
                                < h3 > 3.L'injection SQL</h3>
                                < p >
                                    L'injection SQL exploite des entrées utilisateur
                                    mal sécurisées pour manipuler les requêtes
                                    adressées à une base de données.
                                </p>
                                <div class= "veille-tag" > Sécurité des bases de données</div>
                            </article>

                            <article class= "veille-card" >
                                < div class= "veille-icon" >
                                    < i class= "fas fa-code" ></ i >
                                </ div >
                                < h3 > 4.Les attaques XSS</h3>
                                <p>
                                    Une attaque XSS consiste à injecter un script
                                    malveillant dans une page web consultée par
                                    d'autres utilisateurs.
                                </p>
                                <div class= "veille-tag" > Sécurité des applications web</div>
                            </article>

                        </div>

                        <!-- Analyse personnelle -->
                        <div class= "veille-analysis" >
                            < h3 > Mon analyse personnelle</h3>
                            <p>
                                Comprendre ces attaques me permet d'adopter de
                                bonnes pratiques de développement sécurisé.
                                En tant que futur développeur, je dois notamment
                                protéger les entrées utilisateur, sécuriser les
                                requêtes SQL et vérifier les données affichées
                                dans les pages web.
                            </p>
                        </div>

                        <!-- Automatisation de la veille technologique avec Google Alerts -->
                        <div class= "veille-alerts" >
                            < h3 > Automatisation de ma veille technologique</h3>
                            <p>
                                Pour automatiser ma veille technologique, j'utilise
                                <strong>Google Alerts</strong>. J'ai configuré des alertes
                                avec des mots-clés liés à la cybersécurité afin de recevoir
                                automatiquement par e-mail les nouveaux contenus publiés.
                                Cela me permet de suivre l'actualité sans effectuer
                                manuellement une recherche chaque jour.
                            </p>

                            <h4>Fonctionnement de l'automatisation</h4>
                            <ol class= "veille-automation-steps" >
                                < li > Je choisis des mots-clés en rapport avec mon thème, par exemple : < strong > cybersécurité </ strong >, < strong > phishing </ strong > ou < strong > attaques informatiques </ strong >.</ li >
                                < li > Je crée une alerte sur Google Alerts et je renseigne mon adresse e-mail.</li>
                                <li>Google Alerts surveille les nouvelles publications correspondant à ces mots-clés.</li>
                                <li>Je reçois automatiquement les résultats par e-mail selon la fréquence choisie.</li>
                                <li>Je consulte les articles reçus et je sélectionne les informations utiles pour ma veille.</li>
                            </ol>

                            <div class= "veille-alerts-proof" >
                                < h4 > Preuve de l'automatisation</h4>
                                <p>
                                    La capture d'écran ci-dessous doit montrer mes alertes Google
                                    configurées. Elle permet de prouver que l'automatisation
                                    de ma veille est bien mise en place.
                                </p>
                                <figure>
                                    <img src="images/google-alerts.webp"
                                         alt="Capture d'écran de mes alertes Google configurées"
                                         class= "veille-proof-image" >
                                    < figcaption >
                                        Capture d'écran de mes quatre alertes Google Alerts configurées :
                                        attaque XSS, injection SQL, phishing et ransomware.
                                    </figcaption>
                                </figure>
                            </div>

                            <a href="https://www.google.com/alerts"
                               class= "btn primary"
                               target = "_blank"
                               rel = "noopener noreferrer" >
                                < i class= "fab fa-google" ></ i >
                                Configurer Google Alerts
                            </a>
                        </div>
                    </div>

                    <aside class= "about-info" >
                        < h3 > Informations </ h3 >
                        < ul >
                            < li >< strong > Thème :</ strong > Attaques informatiques </ li >
                            < li >< strong > Période :</ strong > 2025 - 2026 </ li >
                            < li >< strong > Formation :</ strong > BTS SIO SLAM</li>
                            <li><strong>Objectif :</ strong > Comprendre les menaces web</li>
                        </ul>
                    </aside>
                </div>
            </div>
        </section>

        <!-- Contact -->
        <section id="contact" class= "section" >
            < div class= "container" >
                < h2 class= "section-title" > Me contacter </ h2 >

                < div class= "contact-content" >
                    < div class= "contact-info" >
                        < h3 > Restons en contact</h3>
                        <p>
                            Pour toute question concernant mon parcours
                            ou mes projets, tu peux me contacter.
                        </p>

                        <!-- Remplace ces coordonnées par les tiennes -->
                        <div class= "contact-item" >
                            < i class= "fas fa-envelope" ></ i >
                            < span > Ton adresse e-mail</span>
                        </div>

                        <div class= "contact-item" >
                            < i class= "fas fa-graduation-cap" ></ i >
                            < span > BTS SIO SLAM</span>
                        </div>
                    </div>

                    <form class= "contact-form" action = "#" method = "post" >
                        < div class= "form-group" >
                            < input type = "text" name = "nom"
                                   placeholder = "Ton nom" required >
                        </ div >

                        < div class= "form-group" >
                            < input type = "email" name = "email"
                                   placeholder = "Ton adresse e-mail" required >
                        </ div >

                        < div class= "form-group" >
                            < textarea name = "message" rows = "5"
                                      placeholder = "Ton message" required ></ textarea >
                        </ div >

                        < button type = "submit" class= "btn primary" >
                            Envoyer
                        </ button >
                        < p class= "form-note" >
                            Le formulaire nécessite un service côté serveur
                            pour envoyer réellement les messages.
                        </p>
                    </form>
                </div>
            </div>
        </section>
    </main>

    <!-- Pied de page -->
    <footer class= "footer" >
        < div class= "container" >
            < p > &copy; 2026 Arslane Ben Jebalia - Portfolio BTS SIO SLAM</p>
        </div>
    </footer>

</body>
</html>
