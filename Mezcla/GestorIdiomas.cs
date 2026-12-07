using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace Eventos
{
    public enum TipoIdioma
    {
        Espanol = 0,
        Ingles = 1,
        Italiano = 2,
        Portugues = 3
    }

    /// <summary>
    /// Diccionario inicial cargado desde App.xaml para que todas las claves Loc*
    /// existan desde el arranque y en el diseñador de Visual Studio.
    /// </summary>
    public class RecursosIdioma : ResourceDictionary
    {
        public RecursosIdioma()
        {
            GestorIdiomas.RellenarDiccionario(this, TipoIdioma.Espanol);
        }
    }

    public static class GestorIdiomas
    {
        private static readonly Dictionary<string, string[]> Textos =
            new Dictionary<string, string[]>(StringComparer.Ordinal);

        private static readonly Dictionary<string, string[]> DatosTraducidos =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        public static TipoIdioma IdiomaActual { get; private set; } = TipoIdioma.Espanol;

        public static CultureInfo CulturaActual { get; private set; } = new CultureInfo("es-ES");

        public static event Action IdiomaCambiado;

        static GestorIdiomas()
        {
            InicializarTextos();
            InicializarDatos();
        }

        private static void R(string clave, string es, string en, string it, string pt)
        {
            Textos[clave] = new[] { es, en, it, pt };
        }

        private static void D(string es, string en, string it, string pt)
        {
            DatosTraducidos[es.Trim()] = new[] { es, en, it, pt };
        }

        public static void RellenarDiccionario(ResourceDictionary destino, TipoIdioma idioma)
        {
            if (destino == null)
                return;

            int idx = ObtenerIndiceIdioma(idioma);
            foreach (KeyValuePair<string, string[]> par in Textos)
            {
                destino[par.Key] = par.Value[idx];
            }
        }

        public static void AplicarIdioma(TipoIdioma idioma)
        {
            IdiomaActual = idioma;
            CulturaActual = ObtenerCultura(idioma);

            try
            {
                Thread.CurrentThread.CurrentCulture = CulturaActual;
                Thread.CurrentThread.CurrentUICulture = CulturaActual;
            }
            catch
            {
                // Ignorar si no está permitido cambiar la cultura del hilo
            }

            if (Application.Current != null && Application.Current.Resources != null)
            {
                RellenarDiccionario(Application.Current.Resources, idioma);
            }

            IdiomaCambiado?.Invoke();
        }

        /// <summary>
        /// Obliga a ComboBox a reconstruir SelectionBoxItem con el nuevo idioma
        /// sin disparar la lógica de cambio del llamante (usar con guarda inicializando).
        /// </summary>
        public static void RefrescarCombo(ComboBox combo)
        {
            if (combo == null || combo.Items.Count == 0)
                return;

            int idx = combo.SelectedIndex;
            if (idx >= 0)
            {
                combo.SelectedIndex = -1;
                combo.SelectedIndex = idx;
            }
        }

        public static string ObtenerTexto(string clave)
        {
            if (string.IsNullOrEmpty(clave))
                return string.Empty;

            if (Textos.TryGetValue(clave, out string[] valores))
            {
                int idx = ObtenerIndiceIdioma(IdiomaActual);
                if (idx >= 0 && idx < valores.Length && !string.IsNullOrEmpty(valores[idx]))
                    return valores[idx];
                return valores[0];
            }

            return clave;
        }

        public static string ObtenerFormato(string clave, params object[] args)
        {
            string plantilla = ObtenerTexto(clave);
            try
            {
                return string.Format(CulturaActual, plantilla, args);
            }
            catch
            {
                return plantilla;
            }
        }

        public static string ObtenerNombreIdioma(TipoIdioma idioma)
        {
            switch (idioma)
            {
                case TipoIdioma.Ingles:
                    return "English";
                case TipoIdioma.Italiano:
                    return "Italiano";
                case TipoIdioma.Portugues:
                    return "Português";
                default:
                    return "Español";
            }
        }

        public static string TraducirEstadoDisponibilidad(string estadoEs)
        {
            switch (estadoEs)
            {
                case "Libre":
                    return ObtenerTexto("LocDispEstadoLibre");
                case "Reservado":
                    return ObtenerTexto("LocDispEstadoReservado");
                case "Ocupado":
                    return ObtenerTexto("LocDispEstadoOcupado");
                case "Limpieza":
                    return ObtenerTexto("LocDispEstadoLimpieza");
                case "Reparación":
                    return ObtenerTexto("LocDispEstadoReparacion");
                default:
                    return estadoEs ?? string.Empty;
            }
        }

        public static string TraducirDisponibilidadGuia(string dispEs)
        {
            switch (dispEs)
            {
                case "Disponible":
                    return ObtenerTexto("LocGuiasDisponible");
                case "Disponibilidad parcial":
                    return ObtenerTexto("LocGuiasDispParcial");
                case "No disponible":
                    return ObtenerTexto("LocGuiasNoDisponible");
                default:
                    return dispEs ?? string.Empty;
            }
        }

        public static string TraducirEstadoReserva(string estadoEs)
        {
            switch (estadoEs)
            {
                case "Confirmada":
                    return ObtenerTexto("LocResEstConfirmada");
                case "Finalizada":
                    return ObtenerTexto("LocResEstFinalizada");
                case "Cancelada":
                    return ObtenerTexto("LocResEstCancelada");
                default:
                    return estadoEs ?? string.Empty;
            }
        }

        public static string TraducirFuncionGuia(string funcionEs)
        {
            switch (funcionEs)
            {
                case "Guía":
                    return ObtenerTexto("LocGuiasGuia");
                case "Monitor":
                    return ObtenerTexto("LocGuiasMonitor");
                default:
                    return funcionEs ?? string.Empty;
            }
        }

        public static string TraducirListaIdiomas(string idiomasCsv)
        {
            if (string.IsNullOrWhiteSpace(idiomasCsv))
                return string.Empty;

            string[] partes = idiomasCsv.Split(',');
            List<string> resultado = new List<string>(partes.Length);
            foreach (string raw in partes)
            {
                string limpio = raw.Trim();
                if (string.IsNullOrEmpty(limpio))
                    continue;

                switch (limpio)
                {
                    case "Español":
                        resultado.Add(ObtenerTexto("LocGuiasIdiomaEs"));
                        break;
                    case "Inglés":
                        resultado.Add(ObtenerTexto("LocGuiasIdiomaEn"));
                        break;
                    case "Francés":
                        resultado.Add(ObtenerTexto("LocGuiasIdiomaFr"));
                        break;
                    case "Alemán":
                        resultado.Add(ObtenerTexto("LocGuiasIdiomaDe"));
                        break;
                    case "Italiano":
                        resultado.Add(ObtenerTexto("LocGuiasIdiomaIt"));
                        break;
                    case "Portugués":
                        resultado.Add(ObtenerTexto("LocGuiasIdiomaPt"));
                        break;
                    default:
                        resultado.Add(limpio);
                        break;
                }
            }
            return string.Join(", ", resultado);
        }

        public static string TraducirTipoParcela(string tipoEs)
        {
            switch (tipoEs)
            {
                case "Pequeñas":
                    return ObtenerTexto("LocDispCatPequenas");
                case "Medianas":
                    return ObtenerTexto("LocDispCatMedianas");
                case "Deluxe":
                    return ObtenerTexto("LocDispCatDeluxe");
                case "Autocaravana":
                    return ObtenerTexto("LocDispCatAutocaravana");
                default:
                    return tipoEs ?? string.Empty;
            }
        }

        public static string TraducirDestinatarios(string destEs)
        {
            switch (destEs)
            {
                case "Niños":
                    return ObtenerTexto("LocFormActNinos");
                case "Adultos":
                    return ObtenerTexto("LocFormActAdultos");
                case "Ambos":
                    return ObtenerTexto("LocFormActAmbos");
                default:
                    return destEs ?? string.Empty;
            }
        }

        public static string TraducirListaDias(IEnumerable<string> dias)
        {
            if (dias == null)
                return string.Empty;

            List<string> resultado = new List<string>();
            foreach (string d in dias)
            {
                switch (d)
                {
                    case "Lunes":
                        resultado.Add(ObtenerTexto("LocDiaLun"));
                        break;
                    case "Martes":
                        resultado.Add(ObtenerTexto("LocDiaMar"));
                        break;
                    case "Miércoles":
                        resultado.Add(ObtenerTexto("LocDiaMie"));
                        break;
                    case "Jueves":
                        resultado.Add(ObtenerTexto("LocDiaJue"));
                        break;
                    case "Viernes":
                        resultado.Add(ObtenerTexto("LocDiaVie"));
                        break;
                    case "Sábado":
                        resultado.Add(ObtenerTexto("LocDiaSab"));
                        break;
                    case "Domingo":
                        resultado.Add(ObtenerTexto("LocDiaDom"));
                        break;
                    default:
                        if (!string.IsNullOrWhiteSpace(d))
                            resultado.Add(d);
                        break;
                }
            }
            return string.Join(", ", resultado);
        }

        public static string TraducirDato(string textoEs)
        {
            if (string.IsNullOrWhiteSpace(textoEs))
                return textoEs ?? string.Empty;

            if (DatosTraducidos.TryGetValue(textoEs.Trim(), out string[] valores))
            {
                int idx = ObtenerIndiceIdioma(IdiomaActual);
                if (idx >= 0 && idx < valores.Length && !string.IsNullOrEmpty(valores[idx]))
                    return valores[idx];
                return valores[0];
            }

            return textoEs;
        }

        public static string TraducirDistancia(string distanciaEs)
        {
            if (string.IsNullOrWhiteSpace(distanciaEs))
                return distanciaEs ?? string.Empty;

            switch (IdiomaActual)
            {
                case TipoIdioma.Ingles:
                    return distanciaEs.Replace("min a pie", "min walk");
                case TipoIdioma.Italiano:
                    return distanciaEs.Replace("min a pie", "min a piedi");
                case TipoIdioma.Portugues:
                    return distanciaEs.Replace("min a pie", "min a pé");
                default:
                    return distanciaEs;
            }
        }

        private static void InicializarDatos()
        {
            // Empleados - Formación
            D("Técnico Superior en Guía, Información y Asistencias Turísticas",
              "Higher Technician in Guiding, Information and Tourist Assistance",
              "Tecnico Superiore in Guida, Informazione e Assistenza Turistica",
              "Técnico Superior em Guia, Informação e Assistência Turística");
            D("Monitor de ocio y tiempo libre",
              "Leisure and Free-Time Instructor",
              "Istruttore del tempo libero e attività ricreative",
              "Monitor de lazer e tempos livres");
            D("Técnico Superior en Enseñanza y Animación Sociodeportiva",
              "Higher Technician in Teaching and Socio-Sports Animation",
              "Tecnico Superiore in Insegnamento e Animazione Sociosportiva",
              "Técnico Superior em Ensino e Animação Sociodesportiva");
            D("Guía de actividades en el medio natural",
              "Outdoor Nature Activities Guide",
              "Guida di attività in ambiente naturale",
              "Guia de atividades no meio natural");

            // Empleados - Restricciones
            D("Sin restricciones", "No restrictions", "Nessuna restrizione", "Sem restrições");
            D("Disponible por las mañanas", "Available in the mornings", "Disponibile al mattino", "Disponível de manhã");
            D("No disponible los domingos", "Unavailable on Sundays", "Non disponibile la domenica", "Indisponível aos domingos");

            // Actividades - Nombres
            D("Ruta a caballo", "Horseback riding", "Passeggiata a cavallo", "Passeio a cavalo");
            D("Senderismo", "Hiking", "Escursionismo", "Caminhada");
            D("Aquagym", "Aquagym", "Acquagym", "Hidroginástica");
            D("Taller de manualidades", "Crafts workshop", "Laboratorio creativo", "Oficina de trabalhos manuais");
            D("Ruta en bicicleta", "Cycling tour", "Escursione in bicicletta", "Percurso de bicicleta");

            // Actividades - Áreas
            D("Zona ecuestre", "Equestrian area", "Area equestre", "Zona equestre");
            D("Zona natural", "Nature zone", "Zona naturale", "Zona natural");
            D("Piscina", "Pool", "Piscina", "Piscina");
            D("Zona infantil", "Kids area", "Area bambini", "Zona infantil");
            D("Zona deportiva", "Sports area", "Area sportiva", "Zona desportiva");
            D("Zona de ocio", "Leisure area", "Area ricreativa", "Zona de lazer");

            // Actividades - Descripciones
            D("Recorrido guiado a caballo por los caminos y paisajes naturales del complejo rural.",
              "Guided horseback ride along the trails and natural landscapes of the rural resort.",
              "Passeggiata guidata a cavallo lungo i sentieri e i paesaggi naturali del complesso rurale.",
              "Passeio guiado a cavalo pelos trilhos e paisagens naturais do complexo rural.");
            D("Ruta guiada para conocer la flora, la fauna y los paisajes del entorno.",
              "Guided trail to discover the local flora, fauna, and surrounding scenery.",
              "Percorso guidato per scoprire la flora, la fauna e i paesaggi circostanti.",
              "Percurso guiado para conhecer a flora, a fauna e as paisagens envolventes.");
            D("Actividad dirigida de ejercicio físico en la piscina del complejo.",
              "Instructor-led fitness session in the resort swimming pool.",
              "Attività guidata di esercizio fisico nella piscina del complesso.",
              "Sessão orientada de exercício físico na piscina do complexo.");
            D("Taller creativo para niños con diferentes materiales y actividades artísticas.",
              "Creative workshop for children featuring diverse craft materials and art activities.",
              "Laboratorio creativo per bambini con diversi materiali e attività artistiche.",
              "Oficina criativa para crianças com diferentes materiais e atividades artísticas.");
            D("Recorrido guiado en bicicleta por el entorno natural del complejo.",
              "Guided bicycle tour through the resort's natural surroundings.",
              "Tour guidato in bicicletta attraverso l'ambiente naturale del complesso.",
              "Passeio guiado de bicicleta pela envolvente natural do complexo.");

            // Actividades - Materiales y equipamiento
            D("Casco y material de equitación.",
              "Helmet and riding equipment.",
              "Casco e attrezzatura da equitazione.",
              "Capacete e equipamento de equitação.");
            D("Calzado adecuado, agua y mochila.",
              "Appropriate footwear, water, and backpack.",
              "Calzature adeguate, acqua e zaino.",
              "Calçado adequado, água e mochila.");
            D("Bañador, toalla y material acuático.",
              "Swimwear, towel, and pool equipment.",
              "Costume da bagno, asciugamano e attrezzatura acquatica.",
              "Fato de banho, toalha e equipamento aquático.");
            D("Papel, pinturas, pinceles y materiales de manualidades.",
              "Paper, paints, brushes, and craft supplies.",
              "Carta, colori, pennelli e materiali per lavoretti.",
              "Papel, tintas, pincéis e materiais para trabalhos manuais.");
            D("Bicicleta, casco y agua.",
              "Bicycle, helmet, and water.",
              "Bicicletta, casco e acqua.",
              "Bicicleta, capacete e água.");

            // Alojamientos - Zonas
            D("Zona Norte", "North Zone", "Zona Nord", "Zona Norte");
            D("Zona Este", "East Zone", "Zona Est", "Zona Este");
            D("Zona Central", "Central Zone", "Zona Centrale", "Zona Central");
            D("Zona Jardín", "Garden Zone", "Zona Giardino", "Zona Jardim");
            D("Zona Acceso", "Entrance Zone", "Zona Ingresso", "Zona Acesso");
            D("Zona A", "Zone A", "Zona A", "Zona A");
            D("Zona B", "Zone B", "Zona B", "Zona B");
            D("Zona C", "Zone C", "Zona C", "Zona C");
            D("Zona D", "Zone D", "Zona D", "Zona D");

            // Alojamientos - Nombres de bungalows
            D("Bungalow Roble", "Oak Bungalow", "Bungalow Quercia", "Bungalow Carvalho");
            D("Bungalow Encina", "Holm Oak Bungalow", "Bungalow Leccio", "Bungalow Azinheira");

            // Alojamientos - Descripciones de bungalows
            D("Acogedor bungalow rodeado de naturaleza, ideal para una estancia tranquila en pareja. Dispone de cocina y zona de descanso.",
              "Cozy bungalow surrounded by nature, ideal for a peaceful couples' getaway. Includes a kitchen and lounge area.",
              "Accogliente bungalow immerso nella natura, ideale per un soggiorno tranquillo in coppia. Dispone di cucina e area relax.",
              "Bungalow acolhedor rodeado pela natureza, ideal para uma estadia tranquila a dois. Dispõe de cozinha e zona de descanso.");
            D("Bungalow familiar con terraza y vistas a los jardines del complejo. Cuenta con dos dormitorios y cocina equipada.",
              "Family bungalow with a terrace overlooking the resort gardens. Features two bedrooms and a fully equipped kitchen.",
              "Bungalow per famiglie con terrazza e vista sui giardini del complesso. Dispone di due camere e cucina attrezzata.",
              "Bungalow familiar com terraço e vistas para os jardins do complexo. Conta com dois quartos e cozinha equipada.");
        }

        private static int ObtenerIndiceIdioma(TipoIdioma idioma)
        {
            switch (idioma)
            {
                case TipoIdioma.Ingles:
                    return 1;
                case TipoIdioma.Italiano:
                    return 2;
                case TipoIdioma.Portugues:
                    return 3;
                default:
                    return 0;
            }
        }

        private static CultureInfo ObtenerCultura(TipoIdioma idioma)
        {
            switch (idioma)
            {
                case TipoIdioma.Ingles:
                    return new CultureInfo("en-US");
                case TipoIdioma.Italiano:
                    return new CultureInfo("it-IT");
                case TipoIdioma.Portugues:
                    return new CultureInfo("pt-PT");
                default:
                    return new CultureInfo("es-ES");
            }
        }

        private static void InicializarTextos()
        {
            // ==========================
            // COMUNES Y GENERALES
            // ==========================
            R("LocAppNombre", "Valle Verde", "Valle Verde", "Valle Verde", "Valle Verde");
            R("LocAppMarcaMayus", "VALLE VERDE", "VALLE VERDE", "VALLE VERDE", "VALLE VERDE");
            R("LocAppSubtitulo", "Sistema de gestión del complejo rural", "Rural resort management system", "Sistema di gestione del complesso rurale", "Sistema de gestão do complexo rural");
            R("LocAppMarcaCompleta", "Valle Verde – Complejo Rural", "Valle Verde – Rural Resort", "Valle Verde – Complesso Rurale", "Valle Verde – Complexo Rural");
            R("LocAppPieMarca", "Valle Verde · Sistema de gestión", "Valle Verde · Management system", "Valle Verde · Sistema di gestione", "Valle Verde · Sistema de gestão");
            R("LocAppVentanaTitulo", "Valle Verde - Panel de Gestión", "Valle Verde - Management Panel", "Valle Verde - Pannello di Gestione", "Valle Verde - Painel de Gestão");

            R("LocComunTodos", "Todos", "All", "Tutti", "Todos");
            R("LocComunTodas", "Todas", "All", "Tutte", "Todas");
            R("LocComunLimpiarFiltros", "Limpiar filtros", "Clear filters", "Pulisci filtri", "Limpar filtros");
            R("LocComunCancelar", "Cancelar", "Cancel", "Annulla", "Cancelar");
            R("LocComunCerrar", "Cerrar", "Close", "Chiudi", "Fechar");
            R("LocComunObligatorios", "Los campos marcados con * son obligatorios.", "Fields marked with * are required.", "I campi contrassegnati con * sono obbligatori.", "Os campos assinalados com * são obrigatórios.");
            R("LocComunObligatoriosCorto", "* Campos obligatorios", "* Required fields", "* Campi obbligatori", "* Campos obrigatórios");
            R("LocComunPendiente", "Pendiente de completar", "Pending completion", "Da completare", "Pendente de preenchimento");
            R("LocComunSinFoto", "Sin fotografía", "No photo", "Nessuna foto", "Sem fotografia");
            R("LocComunSi", "Sí", "Yes", "Sì", "Sim");
            R("LocComunNo", "No", "No", "No", "Não");

            // ==========================
            // LOGIN (MainWindow)
            // ==========================
            R("LocLoginTituloVentana", "Valle Verde - Complejo Rural", "Valle Verde - Rural Resort", "Valle Verde - Complesso Rurale", "Valle Verde - Complexo Rural");
            R("LocLoginComplejoRural", "Complejo rural", "Rural resort", "Complesso rurale", "Complexo rural");
            R("LocLoginCabecera", "Iniciar sesión", "Sign in", "Accedi", "Iniciar sessão");
            R("LocLoginSubtitulo", "Introduce tus credenciales para acceder.", "Enter your credentials to access.", "Inserisci le tue credenziali per accedere.", "Introduza as suas credenciais para aceder.");
            R("LocLoginUsuario", "Usuario", "Username", "Utente", "Utilizador");
            R("LocLoginContrasena", "Contraseña", "Password", "Password", "Palavra-passe");
            R("LocLoginUsuarioObl", "Usuario *", "Username *", "Utente *", "Utilizador *");
            R("LocLoginContrasenaObl", "Contraseña *", "Password *", "Password *", "Palavra-passe *");
            R("LocLoginMostrarPass", "Mostrar contraseña", "Show password", "Mostra password", "Mostrar palavra-passe");
            R("LocLoginOlvidaste", "¿Olvidaste tu contraseña?", "Forgot your password?", "Hai dimenticato la password?", "Esqueceu-se da palavra-passe?");
            R("LocLoginBoton", "Iniciar sesión", "Sign in", "Accedi", "Iniciar sessão");
            R("LocLoginEstadoInicial", "Introduce tus credenciales para continuar.", "Enter your credentials to continue.", "Inserisci le tue credenziali per continuare.", "Introduza as suas credenciais para continuar.");
            R("LocLoginOcultarPass", "Ocultar contraseña", "Hide password", "Nascondi password", "Ocultar palavra-passe");
            R("LocLoginOk", "Inicio de sesión correcto.", "Sign in successful.", "Accesso riuscito.", "Sessão iniciada com sucesso.");
            R("LocLoginVaciosAmbos", "Introduce el usuario y la contraseña.", "Enter username and password.", "Inserisci utente e password.", "Introduza o utilizador e a palavra-passe.");
            R("LocLoginVacioUsuario", "Introduce el nombre de usuario.", "Enter your username.", "Inserisci il nome utente.", "Introduza o nome de utilizador.");
            R("LocLoginVacioPass", "Introduce la contraseña.", "Enter your password.", "Inserisci la password.", "Introduza a palavra-passe.");
            R("LocLoginMalAmbos", "El usuario y la contraseña son incorrectos.", "Username and password are incorrect.", "Utente e password non sono corretti.", "O utilizador e a palavra-passe estão incorretos.");
            R("LocLoginMalUsuario", "Usuario incorrecto. Revísalo.", "Incorrect username. Please check it.", "Utente errato. Controllalo.", "Utilizador incorreto. Verifique-o.");
            R("LocLoginMalPass", "Contraseña incorrecta. Inténtalo de nuevo.", "Incorrect password. Please try again.", "Password errata. Riprova.", "Palavra-passe incorreta. Tente novamente.");
            R("LocLoginRecupTitulo", "Recuperación de contraseña", "Password recovery", "Recupero password", "Recuperação de palavra-passe");
            R("LocLoginRecupMsg", "Si has olvidado tu contraseña, contacta con el administrador del sistema de Valle Verde.", "If you forgot your password, contact the Valle Verde system administrator.", "Se hai dimenticato la password, contatta l'amministratore di sistema di Valle Verde.", "Se se esqueceu da palavra-passe, contacte o administrador do sistema de Valle Verde.");
            R("LocLoginDespedidaTitulo", "Despedida", "Goodbye", "Arrivederci", "Até breve");
            R("LocLoginDespedidaMsg", "Gracias por usar Valle Verde.", "Thank you for using Valle Verde.", "Grazie per aver usato Valle Verde.", "Obrigado por utilizar o Valle Verde.");

            // ==========================
            // SHELL Y MENÚ LATERAL
            // ==========================
            R("LocShellRolAdmin", "Administrador", "Administrator", "Amministratore", "Administrador");
            R("LocShellGestor", "Gestor del complejo rural", "Rural resort manager", "Gestore del complesso rurale", "Gestor do complexo rural");
            R("LocShellSesionActiva", "Sesión activa", "Active session", "Sessione attiva", "Sessão ativa");
            R("LocShellSesionIniciada", "Sesión iniciada", "Signed in", "Sessione avviata", "Sessão iniciada");
            R("LocShellMenuPrincipal", "MENÚ PRINCIPAL", "MAIN MENU", "MENU PRINCIPALE", "MENU PRINCIPAL");
            R("LocShellPreferencias", "PREFERENCIAS", "PREFERENCES", "PREFERENZE", "PREFERÊNCIAS");

            R("LocNavInicio", "Inicio", "Home", "Home", "Início");
            R("LocNavReservas", "Reservas", "Bookings", "Prenotazioni", "Reservas");
            R("LocNavAlojamientos", "Alojamientos", "Accommodations", "Alloggi", "Alojamentos");
            R("LocNavDisponibilidad", "Disponibilidad", "Availability", "Disponibilità", "Disponibilidade");
            R("LocNavGuias", "Guías y monitores", "Guides & instructors", "Guide e istruttori", "Guias e monitores");
            R("LocNavActividades", "Actividades", "Activities", "Attività", "Atividades");
            R("LocNavConfiguracion", "Configuración", "Settings", "Impostazioni", "Configuração");
            R("LocNavAyuda", "Ayuda", "Help", "Aiuto", "Ajuda");
            R("LocNavCerrarSesion", "Cerrar sesión", "Sign out", "Disconnetti", "Terminar sessão");

            R("LocShellAyudaTitulo", "Ayuda - Valle Verde", "Help - Valle Verde", "Aiuto - Valle Verde", "Ajuda - Valle Verde");
            R("LocShellAyudaTexto",
                "Utiliza el menú lateral para acceder a las distintas secciones de gestión de Valle Verde.\n\nDesde Inicio puedes consultar información general sobre el complejo y sus áreas de gestión.",
                "Use the side menu to access the different management sections of Valle Verde.\n\nFrom Home you can view general information about the resort and its management areas.",
                "Usa il menu laterale per accedere alle diverse sezioni di gestione di Valle Verde.\n\nDa Home puoi consultare le informazioni generali sul complesso e sulle sue aree di gestione.",
                "Utilize o menu lateral para aceder às diferentes secções de gestão de Valle Verde.\n\nA partir de Início pode consultar informações gerais sobre o complexo e as suas áreas de gestão.");
            R("LocShellCerrarSesionPregunta", "¿Estás seguro de que deseas cerrar sesión?", "Are you sure you want to sign out?", "Sei sicuro di voler disconnetterti?", "Tem a certeza de que deseja terminar a sessão?");

            // ==========================
            // PÁGINA DE INICIO
            // ==========================
            R("LocInicioBienvenido", "Bienvenido a Valle Verde", "Welcome to Valle Verde", "Benvenuto a Valle Verde", "Bem-vindo ao Valle Verde");
            R("LocInicioSubtitulo", "Panel de administración del complejo rural", "Rural resort administration panel", "Pannello di amministrazione del complesso rurale", "Painel de administração do complexo rural");
            R("LocInicioNuestroComplejo", "Nuestro complejo", "Our resort", "Il nostro complesso", "O nosso complexo");
            R("LocInicioDescComplejo",
                "Valle Verde es un complejo rural orientado al turismo en la naturaleza, que ofrece alojamiento en parcelas y bungalows, junto con actividades recreativas y deportivas para todas las edades.",
                "Valle Verde is a nature-focused rural resort offering camping pitches and bungalows, along with recreational and sports activities for all ages.",
                "Valle Verde è un complesso rurale orientato al turismo nella natura, che offre alloggio in piazzole e bungalow, insieme ad attività ricreative e sportive per tutte le età.",
                "Valle Verde é um complexo rural orientado para o turismo na natureza, que oferece alojamento em parcelas e bungalows, juntamente com atividades recreativas e desportivas para todas as idades.");
            R("LocInicioAreasGestion", "Áreas de gestión", "Management areas", "Aree di gestione", "Áreas de gestão");
            R("LocInicioDescReservas", "Gestiona las estancias de los clientes, permitiendo crear, modificar y cancelar reservas.", "Manage guest stays by creating, editing, and canceling bookings.", "Gestisci i soggiorni dei clienti, consentendo di creare, modificare e annullare prenotazioni.", "Gira as estadias dos clientes, permitindo criar, modificar e cancelar reservas.");
            R("LocInicioDescAlojamientos", "Consulta las parcelas y bungalows del complejo, sus características, servicios y precios.", "Browse the resort's pitches and bungalows, their features, amenities, and rates.", "Consulta le piazzole e i bungalow del complesso, le loro caratteristiche, servizi e prezzi.", "Consulte as parcelas e bungalows do complexo, as suas características, serviços e preços.");
            R("LocInicioDescDisponibilidad", "Consulta la ocupación semanal y el estado de los alojamientos mediante un calendario.", "View weekly occupancy and accommodation status through an interactive calendar.", "Consulta l'occupazione settimanale e lo stato degli alloggi tramite un calendario.", "Consulte a ocupação semanal e o estado dos alojamentos através de um calendário.");
            R("LocInicioDescGuias", "Organiza el personal del complejo y consulta su formación, idiomas y disponibilidad.", "Organize resort staff and check their training, languages, and availability.", "Organizza il personale del complesso e consulta la formazione, le lingue e la disponibilità.", "Organize o pessoal do complexo e consulte a sua formação, idiomas e disponibilidade.");
            R("LocInicioDescActividades", "Planifica las actividades de verano, sus horarios, responsables, plazas y precios.", "Plan summer activities, schedules, instructors, capacity, and pricing.", "Pianifica le attività estive, gli orari, i responsabili, i posti e i prezzi.", "Planeie as atividades de verão, os seus horários, responsáveis, vagas e preços.");

            // ==========================
            // TEMAS (GestorTemas)
            // ==========================
            R("LocTemaOriginal", "Original", "Original", "Originale", "Original");
            R("LocTemaOscuro", "Oscuro", "Dark", "Scuro", "Escuro");
            R("LocTemaAltoContraste", "Alto contraste", "High contrast", "Alto contrasto", "Alto contraste");
            R("LocTemaDeuteranopia", "Daltonismo (Deuteranopía / Protanopía)", "Color blindness (Deuteranopia / Protanopia)", "Daltonismo (Deuteranopia / Protanopia)", "Daltonismo (Deuteranopia / Protanopia)");
            R("LocTemaTritanopia", "Daltonismo (Tritanopía)", "Color blindness (Tritanopia)", "Daltonismo (Tritanopia)", "Daltonismo (Tritanopia)");

            R("LocTemaDescOriginal", "Paleta clásica de Valle Verde en tonos bosque y crema.", "Classic Valle Verde palette in forest green and cream tones.", "Tavolozza classica di Valle Verde nei toni bosco e crema.", "Paleta clássica de Valle Verde em tons de floresta e creme.");
            R("LocTemaDescOscuro", "Reduce el brillo de pantalla manteniendo la identidad natural de Valle Verde.", "Reduces screen glare while preserving Valle Verde's natural identity.", "Riduce la luminosità dello schermo mantenendo l'identità naturale di Valle Verde.", "Reduz o brilho do ecrã mantendo a identidade natural de Valle Verde.");
            R("LocTemaDescAltoContraste", "Fondo negro puro con texto blanco y resaltado amarillo (contraste máximo WCAG AAA).", "Pure black background with white text and yellow highlights (WCAG AAA maximum contrast).", "Sfondo nero puro con testo bianco ed evidenziazione gialla (contrasto massimo WCAG AAA).", "Fundo preto puro com texto branco e destaque amarelo (contraste máximo WCAG AAA).");
            R("LocTemaDescDeuteranopia", "Adaptado para ceguera rojo-verde: sustituye verdes y rojos por el eje Azul–Naranja/Magenta.", "Adapted for red-green blindness: replaces reds and greens with a Blue–Orange/Magenta axis.", "Adattato per cecità rosso-verde: sostituisce verdi e rossi con l'asse Blu–Arancione/Magenta.", "Adaptado para cegueira vermelho-verde: substitui verdes e vermelhos pelo eixo Azul–Laranja/Magenta.");
            R("LocTemaDescTritanopia", "Adaptado para ceguera azul-amarillo: utiliza el eje Turquesa–Carmesí sin ambigüedad cromática.", "Adapted for blue-yellow blindness: uses a Teal–Crimson axis without chromatic ambiguity.", "Adattato per cecità blu-giallo: utilizza l'asse Turchese–Cremisi senza ambiguità cromatica.", "Adaptado para cegueira azul-amarelo: utiliza o eixo Turquesa–Carmesim sem ambiguidade cromática.");

            // ==========================
            // CONFIGURACIÓN
            // ==========================
            R("LocCfgTitulo", "Configuración", "Settings", "Impostazioni", "Configuração");
            R("LocCfgSubtitulo", "Gestiona tu perfil y personaliza las preferencias de Valle Verde.", "Manage your profile and customize Valle Verde preferences.", "Gestisci il tuo profilo e personalizza le preferenze di Valle Verde.", "Gira o seu perfil e personalize as preferências de Valle Verde.");
            R("LocCfgMiPerfil", "Mi perfil", "My profile", "Il mio profilo", "O meu perfil");
            R("LocCfgNombreApellidos", "Nombre y apellidos", "Full name", "Nome e cognome", "Nome completo");
            R("LocCfgNombreUsuario", "Nombre de usuario", "Username", "Nome utente", "Nome de utilizador");
            R("LocCfgUltimoAcceso", "Último acceso", "Last sign-in", "Ultimo accesso", "Último acesso");
            R("LocCfgPendienteRegistrar", "Pendiente de registrar", "Pending registration", "Da registrare", "Pendente de registo");
            R("LocCfgEditarPerfil", "Editar perfil", "Edit profile", "Modifica profilo", "Editar perfil");
            R("LocCfgEditarPerfilTip", "Modificar los datos personales del gestor", "Modify the manager's personal details", "Modifica i dati personali del gestore", "Modificar os dados pessoais do gestor");
            R("LocCfgCambiarFoto", "Cambiar fotografía", "Change photo", "Cambia foto", "Alterar fotografia");
            R("LocCfgCambiarFotoTip", "Seleccionar una fotografía de perfil", "Select a profile photo", "Seleziona una foto profilo", "Selecionar uma fotografia de perfil");
            R("LocCfgQuitarFoto", "Quitar fotografía", "Remove photo", "Rimuovi foto", "Remover fotografia");
            R("LocCfgQuitarFotoTip", "Restaurar el icono predeterminado de perfil", "Restore the default profile icon", "Ripristina l'icona profilo predefinita", "Repor o ícone de perfil predefinido");
            R("LocCfgSelFotoTitulo", "Seleccionar fotografía de perfil", "Select profile photo", "Seleziona foto profilo", "Selecionar fotografia de perfil");
            R("LocCfgEstadoFotoActualizada", "Fotografía de perfil actualizada.", "Profile photo updated.", "Foto profilo aggiornata.", "Fotografia de perfil atualizada.");
            R("LocCfgEstadoFotoQuitada", "Se ha restaurado la imagen predeterminada de perfil.", "Default profile icon restored.", "Ripristinata l'immagine profilo predefinita.", "Reposta a imagem de perfil predefinida.");
            R("LocCfgEstadoPerfilActualizado", "Datos del perfil actualizados: {0}.", "Profile details updated: {0}.", "Dati del profilo aggiornati: {0}.", "Dados do perfil atualizados: {0}.");
            R("LocCfgEstadoPassActualizada", "Contraseña de acceso actualizada correctamente.", "Access password updated successfully.", "Password di accesso aggiornata correttamente.", "Palavra-passe de acesso atualizada com sucesso.");

            R("LocCfgApariencia", "Apariencia y accesibilidad", "Appearance & accessibility", "Aspetto e accessibilità", "Aparência e acessibilidade");
            R("LocCfgAparienciaSub", "Adapta la interfaz a tus necesidades y preferencias.", "Adapt the interface to your needs and preferences.", "Adatta l'interfaccia alle tue esigenze e preferenze.", "Adapte a interface às suas necessidades e preferências.");
            R("LocCfgTamanoTexto", "Tamaño del texto", "Text size", "Dimensione del testo", "Tamanho do texto");
            R("LocCfgTamanoPequeno", "Pequeño", "Small", "Piccolo", "Pequeno");
            R("LocCfgTamanoNormal", "Mediano", "Medium", "Medio", "Médio");
            R("LocCfgTamanoGrande", "Grande", "Large", "Grande", "Grande");
            R("LocCfgTamanoTip", "Selecciona el tamaño del texto. Se aplica inmediatamente en toda la aplicación.", "Select the text size. Applied immediately across the entire application.", "Seleziona la dimensione del testo. Viene applicata immediatamente in tutta l'applicazione.", "Selecione o tamanho do texto. É aplicado imediatamente em toda a aplicação.");
            R("LocCfgTipoLetra", "Tipo de letra", "Font family", "Tipo di carattere", "Tipo de letra");
            R("LocCfgFuenteTip", "Selecciona el tipo de letra. Se aplica inmediatamente en toda la aplicación.", "Select the font family. Applied immediately across the entire application.", "Seleziona il tipo di carattere. Viene applicato immediatamente in tutta l'applicazione.", "Selecione o tipo de letra. É aplicado imediatamente em toda a aplicação.");
            R("LocCfgTemaApp", "Tema de la aplicación", "Application theme", "Tema dell'applicazione", "Tema da aplicação");
            R("LocCfgTemaTip", "Selecciona el tema visual o modo de accesibilidad cromática", "Select the visual theme or color accessibility mode", "Seleziona il tema visivo o la modalità di accessibilità cromatica", "Selecione o tema visual ou modo de acessibilidade cromática");
            R("LocCfgVistaPrevia", "Vista previa", "Preview", "Anteprima", "Pré-visualização");
            R("LocCfgVistaPreviaDesc", "Gestiona las reservas y alojamientos del complejo.", "Manage resort bookings and accommodations.", "Gestisci le prenotazioni e gli alloggi del complesso.", "Gira as reservas e os alojamentos do complexo.");
            R("LocCfgVistaPreviaBtn", "Consultar reservas", "View bookings", "Consulta prenotazioni", "Consultar reservas");
            R("LocCfgNotaTema", "Los cambios de tema, tamaño y tipo de letra se aplican inmediatamente en toda la aplicación.", "Theme, text size, and font family changes apply immediately across the entire application.", "Le modifiche di tema, dimensione e tipo di carattere vengono applicate immediatamente in tutta l'applicazione.", "As alterações de tema, tamanho e tipo de letra são aplicadas imediatamente em toda a aplicação.");

            R("LocCfgSeguridad", "Seguridad", "Security", "Sicurezza", "Segurança");
            R("LocCfgSeguridadSub", "Gestiona las credenciales de acceso a tu cuenta.", "Manage your account sign-in credentials.", "Gestisci le credenziali di accesso al tuo account.", "Gira as credenciais de acesso à sua conta.");
            R("LocCfgPassAcceso", "Contraseña de acceso", "Access password", "Password di accesso", "Palavra-passe de acesso");
            R("LocCfgCambiarPass", "Cambiar contraseña", "Change password", "Cambia password", "Alterar palavra-passe");
            R("LocCfgCambiarPassTip", "Modificar la contraseña de acceso", "Modify the access password", "Modifica la password di accesso", "Modificar a palavra-passe de acesso");

            R("LocCfgIdiomaRegion", "Idioma y región", "Language & region", "Lingua e area geografica", "Idioma e região");
            R("LocCfgIdiomaSub", "Selecciona el idioma en el que deseas utilizar la aplicación.", "Select the language in which you want to use the application.", "Seleziona la lingua in cui desideri utilizzare l'applicazione.", "Selecione o idioma em que pretende utilizar a aplicação.");
            R("LocCfgIdiomaApp", "Idioma de la aplicación", "Application language", "Lingua dell'applicazione", "Idioma da aplicação");
            R("LocCfgIdiomaTip", "Selecciona el idioma de la interfaz (se aplica de inmediato)", "Select the interface language (applies immediately)", "Seleziona la lingua dell'interfaccia (applicata immediatamente)", "Selecione o idioma da interface (aplicado imediatamente)");
            R("LocCfgIdiomasDisponibles", "Idiomas disponibles: español, inglés, italiano y portugués. El cambio se aplica al instante.", "Available languages: Spanish, English, Italian, and Portuguese. Changes apply immediately.", "Lingue disponibili: spagnolo, inglese, italiano e portoghese. Il cambio è immediato.", "Idiomas disponíveis: espanhol, inglês, italiano e português. A alteração é imediata.");

            R("LocCfgAcerca", "Acerca de Valle Verde", "About Valle Verde", "Informazioni su Valle Verde", "Acerca de Valle Verde");
            R("LocCfgVersion", "Versión 1.0", "Version 1.0", "Versione 1.0", "Versão 1.0");
            R("LocCfgAsignatura", "Asignatura", "Course", "Corso", "Disciplina");
            R("LocCfgAsignaturaValor", "Interacción Persona-Ordenador I", "Human-Computer Interaction I", "Interazione Uomo-Macchina I", "Interação Pessoa-Computador I");
            R("LocCfgUniversidad", "Universidad", "University", "Università", "Universidade");
            R("LocCfgTecnologia", "Tecnología", "Technology", "Tecnologia", "Tecnologia");
            R("LocCfgCurso", "Curso académico", "Academic year", "Anno accademico", "Ano letivo");
            R("LocCfgAutores", "Autores", "Authors", "Autori", "Autores");
            R("LocCfgFechaRealizacion", "Fecha de realización", "Completion date", "Data di realizzazione", "Data de realização");
            R("LocCfgAcercaPie", "Aplicación de gestión del complejo rural desarrollada como parte de la práctica de Interacción Persona-Ordenador I.", "Rural resort management application developed as part of the Human-Computer Interaction I coursework.", "Applicazione di gestione del complesso rurale sviluppata per il corso di Interazione Uomo-Macchina I.", "Aplicação de gestão do complexo rural desenvolvida no âmbito da unidade curricular de Interação Pessoa-Computador I.");

            R("LocCfgEstadoInicial", "Personaliza la aplicación según tus preferencias.", "Customize the application according to your preferences.", "Personalizza l'applicazione in base alle tue preferenze.", "Personalize a aplicação de acordo com as suas preferências.");
            R("LocCfgRestaurar", "Restaurar valores", "Restore defaults", "Ripristina predefiniti", "Repor predefinições");
            R("LocCfgGuardar", "Guardar cambios", "Save changes", "Salva modifiche", "Guardar alterações");
            R("LocCfgEstadoTemaAplicado", "Tema aplicado: {0}.", "Theme applied: {0}.", "Tema applicato: {0}.", "Tema aplicado: {0}.");
            R("LocCfgEstadoIdiomaAplicado", "Idioma aplicado: {0}.", "Language applied: {0}.", "Lingua applicata: {0}.", "Idioma aplicado: {0}.");
            R("LocCfgEstadoTamanoAplicado", "Tamaño de texto aplicado: {0}.", "Text size applied: {0}.", "Dimensione del testo applicata: {0}.", "Tamanho do texto aplicado: {0}.");
            R("LocCfgEstadoFuenteAplicada", "Tipo de letra aplicado: {0}.", "Font family applied: {0}.", "Tipo di carattere applicato: {0}.", "Tipo de letra aplicado: {0}.");
            R("LocCfgRestaurarPregunta", "¿Deseas restaurar la apariencia y el idioma originales de Valle Verde?\n\nSe conservarán tu perfil, fotografía y contraseña actuales.", "Do you want to restore Valle Verde's default appearance and language?\n\nYour current profile, photo, and password will be kept.", "Vuoi ripristinare l'aspetto e la lingua originali di Valle Verde?\n\nProfilo, foto e password attuali verranno mantenuti.", "Deseja repor a aparência e o idioma originais de Valle Verde?\n\nO seu perfil, fotografia e palavra-passe atuais serão mantidos.");
            R("LocCfgEstadoRestaurado", "Preferencias restauradas (apariencia e idioma). Perfil, foto y contraseña conservados.", "Preferences restored (appearance and language). Profile, photo, and password kept.", "Preferenze ripristinate (aspetto e lingua). Profilo, foto e password mantenuti.", "Preferências repostas (aparência e idioma). Perfil, fotografia e palavra-passe mantidos.");
            R("LocCfgEstadoGuardado", "Preferencias confirmadas. Tema: {0} · Idioma: {1} · Texto: {2} · Fuente: {3}.", "Preferences confirmed. Theme: {0} · Language: {1} · Text: {2} · Font: {3}.", "Preferenze confermate. Tema: {0} · Lingua: {1} · Testo: {2} · Carattere: {3}.", "Preferências confirmadas. Tema: {0} · Idioma: {1} · Texto: {2} · Fonte: {3}.");
            R("LocCfgMsgGuardado", "Todos los cambios (tema «{0}», idioma «{1}», texto «{2}», fuente «{3}», perfil y seguridad) se han guardado correctamente y se mantendrán al reiniciar.", "All changes (theme \"{0}\", language \"{1}\", text \"{2}\", font \"{3}\", profile, and security) have been saved and will persist on restart.", "Tutte le modifiche (tema \"{0}\", lingua \"{1}\", testo \"{2}\", carattere \"{3}\", profilo e sicurezza) sono state salvate e verranno mantenute al riavvio.", "Todas as alterações (tema «{0}», idioma «{1}», texto «{2}», fonte «{3}», perfil e segurança) foram guardadas e serão mantidas ao reiniciar.");
            R("LocCfgErrGuardar", "No se pudieron guardar las preferencias en disco: {0}", "Could not save preferences to disk: {0}", "Impossibile salvare le preferenze su disco: {0}", "Não foi possível guardar as preferências em disco: {0}");
            R("LocCfgMsgProximamente", "Esta funcionalidad estará disponible próximamente.", "This feature will be available soon.", "Questa funzionalità sarà disponibile prossimamente.", "Esta funcionalidade estará disponível brevemente.");

            R("LocPerfilVentana", "Editar perfil", "Edit profile", "Modifica profilo", "Editar perfil");
            R("LocPerfilSubtitulo", "Actualiza el nombre mostrado y el identificador de usuario de la cuenta.", "Update the display name and account username.", "Aggiorna il nome visualizzato e il nome utente dell'account.", "Atualize o nome apresentado e o nome de utilizador da conta.");
            R("LocPerfilNombreObl", "Nombre completo *", "Full name *", "Nome completo *", "Nome completo *");
            R("LocPerfilUsuarioObl", "Nombre de usuario *", "Username *", "Nome utente *", "Nome de utilizador *");
            R("LocPerfilErrNombre", "Introduce un nombre completo válido.", "Enter a valid full name.", "Inserisci un nome completo valido.", "Introduza um nome completo válido.");
            R("LocPerfilErrUsuario", "Introduce un nombre de usuario.", "Enter a username.", "Inserisci un nome utente.", "Introduza um nome de utilizador.");
            R("LocPerfilErrUsuarioEspacios", "El nombre de usuario no puede contener espacios.", "Username cannot contain spaces.", "Il nome utente non può contenere spazi.", "O nome de utilizador não pode conter espaços.");
            R("LocPerfilMsgOk", "Los datos del perfil se han actualizado correctamente.", "Profile details were updated successfully.", "I dati del profilo sono stati aggiornati correttamente.", "Os dados do perfil foram atualizados com sucesso.");

            R("LocPassVentana", "Cambiar contraseña", "Change password", "Cambia password", "Alterar palavra-passe");
            R("LocPassSubtitulo", "Introduce tu contraseña actual y define una nueva clave de acceso.", "Enter your current password and choose a new access password.", "Inserisci la password attuale e scegli una nuova password di accesso.", "Introduza a sua palavra-passe atual e defina uma nova palavra-passe de acesso.");
            R("LocPassActualObl", "Contraseña actual *", "Current password *", "Password attuale *", "Palavra-passe atual *");
            R("LocPassNuevaObl", "Nueva contraseña *", "New password *", "Nuova password *", "Nova palavra-passe *");
            R("LocPassConfirmarObl", "Confirmar nueva contraseña *", "Confirm new password *", "Conferma nuova password *", "Confirmar nova palavra-passe *");
            R("LocPassMostrar", "Mostrar contraseñas", "Show passwords", "Mostra password", "Mostrar palavras-passe");
            R("LocPassRequisitos", "La nueva contraseña debe tener al menos 4 caracteres y ser diferente de la actual.", "The new password must be at least 4 characters long and different from the current one.", "La nuova password deve contenere almeno 4 caratteri ed essere diversa da quella attuale.", "A nova palavra-passe deve ter pelo menos 4 caracteres e ser diferente da atual.");
            R("LocPassErrActualVacia", "Introduce tu contraseña actual.", "Enter your current password.", "Inserisci la password attuale.", "Introduza a sua palavra-passe atual.");
            R("LocPassErrActualIncorrecta", "La contraseña actual no es correcta.", "The current password is incorrect.", "La password attuale non è corretta.", "A palavra-passe atual está incorreta.");
            R("LocPassErrNuevaVacia", "Introduce una nueva contraseña.", "Enter a new password.", "Inserisci una nuova password.", "Introduza uma nova palavra-passe.");
            R("LocPassErrLongitud", "La nueva contraseña debe tener al menos 4 caracteres.", "The new password must be at least 4 characters long.", "La nuova password deve avere almeno 4 caratteri.", "A nova palavra-passe deve ter pelo menos 4 caracteres.");
            R("LocPassErrIgual", "La nueva contraseña debe ser diferente de la actual.", "The new password must differ from the current one.", "La nuova password deve essere diversa da quella attuale.", "A nova palavra-passe deve ser diferente da atual.");
            R("LocPassErrNoCoincide", "La confirmación no coincide con la nueva contraseña.", "The confirmation does not match the new password.", "La conferma non corrisponde alla nuova password.", "A confirmação não coincide com a nova palavra-passe.");
            R("LocPassMsgOk", "La contraseña de acceso se ha actualizado correctamente. Úsala en tu próximo inicio de sesión.", "The access password has been updated. Use it on your next sign-in.", "La password di accesso è stata aggiornata. Usala al prossimo accesso.", "A palavra-passe de acesso foi atualizada. Utilize-a no próximo início de sessão.");

            // ==========================
            // RESERVAS
            // ==========================
            R("LocResTitulo", "Gestión de reservas", "Bookings management", "Gestione prenotazioni", "Gestão de reservas");
            R("LocResSubtitulo", "Consulta, creación, modificación y cancelación de reservas.", "View, create, edit, and cancel bookings.", "Consulta, crea, modifica e annulla le prenotazioni.", "Consulte, crie, modifique e cancele reservas.");
            R("LocResDesde", "Desde", "From", "Dal", "Desde");
            R("LocResHasta", "Hasta", "To", "Al", "Até");
            R("LocResAlojamiento", "Alojamiento", "Accommodation", "Alloggio", "Alojamento");
            R("LocResBuscarCliente", "Buscar cliente", "Search guest", "Cerca cliente", "Procurar cliente");
            R("LocResListado", "Listado de reservas", "Bookings list", "Elenco prenotazioni", "Lista de reservas");
            R("LocResNueva", "+ Nueva reserva", "+ New booking", "+ Nuova prenotazione", "+ Nova reserva");
            R("LocResNuevaTip", "Crear una nueva reserva", "Create a new booking", "Crea una nuova prenotazione", "Criar uma nova reserva");
            R("LocResEditar", "Editar reserva", "Edit booking", "Modifica prenotazione", "Editar reserva");
            R("LocResEditarTip", "Modificar la reserva seleccionada", "Edit the selected booking", "Modifica la prenotazione selezionata", "Modificar a reserva selecionada");
            R("LocResCancelar", "Cancelar reserva", "Cancel booking", "Annulla prenotazione", "Cancelar reserva");
            R("LocResCancelarTip", "Cancelar la reserva seleccionada", "Cancel the selected booking", "Annulla la prenotazione selezionata", "Cancelar a reserva selecionada");
            R("LocResColId", "ID", "ID", "ID", "ID");
            R("LocResColCliente", "Cliente", "Guest", "Cliente", "Cliente");
            R("LocResColAlojamiento", "Alojamiento", "Accommodation", "Alloggio", "Alojamento");
            R("LocResColEntrada", "Entrada", "Check-in", "Check-in", "Entrada");
            R("LocResColSalida", "Salida", "Check-out", "Check-out", "Saída");
            R("LocResColOcupantes", "Ocupantes", "Guests", "Ospiti", "Hóspedes");
            R("LocResColEstado", "Estado", "Status", "Stato", "Estado");
            R("LocResCountSingular", "1 reserva", "1 booking", "1 prenotazione", "1 reserva");
            R("LocResCountPlural", "{0} reservas", "{0} bookings", "{0} prenotazioni", "{0} reservas");
            R("LocResMsgYaCancelada", "Esta reserva ya está cancelada.", "This booking is already canceled.", "Questa prenotazione è già annullata.", "Esta reserva já está cancelada.");
            R("LocResMsgConfirmarCancel", "¿Deseas cancelar la reserva de {0}?", "Do you want to cancel the booking for {0}?", "Vuoi annullare la prenotazione di {0}?", "Deseja cancelar a reserva de {0}?");

            // ==========================
            // DISPONIBILIDAD
            // ==========================
            R("LocDispTitulo", "Disponibilidad de alojamientos", "Accommodation availability", "Disponibilità degli alloggi", "Disponibilidade de alojamentos");
            R("LocDispSubtitulo", "Consulta el calendario de disponibilidad y ocupación de parcelas y bungalows.", "Check the weekly availability and occupancy calendar for pitches and bungalows.", "Consulta il calendario di disponibilità e occupazione di piazzole e bungalow.", "Consulte o calendário de disponibilidade e ocupação de parcelas e bungalows.");
            R("LocDispFechaInicio", "Fecha de inicio", "Start date", "Data di inizio", "Data de início");
            R("LocDispTipoAloj", "Tipo de alojamiento", "Accommodation type", "Tipo di alloggio", "Tipo de alojamento");
            R("LocDispCatParcela", "Categoría de parcela", "Pitch category", "Categoria piazzola", "Categoria de parcela");
            R("LocDispParcelas", "Parcelas", "Pitches", "Piazzole", "Parcelas");
            R("LocDispBungalows", "Bungalows", "Bungalows", "Bungalow", "Bungalows");
            R("LocDispCatPequenas", "Pequeñas", "Small", "Piccole", "Pequenas");
            R("LocDispCatMedianas", "Medianas", "Medium", "Medie", "Médias");
            R("LocDispCatDeluxe", "Deluxe", "Deluxe", "Deluxe", "Deluxe");
            R("LocDispCatAutocaravana", "Autocaravana", "Motorhome", "Camper", "Autocaravana");
            R("LocDispCalendarioTitulo", "Calendario de disponibilidad", "Availability calendar", "Calendario di disponibilità", "Calendário de disponibilidade");
            R("LocDispAnterior", "❮ Anterior", "❮ Previous", "❮ Precedente", "❮ Anterior");
            R("LocDispAnteriorTip", "Retroceder siete días", "Go back seven days", "Torna indietro di sette giorni", "Recuar sete dias");
            R("LocDispHoy", "Hoy", "Today", "Oggi", "Hoje");
            R("LocDispHoyTip", "Volver a la fecha actual", "Return to today's date", "Torna alla data odierna", "Voltar à data atual");
            R("LocDispSiguiente", "Siguiente ❯", "Next ❯", "Successivo ❯", "Seguinte ❯");
            R("LocDispSiguienteTip", "Avanzar siete días", "Advance seven days", "Avanza di sette giorni", "Avançar sete dias");
            R("LocDispChipLibre", "● Libre", "● Available", "● Libero", "● Livre");
            R("LocDispChipReservado", "● Reservado", "● Reserved", "● Prenotato", "● Reservado");
            R("LocDispChipOcupado", "● Ocupado", "● Occupied", "● Occupato", "● Ocupado");
            R("LocDispChipLimpieza", "● Limpieza", "● Cleaning", "● Pulizia", "● Limpeza");
            R("LocDispChipReparacion", "● Reparación", "● Maintenance", "● Riparazione", "● Reparação");
            R("LocDispEstadoLibre", "Libre", "Available", "Libero", "Livre");
            R("LocDispEstadoReservado", "Reservado", "Reserved", "Prenotato", "Reservado");
            R("LocDispEstadoOcupado", "Ocupado", "Occupied", "Occupato", "Ocupado");
            R("LocDispEstadoLimpieza", "Limpieza", "Cleaning", "Pulizia", "Limpeza");
            R("LocDispEstadoReparacion", "Reparación", "Maintenance", "Riparazione", "Reparação");
            R("LocDispColAlojamiento", "Alojamiento", "Accommodation", "Alloggio", "Alojamento");
            R("LocDispSinResultados", "No hay alojamientos para este filtro.", "No accommodations match this filter.", "Nessun alloggio per questo filtro.", "Não existem alojamentos para este filtro.");
            R("LocDispInfoTitulo", "Información de disponibilidad", "Availability details", "Informazioni sulla disponibilità", "Informação de disponibilidade");
            R("LocDispInfoPrompt", "Selecciona una casilla para consultar su estado.", "Select a slot to inspect its status.", "Seleziona una casella per verificarne lo stato.", "Selecione uma célula para consultar o seu estado.");
            R("LocDispDetalleFormato", "Alojamiento {0} · {1} · Estado: {2}", "Accommodation {0} · {1} · Status: {2}", "Alloggio {0} · {1} · Stato: {2}", "Alojamento {0} · {1} · Estado: {2}");
            R("LocDispCasillaLibreTip", "{0} - {1} - {2} (Pulsa para reservar desde esta fecha)", "{0} - {1} - {2} (Click to book from this date)", "{0} - {1} - {2} (Clicca per prenotare da questa data)", "{0} - {1} - {2} (Clique para reservar a partir desta data)");

            // ==========================
            // ALOJAMIENTOS
            // ==========================
            R("LocAlojTitulo", "Gestión de alojamientos", "Accommodation management", "Gestione alloggi", "Gestão de alojamentos");
            R("LocAlojSubtitulo", "Consulta y administración de las parcelas y bungalows del complejo rural.", "Browse and manage the resort's pitches and bungalows.", "Consulta e amministra le piazzole e i bungalow del complesso rurale.", "Consulte e administre as parcelas e bungalows do complexo rural.");
            R("LocAlojTipoParcela", "Tipo de parcela", "Pitch type", "Tipo di piazzola", "Tipo de parcela");
            R("LocAlojListadoParcelas", "Listado de parcelas", "Pitches list", "Elenco piazzole", "Lista de parcelas");
            R("LocAlojNuevaParcela", "+ Nueva parcela", "+ New pitch", "+ Nuova piazzola", "+ Nova parcela");
            R("LocAlojNuevaParcelaTip", "Añadir una nueva parcela", "Add a new pitch", "Aggiungi una nuova piazzola", "Adicionar uma nova parcela");
            R("LocAlojEditarParcela", "Editar parcela", "Edit pitch", "Modifica piazzola", "Editar parcela");
            R("LocAlojEditarParcelaTip", "Modificar la parcela seleccionada", "Edit the selected pitch", "Modifica la piazzola selezionata", "Modificar a parcela selecionada");
            R("LocAlojEliminarParcela", "Eliminar parcela", "Delete pitch", "Elimina piazzola", "Eliminar parcela");
            R("LocAlojEliminarParcelaTip", "Eliminar la parcela seleccionada", "Delete the selected pitch", "Elimina la piazzola selezionata", "Eliminar a parcela selecionada");
            R("LocAlojSinParcelaSel", "Selecciona una parcela del listado para consultar sus detalles.", "Select a pitch from the list to view its details.", "Seleziona una piazzola dall'elenco per consultarne i dettagli.", "Selecione uma parcela da lista para consultar os seus detalhes.");
            R("LocAlojTarifasNoche", "Tarifas por noche", "Nightly rates", "Tariffe a notte", "Tarifas por noite");
            R("LocAlojTempBaja", "Temporada baja", "Low season", "Bassa stagione", "Época baixa");
            R("LocAlojTempMedia", "Temporada media", "Mid season", "Media stagione", "Época média");
            R("LocAlojTempAlta", "Temporada alta", "High season", "Alta stagione", "Época alta");
            R("LocAlojUbicacionDist", "Ubicación y distancias", "Location & distances", "Posizione e distanze", "Localização e distâncias");
            R("LocAlojAseos", "Aseos", "Restrooms", "Servizi igienici", "Instalações sanitárias");
            R("LocAlojPiscina", "Piscina", "Pool", "Piscina", "Piscina");
            R("LocAlojBar", "Bar", "Bar", "Bar", "Bar");
            R("LocAlojEntrada", "Entrada", "Entrance", "Ingresso", "Entrada");
            R("LocAlojCaracteristicas", "Características", "Features", "Caratteristiche", "Características");
            R("LocAlojTomaAgua", "Toma de agua", "Water hookup", "Allaccio idrico", "Tomada de água");
            R("LocAlojLuz", "Conexión eléctrica", "Power hookup", "Allaccio elettrico", "Ligação elétrica");
            R("LocAlojDesague", "Desagüe", "Drainage", "Scarico", "Esgoto");
            R("LocAlojSetos", "Delimitada por setos", "Hedge-bordered", "Delimitata da siepi", "Delimitada por sebes");
            R("LocAlojSombra", "Zona de sombra", "Shaded area", "Zona d'ombra", "Zona de sombra");

            R("LocAlojListadoBungalows", "Listado de bungalows", "Bungalows list", "Elenco bungalow", "Lista de bungalows");
            R("LocAlojNuevoBungalow", "+ Nuevo bungalow", "+ New bungalow", "+ Nuovo bungalow", "+ Novo bungalow");
            R("LocAlojNuevoBungalowTip", "Añadir un nuevo bungalow", "Add a new bungalow", "Aggiungi un nuovo bungalow", "Adicionar um novo bungalow");
            R("LocAlojEditarBungalow", "Editar bungalow", "Edit bungalow", "Modifica bungalow", "Editar bungalow");
            R("LocAlojEditarBungalowTip", "Modificar el bungalow seleccionado", "Edit the selected bungalow", "Modifica il bungalow selezionato", "Modificar o bungalow selecionado");
            R("LocAlojEliminarBungalow", "Eliminar bungalow", "Delete bungalow", "Elimina bungalow", "Eliminar bungalow");
            R("LocAlojEliminarBungalowTip", "Eliminar el bungalow seleccionado", "Delete the selected bungalow", "Elimina il bungalow selezionato", "Eliminar o bungalow selecionado");
            R("LocAlojSinBungalowSel", "Selecciona un bungalow del listado para consultar sus detalles.", "Select a bungalow from the list to view its details.", "Seleziona un bungalow dall'elenco per consultarne i dettagli.", "Selecione um bungalow da lista para consultar os seus detalhes.");
            R("LocAlojGaleria", "Galería de fotografías", "Photo gallery", "Galleria fotografica", "Galeria de fotografias");
            R("LocAlojSinFotos", "No hay fotografías disponibles", "No photos available", "Nessuna fotografia disponibile", "Não há fotografias disponíveis");
            R("LocAlojFotoAnterior", "Fotografía anterior", "Previous photo", "Foto precedente", "Fotografia anterior");
            R("LocAlojFotoSiguiente", "Fotografía siguiente", "Next photo", "Foto successiva", "Fotografia seguinte");
            R("LocAlojAmpliarFoto", "Ampliar fotografía", "Enlarge photo", "Ingrandisci foto", "Ampliar fotografia");
            R("LocAlojPulsaAmpliar", "Pulsa sobre la fotografía para ampliarla", "Click on the photo to enlarge it", "Clicca sulla foto per ingrandirla", "Clique na fotografia para a ampliar");
            R("LocAlojCerrarFoto", "Cerrar fotografía", "Close photo", "Chiudi foto", "Fechar fotografia");
            R("LocAlojFotoExterior", "Exterior", "Exterior", "Esterno", "Exterior");
            R("LocAlojFotoDormitorio", "Dormitorio", "Bedroom", "Camera da letto", "Quarto");
            R("LocAlojFotoBano", "Baño", "Bathroom", "Bagno", "Casa de banho");
            R("LocAlojFotoNumero", "Fotografía {0}", "Photo {0}", "Fotografia {0}", "Fotografia {0}");
            R("LocAlojContadorFotos", "{0} de {1}", "{0} of {1}", "{0} di {1}", "{0} de {1}");
            R("LocAlojVerFoto", "Ver {0}", "View {0}", "Visualizza {0}", "Ver {0}");
            R("LocAlojCapacidadMax", "Capacidad máxima", "Max capacity", "Capacità massima", "Capacidade máxima");
            R("LocAlojSuperficie", "Superficie", "Area", "Superficie", "Superfície");
            R("LocAlojPrecioNoche", "Precio por noche", "Price per night", "Prezzo a notte", "Preço por noite");
            R("LocAlojEstanciaMin", "Estancia mínima", "Minimum stay", "Soggiorno minimo", "Estadia mínima");
            R("LocAlojEquipamiento", "Equipamiento incluido", "Included equipment", "Dotazione inclusa", "Equipamento incluído");
            R("LocAlojRopaCama", "Ropa de cama", "Bed linen", "Biancheria da letto", "Roupa de cama");
            R("LocAlojToallas", "Toallas", "Towels", "Asciugamani", "Toalhas");
            R("LocAlojMenaje", "Menaje", "Kitchenware", "Stoviglie", "Utensílios de cozinha");
            R("LocAlojMicroondas", "Microondas", "Microwave", "Microonde", "Micro-ondas");
            R("LocAlojAireAcond", "Aire acondicionado", "Air conditioning", "Aria condizionata", "Ar condicionado");
            R("LocAlojWifi", "Wi-Fi", "Wi-Fi", "Wi-Fi", "Wi-Fi");
            R("LocAlojTerraza", "Terraza", "Terrace", "Terrazza", "Terraço");
            R("LocAlojZona", "Zona", "Zone", "Zona", "Zona");
            R("LocAlojCountParcelasSingular", "1 parcela", "1 pitch", "1 piazzola", "1 parcela");
            R("LocAlojCountParcelasPlural", "{0} parcelas", "{0} pitches", "{0} piazzole", "{0} parcelas");
            R("LocAlojCountBungalowsSingular", "1 bungalow", "1 bungalow", "1 bungalow", "1 bungalow");
            R("LocAlojCountBungalowsPlural", "{0} bungalows", "{0} bungalows", "{0} bungalow", "{0} bungalows");

            // ==========================
            // GUÍAS Y MONITORES
            // ==========================
            R("LocGuiasTitulo", "Guías y monitores", "Guides & instructors", "Guide e istruttori", "Guias e monitores");
            R("LocGuiasSubtitulo", "Consulta y gestiona el personal temporal del complejo rural.", "Browse and manage the rural resort's seasonal staff.", "Consulta e gestisci il personale stagionale del complesso rurale.", "Consulte e gira o pessoal temporário do complexo rural.");
            R("LocGuiasFuncion", "Función", "Role", "Ruolo", "Função");
            R("LocGuiasGuia", "Guía", "Guide", "Guida", "Guia");
            R("LocGuiasMonitor", "Monitor", "Instructor", "Istruttore", "Monitor");
            R("LocGuiasIdioma", "Idioma", "Language", "Lingua", "Idioma");
            R("LocGuiasIdiomaEs", "Español", "Spanish", "Spagnolo", "Espanhol");
            R("LocGuiasIdiomaEn", "Inglés", "English", "Inglese", "Inglês");
            R("LocGuiasIdiomaFr", "Francés", "French", "Francese", "Francês");
            R("LocGuiasIdiomaDe", "Alemán", "German", "Tedesco", "Alemão");
            R("LocGuiasIdiomaIt", "Italiano", "Italian", "Italiano", "Italiano");
            R("LocGuiasIdiomaPt", "Portugués", "Portuguese", "Portoghese", "Português");
            R("LocGuiasDisponibilidad", "Disponibilidad", "Availability", "Disponibilità", "Disponibilidade");
            R("LocGuiasDisponible", "Disponible", "Available", "Disponibile", "Disponível");
            R("LocGuiasDispParcial", "Disponibilidad parcial", "Partially available", "Disponibilità parziale", "Disponibilidade parcial");
            R("LocGuiasNoDisponible", "No disponible", "Unavailable", "Non disponibile", "Indisponível");
            R("LocGuiasListado", "Listado de empleados", "Staff list", "Elenco dipendenti", "Lista de funcionários");
            R("LocGuiasNuevo", "+ Nuevo empleado", "+ New staff member", "+ Nuovo dipendente", "+ Novo funcionário");
            R("LocGuiasEditar", "Editar empleado", "Edit staff member", "Modifica dipendente", "Editar funcionário");
            R("LocGuiasEliminar", "Eliminar empleado", "Delete staff member", "Elimina dipendente", "Eliminar funcionário");
            R("LocGuiasSinSeleccion", "Selecciona un empleado para consultar sus datos.", "Select a staff member to view their details.", "Seleziona un dipendente per consultarne i dati.", "Selecione um funcionário para consultar os seus dados.");
            R("LocGuiasDatosContacto", "Datos de contacto", "Contact details", "Dati di contatto", "Dados de contacto");
            R("LocGuiasTelefono", "Teléfono", "Phone", "Telefono", "Telefone");
            R("LocGuiasCorreo", "Correo electrónico", "Email address", "Indirizzo e-mail", "Correio eletrónico");
            R("LocGuiasIdiomasFormacion", "Idiomas y formación", "Languages & training", "Lingue e formazione", "Idiomas e formação");
            R("LocGuiasIdiomas", "Idiomas", "Languages", "Lingue", "Idiomas");
            R("LocGuiasFormacion", "Formación", "Training", "Formazione", "Formação");
            R("LocGuiasEstado", "Estado", "Status", "Stato", "Estado");
            R("LocGuiasRestricciones", "Restricciones", "Restrictions", "Restrizioni", "Restrições");
            R("LocGuiasCountSingular", "1 empleado", "1 staff member", "1 dipendente", "1 funcionário");
            R("LocGuiasCountPlural", "{0} empleados", "{0} staff members", "{0} dipendenti", "{0} funcionários");

            // ==========================
            // ACTIVIDADES
            // ==========================
            R("LocActTitulo", "Gestión de actividades", "Activities management", "Gestione attività", "Gestão de atividades");
            R("LocActSubtitulo", "Consulta y gestiona las actividades de verano del complejo rural.", "Browse and manage the resort's summer activities.", "Consulta e gestisci le attività estive del complesso rurale.", "Consulte e gira as atividades de verão do complexo rural.");
            R("LocActAreaCamping", "Área del camping", "Camping area", "Area del campeggio", "Área do parque");
            R("LocActDestinatarios", "Destinatarios", "Target group", "Destinatari", "Destinatários");
            R("LocActMonitor", "Monitor", "Instructor", "Istruttore", "Monitor");
            R("LocActDiaSemana", "Día de la semana", "Day of week", "Giorno della settimana", "Dia da semana");
            R("LocActListado", "Listado de actividades", "Activities list", "Elenco attività", "Lista de atividades");
            R("LocActNueva", "+ Nueva actividad", "+ New activity", "+ Nuova attività", "+ Nova atividade");
            R("LocActEditar", "Editar actividad", "Edit activity", "Modifica attività", "Editar atividade");
            R("LocActEliminar", "Eliminar actividad", "Delete activity", "Elimina attività", "Eliminar atividade");
            R("LocActSinSeleccion", "Selecciona una actividad para consultar sus datos.", "Select an activity to view its details.", "Seleziona un'attività per consultarne i dettagli.", "Selecione uma atividade para consultar os seus dados.");
            R("LocActDescripcion", "Descripción", "Description", "Descrizione", "Descrição");
            R("LocActHorarioResp", "Horario y responsables", "Schedule & instructors", "Orario e responsabili", "Horário e responsáveis");
            R("LocActDiasRealizacion", "Días de realización", "Activity days", "Giorni di svolgimento", "Dias de realização");
            R("LocActHorario", "Horario", "Schedule", "Orario", "Horário");
            R("LocActMonitoresResp", "Monitores responsables", "Assigned instructors", "Istruttori responsabili", "Monitores responsáveis");
            R("LocActParticipantes", "Participantes", "Participants", "Partecipanti", "Participantes");
            R("LocActCupoMin", "Cupo mínimo", "Minimum capacity", "Numero minimo", "Lotação mínima");
            R("LocActCupoMax", "Cupo máximo", "Maximum capacity", "Numero massimo", "Lotação máxima");
            R("LocActTarifas", "Tarifas", "Rates", "Tariffe", "Tarifas");
            R("LocActPrecioHora", "Precio por hora", "Price per hour", "Prezzo orario", "Preço por hora");
            R("LocActPrecioMes", "Precio por mes", "Monthly price", "Prezzo mensile", "Preço por mês");
            R("LocActMateriales", "Materiales y equipamiento", "Materials & equipment", "Materiali e attrezzatura", "Materiais e equipamento");
            R("LocActCountSingular", "1 actividad", "1 activity", "1 attività", "1 atividade");
            R("LocActCountPlural", "{0} actividades", "{0} activities", "{0} attività", "{0} atividades");

            // ==========================
            // FORMULARIOS MODALES
            // ==========================
            R("LocFormActVentana", "Valle Verde - Formulario de actividad", "Valle Verde - Activity form", "Valle Verde - Modulo attività", "Valle Verde - Formulário de atividade");
            R("LocFormActSub", "Valle Verde - Gestión de actividades", "Valle Verde - Activities management", "Valle Verde - Gestione attività", "Valle Verde - Gestão de atividades");
            R("LocFormActCabecera", "NUEVA ACTIVIDAD", "NEW ACTIVITY", "NUOVA ATTIVITÀ", "NOVA ATIVIDADE");
            R("LocFormActInfoGen", "Información general", "General information", "Informazioni generali", "Informação geral");
            R("LocFormActNombreObl", "Nombre de la actividad *", "Activity name *", "Nome dell'attività *", "Nome da atividade *");
            R("LocFormActAreaObl", "Área del camping *", "Camping area *", "Area del campeggio *", "Área do parque *");
            R("LocFormActDescObl", "Descripción *", "Description *", "Descrizione *", "Descrição *");
            R("LocFormActDiasObl", "Días de realización *", "Activity days *", "Giorni di svolgimento *", "Dias de realização *");
            R("LocFormActHoraIniObl", "Hora de inicio *", "Start time *", "Ora di inizio *", "Hora de início *");
            R("LocFormActHoraFinObl", "Hora de finalización *", "End time *", "Ora di fine *", "Hora de fim *");
            R("LocFormActFormatoHora", "Formato HH:mm", "HH:mm format", "Formato HH:mm", "Formato HH:mm");
            R("LocFormActTipIni", "Introduce la hora en formato HH:mm. Ejemplo: 09:30", "Enter time in HH:mm format. Example: 09:30", "Inserisci l'ora in formato HH:mm. Esempio: 09:30", "Introduza a hora no formato HH:mm. Exemplo: 09:30");
            R("LocFormActTipFin", "Introduce la hora en formato HH:mm. Ejemplo: 11:30", "Enter time in HH:mm format. Example: 11:30", "Inserisci l'ora in formato HH:mm. Esempio: 11:30", "Introduza a hora no formato HH:mm. Exemplo: 11:30");
            R("LocFormActMonitoresObl", "Monitores responsables *", "Assigned instructors *", "Istruttori responsabili *", "Monitores responsáveis *");
            R("LocFormActSelMonitores", "Selecciona uno o varios monitores.", "Select one or more instructors.", "Seleziona uno o più istruttori.", "Selecione um ou mais monitores.");
            R("LocFormActPartPrecios", "Participantes y precios", "Participants & pricing", "Partecipanti e prezzi", "Participantes e preços");
            R("LocFormActDestObl", "Destinatarios *", "Target group *", "Destinatari *", "Destinatários *");
            R("LocFormActCupoMinObl", "Cupo mínimo *", "Minimum capacity *", "Numero minimo *", "Lotação mínima *");
            R("LocFormActCupoMaxObl", "Cupo máximo *", "Maximum capacity *", "Numero massimo *", "Lotação máxima *");
            R("LocFormActPrecioHoraEur", "Precio por hora (€)", "Hourly rate (€)", "Prezzo orario (€)", "Preço por hora (€)");
            R("LocFormActPrecioMesEur", "Precio por mes (€)", "Monthly rate (€)", "Prezzo mensile (€)", "Preço por mês (€)");
            R("LocFormActPrecioHoraObl", "Precio por hora (€) *", "Hourly rate (€) *", "Prezzo orario (€) *", "Preço por hora (€) *");
            R("LocFormActPrecioMesObl", "Precio por mes (€) *", "Monthly rate (€) *", "Prezzo mensile (€) *", "Preço por mês (€) *");
            R("LocFormActAvisoPrecio", "Debes introducir al menos uno de los dos precios.", "You must enter at least one of the two rates.", "Devi inserire almeno una delle due tariffe.", "Deve introduzir pelo menos um dos dois preços.");
            R("LocFormActMatNec", "Materiales necesarios", "Required materials", "Materiali necessari", "Materiais necessários");
            R("LocFormActGuardar", "Guardar actividad", "Save activity", "Salva attività", "Guardar atividade");
            R("LocFormActNinos", "Niños", "Children", "Bambini", "Crianças");
            R("LocFormActAdultos", "Adultos", "Adults", "Adulti", "Adultos");
            R("LocFormActAmbos", "Ambos", "Both", "Entrambi", "Ambos");
            R("LocDiaLun", "Lunes", "Monday", "Lunedì", "Segunda");
            R("LocDiaMar", "Martes", "Tuesday", "Martedì", "Terça");
            R("LocDiaMie", "Miércoles", "Wednesday", "Mercoledì", "Quarta");
            R("LocDiaJue", "Jueves", "Thursday", "Giovedì", "Quinta");
            R("LocDiaVie", "Viernes", "Friday", "Venerdì", "Sexta");
            R("LocDiaSab", "Sábado", "Saturday", "Sabato", "Sábado");
            R("LocDiaDom", "Domingo", "Sunday", "Domenica", "Domingo");

            R("LocFormBungVentana", "Valle Verde - Bungalow", "Valle Verde - Bungalow", "Valle Verde - Bungalow", "Valle Verde - Bungalow");
            R("LocFormBungCabecera", "Nuevo bungalow", "New bungalow", "Nuovo bungalow", "Novo bungalow");
            R("LocFormBungNombreObl", "Nombre *", "Name *", "Nome *", "Nome *");
            R("LocFormBungPrecioObl", "Precio por noche (€) *", "Price per night (€) *", "Prezzo a notte (€) *", "Preço por noite (€) *");
            R("LocFormBungEstanciaMin", "Estancia mínima (noches)", "Minimum stay (nights)", "Soggiorno minimo (notti)", "Estadia mínima (noites)");
            R("LocFormBungEstanciaTip", "Deja vacía la estancia mínima si no existe esta condición.", "Leave minimum stay blank if there is no restriction.", "Lascia vuoto il soggiorno minimo se non previsto.", "Deixe a estadia mínima em branco se não existir esta condição.");
            R("LocFormBungEstanciaHint", "Dejar vacío si no existe estancia mínima", "Leave blank if no minimum stay applies", "Lascia vuoto se non esiste soggiorno minimo", "Deixar em branco se não existir estadia mínima");
            R("LocFormBungFotos", "Fotografías", "Photos", "Fotografie", "Fotografias");
            R("LocFormBungFotosHint", "Puedes añadir varias imágenes y seleccionar una para previsualizarla.", "You can add multiple images and select one to preview.", "Puoi aggiungere più immagini e selezionarne una per l'anteprima.", "Pode adicionar várias imagens e selecionar uma para pré-visualizar.");
            R("LocFormBungAddFotos", "+ Añadir fotografías", "+ Add photos", "+ Aggiungi fotografie", "+ Adicionar fotografias");
            R("LocFormBungDelFoto", "Quitar fotografía", "Remove photo", "Rimuovi fotografia", "Remover fotografia");
            R("LocFormBungSinFotoSel", "Sin fotografía seleccionada", "No photo selected", "Nessuna foto selezionata", "Nenhuma fotografia selecionada");
            R("LocFormBungGuardar", "Guardar bungalow", "Save bungalow", "Salva bungalow", "Guardar bungalow");

            R("LocFormEmpVentana", "Valle Verde - Formulario de empleado", "Valle Verde - Staff form", "Valle Verde - Modulo dipendente", "Valle Verde - Formulário de funcionário");
            R("LocFormEmpSub", "Valle Verde - Gestión de empleados temporales", "Valle Verde - Seasonal staff management", "Valle Verde - Gestione personale stagionale", "Valle Verde - Gestão de pessoal temporário");
            R("LocFormEmpCabecera", "NUEVO EMPLEADO", "NEW STAFF MEMBER", "NUOVO DIPENDENTE", "NOVO FUNCIONÁRIO");
            R("LocFormEmpDatosPers", "DATOS PERSONALES", "PERSONAL DETAILS", "DATI PERSONALI", "DADOS PESSOAIS");
            R("LocFormEmpNombreObl", "Nombre *", "First name *", "Nome *", "Nome *");
            R("LocFormEmpApellidosObl", "Apellidos *", "Last name *", "Cognome *", "Apelidos *");
            R("LocFormEmpFuncionObl", "Función *", "Role *", "Ruolo *", "Função *");
            R("LocFormEmpFotoOpc", "Fotografía (opcional)", "Photo (optional)", "Fotografia (opzionale)", "Fotografia (opcional)");
            R("LocFormEmpSelFoto", "Seleccionar foto", "Select photo", "Seleziona foto", "Selecionar foto");
            R("LocFormEmpQuitarFoto", "Quitar foto", "Remove photo", "Rimuovi foto", "Remover foto");
            R("LocFormEmpTelefonoObl", "Teléfono *", "Phone *", "Telefono *", "Telefone *");
            R("LocFormEmpCorreoObl", "Correo electrónico *", "Email address *", "Indirizzo e-mail *", "Correio eletrónico *");
            R("LocFormEmpIdiomasObl", "Idiomas *", "Languages *", "Lingue *", "Idiomas *");
            R("LocFormEmpSelIdiomas", "Selecciona los idiomas que domina el empleado.", "Select the languages spoken by the staff member.", "Seleziona le lingue parlate dal dipendente.", "Selecione os idiomas dominados pelo funcionário.");
            R("LocFormEmpOtrosIdiomas", "Otros idiomas (opcional)", "Other languages (optional)", "Altre lingue (opzionale)", "Outros idiomas (opcional)");
            R("LocFormEmpFormacionObl", "Formación *", "Training *", "Formazione *", "Formação *");
            R("LocFormEmpDispTitulo", "DISPONIBILIDAD", "AVAILABILITY", "DISPONIBILITÀ", "DISPONIBILIDADE");
            R("LocFormEmpEstadoDispObl", "Estado de disponibilidad *", "Availability status *", "Stato di disponibilità *", "Estado de disponibilidade *");
            R("LocFormEmpRestriccionesOpc", "Restricciones de disponibilidad (opcional)", "Availability restrictions (optional)", "Restrizioni di disponibilità (opzionale)", "Restrições de disponibilidade (opcional)");
            R("LocFormEmpRestriccionesEj", "Ejemplo: solo disponible por las mañanas o no disponible los domingos.", "Example: available mornings only or unavailable on Sundays.", "Esempio: disponibile solo al mattino o non disponibile la domenica.", "Exemplo: apenas disponível de manhã ou indisponível aos domingos.");
            R("LocFormEmpGuardar", "Guardar empleado", "Save staff member", "Salva dipendente", "Guardar funcionário");

            R("LocFormParcVentana", "Valle Verde - Parcela", "Valle Verde - Pitch", "Valle Verde - Piazzola", "Valle Verde - Parcela");
            R("LocFormParcCabecera", "Nueva parcela", "New pitch", "Nuova piazzola", "Nova parcela");
            R("LocFormParcCodigoObl", "Código *", "Code *", "Codice *", "Código *");
            R("LocFormParcCodigoTip", "Código identificativo único de la parcela", "Unique identification code of the pitch", "Codice identificativo univoco della piazzola", "Código identificativo único da parcela");
            R("LocFormParcTipoObl", "Tipo de parcela *", "Pitch type *", "Tipo di piazzola *", "Tipo de parcela *");
            R("LocFormParcTipoTip", "Selecciona el tipo de parcela", "Select the pitch type", "Seleziona il tipo di piazzola", "Selecione o tipo de parcela");
            R("LocFormParcSupObl", "Superficie (m²) *", "Area (m²) *", "Superficie (m²) *", "Superfície (m²) *");
            R("LocFormParcZonaObl", "Zona *", "Zone *", "Zona *", "Zona *");
            R("LocFormParcZonaTip", "Selecciona la zona de la parcela", "Select the pitch zone", "Seleziona la zona della piazzola", "Selecione a zona da parcela");
            R("LocFormParcZonaA", "Zona A", "Zone A", "Zona A", "Zona A");
            R("LocFormParcZonaB", "Zona B", "Zone B", "Zona B", "Zona B");
            R("LocFormParcZonaC", "Zona C", "Zone C", "Zona C", "Zona C");
            R("LocFormParcZonaD", "Zona D", "Zone D", "Zona D", "Zona D");
            R("LocFormParcTempBajaObl", "Temporada baja (€) *", "Low season (€) *", "Bassa stagione (€) *", "Época baixa (€) *");
            R("LocFormParcTempMediaObl", "Temporada media (€) *", "Mid season (€) *", "Media stagione (€) *", "Época média (€) *");
            R("LocFormParcTempAltaObl", "Temporada alta (€) *", "High season (€) *", "Alta stagione (€) *", "Época alta (€) *");
            R("LocFormParcDistAseos", "Distancia a los aseos", "Distance to restrooms", "Distanza dai servizi", "Distância às instalações");
            R("LocFormParcDistPiscina", "Distancia a la piscina", "Distance to pool", "Distanza dalla piscina", "Distância à piscina");
            R("LocFormParcDistBar", "Distancia al bar", "Distance to bar", "Distanza dal bar", "Distância ao bar");
            R("LocFormParcDistEntrada", "Distancia a la entrada", "Distance to entrance", "Distanza dall'ingresso", "Distância à entrada");
            R("LocFormParcDistEjemplo", "Ejemplo: 80 m (1 min a pie)", "Example: 80 m (1 min walk)", "Esempio: 80 m (1 min a piedi)", "Exemplo: 80 m (1 min a pé)");
            R("LocFormParcGuardar", "Guardar parcela", "Save pitch", "Salva piazzola", "Guardar parcela");
            R("LocFormCapMaxObl", "Capacidad máxima *", "Max capacity *", "Capacità massima *", "Capacidade máxima *");

            R("LocFormResVentana", "Valle Verde - Formulario de reserva", "Valle Verde - Booking form", "Valle Verde - Modulo prenotazione", "Valle Verde - Formulário de reserva");
            R("LocFormResSub", "Valle Verde - Datos de la estancia", "Valle Verde - Stay details", "Valle Verde - Dati del soggiorno", "Valle Verde - Dados da estadia");
            R("LocFormResCabecera", "NUEVA RESERVA", "NEW BOOKING", "NUOVA PRENOTAZIONE", "NOVA RESERVA");
            R("LocFormResDatosCli", "DATOS DEL CLIENTE", "GUEST DETAILS", "DATI DEL CLIENTE", "DADOS DO CLIENTE");
            R("LocFormResNombreObl", "Nombre completo *", "Full name *", "Nome completo *", "Nome completo *");
            R("LocFormResEmailOpc", "Email (opcional)", "Email (optional)", "Email (opzionale)", "Email (opcional)");
            R("LocFormResDatosEst", "DATOS DE LA ESTANCIA", "STAY DETAILS", "DATI DEL SOGGIORNO", "DADOS DA ESTADIA");
            R("LocFormResAlojObl", "Alojamiento *", "Accommodation *", "Alloggio *", "Alojamento *");
            R("LocFormResOcupObl", "Número de ocupantes *", "Number of guests *", "Numero di ospiti *", "Número de hóspedes *");
            R("LocFormResEntradaObl", "Fecha de entrada *", "Check-in date *", "Data di check-in *", "Data de entrada *");
            R("LocFormResSalidaObl", "Fecha de salida *", "Check-out date *", "Data di check-out *", "Data de saída *");
            R("LocFormResHoraEnt", "Hora prevista de entrada (opcional)", "Estimated check-in time (optional)", "Orario di check-in previsto (opzionale)", "Hora prevista de entrada (opcional)");
            R("LocFormResHoraSal", "Hora prevista de salida (opcional)", "Estimated check-out time (optional)", "Orario di check-out previsto (opzionale)", "Hora prevista de saída (opcional)");
            R("LocFormResSolicitudes", "SOLICITUDES ESPECIALES", "SPECIAL REQUESTS", "RICHIESTE SPECIALI", "PEDIDOS ESPECIAIS");
            R("LocFormResSolHint", "Selecciona las solicitudes del cliente (opcional).", "Select guest requests (optional).", "Seleziona le richieste del cliente (opzionale).", "Selecione os pedidos do cliente (opcional).");
            R("LocFormResCuna", "Cuna infantil", "Baby crib", "Culla per bambini", "Berço infantil");
            R("LocFormResCercaAseos", "Cerca de los aseos", "Near restrooms", "Vicino ai servizi", "Perto das instalações");
            R("LocFormResAccesibilidad", "Necesidades de accesibilidad", "Accessibility needs", "Esigenze di accessibilità", "Necessidades de acessibilidade");
            R("LocFormResTranquila", "Zona tranquila", "Quiet area", "Zona tranquilla", "Zona tranquila");
            R("LocFormResObsOpc", "Observaciones adicionales (opcional)", "Additional notes (optional)", "Note aggiuntive (opzionale)", "Observações adicionais (opcional)");
            R("LocFormResGuardar", "Guardar reserva", "Save booking", "Salva prenotazione", "Guardar reserva");

            // ==========================
            // MODELOS, CONTADORES Y DIÁLOGOS C#
            // ==========================
            R("LocComunPersonasFmt", "{0} personas", "{0} people", "{0} persone", "{0} pessoas");
            R("LocComunNocheSingular", "1 noche", "1 night", "1 notte", "1 noite");
            R("LocComunNochesPlural", "{0} noches", "{0} nights", "{0} notti", "{0} noites");
            R("LocComunCambiosGuardadosTitulo", "Cambios guardados", "Changes saved", "Modifiche salvate", "Alterações guardadas");
            R("LocComunConfirmarElimTitulo", "Confirmar eliminación", "Confirm deletion", "Conferma eliminazione", "Confirmar eliminação");
            R("LocComunAccionIrreversible", "Esta acción no se puede deshacer.", "This action cannot be undone.", "Questa azione non può essere annullata.", "Esta ação não pode ser anulada.");
            R("LocComunDatosIncompletosTitulo", "Datos incompletos", "Incomplete data", "Dati incompleti", "Dados incompletos");
            R("LocComunImgFiltro", "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp", "Image files|*.jpg;*.jpeg;*.png;*.bmp", "File immagine|*.jpg;*.jpeg;*.png;*.bmp", "Ficheiros de imagem|*.jpg;*.jpeg;*.png;*.bmp");

            R("LocShellSeccionHerramientas", "Accede a las herramientas de gestión de esta sección.", "Access this section's management tools.", "Accedi agli strumenti di gestione di questa sezione.", "Aceda às ferramentas de gestão desta secção.");
            R("LocShellSeccionPendiente", "Apartado pendiente de implementar.", "Section pending implementation.", "Sezione da implementare.", "Secção pendente de implementação.");
            R("LocShellAbrirGestion", "Abrir gestión", "Open management", "Apri gestione", "Abrir gestão");

            R("LocAlojSinEstanciaMin", "Sin estancia mínima", "No minimum stay", "Nessun soggiorno minimo", "Sem estadia mínima");
            R("LocAlojTituloParcelaFmt", "Parcela {0}", "Pitch {0}", "Piazzola {0}", "Parcela {0}");
            R("LocAlojFotoErrorCarga", "No se ha podido cargar la fotografía", "Could not load photo", "Impossibile caricare la foto", "Não foi possível carregar a fotografia");
            R("LocAlojParcelaGuardadaTitulo", "Parcela guardada", "Pitch saved", "Piazzola salvata", "Parcela guardada");
            R("LocAlojParcelaAnadidaMsg", "La parcela se ha añadido correctamente.", "The pitch was added successfully.", "La piazzola è stata aggiunta correttamente.", "A parcela foi adicionada com sucesso.");
            R("LocAlojParcelaModificadaMsg", "La parcela se ha modificado correctamente.", "The pitch was updated successfully.", "La piazzola è stata modificata correttamente.", "A parcela foi modificada com sucesso.");
            R("LocAlojParcelaEliminarMsg", "¿Estás seguro de que deseas eliminar la parcela {0}?\n\nEsta acción no se puede deshacer.", "Are you sure you want to delete pitch {0}?\n\nThis action cannot be undone.", "Sei sicuro di voler eliminare la piazzola {0}?\n\nQuesta azione non può essere annullata.", "Tem a certeza de que deseja eliminar a parcela {0}?\n\nEsta ação não pode ser anulada.");
            R("LocAlojParcelaEliminadaTitulo", "Parcela eliminada", "Pitch deleted", "Piazzola eliminata", "Parcela eliminada");
            R("LocAlojParcelaEliminadaMsg", "La parcela se ha eliminado correctamente.", "The pitch was deleted successfully.", "La piazzola è stata eliminata correttamente.", "A parcela foi eliminada com sucesso.");
            R("LocAlojBungalowGuardadoTitulo", "Bungalow guardado", "Bungalow saved", "Bungalow salvato", "Bungalow guardado");
            R("LocAlojBungalowAnadidoMsg", "El bungalow se ha añadido correctamente.", "The bungalow was added successfully.", "Il bungalow è stato aggiunto correttamente.", "O bungalow foi adicionado com sucesso.");
            R("LocAlojBungalowModificadoMsg", "El bungalow se ha modificado correctamente.", "The bungalow was updated successfully.", "Il bungalow è stato modificato correttamente.", "O bungalow foi modificado com sucesso.");
            R("LocAlojBungalowEliminarMsg", "¿Estás seguro de que deseas eliminar {0} ({1})?\n\nEsta acción no se puede deshacer.", "Are you sure you want to delete {0} ({1})?\n\nThis action cannot be undone.", "Sei sicuro di voler eliminare {0} ({1})?\n\nQuesta azione non può essere annullata.", "Tem a certeza de que deseja eliminar {0} ({1})?\n\nEsta ação não pode ser anulada.");
            R("LocAlojBungalowEliminadoTitulo", "Bungalow eliminado", "Bungalow deleted", "Bungalow eliminato", "Bungalow eliminado");
            R("LocAlojBungalowEliminadoMsg", "El bungalow se ha eliminado correctamente.", "The bungalow was deleted successfully.", "Il bungalow è stato eliminato correttamente.", "O bungalow foi eliminado com sucesso.");

            R("LocResEstConfirmada", "Confirmada", "Confirmed", "Confermata", "Confirmada");
            R("LocResEstFinalizada", "Finalizada", "Completed", "Completata", "Concluída");
            R("LocResEstCancelada", "Cancelada", "Canceled", "Annullata", "Cancelada");
            R("LocResGuardadaTitulo", "Reserva guardada", "Booking saved", "Prenotazione salvata", "Reserva guardada");
            R("LocResCreadaMsg", "La reserva se ha creado correctamente.", "The booking was created successfully.", "La prenotazione è stata creata correttamente.", "A reserva foi criada com sucesso.");
            R("LocResNoEditableTitulo", "Reserva no editable", "Booking cannot be edited", "Prenotazione non modificabile", "Reserva não editável");
            R("LocResNoEditableMsg", "No se puede editar una reserva cancelada o finalizada.", "A canceled or completed booking cannot be edited.", "Non è possibile modificare una prenotazione annullata o completata.", "Não é possível editar uma reserva cancelada ou concluída.");
            R("LocResModificadaMsg", "La reserva se ha modificado correctamente.", "The booking was updated successfully.", "La prenotazione è stata modificata correttamente.", "A reserva foi modificada com sucesso.");
            R("LocResCanceladaTitulo", "Reserva cancelada", "Booking canceled", "Prenotazione annullata", "Reserva cancelada");
            R("LocResCanceladaMsg", "La reserva se ha cancelado correctamente.", "The booking was canceled successfully.", "La prenotazione è stata annullata correttamente.", "A reserva foi cancelada com sucesso.");

            R("LocGuiasCountCero", "0 empleados", "0 staff members", "0 dipendenti", "0 funcionários");
            R("LocGuiasGuardadoTitulo", "Empleado guardado", "Staff member saved", "Dipendente salvato", "Funcionário guardado");
            R("LocGuiasAnadidoMsg", "El empleado se ha añadido correctamente.", "The staff member was added successfully.", "Il dipendente è stato aggiunto correttamente.", "O funcionário foi adicionado com sucesso.");
            R("LocGuiasModificadoMsg", "Los datos del empleado se han modificado correctamente.", "Staff member details were updated successfully.", "I dati del dipendente sono stati modificati correttamente.", "Os dados do funcionário foram modificados com sucesso.");
            R("LocGuiasEliminarMsg", "¿Seguro que deseas eliminar a {0}?", "Are you sure you want to delete {0}?", "Sei sicuro di voler eliminare {0}?", "Tem a certeza de que deseja eliminar {0}?");
            R("LocGuiasEliminadoTitulo", "Empleado eliminado", "Staff member deleted", "Dipendente eliminato", "Funcionário eliminado");
            R("LocGuiasEliminadoMsg", "El empleado se ha eliminado correctamente.", "The staff member was deleted successfully.", "Il dipendente è stato eliminato correttamente.", "O funcionário foi eliminado com sucesso.");

            R("LocActCountCero", "0 actividades", "0 activities", "0 attività", "0 atividades");
            R("LocActAnadidaTitulo", "Nueva actividad", "New activity", "Nuova attività", "Nova atividade");
            R("LocActAnadidaMsg", "La actividad se ha añadido correctamente.", "The activity was added successfully.", "L'attività è stata aggiunta correttamente.", "A atividade foi adicionada com sucesso.");
            R("LocActModificadaMsg", "La actividad se ha modificado correctamente.", "The activity was updated successfully.", "L'attività è stata modificata correttamente.", "A atividade foi modificada com sucesso.");
            R("LocActEliminarMsg", "¿Estás seguro de que deseas eliminar la actividad \"{0}\"?", "Are you sure you want to delete the activity \"{0}\"?", "Sei sicuro di voler eliminare l'attività \"{0}\"?", "Tem a certeza de que deseja eliminar a atividade \"{0}\"?");
            R("LocActEliminadaTitulo", "Actividad eliminada", "Activity deleted", "Attività eliminata", "Atividade eliminada");
            R("LocActEliminadaMsg", "La actividad se ha eliminado correctamente.", "The activity was deleted successfully.", "L'attività è stata eliminata correttamente.", "A atividade foi eliminada com sucesso.");

            R("LocFormActCabeceraEditar", "EDITAR ACTIVIDAD", "EDIT ACTIVITY", "MODIFICA ATTIVITÀ", "EDITAR ATIVIDADE");
            R("LocFormActAvisoTitulo", "Datos de la actividad", "Activity details", "Dati dell'attività", "Dados da atividade");
            R("LocFormActErrNombreArea", "Debes completar el nombre, la descripción y el área.", "Please fill in the name, description, and area.", "Devi compilare nome, descrizione e area.", "Deve preencher o nome, a descrição e a área.");
            R("LocFormActErrMonitor", "Debes seleccionar al menos un monitor.", "Please select at least one instructor.", "Devi selezionare almeno un istruttore.", "Deve selecionar pelo menos um monitor.");
            R("LocFormActErrDia", "Debes seleccionar al menos un día.", "Please select at least one day.", "Devi selezionare almeno un giorno.", "Deve selecionar pelo menos um dia.");
            R("LocFormActErrHoraFmt", "Introduce las horas en formato HH:mm. Por ejemplo: 09:30.", "Enter times in HH:mm format. Example: 09:30.", "Inserisci gli orari in formato HH:mm. Esempio: 09:30.", "Introduza as horas no formato HH:mm. Exemplo: 09:30.");
            R("LocFormActErrHoraOrden", "La hora de finalización debe ser posterior a la hora de inicio.", "End time must be after start time.", "L'ora di fine deve essere successiva all'ora di inizio.", "A hora de fim deve ser posterior à hora de início.");
            R("LocFormActErrCupos", "Los cupos deben ser números enteros positivos.", "Capacities must be positive whole numbers.", "I posti devono essere numeri interi positivi.", "As lotações devem ser números inteiros positivos.");
            R("LocFormActErrCupoMaxMin", "El cupo máximo no puede ser inferior al mínimo.", "Maximum capacity cannot be less than minimum.", "La capienza massima non può essere inferiore alla minima.", "A lotação máxima não pode ser inferior à mínima.");
            R("LocFormActErrDest", "Debes seleccionar los destinatarios.", "Please select the target group.", "Devi selezionare i destinatari.", "Deve selecionar os destinatários.");
            R("LocFormActErrPrecioHora", "Introduce un precio por hora válido.", "Enter a valid hourly rate.", "Inserisci una tariffa oraria valida.", "Introduza um preço por hora válido.");
            R("LocFormActErrPrecioMes", "Introduce un precio por mes válido.", "Enter a valid monthly rate.", "Inserisci una tariffa mensile valida.", "Introduza um preço por mês válido.");

            R("LocFormBungEditarTitulo", "Valle Verde - Editar bungalow", "Valle Verde - Edit bungalow", "Valle Verde - Modifica bungalow", "Valle Verde - Editar bungalow");
            R("LocFormBungEditarFmt", "Editar {0}", "Edit {0}", "Modifica {0}", "Editar {0}");
            R("LocFormBungSelFotosTitulo", "Seleccionar fotografías", "Select photos", "Seleziona fotografie", "Selecionar fotografias");
            R("LocFormBungCeroFotos", "0 fotografías", "0 photos", "0 fotografie", "0 fotografias");
            R("LocFormBungUnaFoto", "1 fotografía", "1 photo", "1 fotografia", "1 fotografia");
            R("LocFormBungVariasFotos", "{0} fotografías", "{0} photos", "{0} fotografie", "{0} fotografias");
            R("LocFormBungErrCodigo", "Introduce el código del bungalow.", "Enter the bungalow code.", "Inserisci il codice del bungalow.", "Introduza o código do bungalow.");
            R("LocFormBungErrCodigoDup", "Ya existe un bungalow con ese código.", "A bungalow with this code already exists.", "Esiste già un bungalow con questo codice.", "Já existe um bungalow com esse código.");
            R("LocFormBungErrNombre", "Introduce el nombre del bungalow.", "Enter the bungalow name.", "Inserisci il nome del bungalow.", "Introduza o nome do bungalow.");
            R("LocFormBungErrSup", "Introduce una superficie válida y mayor que cero.", "Enter a valid area greater than zero.", "Inserisci una superficie valida maggiore di zero.", "Introduza uma superfície válida superior a zero.");
            R("LocFormBungErrCap", "Introduce una capacidad máxima válida.", "Enter a valid maximum capacity.", "Inserisci una capacità massima valida.", "Introduza uma capacidade máxima válida.");
            R("LocFormBungErrPrecio", "Introduce un precio por noche válido.", "Enter a valid nightly price.", "Inserisci un prezzo a notte valido.", "Introduza um preço por noite válido.");
            R("LocFormBungErrEstancia", "La estancia mínima debe ser un número entero positivo.", "Minimum stay must be a positive whole number.", "Il soggiorno minimo deve essere un numero intero positivo.", "A estadia mínima deve ser um número inteiro positivo.");

            R("LocFormEmpCabeceraEditar", "EDITAR EMPLEADO", "EDIT STAFF MEMBER", "MODIFICA DIPENDENTE", "EDITAR FUNCIONÁRIO");
            R("LocFormEmpSelFotoTitulo", "Seleccionar fotografía del empleado", "Select staff photo", "Seleziona foto dipendente", "Selecionar fotografia do funcionário");
            R("LocFormEmpErrImgTitulo", "Error de imagen", "Image error", "Errore immagine", "Erro de imagem");
            R("LocFormEmpErrImgMsg", "No se ha podido cargar la fotografía.", "Could not load the photo.", "Impossibile caricare la fotografia.", "Não foi possível carregar a fotografia.");
            R("LocFormEmpErrCampos", "Completa todos los campos obligatorios (*).", "Fill in all required fields (*).", "Compila tutti i campi obbligatori (*).", "Preencha todos os campos obrigatórios (*).");

            R("LocFormParcEditarTitulo", "Valle Verde - Editar parcela", "Valle Verde - Edit pitch", "Valle Verde - Modifica piazzola", "Valle Verde - Editar parcela");
            R("LocFormParcEditarFmt", "Editar parcela {0}", "Edit pitch {0}", "Modifica piazzola {0}", "Editar parcela {0}");
            R("LocFormParcErrCodigo", "Introduce el código de la parcela.", "Enter the pitch code.", "Inserisci il codice della piazzola.", "Introduza o código da parcela.");
            R("LocFormParcErrCodigoDup", "Ya existe una parcela con ese código.", "A pitch with this code already exists.", "Esiste già una piazzola con questo codice.", "Já existe uma parcela com esse código.");
            R("LocFormParcErrTipo", "Selecciona un tipo de parcela.", "Select a pitch type.", "Seleziona un tipo di piazzola.", "Selecione um tipo de parcela.");
            R("LocFormParcErrZona", "Selecciona la zona de la parcela.", "Select the pitch zone.", "Seleziona la zona della piazzola.", "Selecione a zona da parcela.");
            R("LocFormParcErrBaja", "Introduce un precio válido para la temporada baja.", "Enter a valid low-season price.", "Inserisci un prezzo valido per la bassa stagione.", "Introduza um preço válido para a época baixa.");
            R("LocFormParcErrMedia", "Introduce un precio válido para la temporada media.", "Enter a valid mid-season price.", "Inserisci un prezzo valido per la media stagione.", "Introduza um preço válido para a época média.");
            R("LocFormParcErrAlta", "Introduce un precio válido para la temporada alta.", "Enter a valid high-season price.", "Inserisci un prezzo valido per la alta stagione.", "Introduza um preço válido para a época alta.");

            R("LocFormResCabeceraEditar", "EDITAR RESERVA", "EDIT BOOKING", "MODIFICA PRENOTAZIONE", "EDITAR RESERVA");
            R("LocFormResSinEspecificar", "Sin especificar", "Not specified", "Non specificato", "Não especificado");
            R("LocFormResAyudaB1", "Bungalow Roble: máximo 2 personas.", "Oak Bungalow: max 2 guests.", "Bungalow Quercia: max 2 ospiti.", "Bungalow Carvalho: máximo 2 hóspedes.");
            R("LocFormResAyudaB2", "Bungalow Encina: máximo 4 personas. Estancia mínima de 2 noches.", "Holm Oak Bungalow: max 4 guests. Minimum stay: 2 nights.", "Bungalow Leccio: max 4 ospiti. Soggiorno minimo: 2 notti.", "Bungalow Azinheira: máximo 4 hóspedes. Estadia mínima: 2 noites.");
            R("LocFormResAyudaB3", "Bungalow Pino: máximo 6 personas. Estancia mínima de 3 noches.", "Pine Bungalow: max 6 guests. Minimum stay: 3 nights.", "Bungalow Pino: max 6 ospiti. Soggiorno minimo: 3 notti.", "Bungalow Pinheiro: máximo 6 hóspedes. Estadia mínima: 3 noites.");
            R("LocFormResAyudaParcela", "Selecciona el número de ocupantes de la parcela.", "Select the number of guests for the pitch.", "Seleziona il numero di ospiti della piazzola.", "Selecione o número de hóspedes da parcela.");
            R("LocFormResErrEmailTitulo", "Email incorrecto", "Invalid email", "Email non valida", "Email inválido");
            R("LocFormResErrEmailMsg", "Introduce un correo electrónico válido.", "Enter a valid email address.", "Inserisci un indirizzo e-mail valido.", "Introduza um endereço de email válido.");
            R("LocFormResErrOcupTitulo", "Ocupantes incorrectos", "Invalid guest count", "Numero di ospiti non valido", "Número de hóspedes inválido");
            R("LocFormResErrOcupMsg", "El número de ocupantes debe ser un número entero mayor que cero.", "Number of guests must be a whole number greater than zero.", "Il numero di ospiti deve essere un intero maggiore di zero.", "O número de hóspedes deve ser um número inteiro superior a zero.");
            R("LocFormResErrCapTitulo", "Capacidad superada", "Capacity exceeded", "Capacità superata", "Capacidade excedida");
            R("LocFormResErrCapMsg", "El alojamiento seleccionado no admite ese número de ocupantes.", "The selected accommodation cannot hold that many guests.", "L'alloggio selezionato non supporta questo numero di ospiti.", "O alojamento selecionado não comporta esse número de hóspedes.");
            R("LocFormResErrFechasTitulo", "Fechas incorrectas", "Invalid dates", "Date non valide", "Datas inválidas");
            R("LocFormResErrFechasMsg", "La fecha de salida debe ser posterior a la fecha de entrada.", "Check-out date must be after check-in date.", "La data di check-out deve essere successiva al check-in.", "A data de saída deve ser posterior à data de entrada.");
            R("LocFormResErrEstMinTitulo", "Estancia mínima", "Minimum stay", "Soggiorno minimo", "Estadia mínima");
            R("LocFormResErrEstMinMsg", "Este bungalow requiere una estancia mínima de {0} noches.", "This bungalow requires a minimum stay of {0} nights.", "Questo bungalow richiede un soggiorno minimo di {0} notti.", "Este bungalow requer uma estadia mínima de {0} noites.");
            R("LocFormResErrNoDispTitulo", "Alojamiento no disponible", "Accommodation unavailable", "Alloggio non disponibile", "Alojamento indisponível");
            R("LocFormResErrNoDispMsg", "Ya existe una reserva para este alojamiento en las fechas seleccionadas.", "A booking already exists for this accommodation on the selected dates.", "Esiste già una prenotazione per questo alloggio nelle date selezionate.", "Já existe uma reserva para este alojamento nas datas selecionadas.");

            // ==========================
            // PESTAÑA DE AYUDA
            // ==========================
            R("LocAyudaTitulo", "Centro de ayuda", "Help center", "Centro assistenza", "Centro de ajuda");
            R("LocAyudaSubtitulo", "Guía rápida de uso, flujo de trabajo, atajos de teclado y soporte de Valle Verde.", "Quick user guide, workflow reference, keyboard shortcuts, and Valle Verde support.", "Guida rapida all'uso, flussi di lavoro, scorciatoie da tastiera e supporto di Valle Verde.", "Guia rápido de utilização, fluxos de trabalho, atalhos de teclado e suporte de Valle Verde.");
            R("LocAyudaBuscar", "Buscar en la ayuda", "Search help", "Cerca nella guida", "Pesquisar na ajuda");
            R("LocAyudaBuscarTip", "Escribe palabras clave para filtrar los temas (ej. reserva, parcela, tema, contraseña...)", "Type keywords to filter help topics (e.g., booking, pitch, theme, password...)", "Digita parole chiave per filtrare gli argomenti (es. prenotazione, piazzola, tema, password...)", "Escreva palavras-chave para filtrar os tópicos (ex. reserva, parcela, tema, palavra-passe...)");
            R("LocAyudaLimpiar", "Limpiar búsqueda", "Clear search", "Cancella ricerca", "Limpar pesquisa");
            R("LocAyudaListadoTitulo", "Temas de ayuda", "Help topics", "Argomenti di aiuto", "Tópicos de ajuda");
            R("LocAyudaCountSingular", "1 tema", "1 topic", "1 argomento", "1 tópico");
            R("LocAyudaCountPlural", "{0} temas", "{0} topics", "{0} argomenti", "{0} tópicos");
            R("LocAyudaSinResultados", "No se han encontrado temas que coincidan con tu búsqueda.", "No help topics match your search.", "Nessun argomento corrisponde alla tua ricerca.", "Não foram encontrados tópicos que correspondam à sua pesquisa.");
            R("LocAyudaPasosTitulo", "Guía paso a paso y funcionamiento", "Step-by-step guide & behavior", "Guida passo dopo passo e funzionamento", "Guia passo a passo e funcionamento");
            R("LocAyudaConsejoTitulo", "Consejo útil", "Helpful tip", "Consiglio utile", "Dica útil");
            R("LocAyudaInfoSistema", "Información del sistema y autoría", "System & authorship information", "Informazioni sul sistema e sugli autori", "Informação do sistema e autoria");
            R("LocAyudaAtajoF1", "Atajo rápido: pulsa F1 en cualquier momento para abrir esta pestaña de Ayuda.", "Quick shortcut: press F1 at any time to open this Help tab.", "Scorciatoia rapida: premi F1 in qualsiasi momento per aprire questa scheda Aiuto.", "Atalho rápido: prima F1 a qualquer momento para abrir este separador de Ajuda.");
            R("LocAyudaLeyendaObligatorios",
                "Campos obligatorios: el asterisco rojo (*) en el inicio de sesión y en los formularios indica que ese dato u opción debe rellenarse o marcarse obligatoriamente antes de continuar o guardar.",
                "Required fields: a red asterisk (*) on the sign-in screen and in forms indicates that the field or selection must be filled in or checked before continuing or saving.",
                "Campi obbligatori: l'asterisco rosso (*) nella schermata di accesso e nei moduli indica che il dato o l'opzione deve essere compilato o selezionato obbligatoriamente prima di continuare o salvare.",
                "Campos obrigatórios: o asterisco vermelho (*) no início de sessão e nos formulários indica que esse dado ou opção tem de ser preenchido ou selecionado antes de continuar ou guardar.");

            // Tema 1: Primeros pasos
            R("LocAyudaT1Titulo", "Primeros pasos", "Getting started", "Primi passi", "Primeiros passos");
            R("LocAyudaT1Resumen", "Acceso inicial, menú lateral y navegación general", "Sign-in, side navigation, and general layout", "Accesso iniziale, menu laterale e navigazione generale", "Início de sessão, menu lateral e navegação geral");
            R("LocAyudaT1Contenido",
                "1. Inicia sesión desde la pantalla principal con tus credenciales (por defecto: usuario «admin» y contraseña «ipo1», modificables en Configuración).\n" +
                "2. Usa el menú lateral izquierdo para moverte entre Inicio, Reservas, Alojamientos, Disponibilidad, Guías y monitores, Actividades, Configuración y Ayuda (puedes ocultarlo o desplegarlo con el botón ☰ o con Ctrl + M).\n" +
                "3. En la barra superior derecha verás tu nombre y fotografía de perfil activos; en la barra inferior se indica el módulo abierto.\n" +
                "4. En los listados, selecciona cualquier tarjeta o fila para ver su ficha completa a la derecha.\n" +
                "5. En el inicio de sesión y en todos los formularios, los campos u opciones marcados con un asterisco rojo (*) son obligatorios y deben rellenarse o marcarse antes de continuar o guardar.",
                "1. Sign in from the welcome screen with your credentials (default: username \"admin\" and password \"ipo1\", editable in Settings).\n" +
                "2. Use the left side menu to switch between Home, Bookings, Accommodations, Availability, Guides & instructors, Activities, Settings, and Help (you can collapse or expand it with the ☰ button or Ctrl + M).\n" +
                "3. The top-right header displays your active display name and profile photo; the bottom bar shows the active module.\n" +
                "4. In list views, select any card or table row to inspect its full details on the right.\n" +
                "5. On the sign-in screen and in all forms, fields or option groups marked with a red asterisk (*) are required and must be completed or selected before continuing or saving.",
                "1. Accedi dalla schermata iniziale con le tue credenziali (predefinite: utente \"admin\" e password \"ipo1\", modificabili in Impostazioni).\n" +
                "2. Usa il menu laterale sinistro per spostarti tra Home, Prenotazioni, Alloggi, Disponibilità, Guide e istruttori, Attività, Impostazioni e Aiuto (puoi nasconderlo o mostrarlo con il pulsante ☰ o con Ctrl + M).\n" +
                "3. In alto a destra vengono mostrati il tuo nome e la foto profilo attivi; nella barra inferiore è indicato il modulo aperto.\n" +
                "4. Negli elenchi, seleziona una scheda o riga per consultarne i dettagli completi sulla destra.\n" +
                "5. Nella schermata di accesso e in tutti i moduli, i campi o i gruppi contrassegnati con un asterisco rosso (*) sono obbligatori e devono essere compilati o selezionati prima di continuare o salvare.",
                "1. Inicie sessão no ecrã inicial com as suas credenciais (predefinição: utilizador «admin» e palavra-passe «ipo1», editáveis em Configuração).\n" +
                "2. Utilize o menu lateral esquerdo para navegar entre Início, Reservas, Alojamentos, Disponibilidade, Guias e monitores, Atividades, Configuração e Ajuda (pode ocultá-lo ou mostrá-lo com o botão ☰ ou com Ctrl + M).\n" +
                "3. No canto superior direito vê o seu nome e fotografia de perfil ativos; na barra inferior é apresentado o módulo aberto.\n" +
                "4. Nas listas, selecione qualquer cartão ou linha para consultar a ficha completa à direita.\n" +
                "5. No início de sessão e em todos os formulários, os campos ou opções assinalados com um asterisco vermelho (*) são obrigatórios e têm de ser preenchidos ou marcados antes de continuar ou guardar.");
            R("LocAyudaT1Consejo",
                "Mantén el puntero sobre cualquier botón o selector para leer su descripción contextual (tooltip), o pulsa F1 desde cualquier módulo para volver aquí.",
                "Hover over any button or dropdown to view its contextual tooltip, or press F1 from any module to return here.",
                "Passa il cursore su qualsiasi pulsante o menu per leggere il suggerimento contestuale, oppure premi F1 da qualsiasi modulo per tornare qui.",
                "Passe o cursor sobre qualquer botão ou seletor para ver a descrição contextual (tooltip), ou prima F1 em qualquer módulo para regressar aqui.");

            // Tema 2: Reservas
            R("LocAyudaT2Titulo", "Gestión de reservas", "Bookings management", "Gestione prenotazioni", "Gestão de reservas");
            R("LocAyudaT2Resumen", "Filtros, altas, modificaciones y cancelaciones", "Filtering, creating, editing, and canceling bookings", "Filtri, creazione, modifica e annullamento", "Filtros, criação, edição e cancelamento");
            R("LocAyudaT2Contenido",
                "• Filtra las reservas por fecha de entrada («Desde»), fecha de salida («Hasta»), alojamiento o nombre del cliente.\n" +
                "• Pulsa «+ Nueva reserva» para registrar una estancia: el formulario valida teléfono, correo opcional, fechas coherentes, capacidad máxima del alojamiento, estancia mínima en bungalows y ausencia de solapamientos.\n" +
                "• Selecciona una fila de la tabla para activar «Editar reserva» o «Cancelar reserva» (las reservas ya canceladas o finalizadas quedan protegidas frente a edición).",
                "• Filter bookings by check-in date (\"From\"), check-out date (\"To\"), accommodation, or guest name.\n" +
                "• Click \"+ New booking\" to register a stay: the form validates phone number, optional email, valid date range, accommodation capacity, bungalow minimum stay, and prevents overlapping dates.\n" +
                "• Select a row in the table to enable \"Edit booking\" or \"Cancel booking\" (already canceled or completed bookings cannot be edited).",
                "• Filtra le prenotazioni per data di check-in (\"Dal\"), check-out (\"Al\"), alloggio o nome dell'ospite.\n" +
                "• Clicca su \"+ Nuova prenotazione\" per registrare un soggiorno: il modulo verifica telefono, email opzionale, date valide, capacità massima, soggiorno minimo nei bungalow e assenza di sovrapposizioni.\n" +
                "• Seleziona una riga nella tabella per attivare \"Modifica prenotazione\" o \"Annulla prenotazione\" (le prenotazioni annullate o completate non sono modificabili).",
                "• Filtre as reservas por data de entrada («Desde»), data de saída («Até»), alojamento ou nome do cliente.\n" +
                "• Clique em «+ Nova reserva» para registar uma estadia: o formulário valida telefone, email opcional, datas válidas, capacidade máxima, estadia mínima em bungalows e ausência de sobreposições.\n" +
                "• Selecione uma linha na tabela para ativar «Editar reserva» ou «Cancelar reserva» (reservas já canceladas ou concluídas não são editáveis).");
            R("LocAyudaT2Consejo",
                "Pulsa «Limpiar filtros» para restablecer todas las condiciones de búsqueda de golpe y volver a ver el listado completo.",
                "Click \"Clear filters\" to reset all search criteria at once and restore the full bookings list.",
                "Clicca su \"Cancella filtri\" per azzerare tutti i criteri di ricerca in un colpo solo e rivedere l'elenco completo.",
                "Clique em «Limpar filtros» para repor todos os critérios de pesquisa de uma só vez e voltar a ver a lista completa.");

            // Tema 3: Alojamientos
            R("LocAyudaT3Titulo", "Parcelas y bungalows", "Pitches & bungalows", "Piazzole e bungalow", "Parcelas e bungalows");
            R("LocAyudaT3Resumen", "Tarifas por temporada, equipamiento y galería de fotos", "Seasonal rates, amenities, and photo gallery", "Tariffe stagionali, dotazioni e galleria fotografica", "Tarifas por época, equipamento e galeria de fotos");
            R("LocAyudaT3Contenido",
                "• Alterna entre la sección de «Parcelas» (con filtro por categoría: Pequeñas, Medianas, Deluxe o Autocaravana) y «Bungalows».\n" +
                "• En Parcelas puedes consultar tarifas de temporada baja, media y alta, ubicación por zona, distancias a servicios a pie y conexiones disponibles.\n" +
                "• En Bungalows puedes revisar superficie, capacidad máxima, estancia mínima, equipamiento incluido y navegar por la galería fotográfica con flechas, miniaturas o vista ampliada.\n" +
                "• Los botones «+ Nueva parcela / + Nuevo bungalow», «Editar» y «Eliminar» permiten administrar todo el inventario.",
                "• Switch between \"Pitches\" (filterable by Small, Medium, Deluxe, or Motorhome) and \"Bungalows\".\n" +
                "• In Pitches, review low/mid/high season rates, resort zone, walking distances to facilities, and available hookups.\n" +
                "• In Bungalows, inspect area, max capacity, minimum stay, included equipment, and browse the photo gallery using arrows, thumbnails, or full-size zoom.\n" +
                "• Use \"+ New pitch / + New bungalow\", \"Edit\", and \"Delete\" to manage the full inventory.",
                "• Alterna tra la sezione \"Piazzole\" (filtrabile per Piccole, Medie, Deluxe o Camper) e \"Bungalow\".\n" +
                "• Nelle Piazzole puoi consultare le tariffe di bassa, media e alta stagione, la zona, le distanze a piedi dai servizi e gli allacci disponibili.\n" +
                "• Nei Bungalow puoi vedere superficie, capacità massima, soggiorno minimo, dotazione inclusa e sfogliare la galleria foto con frecce, miniature o ingrandimento.\n" +
                "• I pulsanti \"+ Nuova piazzola / + Nuovo bungalow\", \"Modifica\" ed \"Elimina\" gestiscono l'intero inventario.",
                "• Alterne entre a secção de «Parcelas» (filtrável por Pequenas, Médias, Deluxe ou Autocaravana) e «Bungalows».\n" +
                "• Em Parcelas consulte tarifas de época baixa, média e alta, zona, distâncias a pé aos serviços e ligações disponíveis.\n" +
                "• Em Bungalows consulte superfície, capacidade máxima, estadia mínima, equipamento incluído e navegue na galeria fotográfica com setas, miniaturas ou ampliação.\n" +
                "• Os botões «+ Nova parcela / + Novo bungalow», «Editar» e «Eliminar» permitem gerir todo o inventário.");
            R("LocAyudaT3Consejo",
                "En la galería de un bungalow, haz clic directamente sobre la fotografía principal para abrirla a pantalla amplia.",
                "In a bungalow's photo gallery, click directly on the main photo to open a larger full-view window.",
                "Nella galleria di un bungalow, clicca direttamente sulla fotografia principale per aprirla a schermo ampio.",
                "Na galeria de um bungalow, clique diretamente na fotografia principal para a abrir em vista ampliada.");

            // Tema 4: Disponibilidad
            R("LocAyudaT4Titulo", "Calendario de disponibilidad", "Availability calendar", "Calendario di disponibilità", "Calendário de disponibilidade");
            R("LocAyudaT4Resumen", "Consulta semanal de ocupación y código de estados", "Weekly occupancy schedule and status legend", "Occupazione settimanale e legenda degli stati", "Consulta semanal de ocupação e legenda de estados");
            R("LocAyudaT4Contenido",
                "• Consulta de un vistazo el estado diario de cada parcela o bungalow en bloques de 7 días.\n" +
                "• Los estados combinan color, símbolo y etiqueta textual para máxima accesibilidad cromática: Libre, Reservado, Ocupado, Limpieza y Reparación.\n" +
                "• Utiliza «Fecha de inicio», «Tipo de alojamiento», «Categoría de parcela» y los botones «❮ Anterior», «Hoy» y «Siguiente ❯» para moverte por el calendario.\n" +
                "• Haz clic sobre cualquier casilla para ver en la barra inferior el detalle exacto del alojamiento y la fecha; si pulsas en una casilla «Libre», te llevará directamente a Reservas con ese alojamiento y día precargados como fecha de entrada.",
                "• Check the daily status of each pitch or bungalow in 7-day blocks at a glance.\n" +
                "• Status badges combine color, dot marker, and text label for color-vision accessibility: Available, Reserved, Occupied, Cleaning, and Maintenance.\n" +
                "• Use \"Start date\", \"Accommodation type\", \"Pitch category\", and the \"❮ Previous\", \"Today\", and \"Next ❯\" buttons to navigate.\n" +
                "• Click any slot to inspect the exact accommodation, date, and status in the bottom detail bar; clicking an \"Available\" slot jumps directly to Bookings with that accommodation and day prefilled as the check-in date.",
                "• Controlla a colpo d'occhio lo stato giornaliero di ogni piazzola o bungalow in blocchi di 7 giorni.\n" +
                "• Gli stati combinano colore, marcatore ed etichetta testuale per l'accessibilità cromatica: Libero, Prenotato, Occupato, Pulizia e Riparazione.\n" +
                "• Usa \"Data di inizio\", \"Tipo di alloggio\", \"Categoria piazzola\" e i pulsanti \"❮ Precedente\", \"Oggi\" e \"Successivo ❯\" per navigare.\n" +
                "• Clicca su qualsiasi casella per visualizzare nella barra inferiore i dettagli esatti di alloggio, data e stato; cliccando su una casella «Libero» si apre direttamente Prenotazioni con quell'alloggio e giorno preimpostati come data di arrivo.",
                "• Consulte rapidamente o estado diário de cada parcela ou bungalow em blocos de 7 dias.\n" +
                "• Os estados combinam cor, marcador e texto para acessibilidade cromática: Livre, Reservado, Ocupado, Limpeza e Reparação.\n" +
                "• Utilize «Data de início», «Tipo de alojamento», «Categoria de parcela» e os botões «❮ Anterior», «Hoje» e «Seguinte ❯» para navegar.\n" +
                "• Clique em qualquer célula para ver na barra inferior o detalhe exato do alojamento e data; ao clicar numa célula «Livre», abre diretamente Reservas com esse alojamento e dia pré-preenchidos como data de entrada.");
            R("LocAyudaT4Consejo",
                "Los colores de disponibilidad se adaptan automáticamente al tema activo, incluidos los modos Deuteranopía, Tritanopía y Alto contraste.",
                "Availability status colors adapt automatically to the active theme, including Deuteranopia, Tritanopia, and High contrast modes.",
                "I colori della disponibilità si adattano automaticamente al tema attivo, incluse le modalità Deuteranopia, Tritanopia e Alto contrasto.",
                "As cores de disponibilidade adaptam-se automaticamente ao tema ativo, incluindo os modos Deuteranopia, Tritanopia e Alto contraste.");

            // Tema 5: Guías y monitores
            R("LocAyudaT5Titulo", "Guías y monitores", "Guides & instructors", "Guide e istruttori", "Guias e monitores");
            R("LocAyudaT5Resumen", "Personal temporal, idiomas, formación y restricciones", "Seasonal staff, languages, training, and restrictions", "Personale stagionale, lingue, formazione e restrizioni", "Pessoal temporário, idiomas, formação e restrições");
            R("LocAyudaT5Contenido",
                "• Filtra la plantilla por función (Guía o Monitor), idioma hablado y estado de disponibilidad.\n" +
                "• Cada ficha muestra fotografía, datos de contacto (teléfono y correo), idiomas, titulación/formación y restricciones horarias.\n" +
                "• Con «+ Nuevo empleado», «Editar empleado» y «Eliminar empleado» puedes mantener el equipo actualizado.",
                "• Filter staff by role (Guide or Instructor), spoken language, and availability status.\n" +
                "• Each profile shows photo, contact info (phone and email), languages, training credentials, and schedule restrictions.\n" +
                "• Use \"+ New staff member\", \"Edit staff member\", and \"Delete staff member\" to keep the team up to date.",
                "• Filtra il personale per ruolo (Guida o Istruttore), lingua parlata e stato di disponibilità.\n" +
                "• Ogni scheda mostra foto, contatti (telefono ed email), lingue, formazione e restrizioni orarie.\n" +
                "• Con \"+ Nuovo dipendente\", \"Modifica dipendente\" ed \"Elimina dipendente\" tieni aggiornato il team.",
                "• Filtre a equipa por função (Guia ou Monitor), idioma falado e estado de disponibilidade.\n" +
                "• Cada ficha apresenta fotografia, contactos (telefone e email), idiomas, formação e restrições de horário.\n" +
                "• Com «+ Novo funcionário», «Editar funcionário» e «Eliminar funcionário» mantém a equipa atualizada.");
            R("LocAyudaT5Consejo",
                "En las fichas de edición puedes añadir una fotografía personalizada desde tu ordenador o dejar el icono predeterminado.",
                "When editing a staff member, you can upload a custom portrait photo from your computer or keep the default avatar icon.",
                "Nelle schede di modifica puoi caricare una foto personalizzata dal computer o mantenere l'icona predefinita.",
                "Nos formulários de edição pode carregar uma fotografia personalizada do computador ou manter o ícone predefinido.");

            // Tema 6: Actividades
            R("LocAyudaT6Titulo", "Actividades de verano", "Summer activities", "Attività estive", "Atividades de verão");
            R("LocAyudaT6Resumen", "Horarios, cupos, monitores asignados y materiales", "Schedules, capacities, assigned instructors, and supplies", "Orari, capienza, istruttori assegnati e materiali", "Horários, lotações, monitores e materiais");
            R("LocAyudaT6Contenido",
                "• Filtra las actividades por área del camping, destinatarios (Niños, Adultos, Ambos), monitor asignado o día de la semana.\n" +
                "• La ficha de detalle incluye descripción, días y franja horaria, monitores responsables, cupo mínimo/máximo, tarifas por hora/mes y materiales necesarios.\n" +
                "• El formulario de alta y edición valida horas en formato HH:mm, coherencia de cupos y asignación de al menos un monitor y un día.",
                "• Filter activities by resort area, target group (Children, Adults, Both), assigned instructor, or day of the week.\n" +
                "• The detail view shows description, days and time slot, assigned instructors, min/max capacity, hourly/monthly rates, and required materials.\n" +
                "• The create/edit form validates HH:mm time formatting, min/max capacity consistency, and at least one instructor and day.",
                "• Filtra le attività per area del campeggio, destinatari (Bambini, Adulti, Entrambi), istruttore o giorno della settimana.\n" +
                "• La scheda dettagliata mostra descrizione, giorni e fascia oraria, istruttori, capienza minima/massima, tariffe orarie/mensili e materiali necessari.\n" +
                "• Il modulo verifica il formato orario HH:mm, la coerenza dei posti e la selezione di almeno un istruttore e un giorno.",
                "• Filtre as atividades por área do parque, destinatários (Crianças, Adultos, Ambos), monitor ou dia da semana.\n" +
                "• A ficha de detalhe inclui descrição, dias e horário, monitores responsáveis, lotação mínima/máxima, preços por hora/mês e materiais.\n" +
                "• O formulário valida horas no formato HH:mm, coerência das lotações e pelo menos um monitor e um dia.");
            R("LocAyudaT6Consejo",
                "Puedes ajustar los filtros combinados (por ejemplo, área + día de la semana) para planificar la agenda diaria rápidamente.",
                "Combine multiple filters (such as area + day of the week) to plan each day's schedule quickly.",
                "Combina più filtri (ad esempio area + giorno della settimana) per pianificare rapidamente il programma giornaliero.",
                "Combine vários filtros (por exemplo, área + dia da semana) para planear rapidamente a agenda diária.");

            // Tema 7: Configuración y accesibilidad
            R("LocAyudaT7Titulo", "Configuración y accesibilidad", "Settings & accessibility", "Impostazioni e accessibilità", "Configuração e acessibilidade");
            R("LocAyudaT7Resumen", "Temas, daltonismo, idiomas, tipografía, perfil y guardado", "Themes, color blindness, languages, fonts, profile & saving", "Temi, daltonismo, lingue, caratteri, profilo e salvataggio", "Temas, daltonismo, idiomas, fontes, perfil e gravação");
            R("LocAyudaT7Contenido",
                "• Apariencia en tiempo real: cambia el tamaño del texto (Pequeño, Mediano, Grande), el tipo de letra (Segoe UI, Arial, Verdana, Tahoma, Times New Roman) y el tema visual (Original, Oscuro, Alto contraste, Deuteranopía y Tritanopía).\n" +
                "• Idioma y región: cambia instantáneamente toda la interfaz entre Español, English, Italiano y Português.\n" +
                "• Mi perfil y Seguridad: edita tu nombre visible y usuario, sube o quita tu foto de perfil y cambia la contraseña actual.\n" +
                "• Guardar cambios: persiste toda la configuración y tu cuenta en disco para mantenerla tras reiniciar.\n" +
                "• Restaurar valores: devuelve apariencia e idioma a sus valores iniciales conservando intactos tu perfil, foto y contraseña.",
                "• Live appearance: switch text size (Small, Medium, Large), font family (Segoe UI, Arial, Verdana, Tahoma, Times New Roman), and visual theme (Original, Dark, High contrast, Deuteranopia, and Tritanopia).\n" +
                "• Language & region: instantly translate the entire app across Spanish, English, Italian, and Portuguese.\n" +
                "• My profile & Security: update your display name and username, upload or remove your profile photo, and change your password.\n" +
                "• Save changes: saves all preferences and account details to disk so they persist across restarts.\n" +
                "• Restore defaults: resets appearance and language to factory defaults while keeping your profile, photo, and password untouched.",
                "• Aspetto in tempo reale: modifica dimensione del testo (Piccolo, Medio, Grande), tipo di carattere (Segoe UI, Arial, Verdana, Tahoma, Times New Roman) e tema visivo (Originale, Scuro, Alto contrasto, Deuteranopia e Tritanopia).\n" +
                "• Lingua e area geografica: traduci istantaneamente tutta l'app tra Spagnolo, Inglese, Italiano e Portoghese.\n" +
                "• Profilo e Sicurezza: modifica nome e nome utente, carica o rimuovi la foto profilo e cambia la password.\n" +
                "• Salva modifiche: salva su disco tutte le preferenze e i dati dell'account per i riavvii futuri.\n" +
                "• Ripristina predefiniti: riporta aspetto e lingua ai valori iniziali mantenendo intatti profilo, foto e password.",
                "• Aparência em tempo real: altere o tamanho do texto (Pequeno, Médio, Grande), o tipo de letra (Segoe UI, Arial, Verdana, Tahoma, Times New Roman) e o tema visual (Original, Escuro, Alto contraste, Deuteranopia e Tritanopia).\n" +
                "• Idioma e região: traduza instantaneamente toda a aplicação entre Espanhol, Inglês, Italiano e Português.\n" +
                "• O meu perfil e Segurança: edite o nome apresentado e o utilizador, carregue ou remova a foto de perfil e altere a palavra-passe.\n" +
                "• Guardar alterações: grava todas as preferências e dados da conta em disco para persistirem ao reiniciar.\n" +
                "• Repor predefinições: repõe aparência e idioma mantendo intactos o perfil, a fotografia e a palavra-passe.");
            R("LocAyudaT7Consejo",
                "Usa «Guardar cambios» en la esquina inferior derecha de Configuración después de personalizar tu perfil o apariencia para conservarlos en el próximo arranque.",
                "Click \"Save changes\" at the bottom right of Settings after customizing your profile or appearance so they persist next time you launch the app.",
                "Clicca su \"Salva modifiche\" in basso a destra in Impostazioni dopo aver personalizzato profilo o aspetto per mantenerli al prossimo avvio.",
                "Clique em «Guardar alterações» no canto inferior direito de Configuração após personalizar o perfil ou aparência para manter tudo no próximo arranque.");

            // Tema 8: Preguntas frecuentes y atajos
            R("LocAyudaT8Titulo", "Preguntas frecuentes y atajos", "FAQ & keyboard shortcuts", "Domande frequenti e scorciatoie", "Perguntas frequentes e atalhos");
            R("LocAyudaT8Resumen", "Teclas rápidas, guardado y resolución de dudas comunes", "Shortcut keys, saving behavior, and common questions", "Tasti rapidi, salvataggio e dubbi comuni", "Teclas rápidas, gravação e dúvidas comuns");
            R("LocAyudaT8Contenido",
                "• F1: abre directamente esta pestaña de Ayuda desde cualquier pantalla.\n" +
                "• Ctrl + M: oculta o vuelve a mostrar el menú lateral izquierdo.\n" +
                "• Tab / Mayús + Tab: navega ordenadamente entre controles de formularios y filtros.\n" +
                "• Enter: confirma el botón principal en el inicio de sesión y en las ventanas modales.\n" +
                "• Esc: cierra las ventanas de formulario, el visor ampliado de fotos y los diálogos de perfil/contraseña.\n" +
                "• ¿Qué significa el asterisco rojo (*) en los formularios? Indica que ese campo o grupo de selección es obligatorio y debe rellenarse o marcarse antes de continuar o guardar.\n" +
                "• ¿Dónde se guarda mi configuración? Al pulsar «Guardar cambios», tus preferencias y credenciales se almacenan localmente en tu perfil de usuario de Windows (%LocalAppData%\\ValleVerde\\configuracion.xml).",
                "• F1: opens this Help tab directly from anywhere in the main window.\n" +
                "• Ctrl + M: collapses or expands the left side navigation menu.\n" +
                "• Tab / Shift + Tab: moves keyboard focus sequentially across filters and form inputs.\n" +
                "• Enter: submits the primary button on the sign-in screen and modal dialogs.\n" +
                "• Esc: closes modal edit forms, the enlarged photo viewer, and profile/password dialogs.\n" +
                "• What does the red asterisk (*) mean in forms? It marks fields or selection groups that are required and must be filled in or checked before continuing or saving.\n" +
                "• Where are settings saved? Clicking \"Save changes\" stores your preferences and credentials locally under your Windows user profile (%LocalAppData%\\ValleVerde\\configuracion.xml).",
                "• F1: apre direttamente questa scheda Aiuto da qualsiasi schermata principale.\n" +
                "• Ctrl + M: nasconde o mostra il menu laterale sinistro.\n" +
                "• Tab / Maiusc + Tab: sposta il focus della tastiera in ordine tra filtri e campi.\n" +
                "• Invio: conferma il pulsante principale nella schermata di accesso e nelle finestre modali.\n" +
                "• Esc: chiude i moduli modali, il visualizzatore foto ingrandito e i dialoghi di profilo/password.\n" +
                "• Cosa significa l'asterisco rosso (*) nei moduli? Indica che quel campo o gruppo di selezione è obbligatorio e deve essere compilato o selezionato prima di continuare o salvare.\n" +
                "• Dove vengono salvate le impostazioni? Cliccando su \"Salva modifiche\", preferenze e credenziali vengono salvate localmente in %LocalAppData%\\ValleVerde\\configuracion.xml.",
                "• F1: abre diretamente este separador de Ajuda a partir de qualquer ecrã principal.\n" +
                "• Ctrl + M: oculta ou volta a mostrar o menu lateral esquerdo.\n" +
                "• Tab / Shift + Tab: navega pelo teclado entre filtros e campos de formulário.\n" +
                "• Enter: confirma o botão principal no início de sessão e nas janelas modais.\n" +
                "• Esc: fecha formulários modais, o visualizador ampliado de fotos e os diálogos de perfil/palavra-passe.\n" +
                "• O que significa o asterisco vermelho (*) nos formulários? Indica que esse campo ou grupo de seleção é obrigatório e tem de ser preenchido ou marcado antes de continuar ou guardar.\n" +
                "• Onde são guardadas as definições? Ao clicar em «Guardar alterações», preferências e credenciais ficam guardadas localmente em %LocalAppData%\\ValleVerde\\configuracion.xml.");
            R("LocAyudaT8Consejo",
                "Si cambias tu usuario o contraseña en Configuración y pulsas «Guardar cambios», podrás iniciar sesión con las nuevas credenciales incluso tras cerrar y volver a abrir el programa.",
                "If you change your username or password in Settings and click \"Save changes\", you can sign in with your new credentials even after restarting the app.",
                "Se cambi nome utente o password in Impostazioni e clicchi su \"Salva modifiche\", potrai accedere con le nuove credenziali anche dopo aver riavviato l'app.",
                "Se alterar o utilizador ou palavra-passe em Configuração e clicar em «Guardar alterações», poderá iniciar sessão com as novas credenciais mesmo após reiniciar a aplicação.");

            // ==========================
            // TOOLTIPS GLOBALES
            // ==========================
            R("LocTipLimpiarFiltros", "Restablecer todos los filtros de búsqueda", "Reset all search filters", "Ripristina tutti i filtri di ricerca", "Repor todos os filtros de pesquisa");
            R("LocTipCancelar", "Descartar cambios y cerrar esta ventana (Esc)", "Discard changes and close this window (Esc)", "Annulla le modifiche e chiudi questa finestra (Esc)", "Descartar alterações e fechar esta janela (Esc)");
            R("LocTipGuardarCambios", "Guardar los cambios introducidos", "Save the entered changes", "Salva le modifiche inserite", "Guardar as alterações introduzidas");

            // Navegación principal
            R("LocTipNavInicio", "Ir a la pantalla de inicio y resumen del complejo", "Go to the home screen and resort overview", "Vai alla schermata iniziale e panoramica del complesso", "Ir para o ecrã inicial e resumo do complexo");
            R("LocTipNavReservas", "Gestionar reservas de parcelas y bungalows", "Manage pitch and bungalow bookings", "Gestisci le prenotazioni di piazzole e bungalow", "Gerir reservas de parcelas e bungalows");
            R("LocTipNavAlojamientos", "Consultar y administrar parcelas y bungalows", "Browse and manage pitches and bungalows", "Consulta e amministra piazzole e bungalow", "Consultar e administrar parcelas e bungalows");
            R("LocTipNavDisponibilidad", "Consultar el calendario semanal de disponibilidad", "Check the weekly availability calendar", "Consulta il calendario settimanale di disponibilità", "Consultar o calendário semanal de disponibilidade");
            R("LocTipNavGuias", "Gestionar guías, monitores y disponibilidad", "Manage guides, instructors, and availability", "Gestisci guide, istruttori e disponibilità", "Gerir guias, monitores e disponibilidade");
            R("LocTipNavActividades", "Organizar actividades, horarios y cupos", "Organize activities, schedules, and capacities", "Organizza attività, orari e posti", "Organizar atividades, horários e lotações");
            R("LocTipNavConfiguracion", "Personalizar perfil, seguridad, idioma, tema, fuente y tamaño", "Customize profile, security, language, theme, font, and size", "Personalizza profilo, sicurezza, lingua, tema, carattere e dimensione", "Personalizar perfil, segurança, idioma, tema, fonte e tamanho");
            R("LocTipNavAyuda", "Abrir la guía de ayuda interactiva y atajos (F1)", "Open the interactive help guide and shortcuts (F1)", "Apri la guida interattiva e le scorciatoie (F1)", "Abrir o guia de ajuda interativo e atalhos (F1)");
            R("LocTipNavCerrarSesion", "Cerrar la sesión actual y volver al inicio de sesión", "Sign out and return to the sign-in screen", "Disconnettiti e torna alla schermata di accesso", "Terminar a sessão atual e voltar ao início de sessão");
            R("LocTipOcultarMenu", "Ocultar el menú lateral (Ctrl+M)", "Hide side menu (Ctrl+M)", "Nascondi il menu laterale (Ctrl+M)", "Ocultar o menu lateral (Ctrl+M)");
            R("LocTipMostrarMenu", "Mostrar el menú lateral (Ctrl+M)", "Show side menu (Ctrl+M)", "Mostra il menu laterale (Ctrl+M)", "Mostrar o menu lateral (Ctrl+M)");

            // Inicio de sesión
            R("LocTipLoginUsuario", "Introduce tu identificador de usuario", "Enter your username", "Inserisci il tuo nome utente", "Introduza o seu nome de utilizador");
            R("LocTipLoginPass", "Introduce tu contraseña de acceso", "Enter your access password", "Inserisci la tua password di accesso", "Introduza a sua palavra-passe de acesso");
            R("LocTipLoginOlvidaste", "Consultar cómo recuperar o restablecer tu acceso", "Check how to recover or reset your access", "Verifica come recuperare o reimpostare l'accesso", "Consultar como recuperar ou repor o seu acesso");
            R("LocTipLoginEntrar", "Validar credenciales e iniciar sesión (Enter)", "Validate credentials and sign in (Enter)", "Convalida le credenziali e accedi (Invio)", "Validar credenciais e iniciar sessão (Enter)");

            // Reservas
            R("LocTipResDesde", "Filtrar reservas con fecha de entrada igual o posterior", "Filter bookings with check-in on or after this date", "Filtra prenotazioni con check-in a partire da questa data", "Filtrar reservas com entrada igual ou posterior a esta data");
            R("LocTipResHasta", "Filtrar reservas con fecha de salida igual o anterior", "Filter bookings with check-out on or before this date", "Filtra prenotazioni con check-out entro questa data", "Filtrar reservas com saída igual ou anterior a esta data");
            R("LocTipResAloj", "Filtrar reservas por código de alojamiento", "Filter bookings by accommodation code", "Filtra prenotazioni per codice alloggio", "Filtrar reservas por código de alojamento");
            R("LocTipResBuscar", "Buscar reservas por nombre del cliente", "Search bookings by guest name", "Cerca prenotazioni per nome dell'ospite", "Pesquisar reservas pelo nome do cliente");

            // Alojamientos
            R("LocTipAlojVerParcelas", "Mostrar el listado y gestión de parcelas", "Show the pitches list and management view", "Mostra l'elenco e la gestione delle piazzole", "Mostrar a lista e gestão de parcelas");
            R("LocTipAlojVerBungalows", "Mostrar el listado, galería y gestión de bungalows", "Show the bungalows list, gallery, and management view", "Mostra l'elenco, la galleria e la gestione dei bungalow", "Mostrar a lista, galeria e gestão de bungalows");
            R("LocTipAlojFiltroTipo", "Filtrar el listado de parcelas por categoría", "Filter the pitches list by category", "Filtra l'elenco delle piazzole per categoria", "Filtrar a lista de parcelas por categoria");

            // Disponibilidad
            R("LocTipDispFecha", "Seleccionar la fecha de inicio de la semana mostrada", "Select the start date of the displayed week", "Seleziona la data di inizio della settimana visualizzata", "Selecionar a data de início da semana apresentada");
            R("LocTipDispTipo", "Filtrar entre todos los alojamientos, parcelas o bungalows", "Filter between all accommodations, pitches, or bungalows", "Filtra tra tutti gli alloggi, piazzole o bungalow", "Filtrar entre todos os alojamentos, parcelas ou bungalows");
            R("LocTipDispCat", "Filtrar por categoría específica de parcela", "Filter by specific pitch category", "Filtra per categoria specifica di piazzola", "Filtrar por categoria específica de parcela");

            // Guías y monitores
            R("LocTipGuiasFiltroFuncion", "Filtrar el personal por función (Guía o Monitor)", "Filter staff by role (Guide or Instructor)", "Filtra il personale per ruolo (Guida o Istruttore)", "Filtrar o pessoal por função (Guia ou Monitor)");
            R("LocTipGuiasFiltroIdioma", "Filtrar por idioma hablado", "Filter by spoken language", "Filtra per lingua parlata", "Filtrar por idioma falado");
            R("LocTipGuiasFiltroDisp", "Filtrar por estado de disponibilidad", "Filter by availability status", "Filtra per stato di disponibilità", "Filtrar por estado de disponibilidade");
            R("LocTipGuiasNuevo", "Dar de alta a un nuevo guía o monitor", "Add a new guide or instructor", "Aggiungi una nuova guida o istruttore", "Adicionar um novo guia ou monitor");
            R("LocTipGuiasEditar", "Editar la ficha del empleado seleccionado", "Edit the selected staff member's profile", "Modifica la scheda del dipendente selezionato", "Editar a ficha do funcionário selecionado");
            R("LocTipGuiasEliminar", "Eliminar al empleado seleccionado del listado", "Delete the selected staff member from the list", "Elimina il dipendente selezionato dall'elenco", "Eliminar o funcionário selecionado da lista");

            // Actividades
            R("LocTipActFiltroArea", "Filtrar actividades por zona o área del camping", "Filter activities by resort area", "Filtra attività per area del campeggio", "Filtrar atividades por área do parque");
            R("LocTipActFiltroDest", "Filtrar actividades por público destinatario", "Filter activities by target audience", "Filtra attività per destinatari", "Filtrar atividades por público destinatário");
            R("LocTipActFiltroMonitor", "Filtrar actividades por monitor responsable", "Filter activities by assigned instructor", "Filtra attività per istruttore assegnato", "Filtrar atividades por monitor responsável");
            R("LocTipActFiltroDia", "Filtrar actividades por día de la semana", "Filter activities by day of the week", "Filtra attività per giorno della settimana", "Filtrar atividades por dia da semana");
            R("LocTipActNueva", "Crear una nueva actividad de verano", "Create a new summer activity", "Crea una nuova attività estiva", "Criar uma nova atividade de verão");
            R("LocTipActEditar", "Modificar la actividad seleccionada", "Edit the selected activity", "Modifica l'attività selezionata", "Modificar a atividade selecionada");
            R("LocTipActEliminar", "Eliminar la actividad seleccionada", "Delete the selected activity", "Elimina l'attività selezionata", "Eliminar a atividade selecionada");

            // Configuración y Ayuda
            R("LocTipCfgRestaurar", "Restablecer tema, idioma, tamaño y fuente originales (conserva perfil, foto y contraseña)", "Reset default theme, language, size, and font (keeps profile, photo, and password)", "Ripristina tema, lingua, dimensione e carattere originali (mantiene profilo, foto e password)", "Repor tema, idioma, tamanho e fonte originais (mantém perfil, foto e palavra-passe)");
            R("LocTipCfgGuardar", "Guardar y conservar toda la configuración y datos de cuenta", "Save and persist all preferences and account details", "Salva e conserva tutte le preferenze e i dati dell'account", "Guardar e conservar todas as preferências e dados da conta");
            R("LocTipAyudaLimpiar", "Borrar el texto de búsqueda y mostrar todos los temas", "Clear search text and show all help topics", "Cancella il testo di ricerca e mostra tutti gli argomenti", "Limpar o texto de pesquisa e mostrar todos os tópicos");

            // Diálogos de perfil y contraseña
            R("LocTipPerfilNombre", "Introduce el nombre y apellidos visibles en la aplicación", "Enter the full name displayed in the app", "Inserisci nome e cognome visualizzati nell'app", "Introduza o nome completo apresentado na aplicação");
            R("LocTipPerfilUsuario", "Introduce el identificador de usuario sin espacios", "Enter the account username without spaces", "Inserisci il nome utente senza spazi", "Introduza o nome de utilizador sem espaços");
            R("LocTipPassActual", "Introduce tu contraseña de acceso actual", "Enter your current access password", "Inserisci la password di accesso attuale", "Introduza a sua palavra-passe de acesso atual");
            R("LocTipPassNueva", "Introduce la nueva contraseña (mínimo 4 caracteres)", "Enter the new password (minimum 4 characters)", "Inserisci la nuova password (minimo 4 caratteri)", "Introduza a nova palavra-passe (mínimo 4 caracteres)");
            R("LocTipPassConfirmar", "Vuelve a escribir la nueva contraseña para confirmarla", "Re-type the new password to confirm it", "Digita nuovamente la nuova password per confermarla", "Volte a escrever a nova palavra-passe para confirmar");
            R("LocTipPassMostrar", "Mostrar u ocultar el texto de las contraseñas", "Show or hide password characters", "Mostra o nascondi il testo delle password", "Mostrar ou ocultar os caracteres das palavras-passe");

            // Formulario Reserva
            R("LocTipFormResNombre", "Nombre y apellidos del cliente titular de la reserva", "Full name of the guest making the booking", "Nome e cognome dell'ospite titolare", "Nome completo do cliente titular da reserva");
            R("LocTipFormResTelefono", "Teléfono de contacto del cliente (obligatorio)", "Guest contact phone number (required)", "Numero di telefono dell'ospite (obbligatorio)", "Número de telefone de contacto do cliente (obrigatório)");
            R("LocTipFormResEmail", "Correo electrónico de contacto del cliente (opcional)", "Guest email address (optional)", "Indirizzo e-mail dell'ospite (opzionale)", "Endereço de email do cliente (opcional)");
            R("LocTipFormResAloj", "Seleccionar la parcela o bungalow asignado", "Select the assigned pitch or bungalow", "Seleziona la piazzola o il bungalow assegnato", "Selecionar a parcela ou bungalow atribuído");
            R("LocTipFormResOcupantes", "Indicar el número total de personas de la estancia", "Specify the total number of guests for the stay", "Indica il numero totale di ospiti per il soggiorno", "Indicar o número total de hóspedes da estadia");
            R("LocTipFormResEntrada", "Seleccionar la fecha de llegada (check-in)", "Select the check-in date", "Seleziona la data di arrivo (check-in)", "Selecionar a data de chegada (check-in)");
            R("LocTipFormResSalida", "Seleccionar la fecha de salida (check-out)", "Select the check-out date", "Seleziona la data di partenza (check-out)", "Selecionar a data de saída (check-out)");
            R("LocTipFormResHoraEntrada", "Seleccionar la hora aproximada de llegada (opcional)", "Select estimated check-in time (optional)", "Seleziona l'orario previsto di arrivo (opzionale)", "Selecionar a hora prevista de chegada (opcional)");
            R("LocTipFormResHoraSalida", "Seleccionar la hora aproximada de salida (opcional)", "Select estimated check-out time (optional)", "Seleziona l'orario previsto di partenza (opzionale)", "Selecionar a hora prevista de saída (opcional)");
            R("LocTipFormResObs", "Anotar observaciones adicionales sobre la reserva", "Add any extra notes about this booking", "Aggiungi note aggiuntive sulla prenotazione", "Registar observações adicionais sobre a reserva");
            R("LocTipFormResSolicitud", "Marcar o desmarcar esta preferencia especial para la estancia", "Toggle this special preference for the stay", "Attiva o disattiva questa preferenza speciale per il soggiorno", "Ativar ou desativar esta preferência especial para a estadia");
            R("LocTipFormResGuardar", "Validar datos y guardar la reserva", "Validate details and save the booking", "Convalida i dati e salva la prenotazione", "Validar os dados e guardar a reserva");

            // Formulario Parcela
            R("LocTipFormParcTamano", "Superficie útil de la parcela en metros cuadrados", "Usable pitch area in square meters", "Superficie della piazzola in metri quadrati", "Área útil da parcela em metros quadrados");
            R("LocTipFormParcPrecio", "Tarifa por noche en euros para esta temporada", "Nightly rate in euros for this season", "Tariffa a notte in euro per questa stagione", "Tarifa por noite em euros para esta época");
            R("LocTipFormParcDistancia", "Distancia aproximada a pie (ej. 80 m (1 min a pie))", "Approximate walking distance (e.g., 80 m (1 min walk))", "Distanza approssimativa a piedi (es. 80 m (1 min a piedi))", "Distância aproximada a pé (ex. 80 m (1 min a pé))");
            R("LocTipFormParcCarac", "Indicar si la parcela incluye este equipamiento o servicio", "Indicate whether the pitch includes this service or feature", "Indica se la piazzola include questa dotazione", "Indicar se a parcela inclui este equipamento ou serviço");
            R("LocTipFormParcGuardar", "Validar datos y guardar la parcela", "Validate details and save the pitch", "Convalida i dati e salva la piazzola", "Validar os dados e guardar a parcela");

            // Formulario Bungalow
            R("LocTipFormBungCodigo", "Código identificador único del bungalow (ej. B-03)", "Unique identifier code for the bungalow (e.g., B-03)", "Codice identificativo univoco del bungalow (es. B-03)", "Código identificador único do bungalow (ex. B-03)");
            R("LocTipFormBungNombre", "Nombre descriptivo del bungalow", "Descriptive name of the bungalow", "Nome descrittivo del bungalow", "Nome descritivo do bungalow");
            R("LocTipFormBungTamano", "Superficie total del bungalow en metros cuadrados", "Total area of the bungalow in square meters", "Superficie totale del bungalow in metri quadrati", "Área total do bungalow em metros quadrados");
            R("LocTipFormBungCap", "Número máximo de huéspedes admitidos", "Maximum number of allowed guests", "Numero massimo di ospiti ammessi", "Número máximo de hóspedes permitidos");
            R("LocTipFormBungPrecio", "Tarifa base por noche en euros", "Base nightly rate in euros", "Tariffa base a notte in euro", "Tarifa base por noite em euros");
            R("LocTipFormBungDesc", "Descripción detallada del bungalow y sus estancias", "Detailed description of the bungalow and rooms", "Descrizione dettagliata del bungalow e degli ambienti", "Descrição detalhada do bungalow e das suas divisões");
            R("LocTipFormBungEquip", "Indicar si este equipamiento está incluido en el bungalow", "Indicate whether this equipment is included in the bungalow", "Indica se questa dotazione è inclusa nel bungalow", "Indicar se este equipamento está incluído no bungalow");
            R("LocTipFormBungAddFotos", "Seleccionar una o varias imágenes desde tu equipo", "Select one or more photos from your computer", "Seleziona una o più foto dal tuo computer", "Selecionar uma ou mais fotografias do seu computador");
            R("LocTipFormBungDelFoto", "Eliminar la fotografía seleccionada de la lista", "Remove the selected photo from the list", "Rimuovi la foto selezionata dall'elenco", "Remover a fotografia selecionada da lista");
            R("LocTipFormBungGuardar", "Validar datos y guardar el bungalow", "Validate details and save the bungalow", "Convalida i dati e salva il bungalow", "Validar os dados e guardar o bungalow");

            // Formulario Empleado
            R("LocTipFormEmpSelFoto", "Elegir una fotografía de perfil desde el ordenador", "Choose a profile photo from your computer", "Scegli una foto profilo dal computer", "Escolher uma fotografia de perfil do computador");
            R("LocTipFormEmpQuitarFoto", "Quitar la fotografía actual y usar el icono predeterminado", "Remove the current photo and restore the default icon", "Rimuovi la foto attuale e ripristina l'icona predefinita", "Remover a fotografia atual e restaurar o ícone predefinido");
            R("LocTipFormEmpNombre", "Nombre del empleado (obligatorio)", "Staff member's first name (required)", "Nome del dipendente (obbligatorio)", "Nome próprio do funcionário (obrigatório)");
            R("LocTipFormEmpApellidos", "Apellidos del empleado (obligatorio)", "Staff member's last name (required)", "Cognome del dipendente (obbligatorio)", "Apelido do funcionário (obrigatório)");
            R("LocTipFormEmpFuncion", "Seleccionar la función principal (Guía o Monitor)", "Select the primary role (Guide or Instructor)", "Seleziona il ruolo principale (Guida o Istruttore)", "Selecionar a função principal (Guia ou Monitor)");
            R("LocTipFormEmpDisp", "Seleccionar el estado de disponibilidad del empleado", "Select the staff member's availability status", "Seleziona lo stato di disponibilità del dipendente", "Selecionar o estado de disponibilidade do funcionário");
            R("LocTipFormEmpTel", "Teléfono de contacto del empleado (obligatorio)", "Staff contact phone number (required)", "Telefono di contatto del dipendente (obbligatorio)", "Telefone de contacto do funcionário (obrigatório)");
            R("LocTipFormEmpEmail", "Correo electrónico del empleado (obligatorio)", "Staff email address (required)", "Indirizzo e-mail del dipendente (obbligatorio)", "Email do funcionário (obrigatório)");
            R("LocTipFormEmpIdioma", "Marcar o desmarcar este idioma hablado por el empleado", "Toggle this spoken language for the staff member", "Attiva o disattiva questa lingua parlata dal dipendente", "Ativar ou desativar este idioma falado pelo funcionário");
            R("LocTipFormEmpOtrosIdiomas", "Especificar otros idiomas adicionales separados por comas", "Specify additional spoken languages separated by commas", "Specifica altre lingue parlate separate da virgole", "Especificar outros idiomas adicionais separados por vírgulas");
            R("LocTipFormEmpFormacion", "Indicar la titulación o formación del empleado", "Specify the staff member's training or qualifications", "Indica la formazione o qualifica del dipendente", "Indicar a formação ou habilitações do funcionário");
            R("LocTipFormEmpRestricciones", "Anotar restricciones horarias o de días disponibles", "Note any schedule or day restrictions", "Annota eventuali restrizioni di orario o giorni", "Registar restrições de horário ou dias disponíveis");
            R("LocTipFormEmpGuardar", "Validar datos y guardar el empleado", "Validate details and save the staff member", "Convalida i dati e salva il dipendente", "Validar os dados e guardar o funcionário");

            // Formulario Actividad
            R("LocTipFormActNombre", "Nombre identificador de la actividad", "Activity name", "Nome dell'attività", "Nome da atividade");
            R("LocTipFormActArea", "Seleccionar o escribir el área del camping donde se realiza", "Select or enter the resort area where it takes place", "Seleziona o inserisci l'area del campeggio", "Selecionar ou escrever a área do parque onde se realiza");
            R("LocTipFormActDesc", "Descripción detallada del desarrollo de la actividad", "Detailed description of the activity", "Descrizione dettagliata dell'attività", "Descrição detalhada da atividade");
            R("LocTipFormActDest", "Seleccionar el grupo de edad destinatario de la actividad", "Select the target age group for the activity", "Seleziona la fascia d'età destinataria dell'attività", "Selecionar o grupo etário destinatário da atividade");
            R("LocTipFormActDia", "Marcar si la actividad se imparte este día de la semana", "Check if the activity takes place on this day of the week", "Seleziona se l'attività si svolge in questo giorno", "Marcar se a atividade decorre neste dia da semana");
            R("LocTipFormActCupoMin", "Número mínimo de participantes para realizar la actividad", "Minimum number of participants required", "Numero minimo di partecipanti richiesti", "Número mínimo de participantes necessário");
            R("LocTipFormActCupoMax", "Aforo máximo permitido en la actividad", "Maximum allowed participants", "Numero massimo di partecipanti ammessi", "Lotação máxima permitida na atividade");
            R("LocTipFormActPrecioHora", "Tarifa por hora en euros", "Hourly price in euros", "Prezzo orario in euro", "Preço por hora em euros");
            R("LocTipFormActPrecioMes", "Tarifa mensual en euros o 0 si no aplica", "Monthly price in euros or 0 if not applicable", "Prezzo mensile in euro o 0 se non applicabile", "Preço mensal em euros ou 0 se não aplicável");
            R("LocTipFormActMateriales", "Listar el material o equipamiento necesario para la actividad", "List required equipment or supplies for the activity", "Elenca attrezzature o materiali necessari per l'attività", "Listar o material ou equipamento necessário para a atividade");
            R("LocTipFormActGuardar", "Validar datos y guardar la actividad", "Validate details and save the activity", "Convalida i dati e salva l'attività", "Validar os dados e guardar a atividade");
        }
    }
}
