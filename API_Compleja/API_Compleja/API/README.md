# **CREANDO UNA API COMPLEJA** 
## OBJETIVO
Desarrollar una API local no demasiado compleja y realizar llamadas a la misma con un nivel y organización algo más complicado que lo visto anteriormente en clase.

## DESCRIPCIóN
La API es `movies.json`. Una biblioteca de veinte películas la cual contiene información de los mismos tales como el titulo, la URL de la portada, el género, la puntuación sobre 5 puntos, etc.

¿Qué se ha hecho? 
- Se ha hecho un menú inicial, a pàrtir del cual puedes filtrar cada juego.

- Filtros `GetMovieBy`:
  - `Name`
  - `Rate`
  - `Genre`

- Se ha hecho un minijuego. Este Escoge una película al azar entre todas las que estan en la API y se muestra por pantalla la portada en ASCII. Esto ha sido posible gracias a la extension `SixLabors.ImageSharp` 

- En el apartado de `Controller` he añadido un método para el control de errores y ahorrar un poco de código. No obstante, tambien puedes encontrar los metodos ADD, DELETE, GET y UPDATE, así como el MovieController que sirve para dar funcionalidad a estos.

## UNA ÚNICA TERMINAL
Uno de los "retos" de este proyecto era como hacer para usar una sola terminal para desplegar el proyecto. He optado por realizar una serie de scripts en el apartado de `package.json`:

```ts
{
  "scripts": {
    "start-api": "node ./API/app/api/api.js",
    "start-main": "dotnet run --project ./API/API.csproj",
    "start-all": "start npm run start-api && dotnet run --project ./API/API.csproj"
  }
}
```
`start-api` mantiene el acceso a la API local.

`start-main` ejecuta el Main.cs
  
De esta forma lo único que se tiene que hacer es escribir `npm run start-all`, abriendo una consola conn Powershell para mantener abierto el acceso a la API, mientras que el usuario puede utilizar la aplicacion en el mismo VSCODE.

> # EASTER EGG
> Digamos que ha cierta película que tiene una portada un tanto CURIOSA.
