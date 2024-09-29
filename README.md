***Proyecto 2: Base de datos de música.***

Autor: García Gutiérrez Erick Gael.

Correo electrónico: erick6aelgg@ciencias.unam.mx

***Uso.***

Se usa DOTNET para el uso de este proyecto:

Puedes descargarlo desde:

    https://dotnet.microsoft.com/es-es/download/dotnet/8.0

Como ejemplo, en Fedora Linux, se instala de la siguiente forma:

    #En el directorio donde se decargó el archivo tar.gz
    
    #Crear directorio para guardar los arhivos de extracción.
    #En este ejemplo se crea un directorio oculto en el directorio raíz.
    mkdir -p ~/.dotnet 

    #Extracción de archivos en el directorio creado ("file" es el nombre del archivo.tar.gz descargado).
    tar -xzf tar zxf file.tar.gz -C ~/.dotnet 

Para agregar al path

    #Se agrega al PATH
    export PATH=$PATH:~/.dotnet 

    #Recarga el archivo de configuración:
    source ~/.bashrc 

Puedes agregar de manera definitiva al path modificando el archivo de configuración.
