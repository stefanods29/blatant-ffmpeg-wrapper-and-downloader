namespace FFmpegStudio.Localization;

public static partial class AppLanguage
{
    // Each entry lists Spanish, French, German, Italian, and Portuguese in that order.
    private static readonly Dictionary<string, Translation> Translations = new(StringComparer.Ordinal)
    {
        // Navigation and workspaces
        ["Convert"] = new("Convertir", "Convertir", "Konvertieren", "Converti", "Converter"),
        ["Download"] = new("Descargar", "Télécharger", "Herunterladen", "Scarica", "Baixar"),
        ["Tools"] = new("Herramientas", "Outils", "Werkzeuge", "Strumenti", "Ferramentas"),
        ["Command"] = new("Comando", "Commande", "Befehl", "Comando", "Comando"),
        ["Command editor"] = new("Editor de comandos", "Éditeur de commandes", "Befehlseditor", "Editor dei comandi", "Editor de comandos"),
        ["Media info"] = new("Información del medio", "Infos du média", "Medieninfo", "Info multimediali", "Informações de mídia"),
        ["Media inspector"] = new("Inspector de medios", "Inspecteur de médias", "Medienanalyse", "Analisi multimediale", "Inspetor de mídia"),
        ["Reference"] = new("Referencia", "Référence", "Referenz", "Riferimento", "Referência"),
        ["FFmpeg reference"] = new("Referencia de FFmpeg", "Référence FFmpeg", "FFmpeg-Referenz", "Riferimento FFmpeg", "Referência do FFmpeg"),
        ["Appearance"] = new("Apariencia", "Apparence", "Darstellung", "Aspetto", "Aparência"),
        ["Tool settings"] = new("Configurar herramientas", "Paramètres des outils", "Werkzeugeinstellungen", "Impostazioni strumenti", "Configurar ferramentas"),
        ["Choose or drop files, then pick the formats you want to save."] = new(
            "Selecciona o suelta archivos y elige los formatos de salida.",
            "Sélectionnez ou déposez des fichiers, puis choisissez les formats de sortie.",
            "Dateien auswählen oder ablegen und anschließend die Ausgabeformate wählen.",
            "Scegli o trascina i file, quindi seleziona i formati di uscita.",
            "Selecione ou solte arquivos e escolha os formatos de saída."),
        ["Paste links and choose how to save them."] = new(
            "Pega enlaces y elige cómo guardarlos.",
            "Collez les liens et choisissez comment les enregistrer.",
            "Links einfügen und auswählen, wie sie gespeichert werden.",
            "Incolla i link e scegli come salvarli.",
            "Cole os links e escolha como salvá-los."),
        ["Run FFmpeg or FFprobe with your own arguments."] = new(
            "Ejecuta FFmpeg o FFprobe con tus propios argumentos.",
            "Exécutez FFmpeg ou FFprobe avec vos propres arguments.",
            "FFmpeg oder FFprobe mit eigenen Argumenten ausführen.",
            "Esegui FFmpeg o FFprobe con i tuoi argomenti.",
            "Execute o FFmpeg ou o FFprobe com seus próprios argumentos."),
        ["Read a file’s streams, metadata, chapters, and container details."] = new(
            "Consulta los flujos, metadatos, capítulos y detalles del contenedor de un archivo.",
            "Consultez les flux, les métadonnées, les chapitres et les détails du conteneur d’un fichier.",
            "Streams, Metadaten, Kapitel und Containerdetails einer Datei anzeigen.",
            "Consulta i flussi, i metadati, i capitoli e i dettagli del contenitore di un file.",
            "Consulte os fluxos, metadados, capítulos e detalhes do contêiner de um arquivo."),
        ["Browse the features and options in your installed build."] = new(
            "Consulta las funciones y opciones de la versión instalada.",
            "Parcourez les fonctionnalités et options de la version installée.",
            "Funktionen und Optionen der installierten Version durchsuchen.",
            "Esplora le funzionalità e le opzioni della versione installata.",
            "Consulte os recursos e opções da versão instalada."),
        ["Change the theme, typography, and layout."] = new(
            "Cambia el tema, la tipografía y la disposición.",
            "Modifiez le thème, la typographie et la disposition.",
            "Design, Schrift und Anordnung ändern.",
            "Cambia il tema, la tipografia e la disposizione.",
            "Altere o tema, a tipografia e o layout."),
        ["Drag a panel by its title to dock or float it. Drag dividers to resize."] = new(
            "Arrastra el título de un panel para acoplarlo o dejarlo flotante. Arrastra los separadores para cambiar su tamaño.",
            "Faites glisser le titre d’un panneau pour l’ancrer ou le détacher. Faites glisser les séparateurs pour le redimensionner.",
            "Ein Fenster am Titel ziehen, um es anzudocken oder zu lösen. Trennleisten ziehen, um die Größe zu ändern.",
            "Trascina il titolo di un pannello per agganciarlo o renderlo mobile. Trascina i divisori per ridimensionarlo.",
            "Arraste o título de um painel para acoplá-lo ou deixá-lo flutuante. Arraste os divisores para redimensioná-lo."),

        // Installed FFmpeg formats
        ["Format"] = new("Formato", "Format", "Format", "Formato", "Formato"),
        ["Formats"] = new("Formatos", "Formats", "Formate", "Formati", "Formatos"),
        ["Formats ({0})"] = new("Formatos ({0})", "Formats ({0})", "Formate ({0})", "Formati ({0})", "Formatos ({0})"),
        ["FFmpeg formats"] = new("Formatos de FFmpeg", "Formats FFmpeg", "FFmpeg-Formate", "Formati FFmpeg", "Formatos do FFmpeg"),
        ["Installed FFmpeg formats"] = new(
            "Formatos de FFmpeg instalados", "Formats FFmpeg installés", "Installierte FFmpeg-Formate", "Formati FFmpeg installati", "Formatos instalados do FFmpeg"),
        ["Browse file formats and choose an output for Convert."] = new(
            "Explora los formatos de archivo y elige uno para convertir.",
            "Parcourez les formats de fichiers et choisissez un format de conversion.",
            "Dateiformate durchsuchen und ein Ausgabeformat für die Konvertierung wählen.",
            "Esplora i formati di file e scegli un formato di conversione.",
            "Explore os formatos de arquivo e escolha um formato de conversão."),
        ["Search formats"] = new("Buscar formatos", "Rechercher des formats", "Formate suchen", "Cerca formati", "Buscar formatos"),
        ["Refresh formats"] = new("Actualizar formatos", "Actualiser les formats", "Formate aktualisieren", "Aggiorna formati", "Atualizar formatos"),
        ["All formats"] = new("Todos los formatos", "Tous les formats", "Alle Formate", "Tutti i formati", "Todos os formatos"),
        ["Show all installed formats"] = new(
            "Mostrar todos los formatos instalados", "Afficher tous les formats installés", "Alle installierten Formate anzeigen",
            "Mostra tutti i formati installati", "Mostrar todos os formatos instalados"),
        ["Video"] = new("Video", "Vidéo", "Video", "Video", "Vídeo"),
        ["Audio"] = new("Audio", "Audio", "Audio", "Audio", "Áudio"),
        ["Image"] = new("Imagen", "Image", "Bild", "Immagine", "Imagem"),
        ["Images"] = new("Imágenes", "Images", "Bilder", "Immagini", "Imagens"),
        ["Subtitles"] = new("Subtítulos", "Sous-titres", "Untertitel", "Sottotitoli", "Legendas"),
        ["Data and other"] = new("Datos y otros", "Données et autres", "Daten und Sonstiges", "Dati e altro", "Dados e outros"),
        ["Device"] = new("Dispositivo", "Périphérique", "Gerät", "Dispositivo", "Dispositivo"),
        ["Extensions"] = new("Extensiones", "Extensions", "Dateiendungen", "Estensioni", "Extensões"),
        ["No file extension reported"] = new(
            "No se indica una extensión de archivo", "Aucune extension de fichier indiquée", "Keine Dateiendung angegeben",
            "Nessuna estensione di file indicata", "Nenhuma extensão de arquivo informada"),
        ["Select a format from the list."] = new(
            "Selecciona un formato de la lista.", "Sélectionnez un format dans la liste.", "Ein Format aus der Liste wählen.",
            "Seleziona un formato dall’elenco.", "Selecione um formato da lista."),
        ["Read only"] = new("Solo lectura", "Lecture seule", "Nur lesen", "Sola lettura", "Somente leitura"),
        ["Write only"] = new("Solo escritura", "Écriture seule", "Nur schreiben", "Sola scrittura", "Somente gravação"),
        ["Read and write"] = new("Lectura y escritura", "Lecture et écriture", "Lesen und schreiben", "Lettura e scrittura", "Leitura e gravação"),
        ["Convert to this format"] = new(
            "Convertir a este formato", "Convertir dans ce format", "In dieses Format konvertieren", "Converti in questo formato", "Converter neste formato"),
        ["Reported by the active FFmpeg build"] = new(
            "Información de la versión activa de FFmpeg", "Informations fournies par la version active de FFmpeg",
            "Angaben der aktiven FFmpeg-Version", "Informazioni dalla versione di FFmpeg in uso", "Informações da versão ativa do FFmpeg"),
        ["No matching formats"] = new(
            "No hay formatos que coincidan", "Aucun format correspondant", "Keine passenden Formate", "Nessun formato corrispondente", "Nenhum formato correspondente"),
        ["Loading formats…"] = new("Cargando formatos…", "Chargement des formats…", "Formate werden geladen…", "Caricamento dei formati…", "Carregando formatos…"),
        ["Choose an FFmpeg executable in Tools to list its formats."] = new(
            "Elige un ejecutable de FFmpeg en Herramientas para ver sus formatos.",
            "Choisissez un exécutable FFmpeg dans Outils pour afficher ses formats.",
            "Unter Werkzeuge eine FFmpeg-Programmdatei auswählen, um deren Formate anzuzeigen.",
            "Scegli un eseguibile FFmpeg in Strumenti per elencarne i formati.",
            "Escolha um executável do FFmpeg em Ferramentas para listar seus formatos."),
        ["The installed build can only read this format."] = new(
            "La versión instalada solo puede leer este formato.",
            "La version installée peut uniquement lire ce format.",
            "Die installierte Version kann dieses Format nur lesen.",
            "La versione installata può solo leggere questo formato.",
            "A versão instalada só consegue ler este formato."),
        ["This format needs additional FFmpeg arguments."] = new(
            "Este formato requiere argumentos adicionales de FFmpeg.",
            "Ce format nécessite des arguments FFmpeg supplémentaires.",
            "Dieses Format erfordert zusätzliche FFmpeg-Argumente.",
            "Questo formato richiede argomenti aggiuntivi di FFmpeg.",
            "Este formato exige argumentos adicionais do FFmpeg."),
        ["Some formats need specific streams or extra options."] = new(
            "Algunos formatos requieren flujos específicos u opciones adicionales.",
            "Certains formats nécessitent des flux spécifiques ou des options supplémentaires.",
            "Einige Formate erfordern bestimmte Streams oder zusätzliche Optionen.",
            "Alcuni formati richiedono flussi specifici o opzioni aggiuntive.",
            "Alguns formatos exigem fluxos específicos ou opções adicionais."),
        ["Could not read FFmpeg's formats."] = new(
            "No se pudieron consultar los formatos de FFmpeg.",
            "Impossible de lire les formats FFmpeg.",
            "FFmpeg-Formate konnten nicht gelesen werden.",
            "Impossibile leggere i formati di FFmpeg.",
            "Não foi possível consultar os formatos do FFmpeg."),

        // Shared controls and conversion
        ["Convert video"] = new("Convertir video", "Convertir une vidéo", "Video konvertieren", "Converti video", "Converter vídeo"),
        ["Convert audio"] = new("Convertir audio", "Convertir un fichier audio", "Audio konvertieren", "Converti audio", "Converter áudio"),
        ["Convert images"] = new("Convertir imágenes", "Convertir des images", "Bilder konvertieren", "Converti immagini", "Converter imagens"),
        ["Convert subtitles"] = new("Convertir subtítulos", "Convertir des sous-titres", "Untertitel konvertieren", "Converti sottotitoli", "Converter legendas"),
        ["Convert data"] = new("Convertir datos", "Convertir des données", "Daten konvertieren", "Converti dati", "Converter dados"),
        ["Choose a video file and an output format."] = new(
            "Elige un archivo de video y un formato de salida.",
            "Choisissez un fichier vidéo et un format de sortie.",
            "Eine Videodatei und ein Ausgabeformat wählen.",
            "Scegli un file video e un formato di uscita.",
            "Escolha um arquivo de vídeo e um formato de saída."),
        ["Choose an audio or video file and an audio output format."] = new(
            "Elige un archivo de audio o video y un formato de salida de audio.",
            "Choisissez un fichier audio ou vidéo et un format de sortie audio.",
            "Eine Audio- oder Videodatei und ein Audio-Ausgabeformat wählen.",
            "Scegli un file audio o video e un formato audio di uscita.",
            "Escolha um arquivo de áudio ou vídeo e um formato de saída de áudio."),
        ["Choose an image or video file and an image output format."] = new(
            "Elige una imagen o un video y un formato de salida de imagen.",
            "Choisissez un fichier image ou vidéo et un format de sortie d’image.",
            "Eine Bild- oder Videodatei und ein Bild-Ausgabeformat wählen.",
            "Scegli un’immagine o un file video e un formato di uscita per l’immagine.",
            "Escolha um arquivo de imagem ou vídeo e um formato de saída de imagem."),
        ["Choose a subtitle file or a video with a subtitle track."] = new(
            "Elige un archivo de subtítulos o un video con una pista de subtítulos.",
            "Choisissez un fichier de sous-titres ou une vidéo avec une piste de sous-titres.",
            "Eine Untertiteldatei oder ein Video mit Untertitelspur wählen.",
            "Scegli un file di sottotitoli o un video con una traccia di sottotitoli.",
            "Escolha um arquivo de legendas ou um vídeo com uma faixa de legendas."),
        ["Choose a source file and a data output format."] = new(
            "Elige un archivo de origen y un formato de salida de datos.",
            "Choisissez un fichier source et un format de sortie de données.",
            "Eine Quelldatei und ein Datenausgabeformat wählen.",
            "Scegli un file sorgente e un formato di uscita per i dati.",
            "Escolha um arquivo de origem e um formato de saída de dados."),
        ["Choose a location to save the converted file."] = new(
            "Elige dónde guardar el archivo convertido.",
            "Choisissez où enregistrer le fichier converti.",
            "Einen Speicherort für die konvertierte Datei wählen.",
            "Scegli dove salvare il file convertito.",
            "Escolha onde salvar o arquivo convertido."),
        ["Choose an FFmpeg executable in Tools to list the available output formats."] = new(
            "Elige un ejecutable de FFmpeg en Herramientas para ver los formatos de salida disponibles.",
            "Choisissez un exécutable FFmpeg dans Outils pour afficher les formats de sortie disponibles.",
            "Unter Werkzeuge eine FFmpeg-Programmdatei auswählen, um die verfügbaren Ausgabeformate anzuzeigen.",
            "Scegli un eseguibile FFmpeg in Strumenti per visualizzare i formati di uscita disponibili.",
            "Escolha um executável do FFmpeg em Ferramentas para listar os formatos de saída disponíveis."),
        ["No guided output formats are available for this file type."] = new(
            "No hay formatos de salida preconfigurados para este tipo de archivo.",
            "Aucun format de sortie prédéfini n’est disponible pour ce type de fichier.",
            "Für diesen Dateityp sind keine vorkonfigurierten Ausgabeformate verfügbar.",
            "Non ci sono formati di uscita preconfigurati per questo tipo di file.",
            "Não há formatos de saída predefinidos para este tipo de arquivo."),
        ["More formats in FFmpeg reference"] = new(
            "Más formatos en la referencia de FFmpeg", "Autres formats dans la référence FFmpeg", "Weitere Formate in der FFmpeg-Referenz",
            "Altri formati nel riferimento FFmpeg", "Mais formatos na referência do FFmpeg"),
        ["Browse…"] = new("Examinar…", "Parcourir…", "Durchsuchen…", "Sfoglia…", "Procurar…"),
        ["Clear"] = new("Limpiar", "Effacer", "Leeren", "Pulisci", "Limpar"),
        ["Copy"] = new("Copiar", "Copier", "Kopieren", "Copia", "Copiar"),
        ["Close"] = new("Cerrar", "Fermer", "Schließen", "Chiudi", "Fechar"),
        ["Cancel"] = new("Cancelar", "Annuler", "Abbrechen", "Annulla", "Cancelar"),
        ["Save"] = new("Guardar", "Enregistrer", "Speichern", "Salva", "Salvar"),
        ["Stop"] = new("Detener", "Arrêter", "Stoppen", "Arresta", "Parar"),
        ["Ready"] = new("Listo", "Prêt", "Bereit", "Pronto", "Pronto"),
        ["Input file"] = new("Archivo de entrada", "Fichier d’entrée", "Eingabedatei", "File di ingresso", "Arquivo de entrada"),
        ["Choose files…"] = new("Elegir archivos…", "Choisir des fichiers…", "Dateien auswählen…", "Scegli file…", "Escolher arquivos…"),
        ["Choose files"] = new("Elegir archivos", "Choisir des fichiers", "Dateien auswählen", "Scegli file", "Escolher arquivos"),
        ["Output type"] = new("Tipo de salida", "Type de sortie", "Ausgabetyp", "Tipo di uscita", "Tipo de saída"),
        ["Output format"] = new("Formato de salida", "Format de sortie", "Ausgabeformat", "Formato di uscita", "Formato de saída"),
        ["Save as"] = new("Guardar como", "Enregistrer sous", "Speichern unter", "Salva con nome", "Salvar como"),
        ["Browse for output file"] = new(
            "Buscar archivo de salida", "Parcourir pour choisir le fichier de sortie", "Ausgabedatei suchen", "Cerca il file di uscita", "Procurar o arquivo de saída"),
        ["More options"] = new("Más opciones", "Plus d’options", "Weitere Optionen", "Altre opzioni", "Mais opções"),
        ["Start time"] = new("Tiempo de inicio", "Temps de début", "Startzeit", "Tempo di inizio", "Tempo inicial"),
        ["Duration"] = new("Duración", "Durée", "Dauer", "Durata", "Duração"),
        ["Optional. Enter seconds or hh:mm:ss."] = new(
            "Opcional. Escribe los segundos o usa hh:mm:ss.",
            "Facultatif. Saisissez des secondes ou utilisez hh:mm:ss.",
            "Optional. Sekunden oder hh:mm:ss eingeben.",
            "Facoltativo. Inserisci i secondi o usa hh:mm:ss.",
            "Opcional. Digite os segundos ou use hh:mm:ss."),
        ["Video filters"] = new("Filtros de video", "Filtres vidéo", "Videofilter", "Filtri video", "Filtros de vídeo"),
        ["A filter chain such as scale=1280:-2 or fps=30."] = new(
            "Una cadena de filtros como scale=1280:-2 o fps=30.",
            "Une chaîne de filtres comme scale=1280:-2 ou fps=30.",
            "Eine Filterkette wie scale=1280:-2 oder fps=30.",
            "Una catena di filtri come scale=1280:-2 o fps=30.",
            "Uma cadeia de filtros como scale=1280:-2 ou fps=30."),
        ["Additional output arguments"] = new(
            "Argumentos de salida adicionales", "Arguments de sortie supplémentaires", "Zusätzliche Ausgabeargumente",
            "Argomenti di uscita aggiuntivi", "Argumentos adicionais de saída"),
        ["Arguments are inserted before the output file."] = new(
            "Los argumentos se insertan antes del archivo de salida.",
            "Les arguments sont insérés avant le fichier de sortie.",
            "Die Argumente werden vor der Ausgabedatei eingefügt.",
            "Gli argomenti vengono inseriti prima del file di uscita.",
            "Os argumentos são inseridos antes do arquivo de saída."),
        ["Overwrite existing output"] = new(
            "Sobrescribir el archivo de salida", "Écraser la sortie existante", "Vorhandene Ausgabedatei überschreiben",
            "Sovrascrivi il file di uscita esistente", "Sobrescrever o arquivo de saída existente"),
        ["Show command preview"] = new(
            "Mostrar vista previa del comando", "Afficher l’aperçu de la commande", "Befehlsvorschau anzeigen",
            "Mostra l’anteprima del comando", "Mostrar prévia do comando"),
        ["Hide command preview"] = new(
            "Ocultar vista previa del comando", "Masquer l’aperçu de la commande", "Befehlsvorschau ausblenden",
            "Nascondi l’anteprima del comando", "Ocultar prévia do comando"),
        ["Command preview"] = new("Vista previa del comando", "Aperçu de la commande", "Befehlsvorschau", "Anteprima del comando", "Prévia do comando"),
        ["Generated FFmpeg command"] = new(
            "Comando de FFmpeg generado", "Commande FFmpeg générée", "Generierter FFmpeg-Befehl", "Comando FFmpeg generato", "Comando do FFmpeg gerado"),
        ["Copy generated command"] = new(
            "Copiar el comando generado", "Copier la commande générée", "Generierten Befehl kopieren", "Copia il comando generato", "Copiar o comando gerado"),
        ["Choose a file and the format you want to save."] = new(
            "Elige un archivo y el formato en el que quieres guardarlo.",
            "Choisissez un fichier et son format de sortie.",
            "Eine Datei und das gewünschte Ausgabeformat wählen.",
            "Scegli un file e il formato in cui salvarlo.",
            "Escolha um arquivo e o formato de saída."),
        ["Drop files here to add them to Convert."] = new(
            "Suelta archivos aquí para añadirlos a la conversión.",
            "Déposez les fichiers ici pour les convertir.",
            "Dateien hier ablegen, um sie zur Konvertierung hinzuzufügen.",
            "Trascina qui i file da convertire.",
            "Solte arquivos aqui para adicioná-los à conversão."),
        ["Open in editor"] = new("Abrir en el editor", "Ouvrir dans l’éditeur", "Im Editor öffnen", "Apri nell’editor", "Abrir no editor"),
        ["Convert file"] = new("Convertir archivo", "Convertir le fichier", "Datei konvertieren", "Converti file", "Converter arquivo"),
        ["Each queued file uses its selected format. Commands appear in Activity during the batch."] = new(
            "Cada archivo en cola usa el formato seleccionado. Durante la conversión, los comandos aparecen en Actividad.",
            "Chaque fichier en file d’attente utilise le format sélectionné. Les commandes s’affichent dans Activité pendant la conversion.",
            "Jede Datei in der Warteschlange verwendet das ausgewählte Format. Die Befehle erscheinen während der Konvertierung unter Aktivität.",
            "Ogni file in coda usa il formato selezionato. Durante la conversione i comandi sono visibili in Attività.",
            "Cada arquivo na fila usa o formato selecionado. Durante a conversão, os comandos aparecem em Atividade."),
        ["Enter a filename with the extension you want. Add FFmpeg arguments under More options if needed."] = new(
            "Escribe un nombre de archivo con la extensión deseada. Añade argumentos de FFmpeg en Más opciones si los necesitas.",
            "Saisissez un nom de fichier avec l’extension souhaitée. Si nécessaire, ajoutez des arguments FFmpeg dans Plus d’options.",
            "Einen Dateinamen mit der gewünschten Endung eingeben. Bei Bedarf unter Weitere Optionen FFmpeg-Argumente hinzufügen.",
            "Inserisci un nome di file con l’estensione desiderata. Se necessario, aggiungi argomenti FFmpeg in Altre opzioni.",
            "Digite um nome de arquivo com a extensão desejada. Se necessário, adicione argumentos do FFmpeg em Mais opções."),
        ["Choose media files"] = new("Elegir archivos multimedia", "Choisir des fichiers multimédias", "Mediendateien auswählen", "Scegli file multimediali", "Escolher arquivos de mídia"),
        ["Choose one or more media files. Folders are skipped."] = new(
            "Elige uno o más archivos multimedia. Se omitirán las carpetas.",
            "Choisissez un ou plusieurs fichiers multimédias. Les dossiers sont ignorés.",
            "Eine oder mehrere Mediendateien auswählen. Ordner werden übersprungen.",
            "Scegli uno o più file multimediali. Le cartelle verranno ignorate.",
            "Escolha um ou mais arquivos de mídia. As pastas serão ignoradas."),
        ["Skipped {0} folder(s) or unavailable files."] = new(
            "Se omitieron {0} carpetas o archivos no disponibles.",
            "{0} dossiers ou fichiers indisponibles ignorés.",
            "{0} Ordner oder nicht verfügbare Dateien übersprungen.",
            "{0} cartelle o file non disponibili ignorati.",
            "{0} pastas ou arquivos indisponíveis foram ignorados."),
        ["Those files are already in the conversion queue."] = new(
            "Esos archivos ya están en la cola de conversión.",
            "Ces fichiers sont déjà dans la file de conversion.",
            "Diese Dateien befinden sich bereits in der Konvertierungswarteschlange.",
            "Questi file sono già nella coda di conversione.",
            "Esses arquivos já estão na fila de conversão."),

        // Download
        ["Media links"] = new("Enlaces multimedia", "Liens multimédias", "Medienlinks", "Link multimediali", "Links de mídia"),
        ["Media link"] = new("Enlace multimedia", "Lien multimédia", "Medienlink", "Link multimediale", "Link de mídia"),
        ["Open link queue"] = new("Abrir cola de enlaces", "Ouvrir la file de liens", "Link-Warteschlange öffnen", "Apri la coda di link", "Abrir fila de links"),
        ["Paste a direct file or supported page link. Paste several links to open the queue."] = new(
            "Pega un enlace directo al archivo o a una página compatible. Pega varios enlaces para abrir la cola.",
            "Collez le lien direct vers un fichier ou une page prise en charge. Collez plusieurs liens pour ouvrir la file d’attente.",
            "Einen direkten Datei- oder einen unterstützten Seitenlink einfügen. Mehrere Links öffnen die Warteschlange.",
            "Incolla il link diretto a un file o a una pagina supportata. Incolla più link per aprire la coda.",
            "Cole o link direto de um arquivo ou de uma página compatível. Cole vários links para abrir a fila."),
        ["Media type"] = new("Tipo de medio", "Type de média", "Medientyp", "Tipo di contenuto", "Tipo de mídia"),
        ["Download output format"] = new(
            "Formato de salida de la descarga", "Format de sortie du téléchargement", "Ausgabeformat des Downloads",
            "Formato di uscita del download", "Formato de saída do download"),
        ["Save to folder"] = new("Guardar en la carpeta", "Enregistrer dans le dossier", "In Ordner speichern", "Salva nella cartella", "Salvar na pasta"),
        ["Browse for download folder"] = new(
            "Buscar carpeta de descargas", "Parcourir pour choisir le dossier de téléchargement", "Downloadordner suchen",
            "Cerca la cartella dei download", "Procurar a pasta de downloads"),
        ["Custom format options"] = new(
            "Opciones de formato personalizado", "Options du format personnalisé", "Optionen für benutzerdefiniertes Format",
            "Opzioni formato personalizzato", "Opções do formato personalizado"),
        ["Choose Custom in Output format to use these options."] = new(
            "Elige Personalizado en Formato de salida para usar estas opciones.",
            "Choisissez Personnalisé dans Format de sortie pour utiliser ces options.",
            "Unter Ausgabeformat Benutzerdefiniert auswählen, um diese Optionen zu verwenden.",
            "Scegli Personalizzato in Formato di uscita per usare queste opzioni.",
            "Escolha Personalizado em Formato de saída para usar estas opções."),
        ["File extension"] = new("Extensión de archivo", "Extension de fichier", "Dateiendung", "Estensione di file", "Extensão de arquivo"),
        ["Custom file extension"] = new(
            "Extensión de archivo personalizada", "Extension de fichier personnalisée", "Benutzerdefinierte Dateiendung",
            "Estensione di file personalizzata", "Extensão de arquivo personalizada"),
        ["An extension such as mpg or tiff."] = new(
            "Una extensión como mpg o tiff.", "Une extension comme mpg ou tiff.", "Eine Dateiendung wie mpg oder tiff.",
            "Un’estensione come mpg o tiff.", "Uma extensão como mpg ou tiff."),
        ["FFmpeg output arguments"] = new(
            "Argumentos de salida de FFmpeg", "Arguments de sortie FFmpeg", "FFmpeg-Ausgabeargumente", "Argomenti di uscita FFmpeg", "Argumentos de saída do FFmpeg"),
        ["Custom FFmpeg output arguments"] = new(
            "Argumentos de salida personalizados de FFmpeg", "Arguments de sortie FFmpeg personnalisés", "Benutzerdefinierte FFmpeg-Ausgabeargumente",
            "Argomenti di uscita FFmpeg personalizzati", "Argumentos personalizados de saída do FFmpeg"),
        ["Download media"] = new("Descargar contenido", "Télécharger le média", "Medien herunterladen", "Scarica contenuti", "Baixar mídia"),
        ["For videos, this saves a single frame."] = new(
            "En los videos se guarda un solo fotograma.", "Pour une vidéo, une seule image est enregistrée.", "Bei Videos wird ein Einzelbild gespeichert.",
            "Per i video viene salvato un solo fotogramma.", "Para vídeos, salva um único quadro."),
        ["For videos, this saves the audio track."] = new(
            "En los videos se guarda la pista de audio.", "Pour une vidéo, la piste audio est enregistrée.", "Bei Videos wird die Tonspur gespeichert.",
            "Per i video viene salvata la traccia audio.", "Para vídeos, salva a faixa de áudio."),

        // Batch conversion and download queues
        ["Open queue"] = new("Abrir cola", "Ouvrir la file", "Warteschlange öffnen", "Apri coda", "Abrir fila"),
        ["Open queue ({0})"] = new("Abrir cola ({0})", "Ouvrir la file ({0})", "Warteschlange öffnen ({0})", "Apri coda ({0})", "Abrir fila ({0})"),
        ["Clear queue"] = new("Vaciar cola", "Vider la file", "Warteschlange leeren", "Svuota coda", "Limpar fila"),
        ["Single file"] = new("Un solo archivo", "Un seul fichier", "Einzeldatei", "File singolo", "Um arquivo"),
        ["Single link"] = new("Un solo enlace", "Un seul lien", "Einzelner Link", "Link singolo", "Um link"),
        ["Conversion queue"] = new("Cola de conversión", "File de conversion", "Konvertierungswarteschlange", "Coda di conversione", "Fila de conversão"),
        ["Download queue"] = new("Cola de descargas", "File de téléchargement", "Downloadwarteschlange", "Coda dei download", "Fila de downloads"),
        ["Remove from queue"] = new("Quitar de la cola", "Retirer de la file", "Aus Warteschlange entfernen", "Rimuovi dalla coda", "Remover da fila"),
        ["Remove {0}"] = new("Quitar {0}", "Retirer {0}", "{0} entfernen", "Rimuovi {0}", "Remover {0}"),
        ["Add links"] = new("Añadir enlaces", "Ajouter des liens", "Links hinzufügen", "Aggiungi link", "Adicionar links"),
        ["Add more links…"] = new("Añadir más enlaces…", "Ajouter d’autres liens…", "Weitere Links hinzufügen…", "Aggiungi altri link…", "Adicionar mais links…"),
        ["Add more links"] = new("Añadir más enlaces", "Ajouter d’autres liens", "Weitere Links hinzufügen", "Aggiungi altri link", "Adicionar mais links"),
        ["Add files…"] = new("Añadir archivos…", "Ajouter des fichiers…", "Dateien hinzufügen…", "Aggiungi file…", "Adicionar arquivos…"),
        ["Add files to queue"] = new(
            "Añadir archivos a la cola", "Ajouter des fichiers à la file", "Dateien zur Warteschlange hinzufügen",
            "Aggiungi file alla coda", "Adicionar arquivos à fila"),
        ["Apply to all"] = new("Aplicar a todos", "Appliquer à tous", "Auf alle anwenden", "Applica a tutti", "Aplicar a todos"),
        ["Add to queue"] = new("Añadir a la cola", "Ajouter à la file", "Zur Warteschlange hinzufügen", "Aggiungi alla coda", "Adicionar à fila"),
        ["Media links (one per line)"] = new(
            "Enlaces multimedia (uno por línea)", "Liens multimédias (un par ligne)", "Medienlinks (einer pro Zeile)",
            "Link multimediali (uno per riga)", "Links de mídia (um por linha)"),
        ["Enter one HTTP or HTTPS link per line."] = new(
            "Escribe un enlace HTTP o HTTPS por línea.",
            "Saisissez un lien HTTP ou HTTPS par ligne.",
            "Einen HTTP- oder HTTPS-Link pro Zeile eingeben.",
            "Inserisci un link HTTP o HTTPS per riga.",
            "Digite um link HTTP ou HTTPS por linha."),
        ["Switch to single-link download"] = new(
            "Cambiar a descarga de un solo enlace", "Passer au téléchargement d’un seul lien",
            "Zum Download eines einzelnen Links wechseln", "Passa al download di un singolo link", "Mudar para download de um único link"),
        ["Switch to single-file conversion"] = new(
            "Cambiar a conversión de un solo archivo", "Passer à la conversion d’un seul fichier",
            "Zur Konvertierung einer Einzeldatei wechseln", "Passa alla conversione di un singolo file", "Mudar para conversão de um único arquivo"),
        ["Save to folder (required)"] = new(
            "Guardar en carpeta (obligatorio)", "Dossier de destination (obligatoire)", "Zielordner (erforderlich)",
            "Cartella di destinazione (obbligatoria)", "Salvar na pasta (obrigatório)"),
        ["Output folder (optional)"] = new(
            "Carpeta de salida (opcional)", "Dossier de sortie (facultatif)", "Ausgabeordner (optional)",
            "Cartella di uscita (facoltativa)", "Pasta de saída (opcional)"),
        ["Choose a folder to save the downloads."] = new(
            "Elige una carpeta para guardar las descargas.",
            "Choisissez un dossier où enregistrer les téléchargements.",
            "Einen Ordner zum Speichern der Downloads auswählen.",
            "Scegli una cartella in cui salvare i download.",
            "Escolha uma pasta para salvar os downloads."),
        ["Leave blank to save beside each source file."] = new(
            "Déjalo en blanco para guardar junto a cada archivo de origen.",
            "Laissez vide pour enregistrer les résultats à côté des fichiers sources.",
            "Leer lassen, um die Ausgabedateien neben den Quelldateien zu speichern.",
            "Lascia vuoto per salvare accanto a ogni file di origine.",
            "Deixe em branco para salvar ao lado de cada arquivo de origem."),
        ["Batch output folder"] = new(
            "Carpeta de salida del lote", "Dossier de sortie du lot", "Ausgabeordner der Stapelverarbeitung", "Cartella di uscita del lotto", "Pasta de saída do lote"),
        ["Browse for batch output folder"] = new(
            "Buscar carpeta de salida del lote", "Parcourir pour choisir le dossier de sortie du lot", "Ausgabeordner der Stapelverarbeitung suchen",
            "Cerca la cartella di uscita del lotto", "Procurar a pasta de saída do lote"),
        ["Added links will appear here."] = new(
            "Los enlaces añadidos aparecerán aquí.", "Les liens ajoutés s’afficheront ici.", "Hinzugefügte Links erscheinen hier.",
            "I link aggiunti appariranno qui.", "Os links adicionados aparecerão aqui."),
        ["Drop media files here or choose Add files to start the queue."] = new(
            "Suelta archivos multimedia aquí o elige Añadir archivos para iniciar la cola.",
            "Déposez des fichiers multimédias ici ou choisissez Ajouter des fichiers pour remplir la file.",
            "Mediendateien hier ablegen oder über Dateien hinzufügen in die Warteschlange aufnehmen.",
            "Trascina qui i file multimediali o scegli Aggiungi file per avviare la coda.",
            "Solte arquivos de mídia aqui ou escolha Adicionar arquivos para iniciar a fila."),
        ["Output type for all links"] = new(
            "Tipo de salida para todos los enlaces", "Type de sortie pour tous les liens", "Ausgabetyp für alle Links",
            "Tipo di uscita per tutti i link", "Tipo de saída para todos os links"),
        ["Output type for all files"] = new(
            "Tipo de salida para todos los archivos", "Type de sortie pour tous les fichiers", "Ausgabetyp für alle Dateien",
            "Tipo di uscita per tutti i file", "Tipo de saída para todos os arquivos"),
        ["Output format for all links"] = new(
            "Formato de salida para todos los enlaces", "Format de sortie pour tous les liens", "Ausgabeformat für alle Links",
            "Formato di uscita per tutti i link", "Formato de saída para todos os links"),
        ["Output format for all files"] = new(
            "Formato de salida para todos los archivos", "Format de sortie pour tous les fichiers", "Ausgabeformat für alle Dateien",
            "Formato di uscita per tutti i file", "Formato de saída para todos os arquivos"),
        ["Output type for {0}"] = new(
            "Tipo de salida de {0}", "Type de sortie de {0}", "Ausgabetyp für {0}", "Tipo di uscita per {0}", "Tipo de saída de {0}"),
        ["Output format for {0}"] = new(
            "Formato de salida de {0}", "Format de sortie de {0}", "Ausgabeformat für {0}", "Formato di uscita per {0}", "Formato de saída de {0}"),
        ["1 link in queue"] = new("1 enlace en cola", "1 lien en file d’attente", "1 Link in der Warteschlange", "1 link in coda", "1 link na fila"),
        ["{0} links in queue"] = new("{0} enlaces en cola", "{0} liens en file d’attente", "{0} Links in der Warteschlange", "{0} link in coda", "{0} links na fila"),
        ["1 file in queue"] = new("1 archivo en cola", "1 fichier en file d’attente", "1 Datei in der Warteschlange", "1 file in coda", "1 arquivo na fila"),
        ["{0} files in queue"] = new("{0} archivos en cola", "{0} fichiers en file d’attente", "{0} Dateien in der Warteschlange", "{0} file in coda", "{0} arquivos na fila"),
        ["Convert all"] = new("Convertir todo", "Tout convertir", "Alle konvertieren", "Converti tutti", "Converter tudo"),
        ["Convert 1 file"] = new("Convertir 1 archivo", "Convertir 1 fichier", "1 Datei konvertieren", "Converti 1 file", "Converter 1 arquivo"),
        ["Convert {0} files"] = new("Convertir {0} archivos", "Convertir {0} fichiers", "{0} Dateien konvertieren", "Converti {0} file", "Converter {0} arquivos"),
        ["Download all"] = new("Descargar todo", "Tout télécharger", "Alle herunterladen", "Scarica tutti", "Baixar tudo"),
        ["Download 1 link"] = new("Descargar 1 enlace", "Télécharger 1 lien", "1 Link herunterladen", "Scarica 1 link", "Baixar 1 link"),
        ["Download {0} links"] = new("Descargar {0} enlaces", "Télécharger {0} liens", "{0} Links herunterladen", "Scarica {0} link", "Baixar {0} links"),
        ["Review links"] = new("Revisar enlaces", "Vérifier les liens", "Links prüfen", "Controlla i link", "Revisar links"),
        ["Choose an output format before converting."] = new(
            "Elige un formato de salida antes de convertir.",
            "Choisissez un format de sortie avant de convertir.",
            "Vor der Konvertierung ein Ausgabeformat auswählen.",
            "Scegli un formato di uscita prima di convertire.",
            "Escolha um formato de saída antes de converter."),
        ["Choose another output type to see available formats."] = new(
            "Elige otro tipo de salida para ver los formatos disponibles.",
            "Choisissez un autre type de sortie pour voir les formats disponibles.",
            "Einen anderen Ausgabetyp wählen, um verfügbare Formate anzuzeigen.",
            "Scegli un altro tipo di uscita per vedere i formati disponibili.",
            "Escolha outro tipo de saída para ver os formatos disponíveis."),
        ["Choose a format"] = new("Elegir un formato", "Choisir un format", "Format auswählen", "Scegli un formato", "Escolher um formato"),
        ["Error and output path for {0}"] = new(
            "Error y ruta de salida de {0}", "Erreur et chemin de sortie de {0}", "Fehler und Ausgabepfad für {0}",
            "Errore e percorso di uscita per {0}", "Erro e caminho de saída de {0}"),
        ["Error for {0}"] = new("Error de {0}", "Erreur pour {0}", "Fehler für {0}", "Errore per {0}", "Erro de {0}"),
        ["Output path for {0}"] = new(
            "Ruta de salida de {0}", "Chemin de sortie de {0}", "Ausgabepfad für {0}", "Percorso di uscita per {0}", "Caminho de saída de {0}"),
        ["Details for {0}"] = new("Detalles de {0}", "Détails de {0}", "Details für {0}", "Dettagli per {0}", "Detalhes de {0}"),
        ["Paste at least one valid HTTP or HTTPS link."] = new(
            "Pega al menos un enlace HTTP o HTTPS válido.",
            "Collez au moins un lien HTTP ou HTTPS valide.",
            "Mindestens einen gültigen HTTP- oder HTTPS-Link einfügen.",
            "Incolla almeno un link HTTP o HTTPS valido.",
            "Cole pelo menos um link HTTP ou HTTPS válido."),
        ["Paste a valid HTTP or HTTPS media link."] = new(
            "Pega un enlace multimedia HTTP o HTTPS válido.",
            "Collez un lien multimédia HTTP ou HTTPS valide.",
            "Einen gültigen HTTP- oder HTTPS-Medienlink einfügen.",
            "Incolla un link multimediale HTTP o HTTPS valido.",
            "Cole um link de mídia HTTP ou HTTPS válido."),
        ["Those links are already in the queue"] = new(
            "Esos enlaces ya están en la cola", "Ces liens sont déjà en file d’attente", "Diese Links befinden sich bereits in der Warteschlange",
            "Questi link sono già in coda", "Esses links já estão na fila"),
        ["Added 1 link"] = new("Se añadió 1 enlace", "1 lien ajouté", "1 Link hinzugefügt", "Aggiunto 1 link", "1 link adicionado"),
        ["Added {0} links"] = new("Se añadieron {0} enlaces", "{0} liens ajoutés", "{0} Links hinzugefügt", "Aggiunti {0} link", "{0} links adicionados"),
        ["Skipped 1 invalid entry"] = new(
            "Se omitió 1 entrada no válida", "1 entrée non valide ignorée", "1 ungültiger Eintrag übersprungen", "1 voce non valida ignorata", "1 item inválido ignorado"),
        ["Skipped {0} invalid entries"] = new(
            "Se omitieron {0} entradas no válidas", "{0} entrées non valides ignorées", "{0} ungültige Einträge übersprungen",
            "{0} voci non valide ignorate", "{0} itens inválidos ignorados"),
        ["Saved file {0} of {1}"] = new(
            "Se guardó el archivo {0} de {1}", "Fichier {0} sur {1} enregistré", "Datei {0} von {1} gespeichert",
            "File {0} di {1} salvato", "Arquivo {0} de {1} salvo"),
        ["Converting {0} of {1}"] = new(
            "Convirtiendo {0} de {1}", "Conversion de {0} sur {1}", "Konvertiere {0} von {1}", "Conversione di {0} di {1}", "Convertendo {0} de {1}"),
        ["Downloading link {0} of {1}"] = new(
            "Descargando enlace {0} de {1}", "Téléchargement du lien {0} sur {1}", "Link {0} von {1} wird heruntergeladen",
            "Download del link {0} di {1}", "Baixando link {0} de {1}"),
        ["Converted 1 file"] = new("Se convirtió 1 archivo", "1 fichier converti", "1 Datei konvertiert", "1 file convertito", "1 arquivo convertido"),
        ["Converted {0} files"] = new("Se convirtieron {0} archivos", "{0} fichiers convertis", "{0} Dateien konvertiert", "{0} file convertiti", "{0} arquivos convertidos"),
        ["Converted {0} of {1} · {2} failed"] = new(
            "Se convirtieron {0} de {1} · {2} con error", "{0} fichiers convertis sur {1} · {2} échecs", "{0} von {1} konvertiert · {2} fehlgeschlagen",
            "{0} file convertiti su {1} · {2} errori", "{0} de {1} arquivos convertidos · {2} falhas"),
        ["Downloaded 1 link"] = new("Se descargó 1 enlace", "1 lien téléchargé", "1 Link heruntergeladen", "1 link scaricato", "1 link baixado"),
        ["Downloaded {0} links"] = new("Se descargaron {0} enlaces", "{0} liens téléchargés", "{0} Links heruntergeladen", "{0} link scaricati", "{0} links baixados"),
        ["Downloaded {0} of {1} · {2} failed"] = new(
            "Se descargaron {0} de {1} · {2} con error", "{0} liens téléchargés sur {1} · {2} échecs", "{0} von {1} heruntergeladen · {2} fehlgeschlagen",
            "{0} link scaricati su {1} · {2} errori", "{0} de {1} links baixados · {2} falhas"),

        // Activity and tool preferences
        ["Activity"] = new("Actividad", "Activité", "Aktivität", "Attività", "Atividade"),
        ["Activity log"] = new("Registro de actividad", "Journal d’activité", "Aktivitätsprotokoll", "Registro attività", "Registro de atividades"),
        ["Clear activity log"] = new(
            "Limpiar registro de actividad", "Effacer le journal d’activité", "Aktivitätsprotokoll leeren",
            "Svuota il registro attività", "Limpar o registro de atividades"),
        ["Resize activity log"] = new(
            "Cambiar tamaño del registro de actividad", "Redimensionner le journal d’activité", "Größe des Aktivitätsprotokolls ändern",
            "Ridimensiona il registro attività", "Redimensionar o registro de atividades"),
        ["Current job progress"] = new(
            "Progreso de la tarea actual", "Progression de la tâche en cours", "Fortschritt des aktuellen Auftrags",
            "Avanzamento dell’operazione in corso", "Progresso da tarefa atual"),
        ["Stop current job"] = new(
            "Detener la tarea actual", "Arrêter la tâche en cours", "Aktuellen Auftrag stoppen", "Arresta l’operazione in corso", "Parar a tarefa atual"),
        ["Stop current job while activity is hidden"] = new(
            "Detener la tarea actual con la actividad oculta", "Arrêter la tâche en cours quand l’activité est masquée",
            "Aktuellen Auftrag bei ausgeblendeter Aktivität stoppen", "Arresta l’operazione mentre l’attività è nascosta", "Parar a tarefa atual com a atividade oculta"),
        ["Checking FFmpeg…"] = new("Comprobando FFmpeg…", "Vérification de FFmpeg…", "FFmpeg wird geprüft…", "Verifica di FFmpeg…", "Verificando o FFmpeg…"),
        ["FFmpeg ready"] = new("FFmpeg listo", "FFmpeg prêt", "FFmpeg bereit", "FFmpeg pronto", "FFmpeg pronto"),
        ["FFprobe unavailable"] = new("FFprobe no disponible", "FFprobe indisponible", "FFprobe nicht verfügbar", "FFprobe non disponibile", "FFprobe indisponível"),
        ["FFmpeg unavailable"] = new("FFmpeg no disponible", "FFmpeg indisponible", "FFmpeg nicht verfügbar", "FFmpeg non disponibile", "FFmpeg indisponível"),
        ["Unavailable"] = new("No disponible", "Indisponible", "Nicht verfügbar", "Non disponibile", "Indisponível"),
        ["Retry setup"] = new("Reintentar instalación", "Réessayer l’installation", "Einrichtung wiederholen", "Riprova installazione", "Tentar instalar novamente"),
        ["Media tool setup progress"] = new(
            "Progreso de la instalación de herramientas multimedia", "Progression de l’installation des outils multimédias",
            "Fortschritt bei der Einrichtung der Medienwerkzeuge", "Avanzamento dell’installazione degli strumenti multimediali", "Progresso da instalação das ferramentas de mídia"),
        ["Downloading media tools for first launch…"] = new(
            "Descargando herramientas multimedia para el primer inicio…",
            "Téléchargement des outils multimédias pour le premier démarrage…",
            "Medienwerkzeuge für den ersten Start werden heruntergeladen…",
            "Download degli strumenti multimediali per il primo avvio…",
            "Baixando ferramentas de mídia para a primeira execução…"),
        ["Tool setup failed. See Activity for details."] = new(
            "No se pudieron instalar las herramientas. Consulta Actividad para ver los detalles.",
            "L’installation des outils a échoué. Consultez Activité pour en savoir plus.",
            "Einrichtung der Werkzeuge fehlgeschlagen. Details stehen unter Aktivität.",
            "Installazione degli strumenti non riuscita. Consulta Attività per i dettagli.",
            "Falha ao instalar as ferramentas. Confira os detalhes em Atividade."),
        ["Converting files"] = new("Convirtiendo archivos", "Conversion de fichiers", "Dateien werden konvertiert", "Conversione dei file", "Convertendo arquivos"),
        ["Converting media"] = new(
            "Convirtiendo contenido multimedia", "Conversion du média", "Medien werden konvertiert", "Conversione del contenuto", "Convertendo mídia"),
        ["Converting…"] = new("Convirtiendo…", "Conversion en cours…", "Wird konvertiert…", "Conversione in corso…", "Convertendo…"),
        ["Downloading links"] = new("Descargando enlaces", "Téléchargement de liens", "Links werden heruntergeladen", "Download dei link", "Baixando links"),
        ["Downloading media"] = new("Descargando contenido", "Téléchargement du média", "Medien werden heruntergeladen", "Download dei contenuti", "Baixando mídia"),
        ["Downloading…"] = new("Descargando…", "Téléchargement en cours…", "Wird heruntergeladen…", "Download in corso…", "Baixando…"),
        ["Running command"] = new("Ejecutando comando", "Exécution de la commande", "Befehl wird ausgeführt", "Esecuzione del comando", "Executando comando"),
        ["Inspecting media"] = new("Inspeccionando contenido", "Inspection du média", "Medien werden analysiert", "Analisi del contenuto", "Inspecionando mídia"),
        ["Reading FFmpeg reference"] = new(
            "Consultando referencia de FFmpeg", "Lecture de la référence FFmpeg", "FFmpeg-Referenz wird gelesen",
            "Lettura del riferimento FFmpeg", "Consultando a referência do FFmpeg"),
        ["Stopping…"] = new("Deteniendo…", "Arrêt en cours…", "Wird gestoppt…", "Arresto in corso…", "Parando…"),
        ["Stopped"] = new("Detenido", "Arrêté", "Gestoppt", "Arrestato", "Parado"),
        ["Completed"] = new("Completado", "Terminé", "Abgeschlossen", "Completato", "Concluído"),
        ["Failed"] = new("Con error", "Échec", "Fehlgeschlagen", "Non riuscito", "Falhou"),
        ["Canceled"] = new("Cancelado", "Annulé", "Abgebrochen", "Annullato", "Cancelado"),
        ["Language"] = new("Idioma", "Langue", "Sprache", "Lingua", "Idioma"),
        ["Restart the app to apply the selected language."] = new(
            "Reinicia la aplicación para aplicar el idioma seleccionado.",
            "Redémarrez l’application pour appliquer la langue sélectionnée.",
            "App neu starten, um die ausgewählte Sprache zu übernehmen.",
            "Riavvia l’app per applicare la lingua selezionata.",
            "Reinicie o aplicativo para aplicar o idioma selecionado."),
        ["Tool locations"] = new(
            "Ubicación de las herramientas", "Emplacement des outils", "Werkzeugpfade", "Percorsi degli strumenti", "Localização das ferramentas"),
        ["Tool location"] = new("Ubicación de la herramienta", "Emplacement de l’outil", "Werkzeugpfad", "Percorso dello strumento", "Localização da ferramenta"),
        ["Leave these fields empty to use the bundled or automatically detected executables."] = new(
            "Deja estos campos en blanco para usar los ejecutables incluidos o detectados automáticamente.",
            "Laissez ces champs vides pour utiliser les exécutables fournis ou détectés automatiquement.",
            "Diese Felder leer lassen, um mitgelieferte oder automatisch erkannte Programmdateien zu verwenden.",
            "Lascia vuoti questi campi per usare gli eseguibili inclusi o rilevati automaticamente.",
            "Deixe estes campos em branco para usar os executáveis incluídos ou detectados automaticamente."),
        ["Third-party notices"] = new("Avisos de terceros", "Mentions relatives aux tiers", "Hinweise zu Drittanbietern", "Informative di terze parti", "Avisos de terceiros"),
        ["{0} executable path"] = new(
            "Ruta del ejecutable de {0}", "Chemin de l’exécutable {0}", "Pfad zur Programmdatei von {0}", "Percorso dell’eseguibile {0}", "Caminho do executável de {0}"),
        ["Choose {0}"] = new("Elegir {0}", "Choisir {0}", "{0} auswählen", "Scegli {0}", "Escolher {0}"),
        ["The {0} executable could not be found at that location."] = new(
            "No se encontró el ejecutable de {0} en esa ubicación.",
            "L’exécutable {0} est introuvable à cet emplacement.",
            "Die Programmdatei von {0} wurde an diesem Pfad nicht gefunden.",
            "L’eseguibile {0} non è stato trovato in quel percorso.",
            "O executável de {0} não foi encontrado nesse local."),
        ["Could not save language settings. {0}"] = new(
            "No se pudo guardar la configuración del idioma. {0}",
            "Impossible d’enregistrer les paramètres de langue. {0}",
            "Spracheinstellungen konnten nicht gespeichert werden. {0}",
            "Impossibile salvare le impostazioni della lingua. {0}",
            "Não foi possível salvar as configurações de idioma. {0}"),
        ["Could not read tool settings ({0})."] = new(
            "No se pudo leer la configuración de las herramientas ({0}).",
            "Impossible de lire les paramètres des outils ({0}).",
            "Werkzeugeinstellungen konnten nicht gelesen werden ({0}).",
            "Impossibile leggere le impostazioni degli strumenti ({0}).",
            "Não foi possível ler as configurações das ferramentas ({0})."),
        ["Could not save tool settings. {0}"] = new(
            "No se pudo guardar la configuración de las herramientas. {0}",
            "Impossible d’enregistrer les paramètres des outils. {0}",
            "Werkzeugeinstellungen konnten nicht gespeichert werden. {0}",
            "Impossibile salvare le impostazioni degli strumenti. {0}",
            "Não foi possível salvar as configurações das ferramentas. {0}"),
        ["Could not open the clipboard. Try copying again."] = new(
            "No se pudo abrir el portapapeles. Intenta copiar de nuevo.",
            "Impossible d’ouvrir le presse-papiers. Réessayez de copier.",
            "Die Zwischenablage konnte nicht geöffnet werden. Erneut kopieren.",
            "Impossibile aprire gli appunti. Riprova a copiare.",
            "Não foi possível abrir a área de transferência. Tente copiar novamente."),
        ["All files"] = new("Todos los archivos", "Tous les fichiers", "Alle Dateien", "Tutti i file", "Todos os arquivos"),
        ["{0} file"] = new("Archivo {0}", "Fichier {0}", "{0}-Datei", "File {0}", "Arquivo {0}"),
        ["Windows executable"] = new("Ejecutable de Windows", "Exécutable Windows", "Windows-Programmdatei", "Eseguibile Windows", "Executável do Windows"),
        ["Choose folder"] = new("Elegir carpeta", "Choisir un dossier", "Ordner auswählen", "Scegli cartella", "Escolher pasta"),
        ["That file already exists. Choose a new name."] = new(
            "Ese archivo ya existe. Elige otro nombre.",
            "Ce fichier existe déjà. Choisissez un autre nom.",
            "Diese Datei existiert bereits. Einen anderen Namen wählen.",
            "Il file esiste già. Scegli un altro nome.",
            "Esse arquivo já existe. Escolha outro nome."),
        ["Tool setup failed. {0}"] = new(
            "No se pudieron instalar las herramientas. {0}", "L’installation des outils a échoué. {0}",
            "Einrichtung der Werkzeuge fehlgeschlagen. {0}", "Installazione degli strumenti non riuscita. {0}", "Falha ao instalar as ferramentas. {0}"),
        ["Could not check which formats this FFmpeg build supports. Showing the full format list."] = new(
            "No se pudo comprobar qué formatos admite esta versión de FFmpeg. Se muestra la lista completa.",
            "Impossible de vérifier les formats pris en charge par cette version de FFmpeg. La liste complète est affichée.",
            "Die unterstützten Formate dieser FFmpeg-Version konnten nicht ermittelt werden. Die vollständige Liste wird angezeigt.",
            "Impossibile verificare i formati supportati da questa versione di FFmpeg. Viene mostrato l’elenco completo.",
            "Não foi possível verificar quais formatos esta versão do FFmpeg aceita. A lista completa será exibida."),
        ["Choose a readable input file."] = new(
            "Elige un archivo de entrada que se pueda leer.", "Choisissez un fichier d’entrée accessible en lecture.", "Eine lesbare Eingabedatei auswählen.",
            "Scegli un file di ingresso leggibile.", "Escolha um arquivo de entrada legível."),
        ["Choose an output file."] = new(
            "Elige un archivo de salida.", "Choisissez un fichier de sortie.", "Eine Ausgabedatei auswählen.", "Scegli un file di uscita.", "Escolha um arquivo de saída."),
        ["Use .{0} for this format, or choose Custom format."] = new(
            "Usa .{0} para este formato o elige un formato personalizado.",
            "Utilisez .{0} pour ce format ou choisissez un format personnalisé.",
            "Für dieses Format .{0} verwenden oder ein benutzerdefiniertes Format wählen.",
            "Usa .{0} per questo formato o scegli un formato personalizzato.",
            "Use .{0} para este formato ou escolha um formato personalizado."),
        ["The output folder does not exist."] = new(
            "La carpeta de salida no existe.", "Le dossier de sortie n’existe pas.", "Der Ausgabeordner existiert nicht.",
            "La cartella di uscita non esiste.", "A pasta de saída não existe."),
        ["Choose a different path for the output file."] = new(
            "Elige otra ruta para el archivo de salida.", "Choisissez un autre chemin pour le fichier de sortie.",
            "Einen anderen Pfad für die Ausgabedatei wählen.", "Scegli un altro percorso per il file di uscita.", "Escolha outro caminho para o arquivo de saída."),
        ["The output file already exists. Choose a new name or enable overwrite."] = new(
            "El archivo de salida ya existe. Elige otro nombre o activa la sobrescritura.",
            "Le fichier de sortie existe déjà. Choisissez un autre nom ou autorisez l’écrasement.",
            "Die Ausgabedatei existiert bereits. Einen anderen Namen wählen oder das Überschreiben erlauben.",
            "Il file di uscita esiste già. Scegli un altro nome o abilita la sovrascrittura.",
            "O arquivo de saída já existe. Escolha outro nome ou ative a opção de sobrescrever."),
        ["Saved {0}"] = new("Se guardó {0}", "{0} enregistré", "{0} gespeichert", "{0} salvato", "{0} salvo"),
        ["Choose output file"] = new(
            "Elegir archivo de salida", "Choisir le fichier de sortie", "Ausgabedatei auswählen", "Scegli file di uscita", "Escolher arquivo de saída"),
        ["Job stopped."] = new("Tarea detenida.", "Tâche arrêtée.", "Auftrag gestoppt.", "Operazione arrestata.", "Tarefa interrompida."),
        ["Error: {0}"] = new("Error: {0}", "Erreur : {0}", "Fehler: {0}", "Errore: {0}", "Erro: {0}"),
        ["{0} was not found. Set its location under Tools."] = new(
            "No se encontró {0}. Indica su ubicación en Herramientas.",
            "{0} est introuvable. Indiquez son emplacement dans Outils.",
            "{0} wurde nicht gefunden. Den Pfad unter Werkzeuge angeben.",
            "{0} non è stato trovato. Imposta il percorso in Strumenti.",
            "{0} não foi encontrado. Defina a localização em Ferramentas."),
        ["{0} exited with code {1}. See Activity for details."] = new(
            "{0} terminó con el código {1}. Consulta Actividad para ver los detalles.",
            "{0} a quitté avec le code {1}. Consultez Activité pour en savoir plus.",
            "{0} wurde mit Code {1} beendet. Details stehen unter Aktivität.",
            "{0} è terminato con il codice {1}. Consulta Attività per i dettagli.",
            "{0} foi encerrado com o código {1}. Confira os detalhes em Atividade."),

        // Command editor
        ["Executable"] = new("Ejecutable", "Exécutable", "Programmdatei", "Eseguibile", "Executável"),
        ["Command executable"] = new(
            "Ejecutable del comando", "Exécutable de la commande", "Programmdatei für Befehl", "Eseguibile del comando", "Executável do comando"),
        ["Insert file…"] = new("Insertar archivo…", "Insérer un fichier…", "Datei einfügen…", "Inserisci file…", "Inserir arquivo…"),
        ["Insert input file"] = new(
            "Insertar archivo de entrada", "Insérer un fichier d’entrée", "Eingabedatei einfügen", "Inserisci file di ingresso", "Inserir arquivo de entrada"),
        ["Insert input path"] = new(
            "Insertar ruta de entrada", "Insérer un chemin d’entrée", "Eingabepfad einfügen", "Inserisci percorso di ingresso", "Inserir caminho de entrada"),
        ["Copy command"] = new("Copiar comando", "Copier la commande", "Befehl kopieren", "Copia comando", "Copiar comando"),
        ["Run command"] = new("Ejecutar comando", "Exécuter la commande", "Befehl ausführen", "Esegui comando", "Executar comando"),
        ["Command arguments"] = new("Argumentos del comando", "Arguments de la commande", "Befehlsargumente", "Argomenti del comando", "Argumentos do comando"),
        ["Paste arguments or a full command. Use double quotes around paths or values that contain spaces."] = new(
            "Pega los argumentos o un comando completo. Usa comillas dobles para las rutas o valores que tengan espacios.",
            "Collez les arguments ou une commande complète. Placez entre guillemets doubles les chemins ou valeurs contenant des espaces.",
            "Argumente oder einen vollständigen Befehl einfügen. Pfade oder Werte mit Leerzeichen in doppelte Anführungszeichen setzen.",
            "Incolla gli argomenti o un comando completo. Usa le virgolette doppie per i percorsi o valori che contengono spazi.",
            "Cole os argumentos ou um comando completo. Use aspas duplas em caminhos ou valores que contêm espaços."),
        ["Working directory and streams"] = new(
            "Directorio de trabajo y flujos", "Dossier de travail et flux", "Arbeitsverzeichnis und Streams",
            "Cartella di lavoro e flussi", "Diretório de trabalho e fluxos"),
        ["Working directory"] = new("Directorio de trabajo", "Dossier de travail", "Arbeitsverzeichnis", "Cartella di lavoro", "Diretório de trabalho"),
        ["Command working directory"] = new(
            "Directorio de trabajo del comando", "Dossier de travail de la commande", "Arbeitsverzeichnis des Befehls",
            "Cartella di lavoro del comando", "Diretório de trabalho do comando"),
        ["Browse for command working directory"] = new(
            "Buscar directorio de trabajo del comando", "Parcourir pour choisir le dossier de travail de la commande", "Arbeitsverzeichnis des Befehls suchen",
            "Cerca la cartella di lavoro del comando", "Procurar o diretório de trabalho do comando"),
        ["Choose an existing working directory."] = new(
            "Elige un directorio de trabajo existente.", "Choisissez un dossier de travail existant.", "Ein vorhandenes Arbeitsverzeichnis wählen.",
            "Scegli una cartella di lavoro esistente.", "Escolha um diretório de trabalho existente."),
        ["Read standard input from file"] = new(
            "Leer la entrada estándar desde un archivo", "Lire l’entrée standard depuis un fichier", "Standardeingabe aus einer Datei lesen",
            "Leggi lo standard input da file", "Ler a entrada padrão de um arquivo"),
        ["Standard input file"] = new(
            "Archivo de entrada estándar", "Fichier d’entrée standard", "Datei für Standardeingabe", "File di standard input", "Arquivo de entrada padrão"),
        ["Browse for standard input file"] = new(
            "Buscar archivo de entrada estándar", "Parcourir pour choisir le fichier d’entrée standard", "Datei für Standardeingabe suchen",
            "Cerca il file di standard input", "Procurar o arquivo de entrada padrão"),
        ["Select file for standard input"] = new(
            "Elegir archivo de entrada estándar", "Choisir le fichier d’entrée standard", "Datei für Standardeingabe auswählen",
            "Seleziona il file di standard input", "Escolher o arquivo de entrada padrão"),
        ["Write standard output to file"] = new(
            "Escribir la salida estándar en un archivo", "Écrire la sortie standard dans un fichier", "Standardausgabe in eine Datei schreiben",
            "Scrivi lo standard output in un file", "Gravar a saída padrão em um arquivo"),
        ["Standard output file"] = new(
            "Archivo de salida estándar", "Fichier de sortie standard", "Datei für Standardausgabe", "File di standard output", "Arquivo de saída padrão"),
        ["Browse for standard output file"] = new(
            "Buscar archivo de salida estándar", "Parcourir pour choisir le fichier de sortie standard", "Datei für Standardausgabe suchen",
            "Cerca il file di standard output", "Procurar o arquivo de saída padrão"),
        ["Save standard output to a new file"] = new(
            "Guardar la salida estándar en un nuevo archivo", "Enregistrer la sortie standard dans un nouveau fichier",
            "Standardausgabe in einer neuen Datei speichern", "Salva lo standard output in un nuovo file", "Salvar a saída padrão em um novo arquivo"),
        ["Saved standard output to {0}"] = new(
            "Salida estándar guardada en {0}", "Sortie standard enregistrée dans {0}", "Standardausgabe in {0} gespeichert",
            "Standard output salvato in {0}", "Saída padrão salva em {0}"),
        ["Send text to the running process"] = new(
            "Enviar texto al proceso en ejecución", "Envoyer du texte au processus en cours", "Text an laufenden Prozess senden",
            "Invia testo al processo in esecuzione", "Enviar texto ao processo em execução"),
        ["Text to send to standard input"] = new(
            "Texto para enviar a la entrada estándar", "Texte à envoyer à l’entrée standard", "Text für die Standardeingabe",
            "Testo da inviare allo standard input", "Texto a enviar para a entrada padrão"),
        ["Send"] = new("Enviar", "Envoyer", "Senden", "Invia", "Enviar"),

        // Media inspector and reference topics
        ["Inspect"] = new("Inspeccionar", "Inspecter", "Analysieren", "Analizza", "Inspecionar"),
        ["Inspect media"] = new("Inspeccionar medios", "Inspecter le média", "Medien analysieren", "Analizza contenuto", "Inspecionar mídia"),
        ["Media"] = new("Medio", "Média", "Medium", "Contenuto", "Mídia"),
        ["Media file"] = new("Archivo multimedia", "Fichier multimédia", "Mediendatei", "File multimediale", "Arquivo de mídia"),
        ["Choose media"] = new("Elegir contenido", "Choisir un média", "Medium auswählen", "Scegli contenuto", "Escolher mídia"),
        ["Choose a readable media file."] = new(
            "Elige un archivo multimedia que se pueda leer.", "Choisissez un fichier multimédia accessible en lecture.", "Eine lesbare Mediendatei wählen.",
            "Scegli un file multimediale leggibile.", "Escolha um arquivo de mídia legível."),
        ["Media file to inspect"] = new(
            "Archivo multimedia para inspeccionar", "Fichier multimédia à inspecter", "Zu analysierende Mediendatei",
            "File multimediale da analizzare", "Arquivo de mídia para inspecionar"),
        ["Browse for media to inspect"] = new(
            "Buscar archivo multimedia para inspeccionar", "Parcourir pour choisir le média à inspecter", "Zu analysierende Mediendatei suchen",
            "Cerca il file multimediale da analizzare", "Procurar mídia para inspecionar"),
        ["Inspect a media file to see its container, streams, and metadata."] = new(
            "Inspecciona un archivo multimedia para ver su contenedor, flujos y metadatos.",
            "Inspectez un fichier multimédia pour consulter son conteneur, ses flux et ses métadonnées.",
            "Eine Mediendatei analysieren, um Container, Streams und Metadaten anzuzeigen.",
            "Analizza un file multimediale per visualizzarne il contenitore, i flussi e i metadati.",
            "Inspecione um arquivo de mídia para visualizar seu contêiner, fluxos e metadados."),
        ["Copy JSON"] = new("Copiar JSON", "Copier le JSON", "JSON kopieren", "Copia JSON", "Copiar JSON"),
        ["FFprobe JSON"] = new("JSON de FFprobe", "JSON de FFprobe", "FFprobe-JSON", "JSON di FFprobe", "JSON do FFprobe"),
        ["FFprobe JSON output"] = new("Salida JSON de FFprobe", "Sortie JSON de FFprobe", "FFprobe-JSON-Ausgabe", "Output JSON di FFprobe", "Saída JSON do FFprobe"),
        ["Reading media…"] = new("Leyendo archivo…", "Lecture du média…", "Mediendatei wird gelesen…", "Lettura del file…", "Lendo arquivo de mídia…"),
        ["Media information unavailable"] = new(
            "Información del medio no disponible", "Informations du média indisponibles", "Medieninformationen nicht verfügbar",
            "Info multimediali non disponibili", "Informações de mídia indisponíveis"),
        ["1 stream"] = new("1 flujo", "1 flux", "1 Stream", "1 flusso", "1 fluxo"),
        ["{0} streams"] = new("{0} flujos", "{0} flux", "{0} Streams", "{0} flussi", "{0} fluxos"),
        ["Reference topic"] = new("Tema de referencia", "Sujet de référence", "Referenzthema", "Argomento di riferimento", "Tópico de referência"),
        ["FFmpeg reference topic"] = new(
            "Tema de referencia de FFmpeg", "Sujet de référence FFmpeg", "FFmpeg-Referenzthema", "Argomento di riferimento FFmpeg", "Tópico de referência do FFmpeg"),
        ["Lookup term (optional)"] = new(
            "Término de búsqueda (opcional)", "Terme à rechercher (facultatif)", "Suchbegriff (optional)",
            "Termine da cercare (facoltativo)", "Termo de pesquisa (opcional)"),
        ["Reference lookup term"] = new(
            "Término de búsqueda en la referencia", "Terme de recherche dans la référence", "Suchbegriff für Referenz",
            "Termine da cercare nel riferimento", "Termo de pesquisa na referência"),
        ["For help on one component, enter a value such as encoder=libx264 or filter=scale."] = new(
            "Para consultar la ayuda de un componente, escribe un valor como encoder=libx264 o filter=scale.",
            "Pour obtenir de l’aide sur un composant, saisissez une valeur comme encoder=libx264 ou filter=scale.",
            "Für Hilfe zu einer Komponente einen Wert wie encoder=libx264 oder filter=scale eingeben.",
            "Per la guida su un componente, inserisci un valore come encoder=libx264 o filter=scale.",
            "Para ver a ajuda sobre um componente, digite um valor como encoder=libx264 ou filter=scale."),
        ["Look up"] = new("Consultar", "Rechercher", "Nachschlagen", "Cerca", "Consultar"),
        ["Copy output"] = new("Copiar salida", "Copier la sortie", "Ausgabe kopieren", "Copia output", "Copiar saída"),
        ["Installed FFmpeg output"] = new(
            "Salida de FFmpeg instalado", "Sortie de la version installée de FFmpeg", "Ausgabe der installierten FFmpeg-Version",
            "Output della versione installata di FFmpeg", "Saída da versão instalada do FFmpeg"),
        ["Installed FFmpeg reference output"] = new(
            "Salida de referencia de FFmpeg instalado", "Sortie de référence de la version installée de FFmpeg", "Referenzausgabe der installierten FFmpeg-Version",
            "Output di riferimento della versione installata di FFmpeg", "Saída de referência da versão instalada do FFmpeg"),
        ["Full option list"] = new("Lista completa de opciones", "Liste complète des options", "Vollständige Optionsliste", "Elenco completo delle opzioni", "Lista completa de opções"),
        ["Encoders"] = new("Codificadores", "Encodeurs", "Encoder", "Codificatori", "Codificadores"),
        ["Decoders"] = new("Decodificadores", "Décodeurs", "Decoder", "Decodificatori", "Decodificadores"),
        ["Filters"] = new("Filtros", "Filtres", "Filter", "Filtri", "Filtros"),
        ["Muxers · output formats"] = new(
            "Multiplexores · formatos de salida", "Multiplexeurs · formats de sortie", "Muxer · Ausgabeformate",
            "Multiplexer · formati di uscita", "Multiplexadores · formatos de saída"),
        ["Demuxers · input formats"] = new(
            "Demultiplexores · formatos de entrada", "Démultiplexeurs · formats d’entrée", "Demuxer · Eingabeformate",
            "Demultiplexer · formati di ingresso", "Demultiplexadores · formatos de entrada"),
        ["Codecs"] = new("Códecs", "Codecs", "Codecs", "Codec", "Codecs"),
        ["Protocols"] = new("Protocolos", "Protocoles", "Protokolle", "Protocolli", "Protocolos"),
        ["Devices"] = new("Dispositivos", "Périphériques", "Geräte", "Dispositivi", "Dispositivos"),
        ["Hardware accelerators"] = new(
            "Aceleradores de hardware", "Accélérateurs matériels", "Hardwarebeschleuniger", "Acceleratori hardware", "Aceleradores de hardware"),
        ["Pixel formats"] = new("Formatos de píxel", "Formats de pixels", "Pixelformate", "Formati pixel", "Formatos de pixel"),
        ["Sample formats"] = new("Formatos de muestra", "Formats d’échantillons", "Sampleformate", "Formati dei campioni", "Formatos de amostra"),
        ["Channel layouts"] = new("Disposiciones de canales", "Dispositions des canaux", "Kanalanordnungen", "Disposizioni dei canali", "Disposições de canais"),
        ["Bitstream filters"] = new(
            "Filtros de flujo de bits", "Filtres de flux binaire", "Bitstromfilter", "Filtri del flusso di bit", "Filtros de fluxo de bits"),
        ["Build configuration"] = new(
            "Configuración de compilación", "Configuration de compilation", "Build-Konfiguration", "Configurazione di compilazione", "Configuração de compilação"),
        ["Version"] = new("Versión", "Version", "Version", "Versione", "Versão"),

        // Appearance
        ["Import profile…"] = new("Importar perfil…", "Importer un profil…", "Profil importieren…", "Importa profilo…", "Importar perfil…"),
        ["Export profile…"] = new("Exportar perfil…", "Exporter le profil…", "Profil exportieren…", "Esporta profilo…", "Exportar perfil…"),
        ["Reset appearance"] = new("Restablecer apariencia", "Réinitialiser l’apparence", "Darstellung zurücksetzen", "Ripristina aspetto", "Redefinir aparência"),
        ["Theme and palette"] = new("Tema y paleta", "Thème et palette", "Design und Farbpalette", "Tema e tavolozza", "Tema e paleta"),
        ["Theme"] = new("Tema", "Thème", "Design", "Tema", "Tema"),
        ["Light"] = new("Claro", "Clair", "Hell", "Chiaro", "Claro"),
        ["Slate"] = new("Pizarra", "Ardoise", "Schiefer", "Ardesia", "Ardósia"),
        ["Amber"] = new("Ámbar", "Ambre", "Bernstein", "Ambra", "Âmbar"),
        ["System"] = new("Sistema", "Système", "System", "Sistema", "Sistema"),
        ["Custom"] = new("Personalizado", "Personnalisé", "Benutzerdefiniert", "Personalizzato", "Personalizado"),
        ["Custom format"] = new("Formato personalizado", "Format personnalisé", "Benutzerdefiniertes Format", "Formato personalizzato", "Formato personalizado"),
        ["Restore defaults…"] = new(
            "Restaurar valores predeterminados…", "Rétablir les valeurs par défaut…", "Standardeinstellungen wiederherstellen…",
            "Ripristina impostazioni predefinite…", "Restaurar padrões…"),
        ["Edit palette"] = new("Editar paleta", "Modifier la palette", "Farbpalette bearbeiten", "Modifica tavolozza", "Editar paleta"),
        ["Enter a hex color or choose a swatch to create a custom theme."] = new(
            "Escribe un color hexadecimal o selecciona una muestra para crear un tema personalizado.",
            "Saisissez une couleur hexadécimale ou choisissez un échantillon pour créer un thème personnalisé.",
            "Einen Hex-Farbwert oder ein Farbfeld auswählen, um ein eigenes Design zu erstellen.",
            "Inserisci un colore esadecimale o seleziona un campione per creare un tema personalizzato.",
            "Digite uma cor hexadecimal ou escolha uma amostra para criar um tema personalizado."),
        ["Typography"] = new("Tipografía", "Typographie", "Typografie", "Tipografia", "Tipografia"),
        ["Text scale"] = new("Escala del texto", "Taille du texte", "Textskalierung", "Dimensione del testo", "Escala do texto"),
        ["Text scale percentage"] = new(
            "Porcentaje de escala del texto", "Pourcentage de taille du texte", "Textskalierung in Prozent",
            "Percentuale della dimensione del testo", "Porcentagem da escala do texto"),
        ["Interface font"] = new("Fuente de la interfaz", "Police de l’interface", "Oberflächenschrift", "Carattere dell’interfaccia", "Fonte da interface"),
        ["Command and log font"] = new(
            "Fuente de comandos y registros", "Police des commandes et du journal", "Schrift für Befehle und Protokoll",
            "Carattere di comandi e registro", "Fonte de comandos e registros"),
        ["Layout"] = new("Disposición", "Disposition", "Anordnung", "Disposizione", "Layout"),
        ["Use Layouts to arrange the live panels. These placement settings define the classic layout and reset defaults."] = new(
            "Usa Disposiciones para organizar los paneles actuales. Estos ajustes de posición definen la disposición clásica y los valores de restablecimiento.",
            "Utilisez Dispositions pour organiser les panneaux actuels. Ces réglages définissent la disposition classique et les positions rétablies par défaut.",
            "Die aktuellen Fenster unter Anordnungen organisieren. Diese Einstellungen legen die klassische Anordnung und die Positionen beim Zurücksetzen fest.",
            "Usa Disposizioni per organizzare i pannelli attuali. Queste impostazioni definiscono la disposizione classica e le posizioni ripristinate.",
            "Use Layouts para organizar os painéis atuais. Estas configurações definem o layout clássico e as posições restauradas."),
        ["Control density"] = new("Densidad de los controles", "Densité des contrôles", "Abstand der Bedienelemente", "Densità dei controlli", "Densidade dos controles"),
        ["Compact"] = new("Compacta", "Compacte", "Kompakt", "Compatta", "Compacta"),
        ["Standard"] = new("Estándar", "Standard", "Standard", "Standard", "Padrão"),
        ["Spacious"] = new("Amplia", "Aérée", "Großzügig", "Spaziosa", "Espaçosa"),
        ["Corner radius"] = new("Radio de las esquinas", "Rayon des coins", "Eckenradius", "Raggio degli angoli", "Raio dos cantos"),
        ["Corner radius in pixels"] = new(
            "Radio de las esquinas en píxeles", "Rayon des coins en pixels", "Eckenradius in Pixeln", "Raggio degli angoli in pixel", "Raio dos cantos em pixels"),
        ["Navigation position"] = new(
            "Posición de la navegación", "Position de la navigation", "Position der Navigation", "Posizione della navigazione", "Posição da navegação"),
        ["Navigation width"] = new(
            "Ancho de la navegación", "Largeur de la navigation", "Breite der Navigation", "Larghezza della navigazione", "Largura da navegação"),
        ["Navigation width in pixels"] = new(
            "Ancho de la navegación en píxeles", "Largeur de la navigation en pixels", "Breite der Navigation in Pixeln",
            "Larghezza della navigazione in pixel", "Largura da navegação em pixels"),
        ["Show navigation icons"] = new(
            "Mostrar iconos de navegación", "Afficher les icônes de navigation", "Navigationssymbole anzeigen",
            "Mostra le icone di navigazione", "Mostrar ícones de navegação"),
        ["Reorder workspaces"] = new(
            "Reordenar espacios de trabajo", "Réorganiser les espaces de travail", "Arbeitsbereiche umsortieren",
            "Riordina le aree di lavoro", "Reordenar espaços de trabalho"),
        ["Reorder Convert and Download, or change the order within Tools."] = new(
            "Cambia el orden de Convertir y Descargar o el de las opciones de Herramientas.",
            "Modifiez l’ordre de Convertir et Télécharger, ou celui des options dans Outils.",
            "Konvertieren und Herunterladen oder die Einträge unter Werkzeuge neu anordnen.",
            "Cambia l’ordine di Converti e Scarica o quello delle voci in Strumenti.",
            "Mude a ordem de Converter e Baixar ou a dos itens em Ferramentas."),
        ["Workspace order"] = new(
            "Orden de los espacios de trabajo", "Ordre des espaces de travail", "Reihenfolge der Arbeitsbereiche",
            "Ordine delle aree di lavoro", "Ordem dos espaços de trabalho"),
        ["Move up"] = new("Subir", "Monter", "Nach oben", "Sposta su", "Mover para cima"),
        ["Move down"] = new("Bajar", "Descendre", "Nach unten", "Sposta giù", "Mover para baixo"),
        ["Move selected workspace up"] = new(
            "Subir el espacio de trabajo seleccionado", "Monter l’espace de travail sélectionné", "Ausgewählten Arbeitsbereich nach oben verschieben",
            "Sposta in alto l’area di lavoro selezionata", "Mover o espaço de trabalho selecionado para cima"),
        ["Move selected workspace down"] = new(
            "Bajar el espacio de trabajo seleccionado", "Descendre l’espace de travail sélectionné", "Ausgewählten Arbeitsbereich nach unten verschieben",
            "Sposta in basso l’area di lavoro selezionata", "Mover o espaço de trabalho selecionado para baixo"),
        ["Conversion preview position"] = new(
            "Posición de la vista previa de conversión", "Position de l’aperçu de conversion", "Position der Konvertierungsvorschau",
            "Posizione dell’anteprima di conversione", "Posição da prévia de conversão"),
        ["Preview width"] = new("Ancho de la vista previa", "Largeur de l’aperçu", "Breite der Vorschau", "Larghezza dell’anteprima", "Largura da prévia"),
        ["Preview width percentage"] = new(
            "Ancho de la vista previa en porcentaje", "Largeur de l’aperçu en pourcentage", "Breite der Vorschau in Prozent",
            "Larghezza dell’anteprima in percentuale", "Porcentagem da largura da prévia"),
        ["Activity log position"] = new(
            "Posición del registro de actividad", "Position du journal d’activité", "Position des Aktivitätsprotokolls",
            "Posizione del registro attività", "Posição do registro de atividades"),
        ["Activity log height"] = new(
            "Altura del registro de actividad", "Hauteur du journal d’activité", "Höhe des Aktivitätsprotokolls",
            "Altezza del registro attività", "Altura do registro de atividades"),
        ["Activity log height in pixels"] = new(
            "Altura del registro de actividad en píxeles", "Hauteur du journal d’activité en pixels", "Höhe des Aktivitätsprotokolls in Pixeln",
            "Altezza del registro attività in pixel", "Altura do registro de atividades em pixels"),
        ["Behavior"] = new("Comportamiento", "Comportement", "Verhalten", "Comportamento", "Comportamento"),
        ["Startup workspace"] = new(
            "Espacio de trabajo inicial", "Espace de travail au démarrage", "Arbeitsbereich beim Start",
            "Area di lavoro all’avvio", "Espaço de trabalho inicial"),
        ["Last used"] = new("Último usado", "Dernier utilisé", "Zuletzt verwendet", "Ultimo usato", "Último usado"),
        ["Hidden"] = new("Oculto", "Masqué", "Ausgeblendet", "Nascosto", "Oculto"),
        ["Show workspace descriptions"] = new(
            "Mostrar descripciones de los espacios de trabajo", "Afficher les descriptions des espaces de travail",
            "Arbeitsbereichsbeschreibungen anzeigen", "Mostra le descrizioni delle aree di lavoro", "Mostrar descrições dos espaços de trabalho"),
        ["Show status bar"] = new("Mostrar barra de estado", "Afficher la barre d’état", "Statusleiste anzeigen", "Mostra la barra di stato", "Mostrar barra de status"),
        ["Wrap long log lines"] = new(
            "Ajustar líneas largas del registro", "Renvoyer à la ligne dans le journal", "Lange Protokollzeilen umbrechen",
            "Manda a capo le righe lunghe del registro", "Quebrar linhas longas do registro"),
        ["Follow the latest log output"] = new(
            "Seguir las últimas líneas del registro", "Suivre les dernières lignes du journal", "Zu den neuesten Protokollzeilen scrollen",
            "Segui le ultime righe del registro", "Acompanhar as últimas linhas do registro"),
        ["Remember window size and position"] = new(
            "Recordar el tamaño y la posición de la ventana", "Mémoriser la taille et la position de la fenêtre",
            "Fenstergröße und -position merken", "Ricorda le dimensioni e la posizione della finestra", "Lembrar tamanho e posição da janela"),
        ["Enter six hex digits, such as #77E7BE."] = new(
            "Escribe seis dígitos hexadecimales, como #77E7BE.", "Saisissez six chiffres hexadécimaux, par exemple #77E7BE.",
            "Sechs Hexadezimalziffern eingeben, zum Beispiel #77E7BE.", "Inserisci sei cifre esadecimali, ad esempio #77E7BE.",
            "Digite seis dígitos hexadecimais, como #77E7BE."),
        ["{0} hex color"] = new(
            "Color hexadecimal de {0}", "Couleur hexadécimale pour {0}", "Hex-Farbwert für {0}", "Colore esadecimale per {0}", "Cor hexadecimal de {0}"),
        ["Choose {0} color"] = new(
            "Elegir color para {0}", "Choisir la couleur pour {0}", "Farbe für {0} wählen", "Scegli il colore per {0}", "Escolher cor para {0}"),
        ["Invalid hex color"] = new(
            "Color hexadecimal no válido", "Couleur hexadécimale non valide", "Ungültiger Hex-Farbwert",
            "Colore esadecimale non valido", "Cor hexadecimal inválida"),
        ["{0} ({1:0.00}:1, target {2:0.#}:1)"] = new(
            "{0} ({1:0.00}:1, objetivo {2:0.#}:1)", "{0} ({1:0.00}:1, cible {2:0.#}:1)", "{0} ({1:0.00}:1, Ziel {2:0.#}:1)",
            "{0} ({1:0.00}:1, obiettivo {2:0.#}:1)", "{0} ({1:0.00}:1, meta {2:0.#}:1)"),
        ["Low contrast for {0}."] = new(
            "Contraste bajo para {0}.", "Contraste faible pour {0}.", "Geringer Kontrast bei {0}.", "Contrasto basso per {0}.", "Contraste baixo para {0}."),
        ["Low contrast for {0} and {1} more."] = new(
            "Contraste bajo para {0} y {1} más.", "Contraste faible pour {0} et {1} autres.",
            "Geringer Kontrast bei {0} und {1} weiteren.", "Contrasto basso per {0} e altri {1}.", "Contraste baixo para {0} e mais {1}."),
        ["The Windows color picker could not open. Enter the hex value in the color field."] = new(
            "No se pudo abrir el selector de color de Windows. Escribe el valor hexadecimal en el campo de color.",
            "Impossible d’ouvrir le sélecteur de couleurs de Windows. Saisissez la valeur hexadécimale dans le champ de couleur.",
            "Die Windows-Farbauswahl konnte nicht geöffnet werden. Den Hex-Wert im Farbfeld eingeben.",
            "Impossibile aprire il selettore colori di Windows. Inserisci il valore esadecimale nel campo del colore.",
            "Não foi possível abrir o seletor de cores do Windows. Digite o valor hexadecimal no campo de cor."),
        ["Appearance profile"] = new("Perfil de apariencia", "Profil d’apparence", "Darstellungsprofil", "Profilo di aspetto", "Perfil de aparência"),
        ["The appearance profile is empty."] = new(
            "El perfil de apariencia está vacío.", "Le profil d’apparence est vide.", "Das Darstellungsprofil ist leer.",
            "Il profilo di aspetto è vuoto.", "O perfil de aparência está vazio."),
        ["The file does not contain a valid appearance profile."] = new(
            "El archivo no contiene un perfil de apariencia válido.", "Le fichier ne contient pas de profil d’apparence valide.",
            "Die Datei enthält kein gültiges Darstellungsprofil.", "Il file non contiene un profilo di aspetto valido.",
            "O arquivo não contém um perfil de aparência válido."),
        ["Choose a file for the appearance profile."] = new(
            "Elige un archivo para el perfil de apariencia.", "Choisissez un fichier pour le profil d’apparence.",
            "Eine Datei für das Darstellungsprofil auswählen.", "Scegli un file per il profilo di aspetto.", "Escolha um arquivo para o perfil de aparência."),
        ["Appearance profile version {0} is unsupported. This app reads version {1}."] = new(
            "La versión {0} del perfil de apariencia no es compatible. Esta aplicación lee la versión {1}.",
            "La version {0} du profil d’apparence n’est pas prise en charge. Cette application lit la version {1}.",
            "Version {0} des Darstellungsprofils wird nicht unterstützt. Diese App liest Version {1}.",
            "La versione {0} del profilo di aspetto non è supportata. Questa app legge la versione {1}.",
            "A versão {0} do perfil de aparência não é compatível. Este aplicativo lê a versão {1}."),
        ["Could not load appearance settings. {0}"] = new(
            "No se pudo cargar la configuración de apariencia. {0}", "Impossible de charger les paramètres d’apparence. {0}",
            "Darstellungseinstellungen konnten nicht geladen werden. {0}", "Impossibile caricare le impostazioni dell’aspetto. {0}",
            "Não foi possível carregar as configurações de aparência. {0}"),
        ["Could not save appearance settings. {0}"] = new(
            "No se pudo guardar la configuración de apariencia. {0}", "Impossible d’enregistrer les paramètres d’apparence. {0}",
            "Darstellungseinstellungen konnten nicht gespeichert werden. {0}", "Impossibile salvare le impostazioni dell’aspetto. {0}",
            "Não foi possível salvar as configurações de aparência. {0}"),
        ["Import appearance profile"] = new(
            "Importar perfil de apariencia", "Importer un profil d’apparence", "Darstellungsprofil importieren", "Importa profilo di aspetto", "Importar perfil de aparência"),
        ["Imported {0}."] = new("Se importó {0}.", "{0} importé.", "{0} importiert.", "{0} importato.", "{0} importado."),
        ["Could not import the profile. {0}"] = new(
            "No se pudo importar el perfil. {0}", "Impossible d’importer le profil. {0}", "Das Profil konnte nicht importiert werden. {0}",
            "Impossibile importare il profilo. {0}", "Não foi possível importar o perfil. {0}"),
        ["Export appearance profile"] = new(
            "Exportar perfil de apariencia", "Exporter le profil d’apparence", "Darstellungsprofil exportieren", "Esporta profilo di aspetto", "Exportar perfil de aparência"),
        ["Exported {0}."] = new("Se exportó {0}.", "{0} exporté.", "{0} exportiert.", "{0} esportato.", "{0} exportado."),
        ["Could not export the profile. {0}"] = new(
            "No se pudo exportar el perfil. {0}", "Impossible d’exporter le profil. {0}", "Das Profil konnte nicht exportiert werden. {0}",
            "Impossibile esportare il profilo. {0}", "Não foi possível exportar o perfil. {0}"),
        ["Restore the original colors, typography, and layout?"] = new(
            "¿Restaurar los colores, la tipografía y la disposición originales?",
            "Rétablir les couleurs, la typographie et la disposition d’origine ?",
            "Ursprüngliche Farben, Typografie und Anordnung wiederherstellen?",
            "Ripristinare i colori, la tipografia e la disposizione originali?",
            "Restaurar as cores, a tipografia e o layout originais?"),
        ["Default appearance restored."] = new(
            "Se restauró la apariencia predeterminada.", "Apparence par défaut rétablie.", "Standarddarstellung wiederhergestellt.",
            "Aspetto predefinito ripristinato.", "A aparência padrão foi restaurada."),
        ["Could not restore the workspace. {0}"] = new(
            "No se pudo restaurar el espacio de trabajo. {0}", "Impossible de rétablir l’espace de travail. {0}",
            "Der Arbeitsbereich konnte nicht wiederhergestellt werden. {0}", "Impossibile ripristinare l’area di lavoro. {0}",
            "Não foi possível restaurar o espaço de trabalho. {0}"),
        ["Workspace background"] = new(
            "Fondo del espacio de trabajo", "Fond de l’espace de travail", "Arbeitsbereichshintergrund", "Sfondo area di lavoro", "Fundo do espaço de trabalho"),
        ["Navigation background"] = new(
            "Fondo de la navegación", "Fond de navigation", "Navigationshintergrund", "Sfondo navigazione", "Fundo da navegação"),
        ["Panel background"] = new("Fondo del panel", "Fond du panneau", "Fensterhintergrund", "Sfondo pannello", "Fundo do painel"),
        ["Input background"] = new("Fondo de entrada", "Fond des champs", "Eingabefeldhintergrund", "Sfondo campo di input", "Fundo dos campos"),
        ["Control border"] = new("Borde del control", "Bordure du contrôle", "Rahmen von Bedienelementen", "Bordo del controllo", "Borda do controle"),
        ["Panel divider"] = new("Separador de paneles", "Séparateur de panneaux", "Fenstertrennleiste", "Divisore dei pannelli", "Divisor de painéis"),
        ["Primary text"] = new("Texto principal", "Texte principal", "Primärtext", "Testo primario", "Texto principal"),
        ["Secondary text"] = new("Texto secundario", "Texte secondaire", "Sekundärtext", "Testo secondario", "Texto secundário"),
        ["Accent"] = new("Color de acento", "Couleur d’accent", "Akzentfarbe", "Colore in evidenza", "Cor de destaque"),
        ["Accent hover"] = new(
            "Acento al pasar el cursor", "Accent au survol", "Akzentfarbe bei Mauszeigerkontakt", "Evidenza al passaggio del puntatore", "Destaque ao passar o cursor"),
        ["Text on accent"] = new("Texto sobre el acento", "Texte sur l’accent", "Text auf Akzentfarbe", "Testo su colore in evidenza", "Texto sobre o destaque"),
        ["Selected background"] = new("Fondo de selección", "Fond de la sélection", "Auswahlhintergrund", "Sfondo selezione", "Fundo da seleção"),
        ["Control hover"] = new(
            "Control al pasar el cursor", "Contrôle au survol", "Bedienelement bei Mauszeigerkontakt",
            "Controllo al passaggio del puntatore", "Controle ao passar o cursor"),
        ["Hover border"] = new(
            "Borde al pasar el cursor", "Bordure au survol", "Rahmen bei Mauszeigerkontakt", "Bordo al passaggio del puntatore", "Borda ao passar o cursor"),
        ["Selection border"] = new(
            "Borde de selección", "Bordure de la sélection", "Auswahlrahmen", "Bordo della selezione", "Borda da seleção"),
        ["Focus on accent"] = new(
            "Foco sobre el acento", "Focus sur l’accent", "Fokus auf Akzentfarbe", "Focus su colore in evidenza", "Foco sobre o destaque"),
        ["Scrollbar thumb"] = new(
            "Control de desplazamiento", "Curseur de défilement", "Bildlaufregler", "Cursore di scorrimento", "Controle de rolagem"),
        ["Scrollbar thumb hover"] = new(
            "Control de desplazamiento al pasar el cursor", "Curseur de défilement au survol", "Bildlaufregler bei Mauszeigerkontakt",
            "Cursore di scorrimento al passaggio del puntatore", "Controle de rolagem ao passar o cursor"),
        ["Command and log text"] = new(
            "Texto de comandos y registros", "Texte des commandes et du journal", "Befehls- und Protokolltext",
            "Testo di comandi e registro", "Texto de comandos e registros"),
        ["workspace text"] = new("texto del espacio de trabajo", "texte de l’espace de travail", "Arbeitsbereichstext", "testo dell’area di lavoro", "texto do espaço de trabalho"),
        ["panel text"] = new("texto del panel", "texte du panneau", "Fenstertext", "testo del pannello", "texto do painel"),
        ["input text"] = new("texto de entrada", "texte des champs", "Eingabetext", "testo dei campi", "texto dos campos"),
        ["navigation text"] = new("texto de navegación", "texte de navigation", "Navigationstext", "testo di navigazione", "texto de navegação"),
        ["secondary text"] = new("texto secundario", "texte secondaire", "Sekundärtext", "testo secondario", "texto secundário"),
        ["selected navigation text"] = new(
            "texto de navegación seleccionado", "texte de navigation sélectionné", "ausgewählten Navigationstext",
            "testo di navigazione selezionato", "texto de navegação selecionado"),
        ["primary button text"] = new(
            "texto del botón principal", "texte du bouton principal", "Text der primären Schaltfläche", "testo del pulsante principale", "texto do botão principal"),
        ["log text"] = new("texto del registro", "texte du journal", "Protokolltext", "testo del registro", "texto do registro"),
        ["input borders"] = new("bordes de entrada", "bordures des champs", "Eingabefeldrahmen", "bordi dei campi", "bordas dos campos"),
        ["button borders"] = new("bordes de botones", "bordures des boutons", "Schaltflächenrahmen", "bordi dei pulsanti", "bordas dos botões"),
        ["keyboard focus outline"] = new(
            "contorno de foco del teclado", "contour du focus clavier", "Tastaturfokusrahmen", "contorno del focus da tastiera", "contorno do foco do teclado"),
        ["scrollbar thumb"] = new(
            "control de desplazamiento", "curseur de défilement", "Bildlaufregler", "cursore di scorrimento", "controle de rolagem"),

        // Workspace layouts
        ["Navigation"] = new("Navegación", "Navigation", "Navigation", "Navigazione", "Navegação"),
        ["Workspace"] = new("Espacio de trabajo", "Espace de travail", "Arbeitsbereich", "Area di lavoro", "Espaço de trabalho"),
        ["Dockable workspace"] = new(
            "Espacio de trabajo acoplable", "Espace de travail avec ancrage", "Andockbarer Arbeitsbereich",
            "Area di lavoro agganciabile", "Espaço de trabalho acoplável"),
        ["Layouts"] = new("Disposiciones", "Dispositions", "Anordnungen", "Disposizioni", "Layouts"),
        ["Save, switch, or arrange layouts"] = new(
            "Guardar, cambiar u ordenar disposiciones", "Enregistrer, changer ou organiser les dispositions",
            "Anordnungen speichern, wechseln oder bearbeiten", "Salva, cambia o organizza le disposizioni", "Salvar, trocar ou organizar layouts"),
        ["Layout options"] = new("Opciones de disposición", "Options de disposition", "Anordnungsoptionen", "Opzioni di disposizione", "Opções de layout"),
        ["Close layout menu"] = new(
            "Cerrar el menú de disposiciones", "Fermer le menu des dispositions", "Anordnungsmenü schließen",
            "Chiudi il menu delle disposizioni", "Fechar menu de layouts"),
        ["Workspace layouts"] = new(
            "Disposiciones del espacio de trabajo", "Dispositions de l’espace de travail", "Arbeitsbereichsanordnungen",
            "Disposizioni dell’area di lavoro", "Layouts do espaço de trabalho"),
        ["Current workspace"] = new(
            "Espacio de trabajo actual", "Espace de travail actuel", "Aktueller Arbeitsbereich", "Area di lavoro attuale", "Espaço de trabalho atual"),
        ["Arrange panels"] = new("Organizar paneles", "Organiser les panneaux", "Fenster anordnen", "Organizza pannelli", "Organizar painéis"),
        ["Return to classic"] = new(
            "Volver a la vista clásica", "Revenir à l’affichage classique", "Zur klassischen Ansicht", "Torna alla vista classica", "Voltar à exibição clássica"),
        ["Arrange mode"] = new("Modo de disposición", "Mode organisation", "Anordnungsmodus", "Modalità disposizione", "Modo de organização"),
        ["Classic mode"] = new("Modo clásico", "Mode classique", "Klassischer Modus", "Modalità classica", "Modo clássico"),
        ["Reset docking"] = new(
            "Restablecer acoplamiento", "Réinitialiser l’ancrage", "Fensteranordnung zurücksetzen", "Ripristina aggancio", "Redefinir acoplamento"),
        ["Saved layouts"] = new(
            "Disposiciones guardadas", "Dispositions enregistrées", "Gespeicherte Anordnungen", "Disposizioni salvate", "Layouts salvos"),
        ["No saved layouts."] = new(
            "No hay disposiciones guardadas.", "Aucune disposition enregistrée.", "Keine gespeicherten Anordnungen.",
            "Nessuna disposizione salvata.", "Nenhum layout salvo."),
        ["Apply"] = new("Aplicar", "Appliquer", "Anwenden", "Applica", "Aplicar"),
        ["Apply selected layout"] = new(
            "Aplicar la disposición seleccionada", "Appliquer la disposition sélectionnée", "Ausgewählte Anordnung anwenden",
            "Applica la disposizione selezionata", "Aplicar layout selecionado"),
        ["Update"] = new("Actualizar", "Mettre à jour", "Aktualisieren", "Aggiorna", "Atualizar"),
        ["Update selected layout"] = new(
            "Actualizar la disposición seleccionada", "Mettre à jour la disposition sélectionnée", "Ausgewählte Anordnung aktualisieren",
            "Aggiorna la disposizione selezionata", "Atualizar layout selecionado"),
        ["Delete…"] = new("Eliminar…", "Supprimer…", "Löschen…", "Elimina…", "Excluir…"),
        ["Delete selected layout"] = new(
            "Eliminar la disposición seleccionada", "Supprimer la disposition sélectionnée", "Ausgewählte Anordnung löschen",
            "Elimina la disposizione selezionata", "Excluir layout selecionado"),
        ["New layout name"] = new(
            "Nombre de la nueva disposición", "Nom de la nouvelle disposition", "Name der neuen Anordnung", "Nome della nuova disposizione", "Nome do novo layout"),
        ["Save new"] = new("Guardar nueva", "Enregistrer une nouvelle", "Neue speichern", "Salva nuova", "Salvar novo"),
        ["Save new layout"] = new(
            "Guardar nueva disposición", "Enregistrer une nouvelle disposition", "Neue Anordnung speichern", "Salva nuova disposizione", "Salvar novo layout"),
        ["Move or restore a panel"] = new(
            "Mover o restaurar un panel", "Déplacer ou rétablir un panneau", "Fenster verschieben oder wiederherstellen",
            "Sposta o ripristina un pannello", "Mover ou restaurar um painel"),
        ["Panel to move or restore"] = new(
            "Panel para mover o restaurar", "Panneau à déplacer ou à rétablir", "Fenster zum Verschieben oder Wiederherstellen",
            "Pannello da spostare o ripristinare", "Painel a mover ou restaurar"),
        ["Left"] = new("Izquierda", "Gauche", "Links", "Sinistra", "Esquerda"),
        ["Right"] = new("Derecha", "Droite", "Rechts", "Destra", "Direita"),
        ["Top"] = new("Arriba", "Haut", "Oben", "In alto", "Superior"),
        ["Bottom"] = new("Abajo", "Bas", "Unten", "In basso", "Inferior"),
        ["Center tab"] = new("Pestaña central", "Onglet central", "Mittlere Registerkarte", "Scheda centrale", "Aba central"),
        ["Float"] = new("Dejar flotante", "Détacher", "Lösen", "Rendi mobile", "Deixar flutuante"),
        ["Restore"] = new("Restaurar", "Rétablir", "Wiederherstellen", "Ripristina", "Restaurar"),
        ["Dock selected panel left"] = new(
            "Acoplar el panel seleccionado a la izquierda", "Ancrer le panneau sélectionné à gauche", "Ausgewähltes Fenster links andocken",
            "Aggancia a sinistra il pannello selezionato", "Acoplar painel selecionado à esquerda"),
        ["Dock selected panel right"] = new(
            "Acoplar el panel seleccionado a la derecha", "Ancrer le panneau sélectionné à droite", "Ausgewähltes Fenster rechts andocken",
            "Aggancia a destra il pannello selezionato", "Acoplar painel selecionado à direita"),
        ["Dock selected panel at the top"] = new(
            "Acoplar el panel seleccionado arriba", "Ancrer le panneau sélectionné en haut", "Ausgewähltes Fenster oben andocken",
            "Aggancia in alto il pannello selezionato", "Acoplar painel selecionado na parte superior"),
        ["Dock selected panel at the bottom"] = new(
            "Acoplar el panel seleccionado abajo", "Ancrer le panneau sélectionné en bas", "Ausgewähltes Fenster unten andocken",
            "Aggancia in basso il pannello selezionato", "Acoplar painel selecionado na parte inferior"),
        ["Dock selected panel as a center tab"] = new(
            "Acoplar el panel seleccionado como pestaña central", "Ancrer le panneau sélectionné en onglet central",
            "Ausgewähltes Fenster als mittlere Registerkarte andocken", "Aggancia il pannello selezionato come scheda centrale",
            "Acoplar painel selecionado como aba central"),
        ["Float selected panel"] = new(
            "Dejar flotante el panel seleccionado", "Détacher le panneau sélectionné", "Ausgewähltes Fenster lösen",
            "Rendi mobile il pannello selezionato", "Deixar flutuante o painel selecionado"),
        ["Restore selected panel"] = new(
            "Restaurar el panel seleccionado", "Rétablir le panneau sélectionné", "Ausgewähltes Fenster wiederherstellen",
            "Ripristina il pannello selezionato", "Restaurar painel selecionado"),
        ["Drag panel tabs to dock or float them."] = new(
            "Arrastra las pestañas para acoplar los paneles o dejarlos flotantes.",
            "Faites glisser les onglets pour ancrer ou détacher les panneaux.",
            "Registerkarten ziehen, um Fenster anzudocken oder zu lösen.",
            "Trascina le schede per agganciare i pannelli o renderli mobili.",
            "Arraste as abas para acoplar os painéis ou deixá-los flutuantes."),
        ["Working from {0}. Drag panel tabs to dock or float them."] = new(
            "Disposición actual: {0}. Arrastra las pestañas para acoplar los paneles o dejarlos flotantes.",
            "Disposition actuelle : {0}. Faites glisser les onglets pour ancrer ou détacher les panneaux.",
            "Aktuelle Anordnung: {0}. Registerkarten ziehen, um Fenster anzudocken oder zu lösen.",
            "Disposizione attuale: {0}. Trascina le schede per agganciare i pannelli o renderli mobili.",
            "Layout atual: {0}. Arraste as abas para acoplar os painéis ou deixá-los flutuantes."),
        ["Using the classic workspace layout."] = new(
            "Se usa la disposición clásica del espacio de trabajo.", "L’espace de travail utilise la disposition classique.",
            "Der Arbeitsbereich verwendet die klassische Anordnung.", "L’area di lavoro usa la disposizione classica.", "O espaço de trabalho usa o layout clássico."),

        // Presets and command validation
        ["Animated GIF"] = new("GIF animado", "GIF animé", "Animiertes GIF", "GIF animata", "GIF animado"),
        ["Animated WebP"] = new("WebP animado", "WebP animé", "Animiertes WebP", "WebP animato", "WebP animado"),
        ["Animated PNG"] = new("PNG animado", "PNG animé", "Animiertes PNG", "PNG animato", "PNG animado"),
        ["Ogg Video"] = new("Video Ogg", "Vidéo Ogg", "Ogg-Video", "Video Ogg", "Vídeo Ogg"),
        ["AMR Wideband"] = new("AMR de banda ancha", "AMR à large bande", "AMR-Breitband", "AMR a banda larga", "AMR de banda larga"),
        ["Remux · copy streams to MKV"] = new(
            "Remultiplexar · copiar flujos a MKV", "Remultiplexer · copier les flux dans un MKV", "Remux · Streams in MKV kopieren",
            "Rimultiplexa · copia i flussi in un MKV", "Remultiplexar · copiar fluxos para MKV"),
        ["Keep downloaded format"] = new(
            "Mantener el formato descargado", "Conserver le format téléchargé", "Format des Downloads beibehalten",
            "Mantieni il formato scaricato", "Manter o formato baixado"),
        ["An argument has an unclosed double quote."] = new(
            "Hay un argumento con comillas dobles sin cerrar.",
            "Un argument contient un guillemet double non fermé.",
            "In einem Argument fehlt ein schließendes doppeltes Anführungszeichen.",
            "In un argomento manca la virgoletta doppia di chiusura.",
            "Um argumento tem aspas duplas sem fechamento."),
    };
}
