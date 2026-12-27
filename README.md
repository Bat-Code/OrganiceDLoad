**# OrganiceDLoad**



**Aplicación de escritorio (C# / .NET / Avalonia) que organiza tu carpeta de**

**Descargas por tipo de archivo, con vista previa y deshacer.**



**!\[Captura de la aplicación](docs/captura.png)**



**## Qué hace**

**- Clasifica archivos por extensión: instaladores, documentos, imágenes,**

&#x20; **videos, código y comprimidos.**

**- Muestra una vista previa de lo que va a mover antes de tocar nada.**

**- Lista los archivos desconocidos aparte.**

**- Nunca sobrescribe: si el nombre ya existe, numera el archivo.**

**- Ignora descargas a medias y archivos ocultos o de sistema.**

**- Registra cada movimiento y permite deshacer la última operación.**



**## Cómo está construido**

**- `Core`: lógica pura (clasificador, planificador, ejecutor), sin interfaz.**

**- `App`: interfaz con Avalonia y patrón MVVM.**

**- `Tests`: pruebas unitarias con xUnit.**



**## Decisiones de diseño**

**Planificar y ejecutar son pasos separados, lo que permite la vista previa y**

**probar la lógica sin riesgo para los archivos reales.**



**## Cómo ejecutarlo**

**1. Instala el SDK de .NET.**

**2. `dotnet run --project src/OrganiceDLoad.App`**



**## Hoja de ruta**

**- v0.2.0: detección de películas y series (por duración), subtítulos y**

&#x20; **carpetas de imágenes.**

**- v0.3.0: interfaz rediseñada y reglas personalizadas.**

